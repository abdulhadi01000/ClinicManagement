CREATE VIEW [dbo].[uv_Prescription]
AS 
	
SELECT 
	ps.PrescriptionID,
    ps.Dosage,
    ps.Frequency,
    ps.StartDate,
    ps.EndDate,
    ps.SpecialInstructions,
    mr.*,
    med.MedicationID,
    med.MedicationName,
    med.Category,
    med.DosageForm,
    med.Strength,
    med.Manufacturer,
    med.Indication,
    med.Classification
FROM Prescription ps INNER JOIN uv_MedicalRecord mr
ON ps.MedicalRecordID = mr.MedicalRecordID

INNER JOIN uv_Medication med 
ON ps.MedicationID = med.MedicationID