CREATE PROCEDURE [dbo].[usp_Prescriptions_Update]
	@PrescriptionID INT,
	@MedicalRecordID INT,
	@MedicationID INT,
	@Dosage NVARCHAR(50),
	@Frequency NVARCHAR(50),
	@StartDate DATE,
	@EndDate DATE,
	@SpecialInstructions NVARCHAR(500)
AS

BEGIN
	SET NOCOUNT ON;

	UPDATE Prescription SET

	MedicalRecordID		= @MedicalRecordID,
	MedicationID		= @MedicationID,
	Dosage				= @Dosage,
	Frequency			= @Frequency,
	StartDate			= @StartDate,
	EndDate				= @EndDate,
	SpecialInstructions = @SpecialInstructions
	
	WHERE PrescriptionID = @PrescriptionID;

END