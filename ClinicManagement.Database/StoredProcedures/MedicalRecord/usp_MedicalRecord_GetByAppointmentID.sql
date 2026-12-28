CREATE PROCEDURE [dbo].[usp_MedicalRecord_GetByAppointmentID]
	@AppointmentID INT
AS 
BEGIN
	SET NOCOUNT ON;

	SELECT TOP 1 *
	FROM uv_MedicalRecord 
	WHERE AppointmentID = @AppointmentID;

END