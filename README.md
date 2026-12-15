# CareLink Clinic Appointment and Patient Management System

ASP.NET Core MVC + Bootstrap 5 with a **MySQL database** (Entity Framework Core, Pomelo provider).
Data is saved in the `clinic_db` database, so records stay after the app restarts.
Sample doctors, patients, logins and appointments are added automatically if the tables are empty.

## Requirements
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- MySQL Server and MySQL Workbench (running on `localhost`, port `3306`)

## Setup

### Step 1: Import the database
1. Open **MySQL Workbench** and connect to your local server.
2. Click **Server -> Data Import**.
3. Choose **Import from Self-Contained File** and select `Database/clinic_db.sql`.
4. Click **Start Import**.
5. Click the refresh icon next to **SCHEMAS**. `clinic_db` should now appear.

Alternative (command line): `mysql -u root -p < Database/clinic_db.sql`

### Step 2: Set your MySQL password
1. Open `appsettings.json`.
2. Find the connection string and replace the password with **your own MySQL root password**:
   ```
   "DefaultConnection": "Server=localhost;Port=3306;Database=clinic_db;User=root;Password=YOUR_PASSWORD;"
   ```
3. Save the file.

### Step 3: Run the app
Open Command Prompt in the project folder (the one that contains `ClinicSystem.csproj`) and run:
```
dotnet run --urls http://localhost:5080
```
The browser opens automatically. If your PC has a different .NET version, change `<TargetFramework>` in `ClinicSystem.csproj`.

### Troubleshooting
| Problem | Fix |
|---|---|
| `Access denied for user 'root'` | The password in `appsettings.json` does not match your MySQL password. |
| `Unable to connect to any of the specified MySQL hosts` | MySQL Server is not running. Start the MySQL service. |
| `Unknown database 'clinic_db'` or missing tables | Redo Step 1 (import `Database/clinic_db.sql`). |
| Console says `Could not seed the database` | The tables do not exist yet. Redo Step 1. |

## Logins
Home page -> **Login** -> choose **Patient**, **Doctor** or **Admin**.

| Type | Username | Password | Can access |
|---|---|---|---|
| Admin | `admin` | `admin123` | Dashboard, Patients, Appointments, Doctors |
| Doctor | `drsantos` | `doctor123` | Own appointments: accept / decline, comment, prescription |
| Doctor | `drreyes`, `drvillanueva`, `drmendoza`, `drfernandez` | `doctor123` | Same, for their own patients |
| Patient | `juan` / `maria` | `patient123` | Own appointments, doctor's comments and prescriptions |

Each login only works through its own form, and each role is blocked from the other roles' pages.

## Appointment flow
1. Admin (or a patient through the portal) books an appointment -> status **Pending**.
2. The doctor opens **My Appointments** and **Accepts** or **Declines** it (optional reason).
3. After accepting, the doctor adds a **comment** and **prescription**, and can mark it **Completed**.
4. The patient sees the status, comment and prescription under **My Appointments**.

Statuses: Pending, Accepted, Declined, Completed, Cancelled.

## Patient registration and booking
- **Register**: the landing page, navbar and login pages have a Register button. A new patient fills in
  personal details and a username/password and is signed in straight away.
- **Book an appointment**: Patient portal > Book Appointment. Choose a doctor (cards show specialty),
  pick a date/time and give a reason. The request is saved as **Pending** and the doctor sees it in the Doctor portal.
- **Cancel**: patients can cancel their own Pending or Accepted upcoming appointments.
- Double-booking the same doctor at the same time is blocked.
- Registrations and appointments are saved in the MySQL database and are kept after a restart.

## Status
| Module | Status |
|---|---|
| Landing page, 3-way login (Patient / Doctor / Admin), role-based access | Done |
| Patients CRUD + search (admin) | Done |
| Appointments CRUD + status filter + double-booking check (admin) | Done |
| Doctor portal: pending queue, accept / decline, comment + prescription | Done |
| Patient portal: view own details, appointments, comments, prescriptions | Done |
| Patient registration, book / cancel appointment | Done |
| MySQL database (EF Core) with automatic sample data | Done |
| About / Contact | Done (fill in your details) |
| Doctors management (admin) | List only - Create / Edit / Delete TODO |

## Structure
- `Database/clinic_db.sql` - MySQL export of the database (import this first)
- `Models/` - entities with validation attributes
- `Data/ApplicationDbContext.cs` - Entity Framework Core database context (MySQL)
- `Data/DbSeeder.cs` - adds sample doctors, patients, logins and appointments when tables are empty
- `Data/ClinicStore.cs` - data access used by the controllers
- `Controllers/` - Home, Account, Patients, Appointments, Doctors, DoctorPortal, Portal
- `Views/` - Razor views with Bootstrap
