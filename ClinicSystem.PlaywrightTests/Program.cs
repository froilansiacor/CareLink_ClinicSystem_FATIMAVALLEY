using Microsoft.Playwright;
using System.Text.RegularExpressions;

// ============================================================
// CLINIC SYSTEM - PLAYWRIGHT TEST SUITE
// TC-A01 .. TC-E05  (30 tests: A=8, B=4, C=7, D=6, E=5)
//
// Before running:
//   1. Start the ClinicSystem app (MySQL must be running and the database seeded).
//   2. Keep it running, then run:  dotnet run
//      (or  dotnet run -- http://localhost:5080  to use another address)
//
// The script signs in once at the start as SETUP.
// There are no login / sign-up / register test cases.
// ============================================================

string baseUrl = args.Length > 0 ? args[0].TrimEnd('/') : "http://localhost:5080";
bool pauseBetweenModules = true;

const string AdminUser = "admin";
const string AdminPass = "admin123";
const string DoctorUser = "drsantos";
const string DoctorPass = "doctor123";

using var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync(
    new BrowserTypeLaunchOptions
    {
        Headless = false,
        Channel = "chrome",
        SlowMo = 150
    }
);

var adminCtx = await browser.NewContextAsync(new BrowserNewContextOptions { IgnoreHTTPSErrors = true });
var doctorCtx = await browser.NewContextAsync(new BrowserNewContextOptions { IgnoreHTTPSErrors = true });
var admin = await adminCtx.NewPageAsync();
var doctor = await doctorCtx.NewPageAsync();
admin.SetDefaultTimeout(8000);
doctor.SetDefaultTimeout(8000);

// The doctor "Decline" button asks "Decline this appointment?" - accept it
doctor.Dialog += async (_, d) => await d.AcceptAsync();

var results = new List<(string Id, bool Pass)>();

// ---------- helpers ----------
string N(string? s) => Regex.Replace(s ?? "", @"\s+", " ").Trim();

async Task<string> Txt(ILocator l) => N(await l.First.TextContentAsync());

async Task<string> Alert(IPage p) => await Txt(p.Locator(".alert"));

async Task<string> Errors(IPage p)
{
    await p.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    await p.WaitForTimeoutAsync(400);
    var all = await p.Locator(".text-danger").AllTextContentsAsync();
    return string.Join(" | ", all.Select(N).Where(t => t != ""));
}

ILocator Row(IPage p, string text) =>
    p.Locator("table tbody tr", new PageLocatorOptions { HasText = text });

async Task Save(IPage p) => await p.Locator("main button[type='submit']").ClickAsync();

async Task<string> Cell(IPage p, string rowText, int index) =>
    await Txt(Row(p, rowText).Locator("td").Nth(index));

async Task Tc(string id, string title, Func<Task<(string Expected, string Actual)>> body)
{
    string expected, actual;
    try
    {
        (expected, actual) = await body();
    }
    catch (Exception ex)
    {
        expected = "no exception";
        actual = $"{ex.GetType().Name}: {ex.Message.Split('\n')[0]}";
    }

    bool pass = expected == actual;
    results.Add((id, pass));
    Console.WriteLine($"{id} - {title}");
    Console.WriteLine($"Expected: {expected}");
    Console.WriteLine($"Actual:   {actual}");
    Console.WriteLine($"Result:   {(pass ? "PASS" : "FAIL")}");
    Console.WriteLine();
}

void Module(string name)
{
    Console.WriteLine("==================================================");
    Console.WriteLine($"MODULE: {name}");
    Console.WriteLine("==================================================");
}

async Task PauseIfNeeded(string next)
{
    if (pauseBetweenModules)
    {
        Console.WriteLine($"Press Enter to proceed to {next}.");
        Console.ReadLine();
    }
    // The login cookie expires after 30 minutes of inactivity, so after a pause
    // make sure both browser sessions are still signed in.
    await EnsureSignedIn(admin, "Admin", AdminUser, AdminPass);
    await EnsureSignedIn(doctor, "Doctor", DoctorUser, DoctorPass);
}

