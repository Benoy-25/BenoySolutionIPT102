CREATE PROCEDURE [dbo].[SearchVehicles]
	@Keyword NVARCHAR(100)
AS
BEGIN
    SELECT *
    FROM Vehicles
    WHERE PlateNumber LIKE '%' + @Keyword + '%'
       OR Model LIKE '%' + @Keyword + '%'
       OR Color LIKE '%' + @Keyword + '%'
       OR VehicleType LIKE '%' + @Keyword + '%'
END
GO