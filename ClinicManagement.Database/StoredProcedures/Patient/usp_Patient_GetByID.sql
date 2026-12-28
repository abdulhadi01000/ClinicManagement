CREATE PROCEDURE [dbo].[usp_Patient_GetByID]
	@PatientID INT
AS
BEGIN

	SET NOCOUNT ON;

	SELECT TOP 1 * 
	FROM uv_Patient vp 
	WHERE vp.PatientID = @PatientID

END