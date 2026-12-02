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
            private string contactNumber;
            private string email;
            private string password;
            private string role;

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

            public Harvester(int userID, string name, string contactNumber, string email, string password, string harvesterID, string produceLocation, string role) : base(userID, name, contactNumber, email, password, role)
            {
                this.harvesterID = harvesterID;
                this.produceLocation = produceLocation;
            }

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

            public void ViewProduce()
            {
            }
        }

        public class LGU : User
        {
            private string psgc_code;
            private string lguLocation;

            public LGU(int userID, string name, string contactNumber, string email, string password, string psgc_code, string lguLocation, string role) : base(userID, name, contactNumber, email, password, role)
            {
                this.psgc_code = psgc_code;
                this.lguLocation = lguLocation;
            }

            public void ViewCompletedOrders()
            {
            }

            public void TransactionPayment()
            {
            }
        }

        public class Trucker : User
        {
            private string truckerLicense;

            public Trucker(int userID, string name, string contactNumber, string email, string password, string truckerLicense, string role) : base(userID, name, contactNumber, email, password, role)
            {
                this.truckerLicense = truckerLicense;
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
            private int truckerID;
            private int truckID;
            private string plateNumber;
            private string model;
            private string truckType;
            private decimal capacity;

            public Truck()
            {
            }
        }
        public class Produce
        {
            private int produceID;
            private int harvesterID;
            private string produceName;
            private decimal pricePerUnit;
            private double quantity;
            private DateTime harvestDate;
            private string availabilityStatus;

            public Produce()
            {
            }

            public void AddProduce()
            {
            }

            public void RemoveProduce()
            {
            }

            public void UpdateProduce()
            {
            }
        }

        public class Order
        {
            private int orderID;
            private int harvesterID;
            private int truckerID;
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
            private int truckerID;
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
            //THIS IS FOR A TEST, THIS IS NOT FINAL 
            Harvester session = new Harvester(0, "", "", "", "", "", "", "");

            while (true)
            {
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Logout");
                Console.WriteLine("4. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        session.Registration("", "", "", "", "", "");
                        break;

                    case "2":
                        session.Login("", "");
                        break;

                    case "3":
                        session.Logout();
                        break;

                    case "4":
                        Console.WriteLine("Exiting...");
                        return;

                    default:
                        Console.WriteLine("Invalid option. Please enter 1 to 4.\n");
                        break;
                }
            }
        }
    }
}
