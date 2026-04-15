CREATE PROCEDURE [dbo].[AddVehicle]
	@PlateNumber NVARCHAR(50),
    @Model NVARCHAR(100),
    @Color NVARCHAR(50),
    @VehicleType NVARCHAR(50)
AS
BEGIN
    INSERT INTO Vehicles
    (
        PlateNumber,
        Model,
        Color,
        VehicleType
    )
    VALUES
    (
        @PlateNumber,
        @Model,
        @Color,
        @VehicleType
    )
END
GO