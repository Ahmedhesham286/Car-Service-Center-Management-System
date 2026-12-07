using Microsoft.Data.SqlClient;
string connectionString = "Server=localhost\\SQL2025;Database=CarServiceCenterDB;Integrated Security=True;Trust Server Certificate=True;";
SqlConnection connection = new SqlConnection(connectionString);
using (connection)
{
    connection.Open();
    //main menu
    while (true)
    {
        string Mtext = "Main Menu \n";
        int MleftPadding = (Console.WindowWidth + Mtext.Length) / 2;
        Console.WriteLine(Mtext.PadLeft(MleftPadding));
        Console.WriteLine("1-Customer\r\n2-cars\r\n3-Maintenance Records\r\n4-Maintenance Issues\r\n5-Services\r\n" +
            "6-Maintenance Records Services\r\n7-Invoices\r\n8-Payments\r\n9-Exit");
        int Mchoice;
        while (!int.TryParse(Console.ReadLine(), out Mchoice))
        {
            Console.WriteLine("Invalid input. Please enter a valid choice.");
        }
        switch (Mchoice)
        {
            //customer menu
            case 1:
                {
                    string Ctext = "Customer Menu \n";
                    int CleftPadding = (Console.WindowWidth + Ctext.Length) / 2;
                    Console.WriteLine(Ctext.PadLeft(CleftPadding));
                    bool backtoMainMenu = false;
                    while (!backtoMainMenu)
                    {
                        Console.WriteLine("1-Add Customer\r\n2-View Customers\r\n3-Main Menu");
                        int Cchoice;
                        while (!int.TryParse(Console.ReadLine(), out Cchoice))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid choice.");
                        }
                        switch (Cchoice)
                        {
                            case 1:
                                {
                                    string query = "insert into Customers(FullName,Phone,Email,Address,DateOfBirth)" +
                                          "values(@FullName,@Phone,@Email,@Address,@DateOfBirth)";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    Console.WriteLine("Enter full name:");
                                    string fullName = Console.ReadLine();
                                    command.Parameters.AddWithValue("@FullName", fullName);
                                    Console.WriteLine("Enter phone:");
                                    string phone = Console.ReadLine();
                                    command.Parameters.AddWithValue("@Phone", phone);
                                    Console.WriteLine("Enter Email:");
                                    string Email = Console.ReadLine();
                                    command.Parameters.AddWithValue("@Email", Email);
                                    Console.WriteLine("Enter Address:");
                                    string Address = Console.ReadLine();
                                    command.Parameters.AddWithValue("@Address", Address);
                                    Console.WriteLine("Enter DOB (yyyy-MM-dd):");
                                    DateTime DOB;
                                    while (!DateTime.TryParse(Console.ReadLine(), out DOB))
                                    {
                                        Console.WriteLine("Invalid input. Please enter a valid Date of Birth.");
                                    }
                                    command.Parameters.AddWithValue("@DateOfBirth", DOB);
                                    try
                                    {
                                        int rowsAffected = command.ExecuteNonQuery();
                                        Console.WriteLine($"{rowsAffected} rows affected.");
                                        Console.WriteLine("customer added successfully");
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"Error occurred while adding customer: {ex.Message}");
                                        Console.WriteLine("customer not added");
                                    }
                                }
                                break;
                            case 2:
                                {
                                    string query = "select Customer_ID,FullName,phone,Email,Address,DateOfBirth" +
                                         " from Customers";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    using (reader)
                                    {
                                        while (reader.Read())
                                        {
                                            Console.WriteLine($"Customer ID: {reader["Customer_ID"]}, " +
                                                $"Full Name: {reader["FullName"]}, " +
                                                $"Phone: {reader["Phone"]}, " +
                                                $"Email: {reader["Email"]}, " +
                                                $"Address: {reader["Address"]}, " +
                                                $"Date of Birth: {reader["DateOfBirth"]}\n");
                                        }
                                    }
                                }
                                break;
                            case 3:
                                {
                                    backtoMainMenu = true;
                                    Console.WriteLine("returning to Main Menu!");
                                }
                                break;
                            default:
                                Console.WriteLine("Invalid choice.\n");
                                break;


                        }
                    }
                }
                break;
            //cars menu
            case 2:
                {
                    string CAtext = "Cars Menu \n";
                    int CAleftPadding = (Console.WindowWidth + CAtext.Length) / 2;
                    Console.WriteLine(CAtext.PadLeft(CAleftPadding));
                    bool backtoMainMenu = false;
                    while (!backtoMainMenu)
                    {
                        Console.WriteLine("1-Add car\r\n2-View cars\r\n3-Main Menu");
                        int CAchoice;
                        while (!int.TryParse(Console.ReadLine(), out CAchoice))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid choice.");
                        }
                        switch (CAchoice)
                        {
                            case 1:
                                {
                                    string query = "select Customer_ID,FullName " +
                                        "from Customers";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    bool noCustomersFound = false;
                                    using (reader)
                                    {
                                        if (!reader.HasRows)
                                        {
                                            Console.WriteLine("No customers found.");
                                            noCustomersFound = true;
                                        }
                                        else
                                        {
                                            while (reader.Read())
                                            {
                                                Console.WriteLine($"Customer ID: {reader["Customer_ID"]}, " +
                                                    $"Full Name: {reader["FullName"]}\n");
                                            }
                                        }
                                    }
                                    if (!noCustomersFound)
                                    {
                                        Console.WriteLine("choose a customer");
                                        int choise;
                                        while (!int.TryParse(Console.ReadLine(), out choise))
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid Customer ID.");
                                        }
                                        string query2 = "insert into Cars (Customer_ID,Brand,Model,ManufacturingYear,Color" +
                                            ",LicensePlate,VehicleLicenseDetails)" +
                                            "values(@Customer_ID,@Brand,@Model,@ManufacturingYear,@Color,@LicensePlate,@VehicleLicenseDetails)";
                                        SqlCommand command2 = new SqlCommand(query2, connection);
                                        command2.Parameters.AddWithValue("@Customer_ID", choise);
                                        Console.WriteLine("Enter Brand");
                                        string Brand = Console.ReadLine();
                                        command2.Parameters.AddWithValue("@Brand", Brand);
                                        Console.WriteLine("Enter Model");
                                        string Model = Console.ReadLine();
                                        command2.Parameters.AddWithValue("@Model", Model);
                                        Console.WriteLine("Enter Manufacturing Year");
                                        int manf;
                                        while (!int.TryParse(Console.ReadLine(), out manf))
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid Manufacturing Year.");
                                        }
                                        command2.Parameters.AddWithValue("@ManufacturingYear", manf);
                                        Console.WriteLine("Enter Color");
                                        string Color = Console.ReadLine();
                                        command2.Parameters.AddWithValue("@Color", Color);
                                        Console.WriteLine("Enter License Plate");
                                        string LicensePlate = Console.ReadLine();
                                        command2.Parameters.AddWithValue("@LicensePlate", LicensePlate);
                                        Console.WriteLine("Enter Vehicle License Details");
                                        string vecde = Console.ReadLine();
                                        command2.Parameters.AddWithValue("@VehicleLicenseDetails", vecde);
                                        try
                                        {
                                            int rowsaffected = command2.ExecuteNonQuery();
                                            Console.WriteLine($"{rowsaffected} rows affeccted");
                                            Console.WriteLine("car added successfully");
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"Error: {ex.Message}");
                                            Console.WriteLine("car not added");
                                        }


                                    }
                                }
                                break;
                            case 2:
                                {
                                    string query = "select Car_ID,FullName,Brand,Model,ManufacturingYear,Color,LicensePlate  " +
                                        "from Cars cr join Customers cs on cr.Customer_ID = cs.Customer_ID";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    using (reader)
                                    {
                                        while (reader.Read())
                                        {
                                            Console.WriteLine($"Car ID: {reader["Car_ID"]}, " +
                                                $"Customer: {reader["FullName"]}, " +
                                                $"Brand: {reader["Brand"]}, " +
                                                $"Model: {reader["Model"]}, " +
                                                $"Manufacturing Year: {reader["ManufacturingYear"]}, " +
                                                $"Color: {reader["Color"]}, " +
                                                $"License Plate: {reader["LicensePlate"]}");
                                        }
                                    }
                                }
                                break;
                            case 3:
                                {
                                    backtoMainMenu = true;
                                    Console.WriteLine("returning to Main Menu!");
                                }
                                break;
                            default:
                                Console.WriteLine("Invalid choice.\n");
                                break;
                        }
                    }
                }
                break;
            //maintenance records menu
            case 3:
                {
                    string MAtext = "Maintenance Records Menu \n";
                    int MaleftPadding = (Console.WindowWidth + MAtext.Length) / 2;
                    Console.WriteLine(MAtext.PadLeft(MaleftPadding));
                    bool backtoMainMenu = false;
                    while (!backtoMainMenu)
                    {
                        Console.WriteLine("1-Add Maintenance Record\r\n2-View Maintenance Records\r\n" +
                            "3-Update Maintenance Record \r\n4-Main Menu");
                        int MRchoice;
                        while (!int.TryParse(Console.ReadLine(), out MRchoice))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid choice.");
                        }
                        switch (MRchoice)
                        {
                            case 1:
                                {
                                    string query = "select Car_ID,FullName,Brand,Model,LicensePlate " +
                                        "from Cars cr join Customers cs on cr.Customer_ID = cs.Customer_ID";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    bool noCarsFound = false;
                                    using (reader)
                                    {
                                        if (!reader.HasRows)
                                        {
                                            Console.WriteLine("No cars found.");
                                            noCarsFound = true;
                                        }
                                        else
                                        {
                                            while (reader.Read())
                                            {
                                                Console.WriteLine($"Car ID: {reader["Car_ID"]}, " +
                                                    $"Customer: {reader["FullName"]}, " +
                                                    $"Brand: {reader["Brand"]}, " +
                                                    $"Model: {reader["Model"]}, " +
                                                    $"License Plate: {reader["LicensePlate"]}");
                                            }
                                        }
                                    }
                                    if (!noCarsFound)
                                    {
                                        Console.WriteLine("Choose a car to add maintenance record for:");
                                        int carChoice;
                                        while (!int.TryParse(Console.ReadLine(), out carChoice))
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid Car ID.");
                                        }
                                        string query2 = "insert into MaintenanceRecords(car_ID,ReceptionDate,ExpectedDeliveryDate,ActualDeliveryDate," +
                                            "MaintenanceStatus,FinalRepairReport) values (@car_ID,@ReceptionDate,@ExpectedDeliveryDate,@ActualDeliveryDate," +
                                            "@MaintenanceStatus,@FinalRepairReport)";
                                        SqlCommand command2 = new SqlCommand(query2, connection);
                                        command2.Parameters.AddWithValue("@car_ID", carChoice);
                                        Console.WriteLine("Enter reception date (yyyy-MM-dd):");
                                        DateTime receptionDate;
                                        while (!DateTime.TryParse(Console.ReadLine(), out receptionDate))
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid Reception Date.");
                                        }
                                        command2.Parameters.AddWithValue("@ReceptionDate", receptionDate);
                                        Console.WriteLine("Enter Expected Delivery Date (yyyy-MM-dd):");
                                        DateTime expectedDeliveryDate;
                                        while (!DateTime.TryParse(Console.ReadLine(), out expectedDeliveryDate) || expectedDeliveryDate < receptionDate)
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid Expected Delivery Date.");
                                        }
                                        command2.Parameters.AddWithValue("@ExpectedDeliveryDate", expectedDeliveryDate);
                                        command2.Parameters.AddWithValue("@ActualDeliveryDate", DBNull.Value);
                                        command2.Parameters.AddWithValue("@MaintenanceStatus", false);
                                        command2.Parameters.AddWithValue("@FinalRepairReport", DBNull.Value);
                                        try
                                        {
                                            int rowsAffected = command2.ExecuteNonQuery();
                                            Console.WriteLine($"{rowsAffected} row(s) affected.");
                                            Console.WriteLine("record added successfully.");
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"Error occurred while adding maintenance record: {ex.Message}");
                                            Console.WriteLine("record not added.");
                                        }
                                    }
                                }
                                break;
                            case 2:
                                {
                                    string query = "select Maint_Rec_ID,FullName,Brand,Model,LicensePlate,ReceptionDate,ExpectedDeliveryDate,MaintenanceStatus " +
                                        "from MaintenanceRecords mr join Cars ca on mr.Car_ID = ca.Car_ID join Customers c on ca.Customer_ID = c.Customer_ID";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    using (reader)
                                    {
                                        while (reader.Read())
                                        {
                                            Console.WriteLine($"Maintenance Record ID: {reader["Maint_Rec_ID"]}, " +
                                                $"Customer: {reader["FullName"]}, " +
                                                $"Brand: {reader["Brand"]}, " +
                                                $"Model: {reader["Model"]}, " +
                                                $"License Plate: {reader["LicensePlate"]}, " +
                                                $"Reception Date: {reader["ReceptionDate"]}, " +
                                                $"Expected Delivery Date: {reader["ExpectedDeliveryDate"]}, " +
                                                $"Maintenance Status: {reader["MaintenanceStatus"]}");
                                        }
                                    }

                                }
                                break;
                            case 3:
                                {
                                    string query = "select Maint_Rec_ID,FullName,Brand,Model,MaintenanceStatus " +
                                        "from MaintenanceRecords mr join Cars ca on mr.Car_ID = " +
                                        "ca.Car_ID join Customers c on ca.Customer_ID = c.Customer_ID " +
                                        "where mr.MaintenanceStatus = 0";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    bool noRecordsFound = false;
                                    using (reader)
                                    {
                                        if (!reader.HasRows)
                                        {
                                            Console.WriteLine("No maintenance records found that are not completed.");
                                            noRecordsFound = true;
                                        }
                                        else
                                        {
                                            while (reader.Read())
                                            {
                                                Console.WriteLine($"Maintenance Record ID: {reader["Maint_Rec_ID"]}, " +
                                                    $"Customer: {reader["FullName"]}, " +
                                                    $"Brand: {reader["Brand"]}, " +
                                                    $"Model: {reader["Model"]}, " +
                                                    $"Maintenance Status: {reader["MaintenanceStatus"]}");
                                            }
                                        }
                                    }
                                    if (!noRecordsFound)
                                    {
                                        Console.WriteLine("select a record to update its status:");
                                        int recordChoice;
                                        while (!int.TryParse(Console.ReadLine(), out recordChoice))
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid Maintenance Record ID.");
                                        }
                                        Console.WriteLine("enter the final repair report:");
                                        string FinalRepairReport = Console.ReadLine();
                                        while (string.IsNullOrWhiteSpace(FinalRepairReport))
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid final repair report.");
                                            FinalRepairReport = Console.ReadLine();
                                        }
                                        string query2 = "Update MaintenanceRecords SET MaintenanceStatus = " +
                                            "1,ActualDeliveryDate = @actualDeliveryDate,FinalRepairReport=@finalRepairReport " +
                                            "WHERE Maint_Rec_ID = @recordChoice and MaintenanceStatus = 0";
                                        SqlCommand command2 = new SqlCommand(query2, connection);
                                        command2.Parameters.AddWithValue("@recordChoice", recordChoice);
                                        command2.Parameters.AddWithValue("@actualDeliveryDate", DateTime.Now);
                                        command2.Parameters.AddWithValue("@finalRepairReport", FinalRepairReport);
                                        try
                                        {
                                            int rowsAffected = command2.ExecuteNonQuery();
                                            if (rowsAffected == 0)
                                            {
                                                Console.WriteLine("No records were updated. Please check the Maintenance Record ID and ensure it is not already completed.");
                                            }
                                            else
                                            {
                                                Console.WriteLine($"{rowsAffected} row(s) affected.");
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"Error occurred while updating maintenance record: {ex.Message}");
                                            Console.WriteLine("record not updated.");
                                        }
                                    }
                                }
                                break;
                            case 4:
                                {
                                    backtoMainMenu = true;
                                    Console.WriteLine("returning to Main Menu!");
                                }
                                break;
                            default:
                                Console.WriteLine("Invalid choice.\n");
                                break;
                        }
                    }

                }
                break;
            // maintenance issue menu
            case 4:
                {
                    string Mitext = "Maintenance Issues Menu \n";
                    int MileftPadding = (Console.WindowWidth + Mitext.Length) / 2;
                    Console.WriteLine(Mitext.PadLeft(MileftPadding));
                    bool backtoMainMenu = false;
                    while (!backtoMainMenu)
                    {
                        Console.WriteLine("1-Add Maintenance Issue\r\n2-View Maintenance Issues\r\n3-Main Menu");
                        int MIchoice;
                        while (!int.TryParse(Console.ReadLine(), out MIchoice))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid choice.");
                        }
                        switch (MIchoice)
                        {
                            case 1:
                                {
                                    string query = "select Maint_Rec_ID ,FullName,Model,Brand " +
                                        "from MaintenanceRecords MR join Cars CA " +
                                        "on MR.Car_ID=CA.Car_ID join Customers CU " +
                                        "on CA.Customer_ID=CU.Customer_ID";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    bool noRecordsFound = false;
                                    using (reader)
                                    {
                                        if (!reader.HasRows)
                                        {
                                            Console.WriteLine("No maintenance records found.");
                                            noRecordsFound = true;
                                        }
                                        else
                                        {
                                            while (reader.Read())
                                            {
                                                Console.WriteLine($"Maintenance Record ID: {reader["Maint_Rec_ID"]}, " +
                                                    $"Customer: {reader["FullName"]}, " +
                                                    $"Model: {reader["Model"]}, " +
                                                    $"Brand: {reader["Brand"]}");
                                            }
                                        }
                                    }
                                    if (!noRecordsFound)
                                    {
                                        Console.WriteLine("Choose a record :");
                                        int MRChoise;
                                        while (!int.TryParse(Console.ReadLine(), out MRChoise))
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid Maintenance Record ID.");
                                        }
                                        string query2 = "insert into MaintenanceIssues(Maint_Rec_ID,IssueDescription) " +
                                            "values (@Maint_Rec_ID,@IssueDescription)";
                                        SqlCommand command2 = new SqlCommand(query2, connection);
                                        command2.Parameters.AddWithValue("@Maint_Rec_ID", MRChoise);
                                        Console.WriteLine("Enter Issue Description");
                                        string desc = Console.ReadLine();
                                        while (string.IsNullOrWhiteSpace(desc))
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid Issue Description.");
                                            desc = Console.ReadLine();
                                        }
                                        command2.Parameters.AddWithValue("@IssueDescription", desc);
                                        try
                                        {
                                            int rowsAffected = command2.ExecuteNonQuery();
                                            Console.WriteLine($"{rowsAffected} row(s) affected.");
                                            Console.WriteLine("Issue added successfully.");
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"Error occurred while adding issue: {ex.Message}");
                                            Console.WriteLine("Issue not added.");
                                        }
                                    }

                                }
                                break;
                            case 2:
                                {
                                    string query = "select MI.Maint_Issue_ID,MR.Maint_Rec_ID,CU.FullName,CA.Brand,CA.Model,MI.IssueDescription " +
                                        "from MaintenanceIssues MI join MaintenanceRecords MR " +
                                        "on MI.Maint_Rec_ID=MR.Maint_Rec_ID join Cars CA " +
                                        "on MR.Car_ID=CA.Car_ID join Customers CU " +
                                        "on CA.Customer_ID=CU.Customer_ID";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    using (reader)
                                    {
                                        while (reader.Read())
                                        {
                                            Console.WriteLine($"Maintenance Issue ID: {reader["Maint_Issue_ID"]}, " +
                                                $"Maintenance Record ID: {reader["Maint_Rec_ID"]}, " +
                                                $"Customer: {reader["FullName"]}, " +
                                                $"Brand: {reader["Brand"]}, " +
                                                $"Model: {reader["Model"]}, " +
                                                $"Issue Description: {reader["IssueDescription"]}");
                                        }
                                    }

                                }
                                break;
                            case 3:
                                {
                                    backtoMainMenu = true;
                                    Console.WriteLine("returning to Main Menu!");
                                }
                                break;
                            default:
                                Console.WriteLine("Invalid choice.\n");
                                break;
                        }
                    }
                }
                break;
            // services menu
            case 5:
                {
                    string Stext = "Services Menu \n";
                    int SleftPadding = (Console.WindowWidth + Stext.Length) / 2;
                    Console.WriteLine(Stext.PadLeft(SleftPadding));
                    bool backtoMainMenu = false;
                    while (!backtoMainMenu)
                    {
                        Console.WriteLine("1-View services\r\n2-Main Menu");
                        int Schoice;
                        while (!int.TryParse(Console.ReadLine(), out Schoice))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid choice.");
                        }
                        switch (Schoice)
                        {
                            case 1:
                                {
                                    string query = "select Service_ID,ServiceName,ServiceDescription from Services";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    using (reader)
                                    {
                                        while (reader.Read())
                                        {
                                            Console.WriteLine($"Service ID: {reader["Service_ID"]}, " +
                                                $"Service Name: {reader["ServiceName"]}, " +
                                                $"Service Description: {reader["ServiceDescription"]}");
                                        }
                                    }
                                }
                                break;
                            case 2:
                                {
                                    backtoMainMenu = true;
                                    Console.WriteLine("returning to Main Menu!");
                                }
                                break;
                            default:
                                Console.WriteLine("Invalid choice.\n");
                                break;
                        }
                    }
                }
                break;
            //maintenance records services menu
            case 6:
                {
                    string MRStext = "Maintenance Records Services Menu \n";
                    int MRSleftPadding = (Console.WindowWidth + MRStext.Length) / 2;
                    Console.WriteLine(MRStext.PadLeft(MRSleftPadding));
                    bool backtoMainMenu = false;
                    while (!backtoMainMenu)
                    {
                        Console.WriteLine("1-Add maintenance records service\r\n2-View maintenance records services\r\n3-Main Menu");
                        int MRSchoice;
                        while (!int.TryParse(Console.ReadLine(), out MRSchoice))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid choice.");
                        }
                        switch (MRSchoice)
                        {
                            case 1:
                                {
                                    string query = "select Maint_Rec_ID,FullName,Model,Brand from MaintenanceRecords MR " +
                                        "join Cars CA " +
                                        "on MR.Car_ID=Ca.Car_ID join Customers CU " +
                                        "on CA.Customer_ID=CU.Customer_ID " +
                                        "where MR.Maint_Rec_ID not in(select Maint_Rec_ID from Invoices) and MR.MaintenanceStatus = 0";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    bool noRecordsFound = false;
                                    using (reader)
                                    {
                                        if (!reader.HasRows)
                                        {
                                            Console.WriteLine("No maintenance records found.");
                                            noRecordsFound = true;
                                        }
                                        else
                                        {
                                            while (reader.Read())
                                            {
                                                Console.WriteLine($"Maintenance Record ID: {reader["Maint_Rec_ID"]}, " +
                                                    $"Customer: {reader["FullName"]}, Model: {reader["Model"]}, Brand: {reader["Brand"]}");
                                            }
                                        }
                                    }
                                    if (!noRecordsFound)
                                    {
                                        Console.WriteLine("Choose maintenance record:");
                                        int Choise;
                                        while (!int.TryParse(Console.ReadLine(), out Choise))
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid Maintenance Record ID.");
                                        }
                                        string query2 = "select Service_ID,ServiceName from Services";
                                        SqlCommand command2 = new SqlCommand(query2, connection);
                                        SqlDataReader reader2 = command2.ExecuteReader();
                                        using (reader2)
                                        {
                                            while (reader2.Read())
                                            {
                                                Console.WriteLine($"Service ID: {reader2["Service_ID"]}, " +
                                                    $"Service Name: {reader2["ServiceName"]}");
                                            }
                                        }
                                        Console.WriteLine("Choose a service:");
                                        int ServiceChoice;
                                        while (!int.TryParse(Console.ReadLine(), out ServiceChoice))
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid Service ID.");
                                        }
                                        Console.WriteLine("Price: $");
                                        decimal price;
                                        while (!decimal.TryParse(Console.ReadLine(), out price) || price <= 0)
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid price.");
                                        }
                                        string query3 = "insert into MaintenanceRecordsServices(Maint_Rec_ID,Service_ID,PriceAtTime)" +
                                            "values(@Maint_Rec_ID,@Service_ID,@PriceAtTime)";
                                        SqlCommand command3 = new SqlCommand(query3, connection);
                                        command3.Parameters.AddWithValue("@Maint_Rec_ID", Choise);
                                        command3.Parameters.AddWithValue("@Service_ID", ServiceChoice);
                                        command3.Parameters.AddWithValue("@PriceAtTime", price);
                                        try
                                        {
                                            int rowsAffected = command3.ExecuteNonQuery();
                                            Console.WriteLine($"{rowsAffected} row(s) affected.");
                                            Console.WriteLine("Maintenance Records Services Added Successfully!");

                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"Error occurred while adding maintenance records service: {ex.Message}");
                                            Console.WriteLine("Maintenance Records Services not added.");
                                        }
                                    }
                                }

                                break;
                            case 2:
                                {
                                    string query = "select MRS_ID,MR.Maint_Rec_ID,FullName,Brand,Model,ServiceName,PriceAtTime " +
                                        "from MaintenanceRecordsServices MRS join MaintenanceRecords MR on MRS.Maint_Rec_ID = MR.Maint_Rec_ID " +
                                        "join Cars CA on MR.Car_ID = CA.Car_ID join Customers CU on CA.Customer_ID = CU.Customer_ID join Services S " +
                                        "on MRS.Service_ID = S.Service_ID";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    using (reader)
                                    {
                                        while (reader.Read())
                                        {
                                            Console.WriteLine($"Maintenance Record Service ID: {reader["MRS_ID"]}, " +
                                                $"Maintenance Record ID: {reader["Maint_Rec_ID"]}, " +
                                                $"Customer: {reader["FullName"]}, " +
                                                $"Brand: {reader["Brand"]}, " +
                                                $"Model: {reader["Model"]}, " +
                                                $"Service Name: {reader["ServiceName"]}, " +
                                                $"Price at Time: {reader["PriceAtTime"]}");
                                        }
                                    }

                                }
                                break;
                            case 3:
                                {
                                    backtoMainMenu = true;
                                    Console.WriteLine("returning to Main Menu!");
                                }
                                break;
                            default:
                                Console.WriteLine("Invalid choice.\n");
                                break;
                        }
                    }
                }
                break;
            // invoices menu
            case 7:
                {
                    string Itext = "Invoices Menu \n";
                    int IleftPadding = (Console.WindowWidth + Itext.Length) / 2;
                    Console.WriteLine(Itext.PadLeft(IleftPadding));
                    bool backtoMainMenu = false;
                    while (!backtoMainMenu)
                    {
                        Console.WriteLine("1-Add invoice\r\n2-View invoices\r\n3-Main Menu");
                        int Ichoice;
                        while (!int.TryParse(Console.ReadLine(), out Ichoice))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid choice.");
                        }
                        switch (Ichoice)
                        {
                            case 1:
                                {
                                    string query = "select Maint_Rec_ID,FullName,Model from MaintenanceRecords MR join " +
                                            "Cars CA on MR.Car_ID = CA.Car_ID join Customers CU " +
                                            "on CA.Customer_ID = CU.Customer_ID " +
                                            "where MR.Maint_Rec_ID not in (select Maint_Rec_ID from Invoices) and MR.MaintenanceStatus = 1";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    bool noRecordsFound = false;
                                    using (reader)
                                    {
                                        if (!reader.HasRows)
                                        {
                                            Console.WriteLine("No maintenance records found.");
                                            noRecordsFound = true;
                                        }
                                        else
                                        {
                                            while (reader.Read())
                                            {
                                                Console.WriteLine($"Maintenance Record ID: {reader["Maint_Rec_ID"]}, Customer: {reader["FullName"]}, Model: {reader["Model"]}");
                                            }
                                        }
                                    }
                                    if (!noRecordsFound)
                                    {
                                        Console.WriteLine("Choose a maintenance record to create an invoice for:");
                                        int MRChoice;
                                        while (!int.TryParse(Console.ReadLine(), out MRChoice))
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid Maintenance Record ID.");
                                        }
                                        string query2 = "select sum(PriceAtTime) from MaintenanceRecordsServices " +
                                             $"where Maint_Rec_ID = @MRChoice";
                                        SqlCommand command2 = new SqlCommand(query2, connection);
                                        command2.Parameters.AddWithValue("@MRChoice", MRChoice);
                                        object result = command2.ExecuteScalar();
                                        decimal summ = result == DBNull.Value ? 0m : Convert.ToDecimal(result);
                                        Console.WriteLine($"Subtotal: {summ}");
                                        decimal taxAmount = summ * 0.14m;
                                        decimal totalAmount = summ + taxAmount;
                                        if (summ == 0)
                                        { Console.WriteLine("Cannot create invoice: No services found for this maintenance record."); }
                                        else if (summ > 0)
                                        {
                                            string query3 = "insert into Invoices(Maint_Rec_ID,InvoiceDate,Subtotal, TaxAmount,TotalAmount) " +
                                            "values(@Maint_Rec_ID,@InvoiceDate,@Subtotal,@TaxAmount,@TotalAmount)";
                                            SqlCommand command3 = new SqlCommand(query3, connection);
                                            command3.Parameters.AddWithValue("@Maint_Rec_ID", MRChoice);
                                            command3.Parameters.AddWithValue("@InvoiceDate", DateTime.Now);
                                            command3.Parameters.AddWithValue("@Subtotal", summ);
                                            command3.Parameters.AddWithValue("@TaxAmount", taxAmount);
                                            command3.Parameters.AddWithValue("@TotalAmount", totalAmount);
                                            try
                                            {
                                                int rowsAffected = command3.ExecuteNonQuery();
                                                Console.WriteLine($"{rowsAffected} row(s) affected.");
                                                Console.WriteLine("invoice created successfully.");
                                            }
                                            catch (Exception ex)
                                            {
                                                Console.WriteLine($"Error occurred while creating invoice: {ex.Message}");
                                                Console.WriteLine("Invoice not created.");
                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine("Invalid subtotal. Invoice not created.");
                                        }
                                    }

                                }
                                break;
                            case 2:
                                {
                                    string query = "select Invoice_ID,I.Maint_Rec_ID,FullName,Model,InvoiceDate,Subtotal,TaxAmount,TotalAmount " +
                                        "from Invoices I join MaintenanceRecords MR on I.Maint_Rec_ID = MR.Maint_Rec_ID join " +
                                        "Cars CA on MR.Car_ID = CA.Car_ID join Customers CU on CA.Customer_ID = CU.Customer_ID";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    using (reader)
                                    {
                                        while (reader.Read())
                                        {
                                            Console.WriteLine($"Invoice ID: {reader["Invoice_ID"]}, Maintenance Record ID: {reader["Maint_Rec_ID"]}, Customer: {reader["FullName"]}, " +
                                                $"Car Model: {reader["Model"]}, Invoice Date: {reader["InvoiceDate"]}, Subtotal: {reader["Subtotal"]}," +
                                                $" Tax Amount: {reader["TaxAmount"]}, Total Amount: {reader["TotalAmount"]}");
                                        }
                                    }
                                }
                                break;
                            case 3:
                                {
                                    backtoMainMenu = true;
                                    Console.WriteLine("returning to Main Menu!");
                                }
                                break;
                            default:
                                Console.WriteLine("Invalid choice.\n");
                                break;
                        }
                    }
                }
                break;
            // payments menu
            case 8:
                {
                    string Ptext = "Payments Menu \n";
                    int PleftPadding = (Console.WindowWidth + Ptext.Length) / 2;
                    Console.WriteLine(Ptext.PadLeft(PleftPadding));
                    bool backtoMainMenu = false;
                    while (!backtoMainMenu)
                    {
                        Console.WriteLine("1-Add payment\r\n2-View payments\r\n3-Main Menu");
                        int Pchoice;
                        while (!int.TryParse(Console.ReadLine(), out Pchoice))
                        {
                            Console.WriteLine("Invalid input. Please enter a valid choice.");
                        }
                        switch (Pchoice)
                        {
                            case 1:
                                {
                                    string query = "select I.Invoice_ID, FullName,InvoiceDate,I.TotalAmount,ISNULL(SUM(P.AmountPaid), 0) AS TotalPaid, " +
                                        "I.TotalAmount-ISNULL(SUM(P.AmountPaid), 0) as remainingAmount " +
                                        "from Invoices I join MaintenanceRecords MR on I.Maint_Rec_ID = MR.Maint_Rec_ID join " +
                                        "Cars CA on MR.Car_ID = CA.Car_ID join Customers CU on CA.Customer_ID = CU.Customer_ID " +
                                        "left join Payments P on I.Invoice_ID = P.Invoice_ID " +
                                        "group by I.Invoice_ID, FullName,InvoiceDate,I.TotalAmount " +
                                        "having ISNULL(SUM(P.AmountPaid), 0) < I.TotalAmount";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    bool noInvoicesFound = false;
                                    using (reader)
                                    {
                                        if (!reader.HasRows)
                                        {
                                            Console.WriteLine("No invoices found that require payment.");
                                            noInvoicesFound = true;
                                        }
                                        else
                                        {
                                            while (reader.Read())
                                            {
                                                Console.WriteLine($"Invoice ID: {reader["Invoice_ID"]}, Customer: {reader["FullName"]}," +
                                                    $" Date: {reader["InvoiceDate"]}, Total: {reader["TotalAmount"]}, Paid: {reader["TotalPaid"]}," +
                                                    $" Remaining: {reader["remainingAmount"]}\n");
                                            }
                                        }
                                    }
                                    if (!noInvoicesFound)
                                    {
                                        Console.WriteLine("Which invoice would you like to add a payment to? (Enter Invoice ID)");
                                        int invoiceId;
                                        while (!int.TryParse(Console.ReadLine(), out invoiceId))
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid Invoice ID.");
                                        }

                                        string query2 = "select I.TotalAmount-ISNULL(SUM(P.AmountPaid), 0) as remainingAmount " +
                                            "from Invoices I left join Payments P on I.Invoice_ID = P.Invoice_ID " +
                                            "where I.Invoice_ID = @InvoiceId " +
                                            "group by  I.TotalAmount";
                                        SqlCommand command2 = new SqlCommand(query2, connection);
                                        command2.Parameters.AddWithValue("@InvoiceId", invoiceId);
                                        SqlDataReader reader2 = command2.ExecuteReader();
                                        bool invoiceFound = false;
                                        decimal remainingAmount = 0m;
                                        using (reader2)
                                        {
                                            while (reader2.Read())
                                            {
                                                invoiceFound = true;
                                                Console.WriteLine($"Remaining Amount: {reader2["remainingAmount"]}");
                                                remainingAmount = Convert.ToDecimal(reader2["remainingAmount"]);
                                            }
                                        }
                                        if (!invoiceFound)
                                        {
                                            Console.WriteLine("Invoice not found.");
                                            break;
                                        }
                                        if (remainingAmount == 0)
                                        {
                                            Console.WriteLine("This invoice is already fully paid.");
                                            break;
                                        }
                                        Console.WriteLine("HOW MUCH WOULD YOU LIKE TO PAY?");
                                        decimal paymentAmount;
                                        while (!decimal.TryParse(Console.ReadLine(), out paymentAmount) || paymentAmount <= 0 ||
                                            paymentAmount > remainingAmount)
                                        {
                                            Console.WriteLine("Invalid input. Please enter a valid payment amount.");
                                        }
                                        Console.WriteLine("Cash or Visa?");
                                        string paymentMethod;
                                        while (string.IsNullOrWhiteSpace(paymentMethod = Console.ReadLine()) ||
                                            !paymentMethod.Equals("Cash", StringComparison.OrdinalIgnoreCase) &&
                                            !paymentMethod.Equals("Visa", StringComparison.OrdinalIgnoreCase))
                                        {
                                            Console.WriteLine("Invalid input. Please enter 'Cash' or 'Visa'.");
                                        }
                                        string quiry3 = "insert into Payments(Invoice_ID,PaymentDate,AmountPaid,PaymentMethod) " +
                                                "values (@Invoice_ID,@PaymentDate,@AmountPaid,@PaymentMethod)";
                                        SqlCommand command3 = new SqlCommand(quiry3, connection);
                                        command3.Parameters.AddWithValue("@Invoice_ID", invoiceId);
                                        command3.Parameters.AddWithValue("@PaymentDate", DateTime.Now);
                                        command3.Parameters.AddWithValue("@AmountPaid", paymentAmount);
                                        command3.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                                        try
                                        {
                                            int rowsAffected = command3.ExecuteNonQuery();
                                            Console.WriteLine($"{rowsAffected} row(s) affected.");
                                            Console.WriteLine("Payment Added successfully.");
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine($"Error occurred while adding payment: {ex.Message}");
                                            Console.WriteLine("Payment not added.");
                                        }
                                    }

                                }
                                break;
                            case 2:
                                {
                                    string query = "select Payment_ID,p.Invoice_ID,FullName,PaymentDate,AmountPaid,PaymentMethod " +
                                        "from Payments P join Invoices I on P.Invoice_ID = I.Invoice_ID join " +
                                        "MaintenanceRecords MR on I.Maint_Rec_ID = MR.Maint_Rec_ID join Cars CA " +
                                        "on MR.Car_ID = CA.Car_ID join Customers CU on CA.Customer_ID = CU.Customer_ID";
                                    SqlCommand command = new SqlCommand(query, connection);
                                    SqlDataReader reader = command.ExecuteReader();
                                    using (reader)
                                    {
                                        while (reader.Read())
                                        {
                                            Console.WriteLine($"Payment ID: {reader["Payment_ID"]}, Invoice ID: {reader["Invoice_ID"]}," +
                                                $" Customer: {reader["FullName"]}, Payment Date: {reader["PaymentDate"]}, " +
                                                $"Amount Paid: {reader["AmountPaid"]}, Payment Method: {reader["PaymentMethod"]}");
                                        }
                                    }
                                }
                                break;
                            case 3:
                                {
                                    backtoMainMenu = true;
                                    Console.WriteLine("returning to Main Menu!");
                                }
                                break;
                            default:
                                Console.WriteLine("Invalid choice.\n");
                                break;
                        }
                    }
                }
                break;
            //exit
            case 9:
                {
                    string Etext = "Goodbye!" + Environment.NewLine;
                    int EleftPadding = (Console.WindowWidth + Etext.Length) / 2;
                    Console.WriteLine(Etext.PadLeft(EleftPadding));
                    return;
                }
            default:
                Console.WriteLine("Invalid choice.\n");
                break;


        }
    }

}