// ---------- unique test data ----------
string run = DateTime.Now.ToString("HHmmss");
int seq = 0;
string U(string prefix) => $"{prefix}{run}x{++seq}";

var slotBase = DateTime.Today.AddDays(30 + Random.Shared.Next(1, 3000)).AddHours(8);
int slot = 0;
DateTime NextSlot() => slotBase.AddMinutes(30 * slot++);
string Dt(DateTime d) => d.ToString("yyyy-MM-ddTHH:mm");

// ---------- setup: sign in once (not a test case) ----------
async Task LoginAs(IPage p, string role, string user, string pass)
{
    await p.GotoAsync($"{baseUrl}/Account/SignIn?role={role}");
    await p.Locator("#Username").FillAsync(user);
    await p.Locator("#Password").FillAsync(pass);
    await p.Locator("main button[type='submit']").ClickAsync();
    await p.Locator("button:has-text('Logout')").WaitForAsync();
}

async Task EnsureSignedIn(IPage p, string role, string user, string pass)
{
    await p.GotoAsync(baseUrl);
    if (await p.Locator("button:has-text('Logout')").CountAsync() == 0)
        await LoginAs(p, role, user, pass);
}

try
{
    await LoginAs(admin, "Admin", AdminUser, AdminPass);
    await LoginAs(doctor, "Doctor", DoctorUser, DoctorPass);
}
catch (Exception ex)
{
    Console.WriteLine("SETUP FAILED. Is the ClinicSystem app running at " + baseUrl + " ?");
    Console.WriteLine(ex.Message);
    return;
}

// ---------- page helpers (patients) ----------
async Task FillPatientForm(string first, string last, string phone, string email, string dob = "1992-04-10")
{
    await admin.Locator("#FirstName").FillAsync(first);
    await admin.Locator("#LastName").FillAsync(last);
    await admin.Locator("#DateOfBirth").FillAsync(dob);
    await admin.Locator("#Gender").SelectOptionAsync("Male");
    await admin.Locator("#Phone").FillAsync(phone);
    await admin.Locator("#Email").FillAsync(email);
    await admin.Locator("#Address").FillAsync("Test Address, Cebu");
}

async Task<string> AddPatient(string first, string last, string phone = "0912-345-6789")
{
    await admin.GotoAsync(baseUrl + "/Patients/Create");
    await FillPatientForm(first, last, phone, last.ToLower() + "@mail.com");
    await Save(admin);
    return await Alert(admin);
}

async Task SearchPatients(string term)
{
    await admin.GotoAsync(baseUrl + "/Patients");
    await admin.Locator("input[name='search']").FillAsync(term);
    await admin.Locator("button:has-text('Search')").ClickAsync();
    await admin.WaitForURLAsync("**search=**");
}

// ---------- page helpers (appointments) ----------
async Task FillAppointment(string patient, string doctorName, string reason, string status, DateTime when)
{
    await admin.GotoAsync(baseUrl + "/Appointments/Create");
    await admin.Locator("#PatientId").SelectOptionAsync(new SelectOptionValue { Label = patient });
    await admin.Locator("#DoctorId").SelectOptionAsync(new SelectOptionValue { Label = doctorName });
    await admin.Locator("#AppointmentDate").FillAsync(Dt(when));
    await admin.Locator("#Status").SelectOptionAsync(new SelectOptionValue { Label = status });
    await admin.Locator("#Reason").FillAsync(reason);
    await Save(admin);
}

// Books an appointment through the admin form and returns its (unique) reason
async Task<string> NewAppt(string patient, string doctorName, string status, string tag, DateTime? when = null)
{
    string reason = U(tag);
    await FillAppointment(patient, doctorName, reason, status, when ?? NextSlot());
    await Alert(admin);
    return reason;
}

async Task<string> BadgeOf(string reason)
{
    await admin.GotoAsync(baseUrl + "/Appointments");
    return await Txt(Row(admin, reason).Locator(".badge"));
}

