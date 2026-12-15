-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: localhost    Database: clinic_db
-- ------------------------------------------------------
-- Server version	8.0.46

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Current Database: `clinic_db`
--

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `clinic_db` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `clinic_db`;

--
-- Table structure for table `appointments`
--

DROP TABLE IF EXISTS `appointments`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `appointments` (
  `AppointmentId` int NOT NULL AUTO_INCREMENT,
  `PatientId` int NOT NULL,
  `DoctorId` int NOT NULL,
  `AppointmentDate` datetime NOT NULL,
  `Reason` varchar(200) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Status` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Pending',
  `Notes` varchar(500) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `DoctorComment` varchar(500) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Prescription` varchar(500) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`AppointmentId`),
  KEY `idx_appt_doctor_date` (`DoctorId`,`AppointmentDate`),
  KEY `idx_appt_patient` (`PatientId`),
  KEY `idx_appt_status` (`Status`),
  CONSTRAINT `fk_appt_doctor` FOREIGN KEY (`DoctorId`) REFERENCES `doctors` (`DoctorId`) ON DELETE RESTRICT,
  CONSTRAINT `fk_appt_patient` FOREIGN KEY (`PatientId`) REFERENCES `patients` (`PatientId`) ON DELETE RESTRICT,
  CONSTRAINT `chk_appt_status` CHECK ((`Status` in (_utf8mb4'Pending',_utf8mb4'Accepted',_utf8mb4'Declined',_utf8mb4'Completed',_utf8mb4'Cancelled')))
) ENGINE=InnoDB AUTO_INCREMENT=98 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `appointments`
--

