--Testing insert into customers table
INSERT INTO Customers (FullName, phone, Email, Address, DateOfBirth)
VALUES ('Ahmed Mohamed','01012345678','ahmed@test.com','Cairo','2002-05-15');

--Testing retrieving data from customers table
SELECT * FROM Customers;

--Testing insert into cars table
INSERT INTO Cars (Customer_ID,Brand,Model,ManufacturingYear,Color,LicensePlate,VehicleLicenseDetails)
VALUES (1,'Mazda','3',2017,'Black','ABC-123','Valid');

--Testing retrieving data from cars table
SELECT * FROM Cars;

--Testing UNIQUE Constraint in cars table
INSERT INTO Cars(Customer_ID,Brand,Model,ManufacturingYear,Color,LicensePlate,VehicleLicenseDetails)
VALUES (1,'Mazda','3',2017,'Black','ABC-123','Valid');

--Testing inserting invalid Customer_ID
INSERT INTO Cars(Customer_ID,Brand,Model,ManufacturingYear,Color,LicensePlate,VehicleLicenseDetails)
VALUES (999,'Mazda','3',2017,'Black','XYZ-999','Valid');

--Testing insert into MaintenanceRecords table
INSERT INTO MaintenanceRecords (Car_ID,ReceptionDate,ExpectedDeliveryDate,ActualDeliveryDate,MaintenanceStatus,FinalRepairReport)
VALUES (1,'2026-11-29 10:00:00','2026-12-02 18:00:00',null,0,null);

--Testing retrieving data from MaintenanceRecords table
SELECT * FROM MaintenanceRecords;

--Testing insert into MaintenanceIssues table
INSERT INTO MaintenanceIssues (Maint_Rec_ID,IssueDescription)
VALUES (1,'Engine makes unusual noise');

--Testing retrieving data from MaintenanceIssues table
SELECT * FROM MaintenanceIssues;

--Testing insert into Services table
INSERT INTO Services (ServiceName,ServiceDescription)
VALUES ('Oil Change','Engine oil replacement'),
('Brake Pad Replacement','Replace worn brake pads'),
('Engine Repair','Diagnose and repair engine problems');

--Testing retrieving data from Services table
SELECT * FROM Services;

--Testing insert into MaintenanceRecordsServices table
INSERT INTO MaintenanceRecordsServices (Maint_Rec_ID,Service_ID,PriceAtTime)
VALUES (1,1,500.00),(1,3,2500.00);

--Testing retrieving data from MaintenanceRecordsServices table
SELECT * FROM MaintenanceRecordsServices;

--Testing insert into Invoices table
INSERT INTO Invoices (Maint_Rec_ID,InvoiceDate,Subtotal,TaxAmount,TotalAmount)
VALUES (1,'2026-11-29 20:00:00',3000.00,0.00,3000.00);

--Testing retrieving data from Invoices table
SELECT * FROM Invoices;

--Testing insert into Payments table
INSERT INTO Payments (Invoice_ID,PaymentDate,AmountPaid,PaymentMethod)
VALUES (1,'2026-11-29 20:10:00',2000.00,'Cash'),(1,'2026-11-29 20:15:00',1000.00,'Visa');

--Testing retrieving data from Payments table
SELECT * FROM Payments;

--Testing insert into Payments table invalid payment method
INSERT INTO Payments (Invoice_ID,PaymentDate,AmountPaid,PaymentMethod)
VALUES (1,'2026-11-29 20:10:00',2000.00,'money');

SELECT i.Invoice_ID,i.InvoiceDate,i.TotalAmount,sum(AmountPaid) "totalPaid"
FROM Invoices i join Payments p 
ON i.Invoice_ID=p.Invoice_ID
WHERE i.Invoice_ID=1
GROUP BY  i.Invoice_ID,i.InvoiceDate,i.TotalAmount;