// Pulls the numeric id off the end of an Edit link such as /Appointments/Edit/12
async Task<int> ApptIdOf(string reason)
{
    await admin.GotoAsync(baseUrl + "/Appointments");
    string? href = await Row(admin, reason).Locator("a:has-text('Edit')").GetAttributeAsync("href");
    return int.Parse(Regex.Match(href ?? "", @"\d+$").Value);
}

// Runs one step of a test; if it fails, the error says which step it was
async Task Step(string name, Func<Task> action)
{
    try { await action(); }
    catch (Exception ex) { throw new Exception($"step '{name}' failed: {ex.Message.Split('\n')[0]}"); }
}

const string SaveBtn = "main button[type='submit']:has-text('Save'):not(:has-text('mark'))";

// ---------- page helpers (doctor portal) ----------
async Task OpenDoctorAppt(string tab, string reason)
{
    await doctor.GotoAsync($"{baseUrl}/DoctorPortal?tab={tab}");
    await Row(doctor, reason).Locator("a.btn-outline-primary").ClickAsync();
}

// ============================================================
// MODULE A: PATIENT MANAGEMENT  (add, update, view, delete, search)   8 tests
// ============================================================
Module("A. Patient Management");

await Tc("TC-A01", "Patient list shows the heading, column headers and the seeded patients", async () =>
{
    await admin.GotoAsync(baseUrl + "/Patients");
    string heading = await Txt(admin.Locator("main h2"));
    var heads = (await admin.Locator("table thead th").AllTextContentsAsync()).Select(N);
    int rows = await admin.Locator("table tbody tr").CountAsync();
    return ("Patients|Name|Date of Birth|Gender|Phone|Email|Actions|True",
        $"{heading}|{string.Join("|", heads)}|{rows >= 6}");
});

await Tc("TC-A02", "Search by last name finds only that patient", async () =>
{
    await SearchPatients("Ramos");
    int rows = await admin.Locator("table tbody tr").CountAsync();
    string name = await Txt(admin.Locator("table tbody tr td").First);
    return ("1|Pedro Ramos", $"{rows}|{name}");
});

await Tc("TC-A03", "Empty add-patient form shows the required-field errors", async () =>
{
    await admin.GotoAsync(baseUrl + "/Patients/Create");
    await Save(admin);
    string errors = await Errors(admin);
    bool ok = errors.Contains("First name is required.") && errors.Contains("Last name is required.")
              && errors.Contains("Phone number is required.");
    return ("True", ok.ToString());
});

await Tc("TC-A04", "A new patient can be added and appears in the list", async () =>
{
    string last = U("Added");
    string alert = await AddPatient("Test", last);
    await admin.GotoAsync(baseUrl + "/Patients");
    int rows = await Row(admin, last).CountAsync();
    return ("Patient added successfully.|1", $"{alert}|{rows}");
});

await Tc("TC-A05", "View shows the patient's details, appointment history and consultation records", async () =>
{
    await admin.GotoAsync(baseUrl + "/Patients");
    await Row(admin, "Pedro Ramos").Locator("a:has-text('View')").ClickAsync();
    string heading = await Txt(admin.Locator("main h2"));
    string details = await Txt(admin.Locator("main dl"));
    string page = await Txt(admin.Locator("main"));
    return ("Pedro Ramos|True|True|True",
        $"{heading}|{details.Contains("Hagdan, Santa Fe, Cebu")}|{page.Contains("Appointment History")}|{page.Contains("Consultation Records")}");
});

await Tc("TC-A06", "A patient's phone number can be edited", async () =>
{
    string last = U("Edit");
    await AddPatient("Test", last);
    await admin.GotoAsync(baseUrl + "/Patients");
    await Row(admin, last).Locator("a:has-text('Edit')").ClickAsync();
    await admin.Locator("#Phone").FillAsync("0999-888-7777");
    await Save(admin);
    string alert = await Alert(admin);
    string phone = await Cell(admin, last, 3);
    return ("Patient updated successfully.|0999-888-7777", $"{alert}|{phone}");
});

