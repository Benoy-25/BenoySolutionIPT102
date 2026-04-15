CREATE TABLE [dbo].[Vehicles]
(
    VehicleId INT PRIMARY KEY IDENTITY(1,1),

    PlateNumber NVARCHAR(50) NOT NULL,

    Model NVARCHAR(100) NOT NULL,

    Color NVARCHAR(50) NOT NULL,

    VehicleType NVARCHAR(50) NOT NULL,

    CreatedDate DATETIME DEFAULT GETDATE()
);