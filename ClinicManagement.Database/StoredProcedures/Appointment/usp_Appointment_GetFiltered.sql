CREATE PROCEDURE [dbo].[usp_Appointment_GetFiltered]
	@DoctorID INT = NULL,
	@PatientID INT = NULL,
	@Status INT = NULL,
	@PageSize INT = 10,
	@Offset INT = 0
AS
BEGIN 
	SET NOCOUNT ON;

	SELECT *
	FROM uv_Appointment a
	
	WHERE 
	(@DoctorID IS NULL OR a.DoctorID = @DoctorID) AND 
	(@PatientID IS NULL OR a.PatientID = @PatientID) AND 
	(@Status IS NULL OR a.Status = @Status)
	ORDER BY a.AppointmentDateTime DESC
	
	OFFSET @Offset ROWS
	FETCH NEXT @PageSize ROWS ONLY;
END 