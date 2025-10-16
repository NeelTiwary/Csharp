using System;
using System.Collections;

namespace StarProtectVehicleSystem
{
    // Simple structure to hold Vehicle information
    struct Vehicle
    {
        public int PolicyNo;
        public string VehicleNo;
        public string VehicleType;
        public string CustomerName;
        public int EngineNo;
        public int ChasisNo;
        public string PhoneNo;
        public string PolicyType;
        public double PremiumAmt;
        public DateTime FromDate;
        public DateTime ToDate;
        public int UnderwriterId;
        
        public Vehicle(int policyNo, string vehicleNo, string vehicleType, string customerName, 
                      int engineNo, int chasisNo, string phoneNo, string policyType, 
                      double premiumAmt, DateTime fromDate, DateTime toDate, int underwriterId)
        {
            PolicyNo = policyNo;
            VehicleNo = vehicleNo;
            VehicleType = vehicleType;
            CustomerName = customerName;
            EngineNo = engineNo;
            ChasisNo = chasisNo;
            PhoneNo = phoneNo;
            PolicyType = policyType;
            PremiumAmt = premiumAmt;
            FromDate = fromDate;
            ToDate = toDate;
            UnderwriterId = underwriterId;
        }
    }
    
    class VehicleManager
    {
        // Using ArrayList to store Vehicle objects as requested
        public static ArrayList vehicles = new ArrayList();
        private static int nextPolicyNo = 1; // For auto-incrementing policy numbers
        
        // Static constructor to initialize with sample data
        static VehicleManager()
        {
            // Adding sample vehicle data for testing
            DateTime startDate = DateTime.Now.AddDays(-30);
            
            // Vehicles for UnderWriter 1 (John Smith)
            vehicles.Add(new Vehicle(nextPolicyNo++, "TN01AB1234", "4-wheeler", "Alice Johnson", 123456, 789012, "9876543210", "Full Insurance", 6500, startDate, startDate.AddDays(365), 1));
            vehicles.Add(new Vehicle(nextPolicyNo++, "TN02CD5678", "2-wheeler", "Bob Wilson", 234567, 890123, "8765432109", "Third Party", 2500, startDate.AddDays(-10), startDate.AddDays(355), 1));
            
            // Vehicles for UnderWriter 2 (Jane Doe)
            vehicles.Add(new Vehicle(nextPolicyNo++, "TN03EF9012", "4-wheeler", "Charlie Brown", 345678, 901234, "7654321098", "Full Insurance", 6500, startDate.AddDays(-5), startDate.AddDays(360), 2));
            vehicles.Add(new Vehicle(nextPolicyNo++, "TN04GH3456", "2-wheeler", "Diana Prince", 456789, 123456, "6543210987", "Full Insurance", 2500, startDate.AddDays(-20), startDate.AddDays(345), 2));
        }
        
        // Method to register a new vehicle insurance
        public static Vehicle RegisterVehicle(string vehicleNo, string vehicleType, string customerName,
                                            int engineNo, int chasisNo, string phoneNo, string policyType,
                                            DateTime fromDate, int underwriterId)
        {
            // Validate phone number (should be 10 digits)
            if (phoneNo.Length != 10 || !IsNumeric(phoneNo))
            {
                throw new ArgumentException("Phone number must be 10 digits");
            }
            
            // Set premium amount based on vehicle type
            double premiumAmt = vehicleType.ToLower() == "2-wheeler" ? 2500 : 6500;
            
            // Calculate ToDate as FromDate + 365 days
            DateTime toDate = fromDate.AddDays(365);
            
            // Create new vehicle with auto-incremented policy number
            Vehicle newVehicle = new Vehicle(nextPolicyNo++, vehicleNo, vehicleType, customerName,
                                           engineNo, chasisNo, phoneNo, policyType, 
                                           premiumAmt, fromDate, toDate, underwriterId);
            
            // Add to vehicles list
            vehicles.Add(newVehicle);
            
            return newVehicle;
        }
        
        // Method to get all vehicles for a specific underwriter
        public static ArrayList GetVehiclesByUnderwriterId(int underwriterId)
        {
            ArrayList result = new ArrayList();
            
            foreach (Vehicle vehicle in vehicles)
            {
                if (vehicle.UnderwriterId == underwriterId)
                {
                    result.Add(vehicle);
                }
            }
            
            return result;
        }
        
        // Method to get a vehicle by policy number
        public static Vehicle GetVehicleByPolicyNo(int policyNo)
        {
            foreach (Vehicle vehicle in vehicles)
            {
                if (vehicle.PolicyNo == policyNo)
                {
                    return vehicle;
                }
            }
            
            // Return empty vehicle if not found
            return new Vehicle();
        }
        
