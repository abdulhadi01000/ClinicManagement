CREATE PROCEDURE [dbo].[usp_Doctor_Delete]
	@DoctorID int
AS
BEGIN
	SET NOCOUNT ON;

	Update Doctor SET
		IsActive = 0

	where DoctorID = @DoctorID;
END