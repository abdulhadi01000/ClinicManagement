CREATE VIEW [dbo].[uv_Medication]
AS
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