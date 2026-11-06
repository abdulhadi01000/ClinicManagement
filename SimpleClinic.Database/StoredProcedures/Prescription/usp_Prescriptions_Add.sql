CREATE PROCEDURE [dbo].[usp_Prescriptions_Add]
	@MedicalRecordID INT,
	@MedicationID INT,
	@Dosage NVARCHAR(50),
	@Frequency NVARCHAR(50),
	@StartDate DATE,
	@EndDate DATE,
	@SpecialInstructions NVARCHAR(500),
	@NewPrescriptionID INT OUTPUT
AS

BEGIN
	SET NOCOUNT ON;

	INSERT Prescription 
	(
		MedicalRecordID,
		MedicationID,
		Dosage,
		Frequency,
		StartDate,
		EndDate,
		SpecialInstructions
	)
	VALUES
	(
		@MedicalRecordID,
		@MedicationID,
		@Dosage,
		@Frequency,
		@StartDate,
		@EndDate,
		@SpecialInstructions
	)
	SET @NewPrescriptionID = SCOPE_IDENTITY(); 

END