using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TillersTillTheEnd
{
    internal class Program
    {
        public abstract class User
        {
            private static readonly string UsersFilePath = "users.txt";
            protected int userID;
            protected string name;
            protected string contactNumber;
            protected string email;
            protected string password;
            protected string role;

            //extra attributes so we know who logged in
            private string loggedInUserId = "";
            private string loggedInUserName = "";
            private string loggedInUserRole = "";
            protected User() { }

            public User(int userID, string name, string contactNumber, string email, string password, string role)
            {
                this.userID = userID;
                this.name = name;
                this.contactNumber = contactNumber;
                this.email = email;
                this.password = password;
                this.role = role;
            }

            public void Login(string email, string password)
            {
                while (true)
                {
                    Console.Write("Enter Email: ");
                    email = Console.ReadLine() ?? "";

                    Console.Write("Enter Password: ");
                    password = Console.ReadLine() ?? "";

                    foreach (string line in File.ReadAllLines(UsersFilePath))
                    {
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            continue;
                        }

                        string[] parts = line.Split('|');

                        if (parts.Length < 6)
                        {
                            continue;
                        }

                        string savedUserId = parts[0];
                        string savedRole = parts[1];
                        string savedName = parts[2];
                        string savedEmail = parts[4];
                        string savedPassword = parts[5];

                        if (savedEmail == email && savedPassword == password)
                        {
                            loggedInUserId = savedUserId;
                            loggedInUserName = savedName;
                            loggedInUserRole = savedRole;

                            Console.WriteLine($"Login successful. Welcome!\n");
                            return;
                        }
                    }
                    Console.WriteLine("Invalid email or password. Please try again.\n");
                }
            }

            public void Logout()
            {
                try
                {
                    // logout process
                }
                catch (Exception e)
                {
                    Console.WriteLine("Logout failed, an error occured" + e.Message + "\n");
                }
            }

            public void Registration(string userID, string name, string contactNumber, string email, string password, string role)
            {
                while (true)
                {
                    try
                    {
                        Console.Write("Enter Name: ");
                        name = Console.ReadLine();

                        Console.Write("Enter Contact Number: "); //I'll also try to add a limit to how much you can type
                        contactNumber = Console.ReadLine();

                        Console.WriteLine("Enter new Email: ");
                        email = Console.ReadLine();

                        Console.WriteLine("Enter new Password: "); //GONNA ADD WHERE YOU TYPE IT TURNS INTO AN ASTERISK
                        password = Console.ReadLine();

                        string roleInput = "";
                        while (true)
                        {
                            Console.WriteLine("Enter your role: ");
                            Console.WriteLine("1. Harvester");
                            Console.WriteLine("2. LGU");
                            Console.WriteLine("3. Driver");

                            try
                            {
                                int roleChoice = Convert.ToInt32(Console.ReadLine());

                                if (roleChoice == 1)
                                {
                                    roleInput = "Harvester";
                                    break;
                                }
                                else if (roleChoice == 2)
                                {
                                    roleInput = "LGU";
                                    break;
                                }
                                else if (roleChoice == 3)
                                {
                                    roleInput = "Driver";
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("Please enter 1, 2, or 3.\n");
                                }
                            }
                            catch (FormatException)
                            {
                                Console.WriteLine("Invalid input. Please enter a number.\n");
                            }
                        }

                        role = roleInput;

                        int nextId = 1;

                        if (File.Exists(UsersFilePath))
                        {
                            foreach (string line in File.ReadAllLines(UsersFilePath))
                            {
                                if (string.IsNullOrWhiteSpace(line))
                                {
                                    continue;
                                }

                                string firstPart = line.Split('|')[0];
                                if (int.TryParse(firstPart, out int currentId) && currentId >= nextId)
                                {
                                    nextId = currentId + 1;
                                }
                            }
                        }

                        userID = nextId.ToString();
                        string lineToSaveNewLogin = $"{userID}|{role}|{name}|{contactNumber}|{email}|{password}{Environment.NewLine}";
                        File.AppendAllText(UsersFilePath, lineToSaveNewLogin);

                        Console.WriteLine($"Registered '{name}' (ID: {userID}) and saved.\n");
                        break;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine("Registration failed, an error occurred: " + e.Message + "\n");
                    }
                }
            }
        }

        public class Harvester : User
        {
            private string harvesterID;
            private string produceLocation;
            private int nextProduceID = 1;
            private List<Produce> produceList = new List<Produce>();

            public Harvester(int userID, string name, string contactNumber, string email, string password, string harvesterID, string produceLocation, string role) : base(userID, name, contactNumber, email, password, role)
            {
                this.userID = userID;
                this.name = name;
                this.contactNumber = contactNumber;
                this.email = email;
                this.password = password;
                this.harvesterID = harvesterID;
                this.produceLocation = produceLocation;
                this.role = role;
            }

            //Order Related Stuff
            public void CreateOrder()
            {
            }

            public void ViewPendingOrder()
            {
            }

            public void ViewCompletedOrders()
            {
            }

            public void CancelOrder()
            {
            }

            //Produce Related Stuff
            public void ViewProduce()
            {
                while (true)
                {
                    Console.WriteLine("Your Produce:");
                    for (int i = 0; i < produceList.Count; i++) 
                    {
                        //will add a more information and ui eventually
                        Console.WriteLine(produceList[i].produceName);
                    }
                    Console.WriteLine("==============");
                    Console.WriteLine("1. Add Produce");
                    Console.WriteLine("2. Remove Produce");
                    Console.WriteLine("3. Update Produce");
                    Console.WriteLine("4. Create Order");
                    Console.WriteLine("5. Exit");
                    Console.Write("Choose an option: ");

                    string choice = Console.ReadLine() ?? "";
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            AddProduce();
                            break;

                        case "2":
                            RemoveProduce();
                            break;

                        case "3":
                            UpdateProduce();
                            break;
                        case "4":
                            CreateOrder();
                            return;
                        case "5":
                            Console.WriteLine("Exiting...");
                            return;

                        default:
                            Console.WriteLine("Invalid option. Please enter 1 to 4.\n");
                            break;
                    }
                }
            }

            public void AddProduce()
            {
                //tracks which step for adding of produce.
                int step = 1;
                string produceName = "";
                decimal price = 0;
                double quantity = 0;
                DateTime harvestDate = DateTime.Today;
                string availabilityStatus = "Available";

                //adds produce and validates each part
                while (true)
                {
                    if (step == 1)
                    {
                        Console.Write("Enter Produce Name: ");
                        produceName = Console.ReadLine() ?? "";

                        if (string.IsNullOrWhiteSpace(produceName))
                        {
                            Console.WriteLine("Invalid name.");
                            continue;
                        }

                        step++;
                    }
                    else if (step == 2)
                    {
                        Console.Write("Enter Price (or B to go back): ");
                        string input = Console.ReadLine() ?? "";

                        if (input.ToUpper() == "B")
                        {
                            step--;
                            continue;
                        }

                        if (!decimal.TryParse(input, out price) || price <= 0)
                        {
                            Console.WriteLine("Invalid price.");
                            continue;
                        }

                        step++;
                    }
                    else if (step == 3)
                    {
                        Console.Write("Enter Quantity(in KG) (or B to go back): ");
                        string input = Console.ReadLine() ?? "";

                        if (input.ToUpper() == "B")
                        {
                            step--;
                            continue;
                        }

                        if (!double.TryParse(input, out quantity) || quantity <= 0)
                        {
                            Console.WriteLine("Invalid quantity.");
                            continue;
                        }

                        step++;
                    }
                    else if (step == 4) 
                    {
                        Console.Write("Enter Harvest Date (DD/MM/YYYY): ");
                        string input = Console.ReadLine() ?? "";

                        if (DateTime.TryParseExact(
                            input,
                            "dd/MM/yyyy",
                            null,
                            System.Globalization.DateTimeStyles.None,
                            out harvestDate))
                        {
                            break;
                        }

                        Console.WriteLine("Invalid date. Please try again.\n");
                    }
                    else if (step == 5) 
                    { 

                    }
                }

                Produce newProduce = new Produce(
                    nextProduceID,
                    Convert.ToInt32(harvesterID),
                    produceName,
                    price,
                    quantity,
                    harvestDate,
                    availabilityStatus
                );

                produceList.Add(newProduce);
                nextProduceID++;

                Console.WriteLine("Produce successfully added!");
            }

            public void RemoveProduce()
            {
                {
                    if (produceList.Count == 0)
                    {
                        Console.WriteLine("You currently have no produce listed.\n");
                        return;
                    }

                    Console.WriteLine("===== YOUR PRODUCE =====");

                    foreach (Produce produce in produceList)
                    {
                        //will be changed similar to line 232
                        Console.WriteLine($"Produce ID: {produce.produceID}");
                        Console.WriteLine($"Produce Name: {produce.produceName}");
                    }

                    Console.Write("\nEnter Produce ID to remove (or B to go back): ");
                    string input = Console.ReadLine() ?? "";

                    if (input.ToUpper() == "B")
                    {
                        return;
                    }

                    if (!int.TryParse(input, out int produceID))
                    {
                        Console.WriteLine("Invalid ID.\n");
                        return;
                    }

                    Produce produceToRemove = produceList.FirstOrDefault(
                        p => p.produceID == produceID
                    );

                    if (produceToRemove != null)
                    {
                        produceList.Remove(produceToRemove);
                        Console.WriteLine("Produce successfully removed!\n");
                    }
                    else
                    {
                        Console.WriteLine("Produce ID not found.\n");
                    }
                }
            }

            public void UpdateProduce()
            {
            }
        }

        public class LGU : User
        {
            private string psgc_code;
            private string lguLocation;

            public LGU(int userID, string name, string contactNumber, string email, string password, string psgc_code, string lguLocation, string role) : base(userID, name, contactNumber, email, password, role)
            {
                this.userID = userID;
                this.name = name;
                this.contactNumber = contactNumber;
                this.email = email;
                this.password = password;
                this.psgc_code = psgc_code;
                this.lguLocation = lguLocation;
                this.role = role;
                
            }

            public void ViewCompletedOrders()
            {
            }

            public void TransactionPayment()
            {
            }
        }

        public class Driver : User
        {
            private string driverLicense;

            public Driver(int userID, string name, string contactNumber, string email, string password, string driverLicense, string role) : base(userID, name, contactNumber, email, password, role)
            {
                this.userID = userID;
                this.name = name;
                this.contactNumber = contactNumber;
                this.email = email;
                this.password = password;
                this.driverLicense = driverLicense;
                this.role = role;
                
            }
            public void ViewOrders()
            {
            }

            public void AcceptOrder()
            {
            }

            public void ViewAssignedOrder()
            {
            }

            public void ViewCompletedOrder()
            {
            }

            public void ViewTripMenu()
            {
            }
        }
        public class Truck
        {
            private int driverID;
            private int truckID;
            private string plateNumber;
            private string model;
            private string truckType;
            private decimal capacity;

            public Truck(int driverID, int truckID, string plateNumber, string model, string truckType, decimal Capacity)
            {
                
            }
        }
        public class Produce
        {
            public int produceID { get; private set; }
            private int harvesterID;
            public string produceName { get;  private set; }
            private decimal pricePerUnit;
            private double quantity;
            private DateTime harvestDate;
            private string availabilityStatus;

            public Produce(int produceID, int harvesterID, string produceName, decimal pricePerUnit, double quantity, DateTime harvestDate, string availabilityStatus)
            {
                this.produceID = produceID;
                this.harvesterID = harvesterID;
                this.produceName = produceName;
                this.pricePerUnit = pricePerUnit;
                this.quantity = quantity;
                this.harvestDate = harvestDate;
                this.availabilityStatus = availabilityStatus;
            }
        }

        public class Order
        {
            private int orderID;
            private int harvesterID;
            private int driverID;
            private string plateNumber;
            private int produceID;
            private double quantityOrdered;
            private decimal totalPrice;
            private string orderStatus;
            private DateTime orderDate;
            private string originLocation;
            private string destinationLocation;

            public Order()
            {
            }
        }

        public class Transaction
        {
            private int transactionID;
            private int orderID;
            private decimal productAmount;
            private decimal transportFee;
            private decimal totalAmount;
            private string paymentMethod;
            private string paymentStatus;
            private DateTime transactionDate;

            public Transaction()
            {
            }
        }

        public class Trip
        {
            private int tripID;
            private int orderID;
            private int driverID;
            private DateTime departureDate;
            private DateTime arrivalDate;
            private string pickupLocation;
            private string dropOffLocation;
            private string tripStatus;

            public Trip()
            {
            }

            public void StartTrip()
            {
            }

            public void EndTrip()
            {
            }

            public void ViewTripDetails()
            {
            }
        }
        static void Main(string[] args)
        {
            Harvester test = new Harvester(1, "a", "+63", "b", "c", "1", "house", "farmer");
            test.ViewProduce();
            
        }
    }
}
