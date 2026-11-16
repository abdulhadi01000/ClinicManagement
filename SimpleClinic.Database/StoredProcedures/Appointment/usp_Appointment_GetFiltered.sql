CREATE PROCEDURE [dbo].[usp_Appointment_GetFiltered]
	@Status INT = NULL,
    @PageSize INT = 10,
    @Offset INT = 0
AS
BEGIN
    SET NOCOUNT ON;

	SELECT * 
    FROM uv_Appointment a
    WHERE (@Status IS NULL OR a.Status = @Status)
    ORDER BY a.AppointmentID
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;

END