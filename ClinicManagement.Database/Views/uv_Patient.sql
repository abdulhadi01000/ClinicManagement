CREATE VIEW [dbo].[uv_Patient]
AS
SELECT 
    pa.PatientID,
    pa.IsActive     AS PatientIsActive,
    p.PersonID      AS PatientPersonID,
    p.FirstName     AS PatientFirstName,
    p.SecondName    AS PatientSecondName,
    p.LastName      AS PatientLastName,
    p.NationalNo    AS PatientNationalNo,
    p.BirthDate     AS PatientBirthDate,
    p.Gender        AS PatientGender,
    p.Phone         AS PatientPhone,
    p.Email         AS PatientEmail,
    p.Address       AS PatientAddress,
    c.CountryID     AS PatientCountryID,
    c.CountryName   AS PatientCountryName
FROM Patient pa
INNER JOIN Person p ON pa.PersonID = p.PersonID
INNER JOIN Country c ON p.CountryID = c.CountryID;