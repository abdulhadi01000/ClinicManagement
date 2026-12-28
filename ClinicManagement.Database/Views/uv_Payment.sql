CREATE VIEW [dbo].[uv_Payment]
AS

SELECT
	p.PaymentID,
	p.AppointmentID,
	p.PaymentDate,
	pm.PaymentMethodID,
	pm.MethodName AS PaymentMethodName,
	p.AmountPaid,
	p.Status AS PaymentStatus,
	p.Notes,

	a.AppointmentDateTime,
    a.Status AS AppointmentStatus,
	
	a.DoctorID,
    a.DoctorIsActive,
    a.SpecializationID,
    a.SpecializationName,
    a.DoctorPersonID,
    a.DoctorFirstName,
    a.DoctorSecondName,
    a.DoctorLastName,
    a.DoctorNationalNo,
    a.DoctorBirthDate,
    a.DoctorGender,
    a.DoctorPhone,
    a.DoctorEmail,
    a.DoctorAddress,
    a.DoctorCountryID,
    a.DoctorCountryName,

    a.PatientID,
    a.PatientIsActive,
    a.PatientPersonID,
    a.PatientFirstName,
    a.PatientSecondName,
    a.PatientLastName,
    a.PatientNationalNo,
    a.PatientBirthDate,
    a.PatientGender,
    a.PatientPhone,
    a.PatientEmail,
    a.PatientAddress,
    a.PatientCountryID,
    a.PatientCountryName

	FROM Payment p
	INNER JOIN uv_Appointment a on a.AppointmentID = p.AppointmentID
	INNER JOIN PaymentMethod pm on p.PaymentMethodID = pm.PaymentMethodID