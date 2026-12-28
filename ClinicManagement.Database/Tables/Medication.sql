CREATE TABLE Medication (
    MedicationID INT IDENTITY(1, 1) PRIMARY KEY,
    MedicationName NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    DosageForm NVARCHAR(50) NOT NULL,
    Strength NVARCHAR(50) NOT NULL,
    Manufacturer NVARCHAR(100) NOT NULL,
    Indication NVARCHAR(100) NOT NULL,
    Classification NVARCHAR(50) NOT NULL
);