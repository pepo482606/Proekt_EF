
CREATE USER 'hoteluser'@'localhost' IDENTIFIED BY 'hotelpass';
GRANT ALL PRIVILEGES ON reservations.* TO 'hoteluser'@'localhost';
FLUSH PRIVILEGES;
CREATE TABLE users (
    user_id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL,
    password VARCHAR(100) NOT NULL,
    role VARCHAR(10) NOT NULL
);

ALTER TABLE guests ADD user_id INT;
ALTER TABLE reservations ADD user_id INT;
UPDATE users
SET password = SHA2('Pb2008', 256)
WHERE user_id = 1;

UPDATE users
SET password = SHA2('123456', 256)
WHERE user_id = 2;
ALTER TABLE users
ADD CONSTRAINT uq_users_username UNIQUE (username);
