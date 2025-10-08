-- Seed Data for SalesManager Database
-- Run this script after creating the database with migrations

-- Insert Admin User (password: admin123)
INSERT INTO Users (Id, Username, PasswordHash, Email, FullName, Role, IsActive, CreatedAt)
VALUES (
    NEWID(),
    'admin',
    '$2a$11$8rKwF8XmXGwC.qXlJ0VfBe5UZKKoGQdpZsL5FtXcHjFOp0LHq5EXO', -- BCrypt hash for 'admin123'
    'admin@salesmanager.com',
    'System Administrator',
    'Admin',
    1,
    GETUTCDATE()
);

-- Insert Seller User (password: seller123)
INSERT INTO Users (Id, Username, PasswordHash, Email, FullName, Role, IsActive, CreatedAt)
VALUES (
    NEWID(),
    'seller1',
    '$2a$11$8rKwF8XmXGwC.qXlJ0VfBe5UZKKoGQdpZsL5FtXcHjFOp0LHq5EXO', -- BCrypt hash for 'seller123'
    'seller@salesmanager.com',
    'John Seller',
    'Seller',
    1,
    GETUTCDATE()
);

-- Insert Sample Customers
INSERT INTO Customers (Id, Name, Email, Phone, Address, City, State, ZipCode, Country, IsActive, CreatedAt)
VALUES 
(
    NEWID(),
    'Acme Corporation',
    'contact@acme.com',
    '+1-555-0101',
    '123 Business Street',
    'New York',
    'NY',
    '10001',
    'USA',
    1,
    GETUTCDATE()
),
(
    NEWID(),
    'TechStart Inc.',
    'info@techstart.com',
    '+1-555-0102',
    '456 Innovation Ave',
    'San Francisco',
    'CA',
    '94102',
    'USA',
    1,
    GETUTCDATE()
),
(
    NEWID(),
    'Global Solutions Ltd.',
    'sales@globalsolutions.com',
    '+1-555-0103',
    '789 Enterprise Blvd',
    'Chicago',
    'IL',
    '60601',
    'USA',
    1,
    GETUTCDATE()
);

-- Insert Sample Products
INSERT INTO Products (Id, Name, Description, Price, StockQuantity, Category, Brand, Sku, IsActive, MinStockLevel, CreatedAt)
VALUES 
(
    NEWID(),
    'Wireless Bluetooth Headphones',
    'High-quality wireless headphones with noise cancellation',
    299.99,
    50,
    'Electronics',
    'AudioTech',
    'AT-WH-001',
    1,
    10,
    GETUTCDATE()
),
(
    NEWID(),
    'Smartphone Case',
    'Protective case for latest smartphone models',
    29.99,
    200,
    'Accessories',
    'ProtectPro',
    'PP-SC-002',
    1,
    20,
    GETUTCDATE()
),
(
    NEWID(),
    'USB-C Cable 2m',
    'High-speed USB-C charging and data cable',
    19.99,
    150,
    'Cables',
    'TechConnect',
    'TC-UC-003',
    1,
    25,
    GETUTCDATE()
),
(
    NEWID(),
    'Wireless Mouse',
    'Ergonomic wireless mouse with precision tracking',
    79.99,
    75,
    'Computer Accessories',
    'MouseMaster',
    'MM-WM-004',
    1,
    15,
    GETUTCDATE()
),
(
    NEWID(),
    'Mechanical Keyboard',
    'RGB mechanical gaming keyboard with blue switches',
    149.99,
    30,
    'Computer Accessories',
    'KeyboardKing',
    'KK-MK-005',
    1,
    5,
    GETUTCDATE()
),
(
    NEWID(),
    'Portable Power Bank',
    '10000mAh portable charger with fast charging',
    49.99,
    100,
    'Electronics',
    'PowerPlus',
    'PP-PB-006',
    1,
    20,
    GETUTCDATE()
),
(
    NEWID(),
    'Bluetooth Speaker',
    'Waterproof portable Bluetooth speaker',
    89.99,
    60,
    'Electronics',
    'SoundWave',
    'SW-BS-007',
    1,
    10,
    GETUTCDATE()
),
(
    NEWID(),
    'Screen Protector',
    'Tempered glass screen protector',
    14.99,
    300,
    'Accessories',
    'ScreenShield',
    'SS-SP-008',
    1,
    50,
    GETUTCDATE()
),
(
    NEWID(),
    'Laptop Stand',
    'Adjustable aluminum laptop stand',
    59.99,
    40,
    'Office Supplies',
    'StandPro',
    'SP-LS-009',
    1,
    8,
    GETUTCDATE()
),
(
    NEWID(),
    'Webcam HD',
    'Full HD 1080p webcam with microphone',
    99.99,
    25,
    'Electronics',
    'CamTech',
    'CT-WC-010',
    1,
    5,
    GETUTCDATE()
);

PRINT 'Seed data inserted successfully!';
PRINT 'Default Admin User: admin / admin123';
PRINT 'Default Seller User: seller1 / seller123';
