create database if not exists inventorywarehousedb;
use inventorywarehousedb;


CREATE TABLE IF NOT EXISTS roles (
    roleID     INT AUTO_INCREMENT PRIMARY KEY,
    roleName   VARCHAR(30) NOT NULL UNIQUE
);

INSERT IGNORE INTO roles (roleName)
VALUES ('Admin'), ('Storekeeper'), ('Sales Clerk'), ('Driver');

CREATE TABLE IF NOT EXISTS employees (
    employeeID     VARCHAR(20) PRIMARY KEY,
    employeeName   VARCHAR(100) NOT NULL,
    email          VARCHAR(100) NOT NULL UNIQUE,
    passwordHash   VARCHAR(255) NOT NULL,
    employeePhone  VARCHAR(20),
    roleID         INT NOT NULL,
    FOREIGN KEY (roleID) REFERENCES roles(roleID)
);

CREATE TABLE IF NOT EXISTS suppliers (
    supplierID       INT AUTO_INCREMENT PRIMARY KEY,
    supplierName     VARCHAR(100) NOT NULL,
    supplierPhone    VARCHAR(20),
    supplierEmail    VARCHAR(100),
    supplierAddress  VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS brands (
    brandID       INT AUTO_INCREMENT PRIMARY KEY,
    brandName     VARCHAR(50) NOT NULL UNIQUE,
    maxStock      INT NOT NULL,
    reorderLevel  INT NOT NULL
);

CREATE TABLE IF NOT EXISTS products (
    productID    INT AUTO_INCREMENT PRIMARY KEY,
    brandID      INT NOT NULL,
    supplierID   INT,
    modelName    VARCHAR(80) NOT NULL,
    unitPrice    DECIMAL(10,2) NOT NULL,
    stockLevel   INT NOT NULL DEFAULT 0,
    FOREIGN KEY (brandID) REFERENCES brands(brandID),
    FOREIGN KEY (supplierID) REFERENCES suppliers(supplierID)
);

CREATE TABLE IF NOT EXISTS purchase_orders (
    orderID          INT AUTO_INCREMENT PRIMARY KEY,
    orderDate        DATE NOT NULL,
    supplierID       INT NOT NULL,
    productID        INT NOT NULL,
    quantityOrdered  INT NOT NULL,
    unitCost         DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (supplierID) REFERENCES suppliers(supplierID),
    FOREIGN KEY (productID) REFERENCES products(productID)
);

CREATE TABLE IF NOT EXISTS import_costs (
    importID     INT AUTO_INCREMENT PRIMARY KEY,
    orderID      INT NOT NULL,
    dutyAmount   DECIMAL(10,2) NOT NULL,
    portCharges  DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (orderID) REFERENCES purchase_orders(orderID)
);

CREATE TABLE IF NOT EXISTS sales (
    saleID          INT AUTO_INCREMENT PRIMARY KEY,
    saleDate        DATE NOT NULL,
    customerName    VARCHAR(100) NOT NULL,
    customerPhone   VARCHAR(20),
    saleType        ENUM('Retail','Wholesale') NOT NULL,
    productID       INT NOT NULL,
    quantitySold    INT NOT NULL,
    sellingPrice    DECIMAL(10,2) NOT NULL,
    employeeID      VARCHAR(20) NOT NULL,
    FOREIGN KEY (productID) REFERENCES products(productID),
    FOREIGN KEY (employeeID) REFERENCES employees(employeeID)
);

CREATE TABLE IF NOT EXISTS shipments (
    shipmentID      INT AUTO_INCREMENT PRIMARY KEY,
    routeType       ENUM('Port to Shop','Shop to Client') NOT NULL,
    pickupLocation  VARCHAR(100) NOT NULL,
    destination     VARCHAR(100) NOT NULL,
    vehicleNumber   VARCHAR(15) NOT NULL,
    driverID        VARCHAR(20) NOT NULL,
    dispatchDate    DATE,
    deliveryDate    DATE,
    transportCost   DECIMAL(10,2),
    deliveryStatus  VARCHAR(20) DEFAULT 'Pending',
    orderID         INT NULL,
    saleID          INT NULL,
    FOREIGN KEY (driverID) REFERENCES employees(employeeID),
    FOREIGN KEY (orderID) REFERENCES purchase_orders(orderID),
    FOREIGN KEY (saleID) REFERENCES sales(saleID)
);

CREATE TABLE IF NOT EXISTS supplier_payments (
    paymentID      INT AUTO_INCREMENT PRIMARY KEY,
    supplierID     INT NOT NULL,
    amountPaid     DECIMAL(10,2) NOT NULL,
    paymentDate    DATE NOT NULL,
    paymentMethod  VARCHAR(20),
    FOREIGN KEY (supplierID) REFERENCES suppliers(supplierID)
);

create user 'app_user'@'localhost' identified BY 'P48xag8362';
grant select, insert, update, delete on inventorywarehousedb.*to 'app_user'@'localhost';
flush privileges;