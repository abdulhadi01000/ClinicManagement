CREATE TABLE Doctor (
    DoctorID INT IDENTITY(1, 1) PRIMARY KEY,
    PersonID INT NOT NULL UNIQUE,
    SpecializationID INT NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Doctor_Person FOREIGN KEY (PersonID) REFERENCES Person(PersonID),
    CONSTRAINT FK_Doctor_Specialization FOREIGN KEY (SpecializationID) REFERENCES Specialization(SpecializationID)
);