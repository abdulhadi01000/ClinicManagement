CREATE PROCEDURE [dbo].[usp_Appointment_Add]
	@PatientID INT,
	@DoctorID INT,
	@AppointmentDateTime DATETIME,
	@Status INT,
    @NewAppointmentID INT OUTPUT
AS 
BEGIN 
	 SET NOCOUNT ON;
     
    INSERT INTO Appointment
    (
        PatientID,
        DoctorID,
        AppointmentDateTime,
        Status
    )
    VALUES 
    (
        @PatientID,
        @DoctorID,
        @AppointmentDateTime,
        @Status
    )

    SET @NewAppointmentID = SCOPE_IDENTITY();
END