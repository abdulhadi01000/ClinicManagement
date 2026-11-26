CREATE TABLE Prescription (
    PrescriptionID INT IDENTITY(1, 1) PRIMARY KEY,
    MedicalRecordID INT NOT NULL,
    MedicationID INT NOT NULL,
    Dosage NVARCHAR(50) NOT NULL,
    Frequency NVARCHAR(50) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    SpecialInstructions NVARCHAR(500) NULL,
    CONSTRAINT FK_Prescription_MedicalRecord FOREIGN KEY (MedicalRecordID) REFERENCES MedicalRecord(MedicalRecordID),
    CONSTRAINT FK_Prescription_Medication FOREIGN KEY (MedicationID) REFERENCES Medication(MedicationID),
    CONSTRAINT UQ_Prescription_MedicalRecord_Medication UNIQUE (MedicalRecordID, MedicationID)
);