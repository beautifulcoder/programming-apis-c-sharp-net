IF DB_ID(N'Cars') IS NULL
    CREATE DATABASE Cars;
GO

USE Cars;
GO

IF OBJECT_ID(N'dbo.Car', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Car (
        Id INT PRIMARY KEY IDENTITY(1,1),
        name NVARCHAR(255) NOT NULL,
        mpg NVARCHAR(255) NOT NULL,
        cylinders NVARCHAR(255) NOT NULL,
        displacement NVARCHAR(255) NOT NULL,
        horsepower NVARCHAR(255) NOT NULL,
        weight NVARCHAR(255) NOT NULL,
        acceleration NVARCHAR(255) NOT NULL,
        model_year NVARCHAR(255) NOT NULL,
        origin NVARCHAR(255) NOT NULL,
        is_deleted INT NULL
    );
END
GO

IF OBJECT_ID(N'dbo.Options', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Options (
        option_id INT PRIMARY KEY IDENTITY(1,1),
        car_id INT NOT NULL REFERENCES dbo.Car(Id),
        option_name NVARCHAR(255) NOT NULL,
        option_price REAL NOT NULL
    );
END
GO
