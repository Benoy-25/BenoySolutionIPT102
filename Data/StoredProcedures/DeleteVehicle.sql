CREATE PROCEDURE [dbo].[DeleteVehicle]
	@VehicleId INT
AS
BEGIN
    DELETE FROM Vehicles
    WHERE VehicleId = @VehicleId
END
GO