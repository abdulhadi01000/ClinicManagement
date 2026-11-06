CREATE PROCEDURE [dbo].[usp_Prescriptions_GetByID]
	@PrescriptionID INT
AS

BEGIN
	SET NOCOUNT ON;

	SELECT TOP 1 *
	FROM uv_Prescription
	WHERE PrescriptionID = @PrescriptionID
END