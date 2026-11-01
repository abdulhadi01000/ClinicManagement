CREATE PROCEDURE [dbo].[usp_Doctor_Add]
    @PersonID INT,
    @SpecializationID INT,
    @IsActive BIT,
    @NewDoctorID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Doctor
    (
        PersonID,
        IsActive,
        SpecializationID
    )
    VALUES 
    (
        @PersonID,
        @IsActive,
        @SpecializationID
    )

    SET @NewDoctorID = SCOPE_IDENTITY();
END