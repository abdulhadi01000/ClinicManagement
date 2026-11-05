CREATE PROCEDURE [dbo].[usp_Appointment_Update]
    @AppointmentID INT,
	@PatientID INT,
	@DoctorID INT,
	@AppointmentDateTime DATETIME,
	@Status INT
AS
BEGIN

	SET NOCOUNT ON;

	UPDATE Appointment SET
		PatientID = @PatientID,
		DoctorID = @DoctorID,
		AppointmentDateTime = @AppointmentDateTime,
		Status = @Status
	WHERE AppointmentID = @AppointmentID

END