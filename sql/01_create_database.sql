-- ============================================================
-- Employee Management System - Database Setup Script
-- ============================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'EmployeeManagementDB')
BEGIN
    CREATE DATABASE EmployeeManagementDB;
END
GO

USE EmployeeManagementDB;
GO

-- ============================================================
-- Users Table
-- ============================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
BEGIN
    CREATE TABLE Users (
        UserId       INT IDENTITY(1,1) PRIMARY KEY,
        Username     NVARCHAR(100) NOT NULL,
        PasswordHash NVARCHAR(MAX) NOT NULL,
        Role         NVARCHAR(20)  NOT NULL DEFAULT 'User',
        IsActive     BIT           NOT NULL DEFAULT 1,
        CONSTRAINT UQ_Users_Username UNIQUE (Username)
    );
END
GO

-- ============================================================
-- Employees Table
-- ============================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Employees' AND xtype='U')
BEGIN
    CREATE TABLE Employees (
        EmployeeId   INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeCode NVARCHAR(20)  NOT NULL,
        FirstName    NVARCHAR(100) NOT NULL,
        LastName     NVARCHAR(100) NOT NULL,
        Email        NVARCHAR(200) NOT NULL,
        Department   NVARCHAR(100) NOT NULL,
        Designation  NVARCHAR(100) NOT NULL,
        JoiningDate  DATE          NOT NULL,
        IsActive     BIT           NOT NULL DEFAULT 1,
        CreatedOn    DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
        ModifiedOn   DATETIME2     NULL,
        CreatedBy    NVARCHAR(100) NOT NULL DEFAULT 'system',
        ModifiedBy   NVARCHAR(100) NULL,
        CONSTRAINT UQ_Employees_Code  UNIQUE (EmployeeCode),
        CONSTRAINT UQ_Employees_Email UNIQUE (Email)
    );
END
GO

-- ============================================================
-- Seed Data — Default Users (BCrypt hashed passwords)
-- Admin@123 and User@123
-- NOTE: EF Core migrations with seed data handle this automatically.
-- These inserts are for manual SQL setup only.
-- ============================================================

-- Seed users only if table is empty
IF NOT EXISTS (SELECT 1 FROM Users)
BEGIN
    -- Admin@123
    INSERT INTO Users (Username, PasswordHash, Role, IsActive)
    VALUES ('admin', '$2a$11$K7RpUuuJ2HBrHsWMsD5oHe5mImJZMuq6MpJLN1SdkgkYOVCU9ZPkm', 'Admin', 1);

    -- User@123
    INSERT INTO Users (Username, PasswordHash, Role, IsActive)
    VALUES ('user', '$2a$11$4.UKLrSDf1Y/kp4K0UMpVuMPFHRNF28DFV7.nVBk1y0WnmtXDXWSC', 'User', 1);
END
GO

-- ============================================================
-- Sample Employees
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM Employees)
BEGIN
    INSERT INTO Employees (EmployeeCode, FirstName, LastName, Email, Department, Designation, JoiningDate, IsActive, CreatedBy)
    VALUES
        ('EMP001', 'Raj',    'Sharma',   'raj.sharma@company.com',   'Engineering',  'Senior Developer',    '2020-03-15', 1, 'admin'),
        ('EMP002', 'Priya',  'Patel',    'priya.patel@company.com',  'HR',           'HR Manager',          '2019-07-01', 1, 'admin'),
        ('EMP003', 'Amit',   'Verma',    'amit.verma@company.com',   'Engineering',  'Backend Developer',   '2021-01-10', 1, 'admin'),
        ('EMP004', 'Sneha',  'Gupta',    'sneha.gupta@company.com',  'Marketing',    'Marketing Executive', '2022-05-20', 1, 'admin'),
        ('EMP005', 'Vikram', 'Singh',    'vikram.singh@company.com', 'Finance',      'Financial Analyst',   '2018-11-08', 1, 'admin'),
        ('EMP006', 'Neha',   'Joshi',    'neha.joshi@company.com',   'Engineering',  'Frontend Developer',  '2023-02-14', 1, 'admin'),
        ('EMP007', 'Arjun',  'Kumar',    'arjun.kumar@company.com',  'Sales',        'Sales Manager',       '2020-08-22', 0, 'admin'),
        ('EMP008', 'Kavya',  'Reddy',    'kavya.reddy@company.com',  'Engineering',  'QA Engineer',         '2021-09-05', 1, 'admin');
END
GO

PRINT 'Database setup complete.';
GO