await Tc("TC-A07", "A patient with no appointments can be deleted", async () =>
{
    string last = U("Del");
    await AddPatient("Test", last);
    await admin.GotoAsync(baseUrl + "/Patients");
    await Row(admin, last).Locator("a:has-text('Delete')").ClickAsync();
    await Save(admin);
    string alert = await Alert(admin);
    int rows = await Row(admin, last).CountAsync();
    return ("Patient deleted.|0", $"{alert}|{rows}");
});

await Tc("TC-A08", "A patient with a pending/accepted appointment cannot be deleted", async () =>
{
    string last = U("Busy");
    await AddPatient("Test", last);
    await NewAppt("Test " + last, "Dr. Maria Santos", "Pending", "Busy");
    await admin.GotoAsync(baseUrl + "/Patients");
    await Row(admin, last).Locator("a:has-text('Delete')").ClickAsync();
    string warning = await Alert(admin);
    int deleteButtons = await admin.Locator("main button[type='submit']").CountAsync();
    return ("True|0", $"{warning.Contains("pending or accepted appointment")}|{deleteButtons}");
});

await PauseIfNeeded("Module B (Doctor Management)");

// ============================================================
// MODULE B: DOCTOR MANAGEMENT  (profiles + specializations)   4 tests
// NOTE: the app currently only lists doctors (Create/Edit/Delete are TODO),
// so these tests cover the doctor profiles and specializations that exist.
// ============================================================
Module("B. Doctor Management");

await Tc("TC-B01", "Doctors page shows the heading, column headers and the doctors", async () =>
{
    await admin.GotoAsync(baseUrl + "/Doctors");
    string heading = await Txt(admin.Locator("main h2"));
    var heads = (await admin.Locator("table thead th").AllTextContentsAsync()).Select(N);
    int rows = await admin.Locator("table tbody tr").CountAsync();
    return ("Doctors|Name|Specialty|Phone|Email|True", $"{heading}|{string.Join("|", heads)}|{rows >= 5}");
});

await Tc("TC-B02", "Each doctor is listed with the correct specialization", async () =>
{
    await admin.GotoAsync(baseUrl + "/Doctors");
    var specs = new List<string>();
    foreach (var n in new[] { "Maria Santos", "Jose Reyes", "Ana Villanueva", "Carlo Mendoza", "Liza Fernandez" })
        specs.Add(await Cell(admin, n, 1));
    return ("General Medicine|Pediatrics|Dermatology|Cardiology|Dentistry", string.Join("|", specs));
});

await Tc("TC-B03", "Doctor profile shows the correct phone number and email", async () =>
{
    await admin.GotoAsync(baseUrl + "/Doctors");
    string phone = await Cell(admin, "Maria Santos", 2);
    string email = await Cell(admin, "Maria Santos", 3);
    return ("0917-111-2233|maria.santos@carelink.ph", $"{phone}|{email}");
});

await Tc("TC-B04", "A doctor account cannot open the admin Doctors page", async () =>
{
    await doctor.GotoAsync(baseUrl + "/Doctors");
    return ("True", doctor.Url.Contains("AccessDenied").ToString());
});

await PauseIfNeeded("Module C (Appointment Management)");

// ============================================================
// MODULE C: APPOINTMENT MANAGEMENT  (book, reschedule, delete, validation)   7 tests
// ============================================================
Module("C. Appointment Management");

await Tc("TC-C01", "Appointments page shows the heading and column headers", async () =>
{
    await admin.GotoAsync(baseUrl + "/Appointments");
    string heading = await Txt(admin.Locator("main h2"));
    var heads = (await admin.Locator("table thead th").AllTextContentsAsync()).Select(N);
    return ("Appointments|Date & Time|Patient|Doctor|Reason|Status|Actions", $"{heading}|{string.Join("|", heads)}");
});

await Tc("TC-C02", "An appointment can be booked and appears in the list as Pending", async () =>
{
    string reason = U("Book");
    await FillAppointment("Pedro Ramos", "Dr. Maria Santos", reason, "Pending", NextSlot());
    string alert = await Alert(admin);
    string badge = await BadgeOf(reason);
    return ("Appointment booked successfully.|Pending", $"{alert}|{badge}");
});

