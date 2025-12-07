-- Check existing tables in car_sales database
-- Run this to see what tables already exist

USE car_sales;

-- Show all tables
SHOW TABLES;

-- Check if Cars table exists and its structure
SHOW CREATE TABLE Cars;

-- Check if AspNetUsers table exists
SHOW CREATE TABLE AspNetUsers;

-- If you want to drop the existing Cars table to let EF recreate it:
-- DROP TABLE IF EXISTS Cars;

-- If you want to drop all tables and start fresh (CAREFUL - this deletes all data):
-- DROP TABLE IF EXISTS Cars;
-- DROP TABLE IF EXISTS __EFMigrationsHistory;
-- DROP TABLE IF EXISTS AspNetUserTokens;
-- DROP TABLE IF EXISTS AspNetUserRoles;
-- DROP TABLE IF EXISTS AspNetUserLogins;
-- DROP TABLE IF EXISTS AspNetUserClaims;
-- DROP TABLE IF EXISTS AspNetRoles;
-- DROP TABLE IF EXISTS AspNetUsers;


