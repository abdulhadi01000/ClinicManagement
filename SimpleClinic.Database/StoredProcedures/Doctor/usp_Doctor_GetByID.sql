CREATE PROCEDURE [dbo].[usp_Doctor_GetByID]
	@DoctorID INT
AS
BEGIN

	SET NOCOUNT ON;

	SELECT TOP 1 * 
	FROM uv_Doctor vd 
	WHERE vd.DoctorID = @DoctorID

END