LOCK TABLES `appointments` WRITE;
/*!40000 ALTER TABLE `appointments` DISABLE KEYS */;
INSERT INTO `appointments` VALUES (1,1,1,'2026-12-04 09:00:00','Annual check-up','Completed','Blood pressure normal.','Vital signs are normal. Keep a balanced diet and exercise 3 times a week.','Vitamin C 500 mg, once daily for 30 days.'),(2,2,3,'2026-12-05 10:30:00','Skin rash consultation','Completed','Prescribed topical cream.','Mild contact dermatitis. Avoid scented soaps.','Hydrocortisone 1% cream, apply twice daily for 7 days.'),(3,3,2,'2026-12-06 14:00:00','Fever and cough','Cancelled','Patient did not show up.',NULL,NULL),(4,4,4,'2026-12-10 09:30:00','Chest pain follow-up','Pending',NULL,NULL,NULL),(5,5,5,'2026-12-10 11:00:00','Teeth cleaning','Accepted',NULL,NULL,NULL),(6,6,1,'2026-12-11 08:30:00','Headache and dizziness','Accepted',NULL,NULL,NULL),(7,1,3,'2026-12-14 15:00:00','Acne treatment','Pending',NULL,NULL,NULL),(8,2,1,'2026-12-10 14:00:00','Lab results review','Completed',NULL,'Rest at the house','Drink the anti-biotics 3x a day'),(9,3,1,'2026-12-12 10:00:00','Persistent cough','Accepted',NULL,NULL,NULL),(10,1,5,'2026-12-11 10:30:00','Sakit  heheh balew','Completed',NULL,'Toothache','Drink antibiotics'),(12,9,1,'2026-12-16 09:00:00','High Fever','Pending',NULL,NULL,NULL),(13,13,1,'2034-07-10 08:00:00','Busy202544x5','Pending',NULL,NULL,NULL),(14,3,1,'2034-07-10 08:30:00','Book202544x6','Pending',NULL,NULL,NULL),(15,3,1,'2034-07-10 09:00:00','First202544x8','Pending',NULL,NULL,NULL),(16,3,1,'2034-07-10 10:00:00','Resched202544x10','Pending',NULL,NULL,NULL),(18,3,1,'2034-07-10 11:00:00','Consult202544x12','Accepted',NULL,NULL,NULL),(19,3,1,'2034-07-10 11:30:00','Consult202544x14','Accepted',NULL,NULL,NULL),(20,3,1,'2034-07-10 12:00:00','NoConsult202544x16','Pending',NULL,NULL,NULL),(21,4,2,'2034-07-10 12:30:00','OtherDr202544x17','Pending',NULL,NULL,NULL),(22,3,1,'2034-07-10 13:00:00','FilterP202544x18','Pending',NULL,NULL,NULL),(23,3,1,'2034-07-10 13:30:00','Accept202544x19','Accepted',NULL,NULL,NULL),(24,3,1,'2034-07-10 14:00:00','Decline202544x20','Declined',NULL,NULL,NULL),(25,3,1,'2034-07-10 14:30:00','Consult202544x21','Completed',NULL,'All good. Come back if symptoms return.',NULL),(26,3,1,'2034-07-10 15:00:00','Cancel202544x22','Cancelled',NULL,NULL,NULL),(27,17,1,'2031-08-15 08:00:00','Busy203507x5','Pending',NULL,NULL,NULL),(28,3,1,'2031-08-15 08:30:00','Book203507x6','Pending',NULL,NULL,NULL),(29,3,1,'2031-08-15 09:00:00','First203507x8','Pending',NULL,NULL,NULL),(30,3,1,'2031-08-15 10:00:00','Resched203507x10','Pending',NULL,NULL,NULL),(32,3,1,'2031-08-15 11:00:00','Consult203507x12','Accepted',NULL,NULL,NULL),(33,3,1,'2031-08-15 11:30:00','Consult203507x14','Accepted',NULL,NULL,NULL),(34,3,1,'2031-08-15 12:00:00','NoConsult203507x16','Pending',NULL,NULL,NULL),(35,4,2,'2031-08-15 12:30:00','OtherDr203507x17','Pending',NULL,NULL,NULL),(36,3,1,'2031-08-15 13:00:00','FilterP203507x18','Pending',NULL,NULL,NULL),(37,3,1,'2031-08-15 13:30:00','Accept203507x19','Accepted',NULL,NULL,NULL),(38,3,1,'2031-08-15 14:00:00','Decline203507x20','Declined',NULL,NULL,NULL),(39,3,1,'2031-08-15 14:30:00','Consult203507x21','Completed',NULL,'All good. Come back if symptoms return.',NULL),(40,3,1,'2031-08-15 15:00:00','Cancel203507x22','Cancelled',NULL,NULL,NULL),(41,21,1,'2033-04-04 08:00:00','Busy204102x5','Pending',NULL,NULL,NULL),(42,3,1,'2033-04-04 08:30:00','Book204102x6','Pending',NULL,NULL,NULL),(43,3,1,'2033-04-04 09:00:00','First204102x8','Pending',NULL,NULL,NULL),(44,3,1,'2033-04-04 10:00:00','Resched204102x10','Pending',NULL,NULL,NULL),(46,3,1,'2033-04-04 11:00:00','Consult204102x13','Accepted',NULL,'Take plenty of rest.','Paracetamol 500 mg, 3 times a day.'),(47,3,1,'2033-04-04 11:30:00','Consult204102x15','Accepted',NULL,NULL,'Amoxicillin 500 mg, 3 times a day.'),(48,3,1,'2033-04-04 12:00:00','NoConsult204102x16','Pending',NULL,NULL,NULL),(49,4,2,'2033-04-04 12:30:00','OtherDr204102x17','Pending',NULL,NULL,NULL),(50,3,1,'2033-04-04 13:00:00','FilterP204102x18','Pending',NULL,NULL,NULL),(51,3,1,'2033-04-04 13:30:00','Accept204102x19','Accepted',NULL,NULL,NULL),(52,3,1,'2033-04-04 14:00:00','Decline204102x20','Declined',NULL,NULL,NULL),(53,3,1,'2033-04-04 14:30:00','Consult204102x21','Completed',NULL,'All good. Come back if symptoms return.',NULL),(54,3,1,'2033-04-04 15:00:00','Cancel204102x22','Cancelled',NULL,NULL,NULL),(55,22,1,'2026-12-16 10:00:00','Agayyy','Accepted',NULL,NULL,NULL),(56,26,1,'2034-03-10 08:00:00','Busy124825x5','Pending',NULL,NULL,NULL),(57,3,1,'2034-03-10 08:30:00','Book124825x6','Pending',NULL,NULL,NULL),(58,3,1,'2034-03-10 09:00:00','First124825x8','Pending',NULL,NULL,NULL),(59,3,1,'2034-03-10 10:00:00','Resched124825x10','Pending',NULL,NULL,NULL),(61,3,1,'2034-03-10 11:00:00','Consult124825x13','Accepted',NULL,'Take plenty of rest.','Paracetamol 500 mg, 3 times a day.'),(62,3,1,'2034-03-10 11:30:00','Consult124825x15','Accepted',NULL,NULL,'Amoxicillin 500 mg, 3 times a day.'),(63,3,1,'2034-03-10 12:00:00','NoConsult124825x16','Pending',NULL,NULL,NULL),(64,4,2,'2034-03-10 12:30:00','OtherDr124825x17','Pending',NULL,NULL,NULL),(65,3,1,'2034-03-10 13:00:00','FilterP124825x18','Pending',NULL,NULL,NULL),(66,3,1,'2034-03-10 13:30:00','Accept124825x19','Accepted',NULL,NULL,NULL),(67,3,1,'2034-03-10 14:00:00','Decline124825x20','Declined',NULL,NULL,NULL),(68,3,1,'2034-03-10 14:30:00','Consult124825x21','Completed',NULL,'All good. Come back if symptoms return.',NULL),(69,3,1,'2034-03-10 15:00:00','Cancel124825x22','Cancelled',NULL,NULL,NULL),(70,30,1,'2034-10-17 08:00:00','Busy180419x5','Pending',NULL,NULL,NULL),(71,3,1,'2034-10-17 08:30:00','Book180419x6','Pending',NULL,NULL,NULL),(72,3,1,'2034-10-17 09:00:00','First180419x8','Pending',NULL,NULL,NULL),(73,3,1,'2034-10-17 10:00:00','Resched180419x10','Pending',NULL,NULL,NULL),(75,3,1,'2034-10-17 11:00:00','Consult180419x13','Accepted',NULL,'Take plenty of rest.','Paracetamol 500 mg, 3 times a day.'),(76,3,1,'2034-10-17 11:30:00','Consult180419x15','Accepted',NULL,NULL,'Amoxicillin 500 mg, 3 times a day.'),(77,3,1,'2034-10-17 12:00:00','NoConsult180419x16','Pending',NULL,NULL,NULL),(78,4,2,'2034-10-17 12:30:00','OtherDr180419x17','Pending',NULL,NULL,NULL),(79,3,1,'2034-10-17 13:00:00','FilterP180419x18','Pending',NULL,NULL,NULL),(80,3,1,'2034-10-17 13:30:00','Accept180419x19','Accepted',NULL,NULL,NULL),(81,3,1,'2034-10-17 14:00:00','Decline180419x20','Declined',NULL,NULL,NULL),(82,3,1,'2034-10-17 14:30:00','Consult180419x21','Completed',NULL,'All good. Come back if symptoms return.',NULL),(83,3,1,'2034-10-17 15:00:00','Cancel180419x22','Cancelled',NULL,NULL,NULL),(84,34,1,'2033-12-10 08:00:00','Busy200414x5','Pending',NULL,NULL,NULL),(85,3,1,'2033-12-10 08:30:00','Book200414x6','Pending',NULL,NULL,NULL),(86,3,1,'2033-12-10 09:00:00','First200414x8','Pending',NULL,NULL,NULL),(87,3,1,'2033-12-10 10:00:00','Resched200414x10','Pending',NULL,NULL,NULL),(89,3,1,'2033-12-10 11:00:00','Consult200414x13','Accepted',NULL,'Take plenty of rest.','Paracetamol 500 mg, 3 times a day.'),(90,3,1,'2033-12-10 11:30:00','Consult200414x15','Accepted',NULL,NULL,'Amoxicillin 500 mg, 3 times a day.'),(91,3,1,'2033-12-10 12:00:00','NoConsult200414x16','Pending',NULL,NULL,NULL),(92,4,2,'2033-12-10 12:30:00','OtherDr200414x17','Pending',NULL,NULL,NULL),(93,3,1,'2033-12-10 13:00:00','FilterP200414x18','Pending',NULL,NULL,NULL),(94,3,1,'2033-12-10 13:30:00','Accept200414x19','Accepted',NULL,NULL,NULL),(95,3,1,'2033-12-10 14:00:00','Decline200414x20','Declined',NULL,NULL,NULL),(96,3,1,'2033-12-10 14:30:00','Consult200414x21','Completed',NULL,'All good. Come back if symptoms return.',NULL),(97,3,1,'2033-12-10 15:00:00','Cancel200414x22','Cancelled',NULL,NULL,NULL);
/*!40000 ALTER TABLE `appointments` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `consultationrecords`
--

DROP TABLE IF EXISTS `consultationrecords`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `consultationrecords` (
  `ConsultationRecordId` int NOT NULL AUTO_INCREMENT,
  `AppointmentId` int NOT NULL,
  `PatientId` int NOT NULL,
  `DoctorId` int NOT NULL,
  `Diagnosis` varchar(200) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `DoctorComment` varchar(500) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Prescription` varchar(500) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `FollowUpDate` datetime(6) DEFAULT NULL,
  `CreatedAt` datetime(6) NOT NULL,
  `UpdatedAt` datetime(6) NOT NULL,
  PRIMARY KEY (`ConsultationRecordId`),
  UNIQUE KEY `IX_ConsultationRecords_AppointmentId` (`AppointmentId`),
  KEY `IX_ConsultationRecords_PatientId` (`PatientId`),
  KEY `IX_ConsultationRecords_DoctorId` (`DoctorId`),
  CONSTRAINT `FK_ConsultationRecords_Appointments` FOREIGN KEY (`AppointmentId`) REFERENCES `appointments` (`AppointmentId`) ON DELETE CASCADE,
  CONSTRAINT `FK_ConsultationRecords_Doctors` FOREIGN KEY (`DoctorId`) REFERENCES `doctors` (`DoctorId`) ON DELETE RESTRICT,
  CONSTRAINT `FK_ConsultationRecords_Patients` FOREIGN KEY (`PatientId`) REFERENCES `patients` (`PatientId`) ON DELETE RESTRICT
) ENGINE=InnoDB AUTO_INCREMENT=20 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `consultationrecords`
--

LOCK TABLES `consultationrecords` WRITE;
/*!40000 ALTER TABLE `consultationrecords` DISABLE KEYS */;
INSERT INTO `consultationrecords` VALUES (1,1,1,1,NULL,'Vital signs are normal. Keep a balanced diet and exercise 3 times a week.','Vitamin C 500 mg, once daily for 30 days.',NULL,'2026-12-04 09:00:00.000000','2026-12-04 09:00:00.000000'),(2,2,2,3,NULL,'Mild contact dermatitis. Avoid scented soaps.','Hydrocortisone 1% cream, apply twice daily for 7 days.',NULL,'2026-12-05 10:30:00.000000','2026-12-05 10:30:00.000000'),(3,10,1,5,NULL,'Toothache','Drink antibiotics',NULL,'2026-12-11 10:30:00.000000','2026-12-14 16:27:47.316634'),(4,8,2,1,'Broken Bones','Rest at the house','Drink the anti-biotics 3x a day',NULL,'2026-12-14 00:46:04.383417','2026-12-14 00:46:06.532950'),(6,25,3,1,NULL,'All good. Come back if symptoms return.',NULL,NULL,'2026-12-14 20:27:04.269638','2026-12-14 20:27:04.272562'),(7,39,3,1,NULL,'All good. Come back if symptoms return.',NULL,NULL,'2026-12-14 20:36:26.697001','2026-12-14 20:36:26.700717'),(8,46,3,1,'Dx204102x12','Take plenty of rest.','Paracetamol 500 mg, 3 times a day.','2030-01-15 00:00:00.000000','2026-12-14 20:42:23.942821','2026-12-14 20:42:23.945768'),(9,47,3,1,'Dx204102x14',NULL,'Amoxicillin 500 mg, 3 times a day.',NULL,'2026-12-14 20:42:29.341795','2026-12-14 20:42:29.341903'),(10,53,3,1,NULL,'All good. Come back if symptoms return.',NULL,NULL,'2026-12-14 20:42:52.052979','2026-12-14 20:42:52.053071'),(11,61,3,1,'Dx124825x12','Take plenty of rest.','Paracetamol 500 mg, 3 times a day.','2030-01-15 00:00:00.000000','2026-12-15 12:49:56.903910','2026-12-15 12:49:56.906812'),(12,62,3,1,'Dx124825x14',NULL,'Amoxicillin 500 mg, 3 times a day.',NULL,'2026-12-15 12:50:02.307712','2026-12-15 12:50:02.307818'),(13,68,3,1,NULL,'All good. Come back if symptoms return.',NULL,NULL,'2026-12-15 12:50:25.778185','2026-12-15 12:50:25.778273'),(14,75,3,1,'Dx180419x12','Take plenty of rest.','Paracetamol 500 mg, 3 times a day.','2030-01-15 00:00:00.000000','2026-12-15 18:06:02.405159','2026-12-15 18:06:02.407911'),(15,76,3,1,'Dx180419x14',NULL,'Amoxicillin 500 mg, 3 times a day.',NULL,'2026-12-15 18:06:07.806298','2026-12-15 18:06:07.806471'),(16,82,3,1,NULL,'All good. Come back if symptoms return.',NULL,NULL,'2026-12-15 18:06:53.055793','2026-12-15 18:06:53.055886'),(17,89,3,1,'Dx200414x12','Take plenty of rest.','Paracetamol 500 mg, 3 times a day.','2030-01-15 00:00:00.000000','2026-12-15 20:06:10.368108','2026-12-15 20:06:10.371046'),(18,90,3,1,'Dx200414x14',NULL,'Amoxicillin 500 mg, 3 times a day.',NULL,'2026-12-15 20:06:12.630150','2026-12-15 20:06:12.630274'),(19,96,3,1,NULL,'All good. Come back if symptoms return.',NULL,NULL,'2026-12-15 20:06:54.818062','2026-12-15 20:06:54.818256');
/*!40000 ALTER TABLE `consultationrecords` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `doctors`
--

DROP TABLE IF EXISTS `doctors`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `doctors` (
  `DoctorId` int NOT NULL AUTO_INCREMENT,
  `FullName` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Specialty` varchar(80) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Phone` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Email` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`DoctorId`)
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `doctors`
--

LOCK TABLES `doctors` WRITE;
/*!40000 ALTER TABLE `doctors` DISABLE KEYS */;
INSERT INTO `doctors` VALUES (1,'Dr. Maria Santos','General Medicine','0917-111-2233','maria.santos@carelink.ph'),(2,'Dr. Jose Reyes','Pediatrics','0918-222-3344','jose.reyes@carelink.ph'),(3,'Dr. Ana Villanueva','Dermatology','0919-333-4455','ana.villanueva@carelink.ph'),(4,'Dr. Carlo Mendoza','Cardiology','0920-444-5566','carlo.mendoza@carelink.ph'),(5,'Dr. Liza Fernandez','Dentistry','0921-555-6677','liza.fernandez@carelink.ph'),(6,'Dr. Nino Siacor','Neurology','09123456789','ninosiacor@gmail.com');
/*!40000 ALTER TABLE `doctors` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `patients`
--

DROP TABLE IF EXISTS `patients`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `patients` (
  `PatientId` int NOT NULL AUTO_INCREMENT,
  `FirstName` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `LastName` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `DateOfBirth` date NOT NULL,
  `Gender` varchar(10) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Phone` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Email` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Address` varchar(200) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  PRIMARY KEY (`PatientId`),
  KEY `idx_patient_name` (`LastName`,`FirstName`)
) ENGINE=InnoDB AUTO_INCREMENT=35 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `patients`
--

LOCK TABLES `patients` WRITE;
/*!40000 ALTER TABLE `patients` DISABLE KEYS */;
INSERT INTO `patients` VALUES (1,'Juan','Dela Cruz','1990-03-15','Male','0905-123-4567','juan.delacruz@email.com','Poblacion, Santa Fe, Cebu'),(2,'Maria','Garcia','1985-07-22','Female','0906-234-5678','maria.garcia@email.com','Kinatarkan, Santa Fe, Cebu'),(3,'Pedro','Ramos','2015-11-02','Male','0907-345-6789',NULL,'Hagdan, Santa Fe, Cebu'),(4,'Sofia','Lim','1978-01-30','Female','0908-456-7890','sofia.lim@email.com','Talisay, Santa Fe, Cebu'),(5,'Miguel','Torres','2001-09-09','Male','0909-567-8901','miguel.torres@email.com','Maricaban, Santa Fe, Cebu'),(6,'Angelica','Cruz','1995-05-18','Female','0910-678-9012','angelica.cruz@email.com','Langub, Santa Fe, Cebu'),(9,'Froilan Nino','Siacor','2006-03-14','Male','09398026307','froilangwapo@gmail.com','Banilad Mandaue City'),(10,'Test','Added202544x1','1992-04-10','Male','0912-345-6789','added202544x1@mail.com','Test Address, Cebu'),(11,'Test','Edit202544x2','1992-04-10','Male','0999-888-7777','edit202544x2@mail.com','Test Address, Cebu'),(13,'Test','Busy202544x4','1992-04-10','Male','0912-345-6789','busy202544x4@mail.com','Test Address, Cebu'),(14,'Test','Added203507x1','1992-04-10','Male','0912-345-6789','added203507x1@mail.com','Test Address, Cebu'),(15,'Test','Edit203507x2','1992-04-10','Male','0999-888-7777','edit203507x2@mail.com','Test Address, Cebu'),(17,'Test','Busy203507x4','1992-04-10','Male','0912-345-6789','busy203507x4@mail.com','Test Address, Cebu'),(18,'Test','Added204102x1','1992-04-10','Male','0912-345-6789','added204102x1@mail.com','Test Address, Cebu'),(19,'Test','Edit204102x2','1992-04-10','Male','0999-888-7777','edit204102x2@mail.com','Test Address, Cebu'),(21,'Test','Busy204102x4','1992-04-10','Male','0912-345-6789','busy204102x4@mail.com','Test Address, Cebu'),(22,'Ralph Vincent','Cabalan','2006-03-27','Female','09123456789','ralpcabalan@gmail.com','Looc Mandaue City'),(23,'Test','Added124825x1','1992-04-10','Male','0912-345-6789','added124825x1@mail.com','Test Address, Cebu'),(24,'Test','Edit124825x2','1992-04-10','Male','0999-888-7777','edit124825x2@mail.com','Test Address, Cebu'),(26,'Test','Busy124825x4','1992-04-10','Male','0912-345-6789','busy124825x4@mail.com','Test Address, Cebu'),(27,'Test','Added180419x1','1992-04-10','Male','0912-345-6789','added180419x1@mail.com','Test Address, Cebu'),(28,'Test','Edit180419x2','1992-04-10','Male','0999-888-7777','edit180419x2@mail.com','Test Address, Cebu'),(30,'Test','Busy180419x4','1992-04-10','Male','0912-345-6789','busy180419x4@mail.com','Test Address, Cebu'),(31,'Test','Added200414x1','1992-04-10','Male','0912-345-6789','added200414x1@mail.com','Test Address, Cebu'),(32,'Test','Edit200414x2','1992-04-10','Male','0999-888-7777','edit200414x2@mail.com','Test Address, Cebu'),(34,'Test','Busy200414x4','1992-04-10','Male','0912-345-6789','busy200414x4@mail.com','Test Address, Cebu');
/*!40000 ALTER TABLE `patients` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `UserId` int NOT NULL AUTO_INCREMENT,
  `Username` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `PasswordHash` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `FullName` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Role` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'Patient',
  `PatientId` int DEFAULT NULL,
  `DoctorId` int DEFAULT NULL,
  PRIMARY KEY (`UserId`),
  UNIQUE KEY `Username` (`Username`),
  KEY `fk_user_patient` (`PatientId`),
  KEY `fk_user_doctor` (`DoctorId`),
  CONSTRAINT `fk_user_doctor` FOREIGN KEY (`DoctorId`) REFERENCES `doctors` (`DoctorId`) ON DELETE SET NULL,
  CONSTRAINT `fk_user_patient` FOREIGN KEY (`PatientId`) REFERENCES `patients` (`PatientId`) ON DELETE SET NULL,
  CONSTRAINT `chk_user_role` CHECK ((`Role` in (_utf8mb4'Admin',_utf8mb4'Doctor',_utf8mb4'Patient')))
) ENGINE=InnoDB AUTO_INCREMENT=14 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'admin','240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9','Clinic Administrator','Admin',NULL,NULL),(2,'juan','d4587ea9ead060c13fd994f21ecfa7926272a78854a2c20136b10a3c9e53e71e','Juan Dela Cruz','Patient',1,NULL),(3,'maria','d4587ea9ead060c13fd994f21ecfa7926272a78854a2c20136b10a3c9e53e71e','Maria Garcia','Patient',2,NULL),(4,'drsantos','f348d5628621f3d8f59c8cabda0f8eb0aa7e0514a90be7571020b1336f26c113','Dr. Maria Santos','Doctor',NULL,1),(5,'drreyes','f348d5628621f3d8f59c8cabda0f8eb0aa7e0514a90be7571020b1336f26c113','Dr. Jose Reyes','Doctor',NULL,2),(6,'drvillanueva','f348d5628621f3d8f59c8cabda0f8eb0aa7e0514a90be7571020b1336f26c113','Dr. Ana Villanueva','Doctor',NULL,3),(7,'drmendoza','f348d5628621f3d8f59c8cabda0f8eb0aa7e0514a90be7571020b1336f26c113','Dr. Carlo Mendoza','Doctor',NULL,4),(8,'drfernandez','f348d5628621f3d8f59c8cabda0f8eb0aa7e0514a90be7571020b1336f26c113','Dr. Liza Fernandez','Doctor',NULL,5),(9,'froilansiacor','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','Froilan Nino Siacor','Patient',NULL,NULL),(11,'froilans','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','Froilan Nino Siacor','Patient',9,NULL),(12,'nsiacor','f348d5628621f3d8f59c8cabda0f8eb0aa7e0514a90be7571020b1336f26c113','Dr. Nino Siacor','Doctor',NULL,6),(13,'rcabalan','8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92','Ralph Vincent Cabalan','Patient',22,NULL);
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-15 21:51:23
