CREATE DATABASE RestaurantDB;
GO

USE RestaurantDB;
GO

CREATE TABLE FoodItems (
    FoodID INT IDENTITY(1,1) PRIMARY KEY,
    FoodName NVARCHAR(100) NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    Price DECIMAL(18,2) NOT NULL
);

CREATE TABLE Orders (
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(150) NOT NULL,
    FoodID INT FOREIGN KEY REFERENCES FoodItems(FoodID),
    Quantity INT NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL
);

USE RestaurantDB;
GO

-- Clean out previous seed data if you want a fresh start
DELETE FROM Orders;
DELETE FROM FoodItems;
DBCC CHECKIDENT ('FoodItems', RESEED, 0);
DBCC CHECKIDENT ('Orders', RESEED, 0);
GO

-- Insert Premium Italian Menu Data
INSERT INTO FoodItems (FoodName, Category, Price) VALUES 
-- Antipasti (Appetizers)
('Truffle Burrata Caprese', 'Appetizer', 14.50),
('Calamari Fritti with Arrabiata', 'Appetizer', 16.00),
('Garlic Herb Focaccia with Balsamic', 'Appetizer', 8.50),

-- Primi & Secondi (Main Course)
('Spicy Rigatoni alla Vodka', 'Main Course', 21.00),
('Slow-Braised Beef Ragu Pappardelle', 'Main Course', 24.50),
('Wild Mushroom & White Truffle Risotto', 'Main Course', 23.00),
('Pan-Seared Chicken Saltimbocca', 'Main Course', 26.00),

-- Dolci (Desserts)
('Classic Espresso Tiramisu', 'Dessert', 9.50),
('Vanilla Bean Panna Cotta with Berries', 'Dessert', 8.50),

-- Bevande (Beverages)
('San Pellegrino Sparkling (750ml)', 'Beverage', 6.50),
('Italian Blood Orange Soda', 'Beverage', 4.50);

select * from Orders;

