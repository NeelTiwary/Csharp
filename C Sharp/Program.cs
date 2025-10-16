using System;
using System.Collections;

namespace StarProtectVehicleSystem
{
    // Simple structure to hold UnderWriter information
    // Following the minimal class design principle
    struct UnderWriter
    {
        public int Id;
        public string Name;
        public DateTime DOB;
        public DateTime JoiningDate;
        public string Password;
        
        public UnderWriter(int id, string name, DateTime dob, DateTime joiningDate, string password)
        {
            Id = id;
            Name = name;
            DOB = dob;
            JoiningDate = joiningDate;
            Password = password;
        }
    }
    
    class Program
    {
        // Using ArrayList to store UnderWriter objects as requested
        private static ArrayList underWriters = new ArrayList();
        // Note: Vehicles are now managed in VehicleManager class

        static void Main(string[] args)
        {
            // Initialize with some sample UnderWriter data for testing
            underWriters.Add(new UnderWriter(1, "John Smith", new DateTime(1985, 5, 15), DateTime.Now, "password123"));
            underWriters.Add(new UnderWriter(2, "Jane Doe", new DateTime(1990, 8, 22), DateTime.Now, "securepass456"));

            Console.WriteLine("Welcome to Star Protect Vehicle System");
            Console.WriteLine("====================================");

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\nPlease select your role:");
                Console.WriteLine("1. Admin Login");
                Console.WriteLine("2. UnderWriter Login");
                Console.WriteLine("3. Exit");
                Console.Write("Enter your choice (1-3): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        HandleAdminLogin();
                        break;
                    case "2":
                        HandleUnderWriterLogin();
                        break;
                    case "3":
                        exit = true;
                        Console.WriteLine("Thank you for using Star Protect Vehicle System!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");
                        break;
                }
            }
        }

        static void HandleAdminLogin()
        {
            Console.WriteLine("\n--- Admin Login ---");
            Console.Write("User ID: ");
            string userId = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();

            // Admin has default credentials: userId = "admin", password = "admin123"
            if (userId == "admin" && password == "admin123")
            {
                Console.WriteLine("Login successful! Welcome Admin.");
                // Show Admin dashboard with menu options
                ShowAdminDashboard();
            }
            else
            {
                Console.WriteLine("Invalid credentials. Please try again.");
            }
        }

        static void HandleUnderWriterLogin()
        {
            Console.WriteLine("\n--- UnderWriter Login ---");
            Console.Write("User ID: ");
            string userId = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();

            bool loginSuccess = false;
            int underWriterId = -1;

            // Check credentials against stored UnderWriter data
            foreach (UnderWriter uw in underWriters)
            {
                if (uw.Name == userId && uw.Password == password)
                {
                    loginSuccess = true;
                    underWriterId = uw.Id;
                    break;
                }
            }

            if (loginSuccess)
            {
                Console.WriteLine("Login successful! Welcome UnderWriter.");
                // Show UnderWriter dashboard
                ShowUnderWriterDashboard(underWriterId);
            }
            else
            {
                Console.WriteLine("Invalid Credential, please try again");
            }
        }
        
