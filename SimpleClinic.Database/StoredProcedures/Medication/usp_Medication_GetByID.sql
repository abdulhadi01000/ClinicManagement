CREATE PROCEDURE [dbo].[usp_Medication_GetByID]
    @MedicationID INT
AS 
BEGIN 
    SET NOCOUNT ON;

    SELECT TOP 1
        MedicationID,
        MedicationName,
        Category,
        DosageForm,
        Strength,
        Manufacturer,
        Indication,
        Classification 
    FROM Medication 
    WHERE MedicationID = @MedicationID;
END