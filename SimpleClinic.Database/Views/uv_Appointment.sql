CREATE VIEW [dbo].[uv_Appointment]
AS 

SELECT
    a.AppointmentID,
    a.AppointmentDateTime,
    a.Status,
    doc.*,
    pat.*
FROM Appointment a
INNER JOIN uv_Doctor doc ON a.DoctorID = doc.DoctorID
INNER JOIN uv_Patient pat ON a.PatientID = pat.PatientID