        static void ShowAdminDashboard()
        {
            bool logout = false;
            while (!logout)
            {
                Console.WriteLine("\n--- Admin Dashboard ---");
                Console.WriteLine("1. UnderWriter Registration");
                Console.WriteLine("2. Search Underwriter by Id");
                Console.WriteLine("3. Update UnderWriter password");
                Console.WriteLine("4. Delete UnderWriter by Id");
                Console.WriteLine("5. View All UnderWriter");
                Console.WriteLine("6. View All Vehicle specific to underWriter Id");
                Console.WriteLine("7. Logout");
                Console.Write("Enter your choice (1-7): ");
                
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        // Will be implemented with US002
                        Console.WriteLine("UnderWriter Registration feature - To be implemented");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    case "2":
                        SearchUnderWriterById();
                        break;
                    case "3":
                        UpdateUnderWriterPassword();
                        break;
                    case "4":
                        DeleteUnderWriterById();
                        break;
                    case "5":
                        ViewAllUnderWriters();
                        break;
                    case "6":
                        ViewAllVehiclesForUnderWriterDetails();
                        break;
                    case "7":
                        logout = true;
                        Console.WriteLine("Logging out...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please enter a number between 1 and 7.");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }
        
        static void SearchUnderWriterById()
        {
            Console.WriteLine("\n--- Search UnderWriter by Id ---");
            Console.Write("Enter UnderWriter Id: ");
            
            if (int.TryParse(Console.ReadLine(), out int searchId))
            {
                UnderWriter foundUnderWriter = new UnderWriter(); // Default initialization
                bool found = false;
                
                // Search for the underwriter with the given ID
                foreach (UnderWriter uw in underWriters)
                {
                    if (uw.Id == searchId)
                    {
                        foundUnderWriter = uw;
                        found = true;
                        break;
                    }
                }
                
                if (found)
                {
                    Console.WriteLine("\nUnderWriter Details:");
                    Console.WriteLine($"ID: {foundUnderWriter.Id}");
                    Console.WriteLine($"Name: {foundUnderWriter.Name}");
                    Console.WriteLine($"DOB: {foundUnderWriter.DOB.ToString("yyyy-MM-dd")}");
                    Console.WriteLine($"Joining Date: {foundUnderWriter.JoiningDate.ToString("yyyy-MM-dd")}");
                    // Note: We don't display the password for security reasons
                }
                else
                {
                    Console.WriteLine("No Such UnderWriter Exist with the Given Id.");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID format. Please enter a valid integer.");
            }
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        
        static void ViewAllUnderWriters()
        {
            Console.WriteLine("\n--- All UnderWriters ---");
            
            if (underWriters.Count == 0)
            {
                Console.WriteLine("No underwriters found in the system.");
            }
            else
            {
                Console.WriteLine($"{"ID",-5} {"Name",-20} {"DOB",-12} {"Joining Date",-12}");
                Console.WriteLine(new string('-', 55));
                
                foreach (UnderWriter uw in underWriters)
                {
                    Console.WriteLine($"{uw.Id,-5} {uw.Name,-20} {uw.DOB.ToString("yyyy-MM-dd"),-12} {uw.JoiningDate.ToString("yyyy-MM-dd"),-12}");
                }
            }
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        
        // Implementation for US005 - Update UnderWriter Password
        static void UpdateUnderWriterPassword()
        {
            Console.WriteLine("\n--- Update UnderWriter Password ---");
            Console.Write("Enter UnderWriter Id: ");
            
            if (int.TryParse(Console.ReadLine(), out int updateId))
            {
                int underWriterIndex = -1;
                
                // Find the underwriter with the given ID
                for (int i = 0; i < underWriters.Count; i++)
                {
                    UnderWriter uw = (UnderWriter)underWriters[i];
                    if (uw.Id == updateId)
                    {
                        underWriterIndex = i;
                        break;
                    }
                }
                
                if (underWriterIndex != -1)
                {
                    Console.Write("Enter the updated password: ");
                    string newPassword = Console.ReadLine();
                    
                    // Validate password - should contain both alphabets and numeric values
                    if (IsValidPassword(newPassword))
                    {
                        // Update the password
                        UnderWriter uw = (UnderWriter)underWriters[underWriterIndex];
                        uw.Password = newPassword;
                        underWriters[underWriterIndex] = uw; // Update the ArrayList
                        
                        Console.WriteLine($"Password updated for Id: {updateId}");
                    }
                    else
                    {
                        Console.WriteLine("Password criteria doesn't match, please enter a combination of alphabets and numeric values");
                    }
                }
                else
                {
                    Console.WriteLine("No Such UnderWriter Exist with the Given Id.");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID format. Please enter a valid integer.");
            }
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        
        // Implementation for US006 - Delete UnderWriter
        static void DeleteUnderWriterById()
        {
            Console.WriteLine("\n--- Delete UnderWriter ---");
            Console.Write("Enter UnderWriter Id: ");
            
            if (int.TryParse(Console.ReadLine(), out int deleteId))
            {
                int underWriterIndex = -1;
                
                // Find the underwriter with the given ID
                for (int i = 0; i < underWriters.Count; i++)
                {
                    UnderWriter uw = (UnderWriter)underWriters[i];
                    if (uw.Id == deleteId)
                    {
                        underWriterIndex = i;
                        break;
                    }
                }
                
                if (underWriterIndex != -1)
                {
                    // Remove the underwriter
                    underWriters.RemoveAt(underWriterIndex);
                    Console.WriteLine($"UnderWriter with Id: {deleteId} is deleted");
                }
                else
                {
                    Console.WriteLine("No Such UnderWriter Exist with the Given Id.");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID format. Please enter a valid integer.");
            }
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        
        // Implementation for US013 - View all vehicles and underwriter details for a specific underwriter
        static void ViewAllVehiclesForUnderWriterDetails()
        {
            Console.WriteLine("\n--- View All Vehicles for UnderWriter Details ---");
            Console.Write("Enter UnderWriter Id: ");
            
            if (int.TryParse(Console.ReadLine(), out int underWriterId))
            {
                // Check if underwriter exists
                UnderWriter foundUnderWriter = new UnderWriter(); // Default initialization
                bool underWriterExists = false;
                
                foreach (UnderWriter uw in underWriters)
                {
                    if (uw.Id == underWriterId)
                    {
                        foundUnderWriter = uw;
                        underWriterExists = true;
                        break;
                    }
                }
                
                if (!underWriterExists)
                {
                    Console.WriteLine("Invalid UnderWriter Id");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    return;
                }
                
                // Get vehicles for this underwriter
                ArrayList vehicles = VehicleManager.GetVehiclesByUnderwriterId(underWriterId);
                
                if (vehicles.Count == 0)
                {
                    Console.WriteLine("No Vehicle is insured by the UnderWriter");
                }
                else
                {
                    Console.WriteLine($"\n--- Vehicles insured by UnderWriter ID: {underWriterId} ---");
                    Console.WriteLine($"{"UnderWriter ID",-15} {"UnderWriter Name",-20} {"Joining Date",-15} {"Vehicle Number",-15} {"Premium Amount",-15} {"From Date",-12} {"To Date",-12}");
                    Console.WriteLine(new string('-', 110));
                    
                    foreach (Vehicle vehicle in vehicles)
                    {
                        Console.WriteLine($"{underWriterId,-15} {foundUnderWriter.Name,-20} {foundUnderWriter.JoiningDate.ToString("yyyy-MM-dd"),-15} {vehicle.VehicleNo,-15} {vehicle.PremiumAmt,-15} {vehicle.FromDate.ToString("yyyy-MM-dd"),-12} {vehicle.ToDate.ToString("yyyy-MM-dd"),-12}");
                    }
                    
                    Console.WriteLine($"\nTotal Vehicle Registered: {vehicles.Count}");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID format. Please enter a valid integer.");
            }
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        
        // Helper method to validate password (should contain both alphabets and numeric values)
        static bool IsValidPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return false;
                
            bool hasLetter = false;
            bool hasDigit = false;
            
            foreach (char c in password)
            {
                if (char.IsLetter(c))
                    hasLetter = true;
                if (char.IsDigit(c))
                    hasDigit = true;
            }
            
            return hasLetter && hasDigit;
        }
        
        // Implementation for UnderWriter dashboard (US009)
        static void ShowUnderWriterDashboard(int underWriterId)
        {
            bool logout = false;
            while (!logout)
            {
                Console.WriteLine($"\n--- UnderWriter Dashboard (ID: {underWriterId}) ---");
                Console.WriteLine("1. View My Profile");
                Console.WriteLine("2. Create a new Vehicle Insurance");
                Console.WriteLine("3. Renewal of a Policy");
                Console.WriteLine("4. Changing of a policy");
                Console.WriteLine("5. View Policy");
                Console.WriteLine("6. View Policy by Policy ID");
                Console.WriteLine("7. Logout");
                Console.Write("Enter your choice (1-7): ");
                
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        // Show underwriter's own profile
                        ShowUnderWriterProfile(underWriterId);
                        break;
                    case "2":
                        CreateNewVehicleInsurance(underWriterId);
                        break;
                    case "3":
                        RenewPolicy(underWriterId);
                        break;
                    case "4":
                        ChangePolicy(underWriterId);
                        break;
                    case "5":
                        ViewPolicies(underWriterId);
                        break;
                    case "6":
                        ViewPolicyByPolicyId(underWriterId);
                        break;
                    case "7":
                        logout = true;
                        Console.WriteLine("Logging out...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please enter a number between 1 and 7.");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }
        
        static void ShowUnderWriterProfile(int underWriterId)
        {
            // Find and display the underwriter's profile
            foreach (UnderWriter uw in underWriters)
            {
                if (uw.Id == underWriterId)
                {
                    Console.WriteLine("\n--- My Profile ---");
                    Console.WriteLine($"ID: {uw.Id}");
                    Console.WriteLine($"Name: {uw.Name}");
                    Console.WriteLine($"DOB: {uw.DOB.ToString("yyyy-MM-dd")}");
                    Console.WriteLine($"Joining Date: {uw.JoiningDate.ToString("yyyy-MM-dd")}");
                    // Note: We don't display the password for security reasons
                    break;
                }
            }
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        
        // Implementation for US008 - Create a new Vehicle Insurance
        static void CreateNewVehicleInsurance(int underWriterId)
        {
            Console.WriteLine("\n--- Create New Vehicle Insurance ---");
            
            try
            {
                Console.Write("Vehicle No: ");
                string vehicleNo = Console.ReadLine();
                
                Console.Write("Vehicle Type (2-wheeler/4-wheeler): ");
                string vehicleType = Console.ReadLine();
                
                // Validate vehicle type
                if (vehicleType != "2-wheeler" && vehicleType != "4-wheeler")
                {
                    Console.WriteLine("Invalid vehicle type. Please enter '2-wheeler' or '4-wheeler'.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    return;
                }
                
                Console.Write("Customer Name: ");
                string customerName = Console.ReadLine();
                
                Console.Write("Engine No: ");
                if (!int.TryParse(Console.ReadLine(), out int engineNo))
                {
                    Console.WriteLine("Invalid Engine No. Please enter a valid integer.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    return;
                }
                
                Console.Write("Chasis No: ");
                if (!int.TryParse(Console.ReadLine(), out int chasisNo))
                {
                    Console.WriteLine("Invalid Chasis No. Please enter a valid integer.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    return;
                }
                
                Console.Write("Phone No (10 digits): ");
                string phoneNo = Console.ReadLine();
                
                Console.Write("Policy Type (Full Insurance/Third Party): ");
                string policyType = Console.ReadLine();
                
                // Validate policy type
                if (policyType != "Full Insurance" && policyType != "Third Party")
                {
                    Console.WriteLine("Invalid policy type. Please enter 'Full Insurance' or 'Third Party'.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    return;
                }
                
                Console.Write("From Date (yyyy-mm-dd): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime fromDate))
                {
                    Console.WriteLine("Invalid date format. Please enter date in yyyy-mm-dd format.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    return;
                }
                
                // Register the vehicle
                Vehicle newVehicle = VehicleManager.RegisterVehicle(vehicleNo, vehicleType, customerName,
                                                                  engineNo, chasisNo, phoneNo, policyType,
                                                                  fromDate, underWriterId);
                
                Console.WriteLine($"Vehicle insurance created successfully with Policy No: {newVehicle.PolicyNo}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating vehicle insurance: {ex.Message}");
            }
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        
        // Implementation for US010 - Enhanced Renewal of a Policy
        static void RenewPolicy(int underWriterId)
        {
            Console.WriteLine("\n--- Renew Policy ---");
            
            Console.Write("Enter Policy No: ");
            if (!int.TryParse(Console.ReadLine(), out int policyNo))
            {
                Console.WriteLine("Invalid Policy No. Please enter a valid integer.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }
            
            // Check if policy exists and belongs to this underwriter
            Vehicle vehicle = VehicleManager.GetVehicleByPolicyNo(policyNo);
            if (vehicle.PolicyNo == 0) // Empty vehicle means not found
            {
                Console.WriteLine("No such policy exists with the given policy number.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }
            
            if (vehicle.UnderwriterId != underWriterId)
            {
                Console.WriteLine("You don't have permission to renew this policy.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }
            
            // Display the vehicle details
            VehicleManager.DisplayVehicleDetails(vehicle);
            
            // Ask for confirmation
            Console.WriteLine("\nPress 'R' to confirm the renewal or any other key to cancel: ");
            string confirmation = Console.ReadLine();
            
            if (confirmation.ToUpper() != "R")
            {
                Console.WriteLine("Renewal cancelled.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }
            
            // Ask for new premium amount
            Console.Write("Enter the updated premium amount: ");
            if (!double.TryParse(Console.ReadLine(), out double newPremiumAmt))
            {
                Console.WriteLine("Invalid premium amount. Please enter a valid number.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }
            
            try
            {
                // Renew the policy with the new premium amount
                Vehicle renewedVehicle = VehicleManager.RenewPolicy(policyNo, newPremiumAmt, underWriterId);
                
                Console.WriteLine($"\nPolicy renewed successfully!");
                Console.WriteLine($"New Policy No: {renewedVehicle.PolicyNo}");
                Console.WriteLine($"New From Date: {renewedVehicle.FromDate.ToString("yyyy-MM-dd")}");
                Console.WriteLine($"New To Date: {renewedVehicle.ToDate.ToString("yyyy-MM-dd")}");
                Console.WriteLine($"New Premium Amount: {renewedVehicle.PremiumAmt}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error renewing policy: {ex.Message}");
            }
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        
        // Implementation for US011 - Enhanced Changing of a policy
        static void ChangePolicy(int underWriterId)
        {
            Console.WriteLine("\n--- Change Policy Type ---");
            
            Console.Write("Enter Policy No: ");
            if (!int.TryParse(Console.ReadLine(), out int policyNo))
            {
                Console.WriteLine("Invalid Policy No. Please enter a valid integer.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }
            
            // Check if policy exists and belongs to this underwriter
            Vehicle vehicle = VehicleManager.GetVehicleByPolicyNo(policyNo);
            if (vehicle.PolicyNo == 0) // Empty vehicle means not found
            {
                Console.WriteLine("No such policy exists with the given policy number.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }
            
            if (vehicle.UnderwriterId != underWriterId)
            {
                Console.WriteLine("You don't have permission to change this policy.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }
            
            // Check current policy type
            if (vehicle.PolicyType == "Third Party")
            {
                Console.WriteLine("There's no provision to update the policy type from Third party to full Insurance");
            }
            else if (vehicle.PolicyType == "Full Insurance")
            {
                Console.WriteLine("Press U to update the insurance type from full insurance to third party");
                string confirmation = Console.ReadLine();
                
                if (confirmation.ToUpper() == "U")
                {
                    try
                    {
                        // Change the policy type
                        if (VehicleManager.ChangePolicyType(policyNo, "Third Party", underWriterId))
                        {
                            Console.WriteLine("Policy type updated successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Failed to update policy type.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating policy type: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid choice");
                }
            }
            else
            {
                Console.WriteLine("Invalid policy type.");
            }
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        
        // Implementation for US012 - View Policy by Policy ID
        static void ViewPolicyByPolicyId(int underWriterId)
        {
            Console.WriteLine("\n--- View Policy by Policy ID ---");
            
            Console.Write("Enter Policy No: ");
            if (!int.TryParse(Console.ReadLine(), out int policyNo))
            {
                Console.WriteLine("Invalid Policy No. Please enter a valid integer.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }
            
            // Check if policy exists
            Vehicle vehicle = VehicleManager.GetVehicleByPolicyNo(policyNo);
            if (vehicle.PolicyNo == 0) // Empty vehicle means not found
            {
                Console.WriteLine("No such policy exists, please try again");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }
            
            // Check if policy belongs to this underwriter
            if (vehicle.UnderwriterId != underWriterId)
            {
                Console.WriteLine("You don't have permission to view this policy.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }
            
            // Display the vehicle details
            VehicleManager.DisplayVehicleDetails(vehicle);
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        
        // Implementation for US012 - View All Policies (existing method)
        static void ViewPolicies(int underWriterId)
        {
            Console.WriteLine("\n--- View Policies ---");
            
            ArrayList vehicles = VehicleManager.GetVehiclesByUnderwriterId(underWriterId);
            VehicleManager.DisplayVehicles(vehicles);
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}