CREATE PROCEDURE [dbo].[usp_Medication_GetByID]
    @MedicationID INT
AS 
BEGIN 
    SET NOCOUNT ON;

    SELECT TOP 1 *
    FROM uv_Medication
    WHERE MedicationID = @MedicationID;
END