CREATE PROCEDURE [dbo].[usp_Appointment_GetAll]
	@Status INT = NULL,
    @PageSize INT = 10,
    @Offset INT = 0
AS
BEGIN
    SET NOCOUNT ON;

	SELECT 
        a.AppointmentID,
        a.AppointmentDateTime,
        a.Status,
        doc.*,
        pat.*
    FROM Appointment a
    INNER JOIN uv_Doctor doc ON a.DoctorID = doc.DoctorID
    INNER JOIN uv_Patient pat ON a.PatientID = pat.PatientID
    WHERE (@Status IS NULL OR a.Status = @Status)
    ORDER BY a.AppointmentID
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;

END