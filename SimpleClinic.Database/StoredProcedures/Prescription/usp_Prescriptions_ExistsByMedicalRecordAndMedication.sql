CREATE PROCEDURE [dbo].[usp_Prescriptions_ExistsByMedicalRecordAndMedication]
    @MedicalRecordID INT,
    @MedicationID INT,
    @ExcludePrescriptionID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM Prescription
        WHERE MedicalRecordID = @MedicalRecordID
          AND MedicationID = @MedicationID
          AND (@ExcludePrescriptionID IS NULL OR PrescriptionID <> @ExcludePrescriptionID)
    )
        SELECT CAST(1 AS BIT);
    ELSE
        SELECT CAST(0 AS BIT);
END