await Tc("TC-C03", "Empty booking form shows the required-field errors", async () =>
{
    await admin.GotoAsync(baseUrl + "/Appointments/Create");
    await Save(admin);
    string errors = await Errors(admin);
    bool ok = errors.Contains("Please select a patient.") && errors.Contains("Please select a doctor.")
              && errors.Contains("Reason for visit is required.");
    return ("True", ok.ToString());
});

await Tc("TC-C04", "Booking in the past is rejected", async () =>
{
    await FillAppointment("Pedro Ramos", "Dr. Maria Santos", U("Past"), "Pending", DateTime.Today.AddDays(-1).AddHours(9));
    return ("True", (await Errors(admin)).Contains("Appointment must be in the future.").ToString());
});

await Tc("TC-C05", "Double-booking the same doctor and time is blocked", async () =>
{
    var when = NextSlot();
    await NewAppt("Pedro Ramos", "Dr. Maria Santos", "Pending", "First", when);
    await FillAppointment("Sofia Lim", "Dr. Maria Santos", U("Second"), "Pending", when);
    return ("True", (await Errors(admin)).Contains("This doctor already has an appointment at that time.").ToString());
});

await Tc("TC-C06", "An appointment can be rescheduled to a new date and time", async () =>
{
    string reason = await NewAppt("Pedro Ramos", "Dr. Maria Santos", "Pending", "Resched");
    var newWhen = NextSlot();
    await admin.GotoAsync(baseUrl + "/Appointments");
    await Row(admin, reason).Locator("a:has-text('Edit')").ClickAsync();
    await admin.Locator("#AppointmentDate").FillAsync(Dt(newWhen));
    await Save(admin);
    string alert = await Alert(admin);
    await admin.GotoAsync(baseUrl + "/Appointments");
    await Row(admin, reason).Locator("a:has-text('Edit')").ClickAsync();
    string saved = await admin.Locator("#AppointmentDate").InputValueAsync();
    return ($"Appointment updated.|{Dt(newWhen)}", $"{alert}|{saved}");
});

await Tc("TC-C07", "An appointment can be deleted", async () =>
{
    string reason = await NewAppt("Pedro Ramos", "Dr. Maria Santos", "Pending", "Del");
    await admin.GotoAsync(baseUrl + "/Appointments");
    await Row(admin, reason).Locator("a:has-text('Delete')").ClickAsync();
    await Save(admin);
    string alert = await Alert(admin);
    int rows = await Row(admin, reason).CountAsync();
    return ("Appointment deleted.|0", $"{alert}|{rows}");
});

await PauseIfNeeded("Module D (Consultation Records)");

// ============================================================
// MODULE D: CONSULTATION RECORDS  (diagnosis, comment, prescription, access)   6 tests
// Signed in as Dr. Maria Santos
// ============================================================
Module("D. Consultation Records");

async Task<string> AcceptedForSantos(string patient = "Pedro Ramos") =>
    await NewAppt(patient, "Dr. Maria Santos", "Accepted", "Consult");

await Tc("TC-D01", "Doctor dashboard welcomes Dr. Maria Santos and shows the specialty", async () =>
{
    await doctor.GotoAsync(baseUrl + "/DoctorPortal");
    string welcome = await Txt(doctor.Locator("main h2"));
    string specialty = await Txt(doctor.Locator("div.mb-4 > p.mb-0"));
    return ("Welcome, Dr. Maria Santos|General Medicine", $"{welcome}|{specialty}");
});

await Tc("TC-D02", "Completed visit shows the saved doctor's comment and prescription", async () =>
{
    await OpenDoctorAppt("History", "Annual check-up");
    string comment = N(await doctor.Locator("#doctorComment").InputValueAsync());
    string rx = N(await doctor.Locator("#prescription").InputValueAsync());
    return ("Vital signs are normal. Keep a balanced diet and exercise 3 times a week.|Vitamin C 500 mg, once daily for 30 days.",
        $"{comment}|{rx}");
});

