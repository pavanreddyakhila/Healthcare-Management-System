CREATE DATABASE HealthcareDB;
USE HealthcareDB;

CREATE TABLE Users (
    UserId INT IDENTITY PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL,
    PasswordHash NVARCHAR(500) NOT NULL,
    Role NVARCHAR(50) NOT NULL
);

CREATE TABLE Doctors (
    DoctorId INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(100),
    Specialty NVARCHAR(100),
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    UserId INT FOREIGN KEY REFERENCES Users(UserId)
);

CREATE TABLE Patients (
    PatientId INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(100),
    Age INT,
    Gender NVARCHAR(10),
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    UserId INT FOREIGN KEY REFERENCES Users(UserId)
);

CREATE TABLE Appointments (
    AppointmentId INT IDENTITY PRIMARY KEY,
    DoctorId INT FOREIGN KEY REFERENCES Doctors(DoctorId),
    PatientId INT FOREIGN KEY REFERENCES Patients(PatientId),
    Date DATETIME,
    Status NVARCHAR(20)
);

CREATE TABLE Prescriptions (
    PrescriptionId INT IDENTITY PRIMARY KEY,
    AppointmentId INT FOREIGN KEY REFERENCES Appointments(AppointmentId),
    Medication NVARCHAR(200),
    Dosage NVARCHAR(100),
    Notes NVARCHAR(500)
);
