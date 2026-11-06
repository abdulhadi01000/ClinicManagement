CREATE PROCEDURE [dbo].[usp_Medication_GetAll]
    @PageSize INT = 50,
    @Offset INT = 0
AS 
BEGIN 
    SET NOCOUNT ON;

    SELECT *
    FROM uv_Medication
    ORDER BY MedicationID
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END