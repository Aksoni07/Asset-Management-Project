using AssetManagement.Core.Entities;
using AssetManagement.DataAccess;

namespace AssetManagement.UI.Data
{
    public static class DataSeeder
    {
        public static void Seed(IApplicationBuilder app) // app: holds the "keys" to all the services we configured in Program.cs
        {
            using (var serviceScope = app.ApplicationServices.CreateScope()) //  isolated workspace. : lives forever not like ApplicationDbContext
            {
                var context = serviceScope.ServiceProvider.GetService<ApplicationDbContext>();
                if (context == null) return;

                // Ensure the database is created: before the seeder tries to add data to it.
                context.Database.EnsureCreated();

                // Seed Employees if the table is empty
                if (!context.Employees.Any())
                {
                    context.Employees.AddRange(
                        new Employee { FullName = "Admin User", Department = "IT", Email = "admin@test.com", Designation = "Administrator", PhoneNumber = "111-222-3333" },
                        new Employee { FullName = "John Doe", Department = "Sales", Email = "john@test.com", Designation = "Sales Rep", PhoneNumber = "444-555-6666" },
                        new Employee { FullName = "Priya Sharma", Department = "HR", Email = "priya.sharma@test.com", Designation = "HR Manager", PhoneNumber = "222-333-4444" },
                        new Employee { FullName = "Rahul Verma", Department = "Engineering", Email = "rahul.verma@test.com", Designation = "Software Engineer", PhoneNumber = "333-444-5555" },
                        new Employee { FullName = "Ananya Iyer", Department = "Finance", Email = "ananya.iyer@test.com", Designation = "Accountant", PhoneNumber = "555-666-7777" },
                        new Employee { FullName = "Vikram Singh", Department = "Operations", Email = "vikram.singh@test.com", Designation = "Operations Lead", PhoneNumber = "666-777-8888" },
                        new Employee { FullName = "Neha Gupta", Department = "Marketing", Email = "neha.gupta@test.com", Designation = "Marketing Executive", PhoneNumber = "777-888-9999" },
                        new Employee { FullName = "Arjun Mehta", Department = "Engineering", Email = "arjun.mehta@test.com", Designation = "QA Engineer", PhoneNumber = "888-999-0000" }
                    );
                    context.SaveChanges();
                }

                // Seed Assets if the table is empty
                if (!context.Assets.Any())
                {
                    context.Assets.AddRange(
                        new Asset { AssetName = "Dev Laptop", AssetType = "Laptop", MakeModel = "Dell XPS 15", SerialNumber = "SN12345", Status = "Available", Condition = "New", IsSpare = false, PurchaseDate = DateTime.UtcNow.AddYears(-1), WarrantyExpiryDate = DateTime.UtcNow.AddYears(2), Specifications = "16GB RAM, 512GB SSD" },
                        new Asset { AssetName = "Marketing Monitor", AssetType = "Monitor", MakeModel = "LG UltraWide", SerialNumber = "SN67890", Status = "Available", Condition = "Good", IsSpare = false, PurchaseDate = DateTime.UtcNow.AddYears(-2), WarrantyExpiryDate = DateTime.UtcNow.AddYears(1), Specifications = "34-inch QHD" },
                        new Asset { AssetName = "Sales Laptop", AssetType = "Laptop", MakeModel = "MacBook Air M2", SerialNumber = "SN11111", Status = "Assigned", Condition = "Good", IsSpare = false, PurchaseDate = DateTime.UtcNow.AddMonths(-8), WarrantyExpiryDate = DateTime.UtcNow.AddDays(20), Specifications = "8GB RAM, 256GB SSD" },
                        new Asset { AssetName = "HR Printer", AssetType = "Printer", MakeModel = "HP LaserJet Pro", SerialNumber = "SN22222", Status = "Available", Condition = "Good", IsSpare = false, PurchaseDate = DateTime.UtcNow.AddMonths(-18), WarrantyExpiryDate = DateTime.UtcNow.AddDays(45), Specifications = "Monochrome, Duplex printing" },
                        new Asset { AssetName = "Finance Desktop", AssetType = "Desktop", MakeModel = "Dell OptiPlex", SerialNumber = "SN33333", Status = "Assigned", Condition = "New", IsSpare = false, PurchaseDate = DateTime.UtcNow.AddMonths(-3), WarrantyExpiryDate = DateTime.UtcNow.AddYears(3), Specifications = "16GB RAM, 1TB HDD" },
                        new Asset { AssetName = "Ops Tablet", AssetType = "Tablet", MakeModel = "iPad Air", SerialNumber = "SN44444", Status = "Under Repair", Condition = "Needs Repair", IsSpare = false, PurchaseDate = DateTime.UtcNow.AddYears(-2), WarrantyExpiryDate = DateTime.UtcNow.AddDays(-10), Specifications = "64GB, Wi-Fi" },
                        new Asset { AssetName = "Spare Keyboard", AssetType = "Keyboard", MakeModel = "Logitech MX Keys", SerialNumber = "SN55555", Status = "Available", Condition = "New", IsSpare = true, PurchaseDate = DateTime.UtcNow.AddMonths(-6), WarrantyExpiryDate = DateTime.UtcNow.AddMonths(18), Specifications = "Wireless, backlit" },
                        new Asset { AssetName = "Spare Mouse", AssetType = "Mouse", MakeModel = "Logitech MX Master", SerialNumber = "SN66666", Status = "Available", Condition = "New", IsSpare = true, PurchaseDate = DateTime.UtcNow.AddMonths(-6), WarrantyExpiryDate = DateTime.UtcNow.AddMonths(18), Specifications = "Wireless, ergonomic" },
                        new Asset { AssetName = "Conference Projector", AssetType = "Projector", MakeModel = "Epson PowerLite", SerialNumber = "SN77777", Status = "Available", Condition = "Good", IsSpare = false, PurchaseDate = DateTime.UtcNow.AddYears(-2), WarrantyExpiryDate = DateTime.UtcNow.AddDays(-60), Specifications = "Full HD, 3500 lumens" },
                        new Asset { AssetName = "Retired Laptop", AssetType = "Laptop", MakeModel = "HP EliteBook", SerialNumber = "SN88888", Status = "Retired", Condition = "Damaged", IsSpare = false, PurchaseDate = DateTime.UtcNow.AddYears(-5), WarrantyExpiryDate = DateTime.UtcNow.AddYears(-2), Specifications = "8GB RAM, 256GB SSD" },
                        new Asset { AssetName = "Marketing Phone", AssetType = "Phone", MakeModel = "iPhone 13", SerialNumber = "SN99999", Status = "Assigned", Condition = "Good", IsSpare = false, PurchaseDate = DateTime.UtcNow.AddYears(-1), WarrantyExpiryDate = DateTime.UtcNow.AddDays(15), Specifications = "128GB, Blue" },
                        new Asset { AssetName = "QA Monitor", AssetType = "Monitor", MakeModel = "Dell UltraSharp", SerialNumber = "SN10101", Status = "Available", Condition = "Good", IsSpare = false, PurchaseDate = DateTime.UtcNow.AddYears(-1), WarrantyExpiryDate = DateTime.UtcNow.AddYears(1), Specifications = "27-inch 4K" }
                    );
                    context.SaveChanges();
                }

                // Seed assignment history if the table is empty, linking the employees/assets above
                if (!context.AssetAssignmentHistories.Any())
                {
                    var employees = context.Employees.ToList();
                    var assets = context.Assets.ToList();

                    Employee? EmployeeByName(string name) => employees.FirstOrDefault(e => e.FullName == name);
                    Asset? AssetBySerial(string serial) => assets.FirstOrDefault(a => a.SerialNumber == serial);

                    var salesLaptop = AssetBySerial("SN11111");
                    var financeDesktop = AssetBySerial("SN33333");
                    var marketingPhone = AssetBySerial("SN99999");
                    var devLaptop = AssetBySerial("SN12345");
                    var marketingMonitor = AssetBySerial("SN67890");

                    var john = EmployeeByName("John Doe");
                    var ananya = EmployeeByName("Ananya Iyer");
                    var neha = EmployeeByName("Neha Gupta");
                    var rahul = EmployeeByName("Rahul Verma");
                    var arjun = EmployeeByName("Arjun Mehta");

                    var histories = new List<AssetAssignmentHistory>();

                    // Currently assigned (no ReturnedDate) - matches each asset's "Assigned" status
                    if (salesLaptop != null && john != null)
                        histories.Add(new AssetAssignmentHistory { AssetId = salesLaptop.AssetId, EmployeeId = john.EmployeeId, AssignedDate = DateTime.UtcNow.AddMonths(-8), ReturnedDate = null, Notes = "Assigned for client travel" });

                    if (financeDesktop != null && ananya != null)
                        histories.Add(new AssetAssignmentHistory { AssetId = financeDesktop.AssetId, EmployeeId = ananya.EmployeeId, AssignedDate = DateTime.UtcNow.AddMonths(-3), ReturnedDate = null, Notes = "Workstation setup" });

                    if (marketingPhone != null && neha != null)
                        histories.Add(new AssetAssignmentHistory { AssetId = marketingPhone.AssetId, EmployeeId = neha.EmployeeId, AssignedDate = DateTime.UtcNow.AddYears(-1), ReturnedDate = null, Notes = "Company phone" });

                    // Completed assignments (returned) - these assets are back to "Available"
                    if (devLaptop != null && rahul != null)
                        histories.Add(new AssetAssignmentHistory { AssetId = devLaptop.AssetId, EmployeeId = rahul.EmployeeId, AssignedDate = DateTime.UtcNow.AddMonths(-10), ReturnedDate = DateTime.UtcNow.AddMonths(-2), Notes = "Returned after project completion" });

                    if (marketingMonitor != null && arjun != null)
                        histories.Add(new AssetAssignmentHistory { AssetId = marketingMonitor.AssetId, EmployeeId = arjun.EmployeeId, AssignedDate = DateTime.UtcNow.AddMonths(-18), ReturnedDate = DateTime.UtcNow.AddMonths(-6), Notes = "Returned after role change" });

                    if (histories.Count > 0)
                    {
                        context.AssetAssignmentHistories.AddRange(histories);
                        context.SaveChanges();
                    }
                }
            }
        }
    }
}
