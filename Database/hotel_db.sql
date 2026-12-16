-- =====================================================================
-- Hotel Reservation and Room Management System  |  Team Hunters
-- MySQL script: creates the database, 6 tables, and sample data.
-- How to run: open in MySQL Workbench and execute the whole script.
-- WARNING: this drops and recreates hotel_db (all existing data is lost).
-- =====================================================================

DROP DATABASE IF EXISTS hotel_db;
CREATE DATABASE hotel_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE hotel_db;

-- ---------------------------------------------------------------------
-- TABLES
-- ---------------------------------------------------------------------

-- Staff accounts for the Login page (passwords are stored as SHA-256 hashes)
CREATE TABLE Users (
    UserId        INT AUTO_INCREMENT PRIMARY KEY,
    Username      VARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash  VARCHAR(100) NOT NULL,
    FullName      VARCHAR(100) NOT NULL,
    Role          VARCHAR(20)  NOT NULL            -- Manager or Receptionist
);

CREATE TABLE RoomTypes (
    RoomTypeId    INT AUTO_INCREMENT PRIMARY KEY,
    Name          VARCHAR(50)   NOT NULL UNIQUE,
    Description   VARCHAR(200)  NULL,
    RatePerNight  DECIMAL(10,2) NOT NULL,
    Capacity      INT           NOT NULL
);

CREATE TABLE Rooms (
    RoomId        INT AUTO_INCREMENT PRIMARY KEY,
    RoomNumber    VARCHAR(10) NOT NULL UNIQUE,
    RoomTypeId    INT         NOT NULL,
    Floor         INT         NOT NULL,
    Status        VARCHAR(20) NOT NULL DEFAULT 'Available',   -- Available, Occupied, Maintenance
    CONSTRAINT FK_Rooms_RoomTypes FOREIGN KEY (RoomTypeId) REFERENCES RoomTypes(RoomTypeId)
);

CREATE TABLE Guests (
    GuestId       INT AUTO_INCREMENT PRIMARY KEY,
    FirstName     VARCHAR(50)  NOT NULL,
    LastName      VARCHAR(50)  NOT NULL,
    Email         VARCHAR(100) NOT NULL,
    Phone         VARCHAR(20)  NOT NULL,
    Address       VARCHAR(200) NULL
);

CREATE TABLE Reservations (
    ReservationId  INT AUTO_INCREMENT PRIMARY KEY,
    GuestId        INT           NOT NULL,
    RoomId         INT           NOT NULL,
    CheckInDate    DATE          NOT NULL,
    CheckOutDate   DATE          NOT NULL,
    NumberOfGuests INT           NOT NULL DEFAULT 1,
    Status         VARCHAR(20)   NOT NULL DEFAULT 'Confirmed',  -- Confirmed, CheckedIn, CheckedOut, Cancelled
    TotalCost      DECIMAL(10,2) NOT NULL DEFAULT 0,
    PaymentStatus  VARCHAR(20)   NOT NULL DEFAULT 'Unpaid',     -- Unpaid, Partial, Paid
    CreatedAt      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT FK_Reservations_Guests FOREIGN KEY (GuestId) REFERENCES Guests(GuestId),
    CONSTRAINT FK_Reservations_Rooms  FOREIGN KEY (RoomId)  REFERENCES Rooms(RoomId),
    CONSTRAINT CK_Reservations_Dates  CHECK (CheckOutDate > CheckInDate)
);

CREATE TABLE Payments (
    PaymentId      INT AUTO_INCREMENT PRIMARY KEY,
    ReservationId  INT           NOT NULL,
    Amount         DECIMAL(10,2) NOT NULL,
    PaymentDate    DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PaymentMethod  VARCHAR(30)   NOT NULL,
    Remarks        VARCHAR(200)  NULL,
    CONSTRAINT FK_Payments_Reservations FOREIGN KEY (ReservationId) REFERENCES Reservations(ReservationId)
);

-- ---------------------------------------------------------------------
-- SAMPLE DATA
-- ---------------------------------------------------------------------

-- Login accounts:  manager / Manager@123   and   reception / Reception@123
INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES
('manager',   'e8392925a98c9c22795d1fc5d0dfee5b9a6943f6b768ec5a2a0c077e5ed119cf', 'Hotel Manager',      'Manager'),
('reception', '238f1cf33d39690fba3c171984fc1120a1181d236723d337e6a2fdc8d92ae88a', 'Front Desk Staff',   'Receptionist');

