CREATE PROCEDURE [dbo].[usp_Patient_Add]
    @PersonID INT,
    @IsActive BIT,
    @NewPatientID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Patient
    (
        PersonID,
        IsActive
    )
    VALUES 
    (
        @PersonID,
        @IsActive
    )

    SET @NewPatientID = SCOPE_IDENTITY();
END