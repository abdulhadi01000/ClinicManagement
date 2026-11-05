CREATE PROCEDURE [dbo].[usp_Medication_GetAll]
    @PageSize INT = 50,
    @Offset INT = 0
AS 
BEGIN 
    SET NOCOUNT ON;

    SELECT 
        MedicationID,
        MedicationName,
        Category,
        DosageForm,
        Strength,
        Manufacturer,
        Indication,
        Classification 
    FROM Medication 
    ORDER BY MedicationID
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END