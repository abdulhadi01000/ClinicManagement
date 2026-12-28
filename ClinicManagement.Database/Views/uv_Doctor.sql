CREATE VIEW [dbo].[uv_Doctor]
AS
SELECT 
    d.DoctorID,
    d.IsActive      AS DoctorIsActive,
    p.PersonID      AS DoctorPersonID,
    p.FirstName     AS DoctorFirstName,
    p.SecondName    AS DoctorSecondName,
    p.LastName      AS DoctorLastName,
    p.NationalNo    AS DoctorNationalNo,
    p.BirthDate     AS DoctorBirthDate,
    p.Gender        AS DoctorGender,
    p.Phone         AS DoctorPhone,
    p.Email         AS DoctorEmail,
    p.Address       AS DoctorAddress,
    c.CountryID     AS DoctorCountryID,
    c.CountryName   AS DoctorCountryName,
    s.SpecializationID,
    s.SpecializationName
FROM Doctor d
INNER JOIN Person p ON d.PersonID = p.PersonID
INNER JOIN Country c ON p.CountryID = c.CountryID
INNER JOIN Specialization s ON d.SpecializationID = s.SpecializationID;