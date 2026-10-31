CREATE PROCEDURE [dbo].[usp_Country_GetAll]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        CountryID, 
        CountryName 
    FROM Country;
END