CREATE PROCEDURE [dbo].[usp_MedicalRecord_GetAll]
	@PageSize INT = 10,
    @Offset INT = 0
AS
BEGIN
    SET NOCOUNT ON;

	SELECT
		md.MedicalRecordID,
		md.AppointmentID,
		md.Description,
		md.Diagnosis,
		md.Notes,
		va.*
	FROM MedicalRecord md INNER JOIN uv_Appointment va 
	on md.AppointmentID = va.AppointmentID

	ORDER BY MedicalRecordID
	OFFSET @Offset ROWS
	FETCH NEXT @PageSize ROWS ONLY;

END