CREATE PROCEDURE [dbo].[usp_Doctor_Update]
	@DoctorID INT,
	@SpecializationID INT,
	@IsActive BIT
AS
BEGIN

	SET NOCOUNT ON;

	UPDATE Doctor SET
	
		IsActive = @IsActive,
		SpecializationID = @SpecializationID

	WHERE DoctorID = @DoctorID

END