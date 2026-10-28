CREATE TABLE MedicalRecord (
    MedicalRecordID INT IDENTITY(1, 1) PRIMARY KEY,
    AppointmentID INT NOT NULL UNIQUE,
    Description NVARCHAR(500) NOT NULL,
    Diagnosis NVARCHAR(500) NOT NULL,
    Notes NVARCHAR(500) NULL,
    CONSTRAINT FK_MedicalRecord_Appointment FOREIGN KEY (AppointmentID) REFERENCES Appointment(AppointmentID)
);