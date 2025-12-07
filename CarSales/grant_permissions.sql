-- Grant additional permissions to cars_app user for Entity Framework migrations
-- Run this as a MySQL root/admin user

-- Grant CREATE, ALTER, DROP permissions needed for migrations
GRANT CREATE, ALTER, DROP, INDEX ON car_sales.* TO 'cars_app'@'localhost';
GRANT CREATE, ALTER, DROP, INDEX ON car_sales.* TO 'cars_app'@'%';

-- If the user doesn't exist for localhost, create it
CREATE USER IF NOT EXISTS 'cars_app'@'localhost' IDENTIFIED BY 'SuperTempOnly!';
GRANT SELECT, INSERT, UPDATE, DELETE, CREATE, ALTER, DROP, INDEX ON car_sales.* TO 'cars_app'@'localhost';

-- Refresh privileges
FLUSH PRIVILEGES;

-- Verify permissions (optional - run as root)
-- SHOW GRANTS FOR 'cars_app'@'localhost';


