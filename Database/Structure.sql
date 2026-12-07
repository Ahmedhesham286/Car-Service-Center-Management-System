CREATE DATABASE CarServiceCenterDB;

-- Customers Table
CREATE TABLE Customers
(
Customer_ID INT IDENTITY(1,1) PRIMARY KEY,
FullName VARCHAR(100) NOT NULL,
phone VARCHAR(20) NOT NULL,
Email VARCHAR(250) NOT NULL,
Address VARCHAR(250) NOT NULL,
DateOfBirth date NULL
);

--Cars Table
CREATE TABLE Cars
(
Car_ID INT IDENTITY(1,1) PRIMARY KEY,
Customer_ID INT NOT NULL,
Brand VARCHAR(50) NOT NULL,
Model VARCHAR(50) NOT NULL,
ManufacturingYear int NOT NULL,
Color VARCHAR(30) NOT NULL,
LicensePlate VARCHAR(20) NOT NULL UNIQUE,
VehicleLicenseDetails VARCHAR(250) NOT NULL,
CONSTRAINT cars_customers_fk FOREIGN KEY(Customer_ID)
REFERENCES  Customers (Customer_ID)
);

--Maintenance Records Table
CREATE TABLE MaintenanceRecords
(
Maint_Rec_ID INT IDENTITY(1,1) PRIMARY KEY,
Car_ID INT NOT NULL,
ReceptionDate DATETIME2 NOT NULL,
ExpectedDeliveryDate DATETIME2 NOT NULL,
ActualDeliveryDate DATETIME2  NULL,
MaintenanceStatus BIT NOT NULL,
FinalRepairReport VARCHAR(MAX)  NULL,
CONSTRAINT mainrecs_cars_fk FOREIGN KEY(Car_ID)
REFERENCES  Cars (Car_ID)
);

--Services Table
CREATE TABLE Services
(
Service_ID INT IDENTITY(1,1) PRIMARY KEY,
ServiceName VARCHAR(100) NOT NULL,
ServiceDescription VARCHAR(250) NULL
);

--Maintenance Issues Table
CREATE TABLE MaintenanceIssues
(
Maint_Issue_ID INT IDENTITY(1,1) PRIMARY KEY,
Maint_Rec_ID INT NOT NULL,
IssueDescription VARCHAR(MAX) NOT NULL,
CONSTRAINT mainissus_mainrecs_fk FOREIGN KEY(Maint_Rec_ID)
REFERENCES  MaintenanceRecords (Maint_Rec_ID)
);

--MaintenanceRecordsServices
CREATE TABLE MaintenanceRecordsServices
(
MRS_ID INT IDENTITY(1,1) PRIMARY KEY,
Maint_Rec_ID INT NOT NULL,
Service_ID INT NOT NULL,
PriceAtTime DECIMAL(10,2) NOT NULL,
CONSTRAINT MRS_mainrecs_fk FOREIGN KEY(Maint_Rec_ID)
REFERENCES  MaintenanceRecords (Maint_Rec_ID),
CONSTRAINT MRS_services_fk FOREIGN KEY(Service_ID)
REFERENCES  Services (Service_ID),
CONSTRAINT UQ_MRS_Visit_Service UNIQUE (Maint_Rec_ID, Service_ID)
);

--Invoices Table
CREATE TABLE Invoices
(
Invoice_ID INT IDENTITY(1,1) PRIMARY KEY,
Maint_Rec_ID INT NOT NULL UNIQUE,
InvoiceDate DATETIME2 NOT NULL,
Subtotal DECIMAL(10,2) NOT NULL,
TaxAmount DECIMAL(10,2) NOT NULL,
TotalAmount DECIMAL(10,2) NOT NULL,
CONSTRAINT invoices_mainrecs_fk FOREIGN KEY(Maint_Rec_ID)
REFERENCES  MaintenanceRecords (Maint_Rec_ID)
);

--Payments Table
CREATE TABLE Payments
(
Payment_ID INT IDENTITY(1,1) PRIMARY KEY,
Invoice_ID INT NOT NULL,
PaymentDate DATETIME2 NOT NULL,
AmountPaid DECIMAL(10,2) NOT NULL,
PaymentMethod VARCHAR(10) NOT NULL,
CONSTRAINT payment_invoices_fk FOREIGN KEY(Invoice_ID)
REFERENCES  Invoices (Invoice_ID),
CONSTRAINT CK_Payments_PaymentMethod CHECK (PaymentMethod IN ('Cash', 'Visa'))
);