await Tc("TC-D03", "Diagnosis, comment, prescription and follow-up can be saved and reloaded", async () =>
{
    string reason = "";
    string diagnosis = U("Dx");
    await Step("book an Accepted appointment (admin)", async () => reason = await AcceptedForSantos());
    await Step("open it from the doctor's Accepted tab", () => OpenDoctorAppt("Accepted", reason));
    await Step("fill diagnosis", () => doctor.Locator("#diagnosis").FillAsync(diagnosis));
    await Step("fill comment", () => doctor.Locator("#doctorComment").FillAsync("Take plenty of rest."));
    await Step("fill prescription", () => doctor.Locator("#prescription").FillAsync("Paracetamol 500 mg, 3 times a day."));
    await Step("fill follow-up date", () => doctor.Locator("#followUpDate").FillAsync("2030-01-15"));
    await Step("click Save", () => doctor.Locator(SaveBtn).ClickAsync());
    string alert = "";
    await Step("read the success message", async () => alert = await Alert(doctor));
    string saved = string.Join("|",
        await doctor.Locator("#diagnosis").InputValueAsync(),
        N(await doctor.Locator("#doctorComment").InputValueAsync()),
        N(await doctor.Locator("#prescription").InputValueAsync()),
        await doctor.Locator("#followUpDate").InputValueAsync());
    return ($"Comment and prescription saved.|{diagnosis}|Take plenty of rest.|Paracetamol 500 mg, 3 times a day.|2030-01-15",
        $"{alert}|{saved}");
});

await Tc("TC-D04", "A saved consultation appears in the patient's record on the admin side", async () =>
{
    string reason = "";
    string diagnosis = U("Dx");
    await Step("book an Accepted appointment (admin)", async () => reason = await AcceptedForSantos());
    await Step("open it from the doctor's Accepted tab", () => OpenDoctorAppt("Accepted", reason));
    await Step("fill diagnosis", () => doctor.Locator("#diagnosis").FillAsync(diagnosis));
    await Step("fill prescription", () => doctor.Locator("#prescription").FillAsync("Amoxicillin 500 mg, 3 times a day."));
    await Step("click Save", () => doctor.Locator(SaveBtn).ClickAsync());
    await Step("read the success message", async () => await Alert(doctor));
    await Step("open Pedro Ramos in the admin Patients list", async () =>
    {
        await admin.GotoAsync(baseUrl + "/Patients");
        await Row(admin, "Pedro Ramos").Locator("a:has-text('View')").ClickAsync();
    });
    string page = await Txt(admin.Locator("main"));
    return ("True", page.Contains(diagnosis).ToString());
});

await Tc("TC-D05", "A pending appointment has no consultation form until it is accepted", async () =>
{
    string reason = await NewAppt("Pedro Ramos", "Dr. Maria Santos", "Pending", "NoConsult");
    await OpenDoctorAppt("Pending", reason);
    int forms = await doctor.Locator("#doctorComment").CountAsync();
    string body = await Txt(doctor.Locator("main"));
    return ("0|True", $"{forms}|{body.Contains("Respond to this request")}");
});

await Tc("TC-D06", "A doctor cannot open another doctor's appointment (access restricted)", async () =>
{
    string reason = await NewAppt("Sofia Lim", "Dr. Jose Reyes", "Pending", "OtherDr");
    int id = await ApptIdOf(reason);
    // Read the status without navigating: the browser reports an empty 404 page as a navigation error.
    var response = await doctor.Context.APIRequest.GetAsync($"{baseUrl}/DoctorPortal/Details/{id}",
        new APIRequestContextOptions { MaxRedirects = 0 });
    return ("404", response.Status.ToString());
});

await PauseIfNeeded("Module E (Appointment Tracking)");

// ============================================================
// MODULE E: APPOINTMENT TRACKING  (Pending -> Accepted/Declined -> Completed/Cancelled)   5 tests
// ============================================================
Module("E. Appointment Tracking");

