CREATE PROCEDURE [dbo].[usp_Country_GetByID] 
	@CountryID INT 
AS 
BEGIN

	SET NOCOUNT ON;

	SELECT 
		CountryID,
		CountryName
	FROM Country 
	WHERE CountryID = @CountryID;

END