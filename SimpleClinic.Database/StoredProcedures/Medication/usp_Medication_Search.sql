CREATE PROCEDURE [dbo].[usp_Medication_Search]
    @MedicationName NVARCHAR(100) = NULL,
    @Category NVARCHAR(50) = NULL,
    @DosageForm NVARCHAR(50) = NULL,
    @Strength NVARCHAR(50) = NULL,
    @Manufacturer NVARCHAR(100) = NULL,
    @Indication NVARCHAR(100) = NULL,
    @Classification NVARCHAR(50) = NULL,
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
    WHERE 
        (@MedicationName IS NULL OR MedicationName LIKE @MedicationName + '%') AND
        (@Category       IS NULL OR Category       LIKE @Category       + '%') AND
        (@DosageForm     IS NULL OR DosageForm     LIKE @DosageForm     + '%') AND
        (@Strength       IS NULL OR Strength       LIKE @Strength       + '%') AND
        (@Manufacturer   IS NULL OR Manufacturer   LIKE @Manufacturer   + '%') AND
        (@Indication     IS NULL OR Indication     LIKE @Indication     + '%') AND
        (@Classification IS NULL OR Classification LIKE @Classification + '%')
    ORDER BY MedicationID
    OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;
END