CREATE PROCEDURE [dbo].[usp_MedicalRecord_GetAll]
	@PageSize INT = 10,
    @Offset INT = 0
AS
BEGIN
    SET NOCOUNT ON;

	SELECT *
	FROM uv_MedicalRecord
	ORDER BY MedicalRecordID
	OFFSET @Offset ROWS
	FETCH NEXT @PageSize ROWS ONLY;

END