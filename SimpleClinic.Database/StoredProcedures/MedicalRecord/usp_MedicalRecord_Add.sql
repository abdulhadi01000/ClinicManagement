CREATE PROCEDURE [dbo].[usp_MedicalRecord_Add]
    @AppointmentID INT,
    @Description NVARCHAR(500),
    @Diagnosis NVARCHAR(500),
    @Notes NVARCHAR(500),
    @NewMedicalRecordID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO MedicalRecord
    (
        AppointmentID,
        Description,
        Diagnosis,
        Notes 
    )
    VALUES 
    (
        @AppointmentID,
        @Description,
        @Diagnosis,
        @Notes
    )

    SET @NewMedicalRecordID = SCOPE_IDENTITY();
END