        // Method to update a vehicle's policy type (US011)
        public static bool ChangePolicyType(int policyNo, string newPolicyType, int underwriterId)
        {
            for (int i = 0; i < vehicles.Count; i++)
            {
                Vehicle vehicle = (Vehicle)vehicles[i];
                if (vehicle.PolicyNo == policyNo)
                {
                    // Check if the policy belongs to the underwriter
                    if (vehicle.UnderwriterId != underwriterId)
                    {
                        throw new ArgumentException("You don't have permission to change this policy.");
                    }
                    
                    vehicle.PolicyType = newPolicyType;
                    vehicles[i] = vehicle;
                    return true;
                }
            }
            
            return false; // Vehicle not found
        }
        
        // Enhanced method to renew a vehicle policy (US010)
        public static Vehicle RenewPolicy(int policyNo, double newPremiumAmt, int underwriterId)
        {
            // Find the existing vehicle policy
            Vehicle existingVehicle = GetVehicleByPolicyNo(policyNo);
            
            if (existingVehicle.PolicyNo == 0) // Empty vehicle means not found
            {
                throw new ArgumentException("No such policy exists with the given policy number.");
            }
            
            // Check if the policy belongs to the underwriter
            if (existingVehicle.UnderwriterId != underwriterId)
            {
                throw new ArgumentException("You don't have permission to renew this policy.");
            }
            
            DateTime newFromDate;
            DateTime currentDate = DateTime.Now.Date;
            
            // Determine the new from date based on policy expiration
            if (currentDate > existingVehicle.ToDate) // Policy has expired
            {
                // From date should be current system date
                newFromDate = currentDate;
            }
            else // Policy is still valid
            {
                // From date should be previous to date + 1 day
                newFromDate = existingVehicle.ToDate.AddDays(1);
            }
            
            // Calculate ToDate as FromDate + 365 days
            DateTime newToDate = newFromDate.AddDays(365);
            
            // Create new vehicle policy with updated information
            Vehicle renewedVehicle = new Vehicle(
                nextPolicyNo++, // New auto-incremented policy number
                existingVehicle.VehicleNo,
                existingVehicle.VehicleType,
                existingVehicle.CustomerName,
                existingVehicle.EngineNo,
                existingVehicle.ChasisNo,
                existingVehicle.PhoneNo,
                existingVehicle.PolicyType,
                newPremiumAmt, // Updated premium amount
                newFromDate,   // Updated from date
                newToDate,     // Updated to date
                underwriterId  // Same underwriter ID
            );
            
            // Add the renewed policy to vehicles list
            vehicles.Add(renewedVehicle);
            
            return renewedVehicle;
        }
        
        // Helper method to check if a string contains only numeric characters
        private static bool IsNumeric(string str)
        {
            foreach (char c in str)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }
        
        // Method to display all vehicles for an underwriter
        public static void DisplayVehicles(ArrayList vehiclesList)
        {
            if (vehiclesList.Count == 0)
            {
                Console.WriteLine("No vehicles found.");
            }
            else
            {
                Console.WriteLine($"{"Policy No",-10} {"Vehicle No",-15} {"Type",-12} {"Customer Name",-20} {"Policy Type",-15} {"Premium",-10} {"From Date",-12} {"To Date",-12}");
                Console.WriteLine(new string('-', 120));
                
                foreach (Vehicle vehicle in vehiclesList)
                {
                    Console.WriteLine($"{vehicle.PolicyNo,-10} {vehicle.VehicleNo,-15} {vehicle.VehicleType,-12} {vehicle.CustomerName,-20} {vehicle.PolicyType,-15} {vehicle.PremiumAmt,-10} {vehicle.FromDate.ToString("yyyy-MM-dd"),-12} {vehicle.ToDate.ToString("yyyy-MM-dd"),-12}");
                }
            }
        }
        
        // Method to display a single vehicle's details
        public static void DisplayVehicleDetails(Vehicle vehicle)
        {
            Console.WriteLine("\n--- Vehicle Policy Details ---");
            Console.WriteLine($"Policy No: {vehicle.PolicyNo}");
            Console.WriteLine($"Vehicle No: {vehicle.VehicleNo}");
            Console.WriteLine($"Vehicle Type: {vehicle.VehicleType}");
            Console.WriteLine($"Customer Name: {vehicle.CustomerName}");
            Console.WriteLine($"Engine No: {vehicle.EngineNo}");
            Console.WriteLine($"Chasis No: {vehicle.ChasisNo}");
            Console.WriteLine($"Phone No: {vehicle.PhoneNo}");
            Console.WriteLine($"Policy Type: {vehicle.PolicyType}");
            Console.WriteLine($"Premium Amount: {vehicle.PremiumAmt}");
            Console.WriteLine($"From Date: {vehicle.FromDate.ToString("yyyy-MM-dd")}");
            Console.WriteLine($"To Date: {vehicle.ToDate.ToString("yyyy-MM-dd")}");
            Console.WriteLine($"Underwriter ID: {vehicle.UnderwriterId}");
        }
    }
}