-- ===========================================
-- Create separate database for Blazor app
-- ===========================================

-- Create new database for Blazor application
CREATE DATABASE IF NOT EXISTS car_sales_blazor
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

-- Grant permissions to cars_app user for the new database
-- (Assuming cars_app user already exists from Xamarin setup)
GRANT SELECT, INSERT, UPDATE, DELETE, CREATE, ALTER, DROP, INDEX ON car_sales_blazor.* TO 'cars_app'@'localhost';
GRANT SELECT, INSERT, UPDATE, DELETE, CREATE, ALTER, DROP, INDEX ON car_sales_blazor.* TO 'cars_app'@'%';

-- Refresh privileges
FLUSH PRIVILEGES;

-- Verify database was created
SHOW DATABASES LIKE 'car_sales%';

-- Use the new database
USE car_sales_blazor;

-- Note: Entity Framework will create all tables automatically when you run:
-- dotnet ef database update