await Tc("TC-E01", "Pending filter lists only Pending appointments", async () =>
{
    await NewAppt("Pedro Ramos", "Dr. Maria Santos", "Pending", "FilterP");
    await admin.GotoAsync(baseUrl + "/Appointments?status=Pending");
    var badges = (await admin.Locator("table tbody tr .badge").AllTextContentsAsync()).Select(N).Distinct();
    return ("Pending", string.Join("|", badges));
});

await Tc("TC-E02", "Doctor accepts a pending request and the status becomes Accepted", async () =>
{
    string reason = await NewAppt("Pedro Ramos", "Dr. Maria Santos", "Pending", "Accept");
    await doctor.GotoAsync($"{baseUrl}/DoctorPortal?tab=Pending");
    await Row(doctor, reason).Locator("button:has-text('Accept')").ClickAsync();
    string alert = await Alert(doctor);
    string badge = await BadgeOf(reason);
    return ("True|Accepted", $"{alert.Contains("accepted")}|{badge}");
});

await Tc("TC-E03", "Doctor declines a pending request and the status becomes Declined", async () =>
{
    string reason = await NewAppt("Pedro Ramos", "Dr. Maria Santos", "Pending", "Decline");
    await doctor.GotoAsync($"{baseUrl}/DoctorPortal?tab=Pending");
    await Row(doctor, reason).Locator("button:has-text('Decline')").ClickAsync();   // confirm dialog auto-accepted
    string alert = await Alert(doctor);
    string badge = await BadgeOf(reason);
    return ("True|Declined", $"{alert.Contains("declined")}|{badge}");
});

await Tc("TC-E04", "'Save & mark completed' changes an accepted appointment to Completed", async () =>
{
    string reason = await AcceptedForSantos();
    await OpenDoctorAppt("Accepted", reason);
    await doctor.Locator("#doctorComment").FillAsync("All good. Come back if symptoms return.");
    await doctor.Locator("button:has-text('mark completed')").ClickAsync();
    string alert = await Alert(doctor);
    string badge = await BadgeOf(reason);
    return ("Saved and marked as completed.|Completed", $"{alert}|{badge}");
});

await Tc("TC-E05", "A cancelled appointment shows under the Cancelled filter and the doctor's History", async () =>
{
    string reason = await NewAppt("Pedro Ramos", "Dr. Maria Santos", "Pending", "Cancel");
    await admin.GotoAsync(baseUrl + "/Appointments");
    await Row(admin, reason).Locator("a:has-text('Edit')").ClickAsync();
    await admin.Locator("#Status").SelectOptionAsync(new SelectOptionValue { Label = "Cancelled" });
    await Save(admin);
    await Alert(admin);

    await admin.GotoAsync(baseUrl + "/Appointments?status=Cancelled");
    string badge = await Txt(Row(admin, reason).Locator(".badge"));
    await doctor.GotoAsync($"{baseUrl}/DoctorPortal?tab=History");
    int inHistory = await Row(doctor, reason).CountAsync();
    return ("Cancelled|1", $"{badge}|{inHistory}");
});

// ============================================================
// SUMMARY
// ============================================================
var moduleNames = new Dictionary<string, string>
{
    ["A"] = "Patient Management",
    ["B"] = "Doctor Management",
    ["C"] = "Appointment Management",
    ["D"] = "Consultation Records",
    ["E"] = "Appointment Tracking"
};

Console.WriteLine("==================================================");
Console.WriteLine("SUMMARY");
Console.WriteLine("==================================================");
foreach (var group in results.GroupBy(r => r.Id.Substring(3, 1)))
{
    int passed = group.Count(r => r.Pass);
    Console.WriteLine($"{group.Key}. {moduleNames[group.Key],-24} {passed}/{group.Count()} PASS");
}
Console.WriteLine($"TOTAL: {results.Count(r => r.Pass)}/{results.Count} PASS");

var failed = results.Where(r => !r.Pass).Select(r => r.Id).ToList();
if (failed.Count > 0)
    Console.WriteLine("FAILED: " + string.Join(", ", failed));
Console.WriteLine();

Console.WriteLine("Press Enter to close the browser.");
Console.ReadLine();