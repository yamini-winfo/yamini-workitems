-- Sample PostgreSQL schema for Order Management System
CREATE TABLE Customers (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    Phone VARCHAR(20)
);

CREATE TABLE Products (
    Id SERIAL PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Description TEXT,
    Price DECIMAL(18,2) NOT NULL
);

CREATE TABLE Inventory (
    Id SERIAL PRIMARY KEY,
    ProductId INT NOT NULL REFERENCES Products(Id),
    Quantity INT NOT NULL
);

CREATE TABLE Orders (
    Id SERIAL PRIMARY KEY,
    CustomerId INT NOT NULL REFERENCES Customers(Id),
    OrderDate TIMESTAMP NOT NULL
);

CREATE TABLE OrderItems (
    Id SERIAL PRIMARY KEY,
    OrderId INT NOT NULL REFERENCES Orders(Id),
    ProductId INT NOT NULL REFERENCES Products(Id),
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL
);