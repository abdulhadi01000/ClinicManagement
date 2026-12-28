CREATE PROCEDURE [dbo].[usp_Appointment_ExistsByFilter]
	@DoctorID INT = NULL,
	@PatientID INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	IF (@PatientID IS NULL and @DoctorID IS NULL) 
	BEGIN
		SELECT CAST(0 AS BIT);
		RETURN;
	END

	If EXISTS (
	SELECT 1 
	FROM Appointment 
	WHERE (@PatientID IS NULL OR PatientID = @PatientID) 
	AND (@DoctorID IS NULL OR DoctorID = @DoctorID)
	)
		SELECT CAST (1 AS BIT);
	ELSE
		SELECT CAST (0 AS BIT);
END