INSERT INTO RoomTypes (Name, Description, RatePerNight, Capacity) VALUES
('Standard', 'Cozy room with one double bed, aircon and TV',             1500.00, 2),
('Deluxe',   'Spacious room with two beds, city view and mini fridge',   2500.00, 3),
('Suite',    'Large suite with living area, kitchenette and balcony',    4500.00, 5);

INSERT INTO Rooms (RoomNumber, RoomTypeId, Floor, Status) VALUES
('101', 1, 1, 'Available'),
('102', 1, 1, 'Occupied'),
('103', 1, 1, 'Available'),
('104', 1, 1, 'Available'),
('201', 2, 2, 'Available'),
('202', 2, 2, 'Available'),
('203', 2, 2, 'Available'),
('301', 3, 3, 'Available'),
('302', 3, 3, 'Available'),
('303', 3, 3, 'Maintenance');

INSERT INTO Guests (FirstName, LastName, Email, Phone, Address) VALUES
('Maria',   'Santos',     'maria.santos@example.com',   '09171234567', 'Mandaue City, Cebu'),
('Juan',    'Dela Cruz',  'juan.delacruz@example.com',  '09181234567', 'Lapu-Lapu City, Cebu'),
('Ana',     'Reyes',      'ana.reyes@example.com',      '09191234567', 'Cebu City'),
('Pedro',   'Garcia',     'pedro.garcia@example.com',   '09201234567', 'Talisay City, Cebu'),
('Liza',    'Mendoza',    'liza.mendoza@example.com',   '09211234567', 'Consolacion, Cebu'),
('Carlo',   'Villanueva', 'carlo.v@example.com',        '09221234567', 'Danao City, Cebu'),
('Grace',   'Ramos',      'grace.ramos@example.com',    '09231234567', 'Minglanilla, Cebu');

-- Dates are relative to today so the demo always looks current.
INSERT INTO Reservations (GuestId, RoomId, CheckInDate, CheckOutDate, NumberOfGuests, Status, TotalCost, PaymentStatus) VALUES
(1, 2, DATE_SUB(CURDATE(), INTERVAL 2 DAY),  CURDATE(),                      2, 'CheckedIn',  3000.00,  'Partial'),   -- 1: in-house, leaves today
(2, 5, CURDATE(),                            DATE_ADD(CURDATE(), INTERVAL 3 DAY),  2, 'Confirmed',  7500.00,  'Partial'),   -- 2: arrives today
(3, 8, DATE_ADD(CURDATE(), INTERVAL 5 DAY),  DATE_ADD(CURDATE(), INTERVAL 8 DAY),  4, 'Confirmed', 13500.00,  'Unpaid'),    -- 3
(4, 1, DATE_SUB(CURDATE(), INTERVAL 10 DAY), DATE_SUB(CURDATE(), INTERVAL 7 DAY),  1, 'CheckedOut', 4500.00, 'Paid'),       -- 4
(5, 3, DATE_SUB(CURDATE(), INTERVAL 3 DAY),  DATE_SUB(CURDATE(), INTERVAL 1 DAY),  2, 'CheckedOut', 3000.00, 'Paid'),       -- 5
(6, 6, DATE_ADD(CURDATE(), INTERVAL 2 DAY),  DATE_ADD(CURDATE(), INTERVAL 4 DAY),  2, 'Cancelled',  5000.00, 'Unpaid'),     -- 6
(7, 4, DATE_ADD(CURDATE(), INTERVAL 1 DAY),  DATE_ADD(CURDATE(), INTERVAL 2 DAY),  1, 'Confirmed',  1500.00, 'Paid'),       -- 7
(1, 5, DATE_ADD(CURDATE(), INTERVAL 10 DAY), DATE_ADD(CURDATE(), INTERVAL 12 DAY), 2, 'Confirmed',  5000.00, 'Unpaid');     -- 8

INSERT INTO Payments (ReservationId, Amount, PaymentDate, PaymentMethod, Remarks) VALUES
(1, 2000.00, DATE_SUB(NOW(), INTERVAL 2 DAY),  'Cash',          'Deposit on arrival'),
(2, 3000.00, NOW(),                            'Card',          'Advance payment'),
(4, 4500.00, DATE_SUB(NOW(), INTERVAL 7 DAY),  'Cash',          'Paid in full'),
(5, 3000.00, DATE_SUB(NOW(), INTERVAL 1 DAY),  'E-Wallet',      'Paid in full'),
(7, 1500.00, NOW(),                            'Bank Transfer', 'Paid in full');
