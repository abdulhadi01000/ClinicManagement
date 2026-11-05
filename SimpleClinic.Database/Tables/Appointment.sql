CREATE TABLE Appointment (
    AppointmentID INT IDENTITY(1, 1) PRIMARY KEY,
    PatientID INT NOT NULL,
    DoctorID INT NOT NULL,
    AppointmentDateTime DATETIME NOT NULL,
    Status INT NOT NULL,
    CONSTRAINT FK_Appointment_Patient FOREIGN KEY (PatientID) REFERENCES Patient(PatientID),
    CONSTRAINT FK_Appointment_Doctor FOREIGN KEY (DoctorID) REFERENCES Doctor(DoctorID)
);

GO 

EXEC sys.sp_addextendedproperty 
    @name = N'MS_Description', 
    @value = N'Status: Pending = 1, Confirmed = 2, Completed = 3, Canceled = 4, Rescheduled = 5, NoShow = 6', 
    @level0type = N'SCHEMA', @level0name = N'dbo',
    @level1type = N'TABLE',  @level1name = N'Appointment',
    @level2type = N'COLUMN', @level2name = N'Status';
GO