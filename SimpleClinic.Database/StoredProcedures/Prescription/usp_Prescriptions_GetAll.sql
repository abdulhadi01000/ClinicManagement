CREATE PROCEDURE [dbo].[usp_Prescriptions_GetAll]
	@PageSize INT = 10,
    @Offset INT = 0
AS
BEGIN
    SET NOCOUNT ON;

	SELECT *
	FROM uv_Prescription
	ORDER BY PrescriptionID
	OFFSET @Offset ROWS
	FETCH NEXT @PageSize ROWS ONLY;

END