CREATE DATABASE IF NOT EXISTS hcl_banking_db;
USE hcl_banking_db;

CREATE TABLE IF NOT EXISTS customers (
    id INT AUTO_INCREMENT PRIMARY KEY,
    customer_id VARCHAR(50) UNIQUE NOT NULL,
    password VARCHAR(255) NOT NULL,
    customer_name VARCHAR(100) NOT NULL,
    account_number VARCHAR(20) UNIQUE NOT NULL,
    balance DECIMAL(18, 2) NOT NULL DEFAULT 10000.00
);

CREATE TABLE IF NOT EXISTS beneficiaries (
    id INT AUTO_INCREMENT PRIMARY KEY,
    customer_id INT NOT NULL,
    name VARCHAR(100) NOT NULL,
    account_number VARCHAR(20) NOT NULL,
    bank_name VARCHAR(100) NOT NULL,
    ifsc_code VARCHAR(20) NOT NULL,
    FOREIGN KEY (customer_id) REFERENCES customers(id) ON DELETE CASCADE,
    UNIQUE KEY uq_customer_beneficiary (customer_id, account_number)
);

CREATE TABLE IF NOT EXISTS transactions (
    id INT AUTO_INCREMENT PRIMARY KEY,
    sender_customer_id INT NOT NULL,
    beneficiary_id INT NOT NULL,
    amount DECIMAL(18, 2) NOT NULL,
    transaction_date DATETIME DEFAULT CURRENT_TIMESTAMP,
    status VARCHAR(20) NOT NULL,
    FOREIGN KEY (sender_customer_id) REFERENCES customers(id) ON DELETE CASCADE,
    FOREIGN KEY (beneficiary_id) REFERENCES beneficiaries(id) ON DELETE CASCADE
);

-- Seed default customers
-- 'cust101' with password 'password123' (SHA256 hashed: ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f)
INSERT INTO customers (customer_id, password, customer_name, account_number, balance)
VALUES ('cust101', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f', 'John Doe', '1002003004', 15000.00)
ON DUPLICATE KEY UPDATE customer_id=customer_id;

-- 'bruce101' with password 'password123' (SHA256 hashed: ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f)
INSERT INTO customers (customer_id, password, customer_name, account_number, balance)
VALUES ('bruce101', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f', 'Bruce Wayne', '9998887776', 5000.00)
ON DUPLICATE KEY UPDATE customer_id=customer_id;

-- 'uday101' with password 'password123' (SHA256 hashed: ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f)
INSERT INTO customers (customer_id, password, customer_name, account_number, balance)
VALUES ('uday101', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f', 'Uday', '2001001001', 10000.00)
ON DUPLICATE KEY UPDATE customer_id=customer_id;

-- 'himanshu101' with password 'password123' (SHA256 hashed: ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f)
INSERT INTO customers (customer_id, password, customer_name, account_number, balance)
VALUES ('himanshu101', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f', 'Himanshu', '2001001002', 10000.00)
ON DUPLICATE KEY UPDATE customer_id=customer_id;

-- 'uday' with password 'password123' (SHA256 hashed: ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f)
INSERT INTO customers (customer_id, password, customer_name, account_number, balance)
VALUES ('uday', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f', 'Uday', '2001001003', 10000.00)
ON DUPLICATE KEY UPDATE customer_id=customer_id;

-- 'himanshu' with password 'password123' (SHA256 hashed: ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f)
INSERT INTO customers (customer_id, password, customer_name, account_number, balance)
VALUES ('himanshu', 'ef92b778bafe771e89245b89ecbc08a44a4e166c06659911881f383d4473e94f', 'Himanshu', '2001001004', 10000.00)
ON DUPLICATE KEY UPDATE customer_id=customer_id;

