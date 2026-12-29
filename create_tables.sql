CREATE DATABASE IF NOT EXISTS sme_budget;
USE sme_budget;

CREATE TABLE IF NOT EXISTS users (
    user_id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password VARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS business_profile (
    profile_id INT AUTO_INCREMENT PRIMARY KEY,
    business_name VARCHAR(100) NOT NULL,
    owner_name VARCHAR(100),
    phone VARCHAR(20),
    business_type VARCHAR(50),
    location VARCHAR(100),
    currency VARCHAR(10),
    start_balance DECIMAL(12,2),
    monthly_budget DECIMAL(12,2)
);