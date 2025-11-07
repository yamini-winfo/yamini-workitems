-- Sample data for Customers
INSERT INTO Customers (Name, Email, Phone) VALUES
('Alice Smith', 'alice@example.com', '1234567890'),
('Bob Johnson', 'bob@example.com', '2345678901'),
('Carol Lee', 'carol@example.com', '3456789012');

-- Sample data for Products
INSERT INTO Products (Name, Description, Price) VALUES
('Laptop', 'High performance laptop', 1200.00),
('Mouse', 'Wireless mouse', 25.50),
('Keyboard', 'Mechanical keyboard', 75.00);

-- Sample data for Inventory
INSERT INTO Inventory (ProductId, Quantity) VALUES
(1, 10),
(2, 50),
(3, 30);

-- Sample data for Orders
INSERT INTO Orders (CustomerId, OrderDate) VALUES
(1, '2025-11-01 10:00:00'),
(2, '2025-11-02 11:30:00');

-- Sample data for OrderItems
INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice) VALUES
(1, 1, 1, 1200.00),
(1, 2, 2, 25.50),
(2, 3, 1, 75.00);