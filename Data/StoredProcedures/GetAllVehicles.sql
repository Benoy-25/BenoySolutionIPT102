CREATE PROCEDURE [dbo].[GetAllVehicles]
	AS
BEGIN
    SELECT * FROM Vehicles
    ORDER BY VehicleId DESC
END
GO