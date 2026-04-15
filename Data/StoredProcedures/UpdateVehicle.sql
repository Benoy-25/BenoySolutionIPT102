CREATE PROCEDURE [dbo].[UpdateVehicle]
	@VehicleId INT,
    @PlateNumber NVARCHAR(50),
    @Model NVARCHAR(100),
    @Color NVARCHAR(50),
    @VehicleType NVARCHAR(50)
AS
BEGIN
    UPDATE Vehicles
    SET
        PlateNumber = @PlateNumber,
        Model = @Model,
        Color = @Color,
        VehicleType = @VehicleType
    WHERE VehicleId = @VehicleId
END
GO