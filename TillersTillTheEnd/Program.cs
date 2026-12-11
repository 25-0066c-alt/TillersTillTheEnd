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
        public static void Pause()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine();
            Console.WriteLine("                 [ PRESS ANY KEY TO CONTINUE ]                ");
            Console.ResetColor();
            Console.ReadKey(true);
        }
        public abstract class User
        {
            private static readonly string UsersFilePath = "users.txt";
            //[ADDED] same file that LGURepository reads. LGU accounts are saved here so the repository can load them
            private static readonly string LGUsFilePath = "LGUs.txt";
            protected int userID;
            protected string name;
            protected string contactNumber;
            protected string email;
            protected string password;
            protected string role;

            //extra attributes so we know who logged in
            //[MODIFIED] now static (they were private instance fields) because Login runs before any User object exists
            private static string loggedInUserId = "";
            private static string loggedInUserName = "";
            private static string loggedInUserRole = "";

            //[ADDED] keeps every Harvester that was created so a Harvester keeps their produce after logging out and in again
            //(Drivers do not need this because DriverManager already keeps them, LGUs are kept by LGURepository)
            private static List<Harvester> harvesterList = new List<Harvester>();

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

            //[ADDED] getters so Main and the managers can tell which user they are working with
            public int GetID()
            {
                return userID;
            }
            public string GetName()
            {
                return name;
            }
            public string GetRole()
            {
                return role;
            }

            //[MODIFIED] now static and returns the logged in user object (Harvester, LGU or Driver), or null if the user goes back
            public static User Login()
            {
                while (true)
                {
                    Console.Clear();
                    int uiWidth = 69;
                    int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
                    string pad = new string(' ', leftPad);

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine(pad + @"╔═════════════════════════════════════════════════════════════════════╗");
                    Console.WriteLine(pad + @"║                       [ USER AUTHENTICATION ]                        ║");
                    Console.WriteLine(pad + @"╠═════════════════════════════════════════════════════════════════════╣");
                    Console.WriteLine(pad + @"║                                                                     ║");
                    Console.WriteLine(pad + @"║                 .---------------------------.                       ║");
                    Console.WriteLine(pad + @"║                 |       ___________         |                       ║");
                    Console.WriteLine(pad + @"║                 |      |  _______  |        |                       ║");
                    Console.WriteLine(pad + @"║                 |      | |       | |        |                       ║");
                    Console.WriteLine(pad + @"║                 |      | |_______| |        |                       ║");
                    Console.WriteLine(pad + @"║                 |      |___________|        |                       ║");
                    Console.WriteLine(pad + @"║                 '---------------------------'                       ║");
                    Console.WriteLine(pad + @"║                                                                     ║");
                    Console.WriteLine(pad + @"║                    ENTER YOUR ACCOUNT DETAILS                      ║");
                    Console.WriteLine(pad + @"╚═════════════════════════════════════════════════════════════════════╝");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine(pad + "Enter 0 at any prompt to go back.");
                    Console.ResetColor();
                    Console.WriteLine();

                    Console.Write("Enter Email: ");
                    string email = (Console.ReadLine() ?? "").Trim();

                    if (email.ToUpper() == "0")
                    {
                        return null;
                    }

                    Console.Write("Enter Password: ");
                    string password = ReadPassword();

                    if (password.ToUpper() == "0")
                    {
                        return null;
                    }

                    User foundUser = FindUser(email, password);

                    if (foundUser != null)
                    {
                        loggedInUserId = foundUser.userID.ToString();
                        loggedInUserName = foundUser.name;
                        loggedInUserRole = foundUser.role;

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
                        Console.WriteLine("║                    [ ACCESS GRANTED ]                         ║");
                        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
                        Console.ResetColor();
                        Console.WriteLine($"Welcome, {loggedInUserName}!");
                        Pause();
                        return foundUser;
                    }

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║                     [ ACCESS DENIED ]                         ║");
                    Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
                    Console.ResetColor();
                    Console.WriteLine("Invalid email or password. Please try again.");
                    Pause();
                }
            }

            //[MODIFIED] the method body was only a placeholder before
            public void Logout()
            {
                try
                {
                    Console.WriteLine($"\nLogging out {loggedInUserName} ({loggedInUserRole})...");

                    loggedInUserId = "";
                    loggedInUserName = "";
                    loggedInUserRole = "";

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║                    LOGOUT SUCCESSFUL                          ║");
                    Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
                    Console.ResetColor();
                }
                catch (Exception e)
                {
                    Console.WriteLine("Logout failed, an error occurred: " + e.Message + "\n");
                }
            }

            //[MODIFIED] now static (no object exists before an account does) and takes no parameters because the old ones were overwritten anyway
            public static void Registration()
            {
                Console.Clear();
                int uiWidth = 69;
                int leftPad = Math.Max(0, (Console.WindowWidth - uiWidth) / 2);
                string pad = new string(' ', leftPad);

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(pad + @"╔═════════════════════════════════════════════════════════════════════╗");
                Console.WriteLine(pad + @"║                     [ NEW USER REGISTRATION ]                       ║");
                Console.WriteLine(pad + @"╠═════════════════════════════════════════════════════════════════════╣");
                Console.WriteLine(pad + @"║                                                                     ║");
                Console.WriteLine(pad + @"║                         .----------------.                          ║");
                Console.WriteLine(pad + @"║                         |  NEW ACCOUNT   |                          ║");
                Console.WriteLine(pad + @"║                         |   __________   |                          ║");
                Console.WriteLine(pad + @"║                         |  |  ______  |  |                          ║");
                Console.WriteLine(pad + @"║                         |  | |      | |  |                          ║");
                Console.WriteLine(pad + @"║                         |  | |______| |  |                          ║");
                Console.WriteLine(pad + @"║                         |  |__________|  |                          ║");
                Console.WriteLine(pad + @"║                         '----------------'                          ║");
                Console.WriteLine(pad + @"║                                                                     ║");
                Console.WriteLine(pad + @"║                    COMPLETE THE DETAILS BELOW                       ║");
                Console.WriteLine(pad + @"╚═════════════════════════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(pad + "Enter 0 at any prompt to cancel.");
                Console.ResetColor();
                Console.WriteLine();

                string name = ReadRequiredText("Enter Name: ");
                if (name == null)
                {
                    RegistrationCancelled();
                    return;
                }

                string contactNumber = ReadContactNumber();
                if (contactNumber == null)
                {
                    RegistrationCancelled();
                    return;
                }

                string email = ReadNewEmail();
                if (email == null)
                {
                    RegistrationCancelled();
                    return;
                }

                string password = ReadNewPassword();
                if (password == null)
                {
                    RegistrationCancelled();
                    return;
                }

                string role = "";
                while (role == "")
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║                       SELECT YOUR ROLE                        ║");
                    Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("║  [1]  Harvester                                               ║");
                    Console.WriteLine("║  [2]  LGU                                                     ║");
                    Console.WriteLine("║  [3]  Driver                                                  ║");
                    Console.WriteLine("║  [0]  Cancel                                                  ║");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
                    Console.ResetColor();
                    Console.Write("Choose an option: ");

                    string roleChoice = Console.ReadLine() ?? "";

                    if (roleChoice == "1")
                    {
                        role = "Harvester";
                    }
                    else if (roleChoice == "2")
                    {
                        role = "LGU";
                    }
                    else if (roleChoice == "3")
                    {
                        role = "Driver";
                    }
                    else if (roleChoice == "0")
                    {
                        RegistrationCancelled();
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Invalid option. Please enter 1 to 3, or 0 to cancel.");
                    }
                }

                //extra information that each role's constructor needs
                //Harvester: info1 = produce location
                //Driver:    info1 = driver license, info2 = ID of the LGU the driver works under
                //LGU:       info1 = PSGC code, info2 = LGU location
                string info1 = "";
                string info2 = "";

                Console.WriteLine();

                if (role == "Harvester")
                {
                    info1 = ReadRequiredText("Enter Produce Location (farm name or address): ");
                    if (info1 == null)
                    {
                        RegistrationCancelled();
                        return;
                    }
                }
                else if (role == "Driver")
                {
                    IReadOnlyList<LGU> lguList = LGURepository.GetLGUs();

                    if (lguList.Count == 0)
                    {
                        Console.WriteLine("There are no LGUs yet. A Driver must work under an LGU.");
                        Console.WriteLine("Please register an LGU first.");
                        RegistrationCancelled();
                        return;
                    }

                    info1 = ReadRequiredText("Enter Driver License Number: ");
                    if (info1 == null)
                    {
                        RegistrationCancelled();
                        return;
                    }

                    Console.WriteLine("\n===== AVAILABLE LGUs =====");

                    foreach (LGU lgu in lguList)
                    {
                        Console.WriteLine($"ID: {lgu.GetUserID()} | {lgu.GetName()}");
                    }

                    Console.WriteLine("==========================");

                    while (info2 == "")
                    {
                        Console.Write("Enter the ID of the LGU you work under: ");
                        string lguInput = (Console.ReadLine() ?? "").Trim();

                        if (lguInput.ToUpper() == "0")
                        {
                            RegistrationCancelled();
                            return;
                        }

                        if (!int.TryParse(lguInput, out int selectedLguID))
                        {
                            Console.WriteLine("Invalid ID. Please enter a number from the list.\n");
                            continue;
                        }

                        bool lguExists = false;

                        foreach (LGU lgu in lguList)
                        {
                            if (lgu.GetUserID() == selectedLguID)
                            {
                                lguExists = true;
                            }
                        }

                        if (!lguExists)
                        {
                            Console.WriteLine("That LGU ID is not in the list. Please try again.\n");
                            continue;
                        }

                        info2 = selectedLguID.ToString();
                    }
                }
                else
                {
                    info1 = ReadRequiredText("Enter PSGC Code: ");
                    if (info1 == null)
                    {
                        RegistrationCancelled();
                        return;
                    }

                    info2 = ReadRequiredText("Enter LGU Location (city or municipality): ");
                    if (info2 == null)
                    {
                        RegistrationCancelled();
                        return;
                    }
                }

                try
                {
                    if (role == "LGU")
                    {
                        //LGU accounts are saved in LGUs.txt, the file LGURepository already loads
                        int nextLguId = 1;

                        foreach (LGU lgu in LGURepository.GetLGUs())
                        {
                            if (lgu.GetUserID() >= nextLguId)
                            {
                                nextLguId = lgu.GetUserID() + 1;
                            }
                        }

                        string lineToSaveNewLGU = $"{nextLguId},{name},{contactNumber},{email},{password},{info1},{info2},{role}{Environment.NewLine}";
                        File.AppendAllText(LGUsFilePath, lineToSaveNewLGU);

                        //load the new LGU into LGURepository so it can be used right away
                        ReloadLGUsKeepVehicles();

                        Console.WriteLine($"\nRegistered '{name}' (ID: {nextLguId}) and saved.");
                    }
                    else
                    {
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

                        string lineToSaveNewLogin = $"{nextId}|{role}|{name}|{contactNumber}|{email}|{password}|{info1}";

                        if (role == "Driver")
                        {
                            lineToSaveNewLogin += "|" + info2;
                        }

                        lineToSaveNewLogin += Environment.NewLine;
                        File.AppendAllText(UsersFilePath, lineToSaveNewLogin);

                        Console.WriteLine($"\nRegistered '{name}' (ID: {nextId}) and saved.");
                    }

                    Console.WriteLine("You can now log in using your email and password.");
                }
                catch (Exception e)
                {
                    Console.WriteLine("Registration failed, an error occurred: " + e.Message);
                }

                Pause();
            }

            //[ADDED] everything below are helper methods used by Login and Registration

            //checks users.txt (Harvester and Driver accounts) and LGURepository (LGU accounts)
            private static User FindUser(string email, string password)
            {
                if (File.Exists(UsersFilePath))
                {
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

                        string savedEmail = parts[4];
                        string savedPassword = parts[5];

                        if (savedEmail.ToLower() == email.ToLower() && savedPassword == password)
                        {
                            return CreateUserFromLine(parts);
                        }
                    }
                }

                foreach (LGU lgu in LGURepository.GetLGUs())
                {
                    if (lgu.email.ToLower() == email.ToLower() && lgu.password == password)
                    {
                        return lgu;
                    }
                }

                return null;
            }

            //turns one line of users.txt into a Harvester or Driver object
            //line format: ID|Role|Name|Contact|Email|Password|Info1|Info2
            private static User CreateUserFromLine(string[] parts)
            {
                if (!int.TryParse(parts[0], out int savedID))
                {
                    return null;
                }

                string savedRole = parts[1];

                if (savedRole == "Harvester" && parts.Length >= 7)
                {
                    foreach (Harvester existingHarvester in harvesterList)
                    {
                        if (existingHarvester.GetID() == savedID)
                        {
                            return existingHarvester;
                        }
                    }

                    Harvester newHarvester = new Harvester(
                        savedID, parts[2], parts[3], parts[4], parts[5], parts[6], savedRole
                    );

                    harvesterList.Add(newHarvester);
                    return newHarvester;
                }

                if (savedRole == "Driver" && parts.Length >= 8)
                {
                    if (!int.TryParse(parts[7], out int savedLguID))
                    {
                        return null;
                    }

                    foreach (Driver existingDriver in DriverManager.GetDrivers())
                    {
                        if (existingDriver.GetID() == savedID)
                        {
                            return existingDriver;
                        }
                    }

                    //the Driver constructor adds the new Driver to DriverManager by itself
                    return new Driver(
                        savedID, parts[2], parts[3], parts[4], parts[5], parts[6], savedLguID, savedRole
                    );
                }

                return null;
            }

            //LoadLGUs() creates brand new LGU objects, which would erase their vehicles, so the vehicles are copied over
            private static void ReloadLGUsKeepVehicles()
            {
                List<LGU> oldLGUs = new List<LGU>(LGURepository.GetLGUs());

                LGURepository.LoadLGUs();

                foreach (LGU oldLGU in oldLGUs)
                {
                    foreach (LGU newLGU in LGURepository.GetLGUs())
                    {
                        if (newLGU.GetUserID() == oldLGU.GetUserID())
                        {
                            foreach (Vehicle vehicle in oldLGU.GetVehicleList())
                            {
                                newLGU.GetVehicleList().Add(vehicle);
                            }
                        }
                    }
                }
            }

            private static bool EmailExists(string email)
            {
                if (File.Exists(UsersFilePath))
                {
                    foreach (string line in File.ReadAllLines(UsersFilePath))
                    {
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            continue;
                        }

                        string[] parts = line.Split('|');

                        if (parts.Length >= 5 && parts[4].ToLower() == email.ToLower())
                        {
                            return true;
                        }
                    }
                }

                foreach (LGU lgu in LGURepository.GetLGUs())
                {
                    if (lgu.email.ToLower() == email.ToLower())
                    {
                        return true;
                    }
                }

                return false;
            }

            //the files use | and , to separate the fields, so they cannot be typed inside a field
            private static bool HasInvalidCharacter(string text)
            {
                return text.Contains("|") || text.Contains(",");
            }

            //types * instead of the real characters
            private static string ReadPassword()
            {
                string typed = "";

                while (true)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);

                    if (key.Key == ConsoleKey.Enter)
                    {
                        Console.WriteLine();
                        return typed;
                    }
                    else if (key.Key == ConsoleKey.Backspace)
                    {
                        if (typed.Length > 0)
                        {
                            typed = typed.Substring(0, typed.Length - 1);
                            Console.Write("\b \b");
                        }
                    }
                    else if (!char.IsControl(key.KeyChar))
                    {
                        typed += key.KeyChar;
                        Console.Write("*");
                    }
                }
            }

            //returns null when the user types B
            private static string ReadRequiredText(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    string input = (Console.ReadLine() ?? "").Trim();

                    if (input.ToUpper() == "0")
                    {
                        return null;
                    }

                    if (input == "")
                    {
                        Console.WriteLine("This field cannot be empty. Please try again.\n");
                        continue;
                    }

                    if (HasInvalidCharacter(input))
                    {
                        Console.WriteLine("Commas (,) and pipes (|) are not allowed. Please try again.\n");
                        continue;
                    }

                    return input;
                }
            }

            private static string ReadContactNumber()
            {
                while (true)
                {
                    Console.Write("Enter Contact Number (11 digits, example 09123456789): ");
                    string input = (Console.ReadLine() ?? "").Trim();

                    if (input.ToUpper() == "0")
                    {
                        return null;
                    }

                    bool allDigits = true;

                    foreach (char letter in input)
                    {
                        if (letter < '0' || letter > '9')
                        {
                            allDigits = false;
                        }
                    }

                    if (input.Length != 11 || !allDigits)
                    {
                        Console.WriteLine("The contact number must be exactly 11 digits (numbers only).\n");
                        continue;
                    }

                    return input;
                }
            }

            private static string ReadNewEmail()
            {
                while (true)
                {
                    Console.Write("Enter new Email: ");
                    string input = (Console.ReadLine() ?? "").Trim();

                    if (input.ToUpper() == "0")
                    {
                        return null;
                    }

                    if (!input.Contains("@") || !input.Contains(".") || input.Contains(" "))
                    {
                        Console.WriteLine("Invalid email. Please use a format like name@email.com.\n");
                        continue;
                    }

                    if (HasInvalidCharacter(input))
                    {
                        Console.WriteLine("Commas (,) and pipes (|) are not allowed. Please try again.\n");
                        continue;
                    }

                    if (EmailExists(input))
                    {
                        Console.WriteLine("That email is already registered. Please use a different email.\n");
                        continue;
                    }

                    return input;
                }
            }

            private static string ReadNewPassword()
            {
                while (true)
                {
                    Console.Write("Enter new Password (at least 6 characters): ");
                    string typedPassword = ReadPassword();

                    if (typedPassword.ToUpper() == "0")
                    {
                        return null;
                    }

                    if (typedPassword.Length < 6)
                    {
                        Console.WriteLine("The password must have at least 6 characters.\n");
                        continue;
                    }

                    if (HasInvalidCharacter(typedPassword))
                    {
                        Console.WriteLine("Commas (,) and pipes (|) are not allowed. Please try again.\n");
                        continue;
                    }

                    Console.Write("Confirm Password: ");
                    string confirmPassword = ReadPassword();

                    if (confirmPassword != typedPassword)
                    {
                        Console.WriteLine("The passwords do not match. Please try again.\n");
                        continue;
                    }

                    return typedPassword;
                }
            }

            private static void RegistrationCancelled()
            {
                Console.WriteLine("\nRegistration cancelled. Nothing was saved.");
                Pause();
            }
        }

        public class Harvester : User
        {
            private void ShowHarvesterError(string message)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [!] " + message + "\n");
                Console.ResetColor();
            }

            private void ShowHarvesterSuccess(string message)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  [+] " + message + "\n");
                Console.ResetColor();
            }

            private void ShowHarvesterSection(string title)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("+==========================================================+");
                Console.WriteLine("|                    TILLERS TILL THE END                  |");
                Console.WriteLine("+----------------------------------------------------------+");
                Console.WriteLine("| " + title.PadRight(57) + "|");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("|          .-^-._       .-^-._       .-^-._                |");
                Console.WriteLine("|         /     \\     /     \\     /     \\               |");
                Console.WriteLine("|         \\_____/     \\_____/     \\_____/               |");
                Console.WriteLine("|            ||           ||           ||                  |");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("+==========================================================+");
                Console.ResetColor();
            }


            private void ShowHarvesterOrderCard(Order order)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("  +--------------------------------------------------------+");
                string[] lines = order.GetSummary().Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                foreach (string line in lines)
                {
                    string display = line.Length > 54 ? line.Substring(0, 54) : line;
                    Console.WriteLine("  | " + display.PadRight(54) + " |");
                }
                Console.WriteLine("  +--------------------------------------------------------+");
                Console.ResetColor();
            }

            private void ShowHarvesterInfo(string message)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("  " + message);
                Console.ResetColor();
            }

            private void ShowHarvesterPrompt(string message)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("  > ");
                Console.ResetColor();
                Console.Write(message);
            }


            private string produceLocation;
            private List<Produce> produceList = new List<Produce>();
            private static int nextProduceID = 1;
            private static int nextOrderID = 1;

            public Harvester(int userID, string name, string contactNumber, string email, string password, string produceLocation, string role) : base(userID, name, contactNumber, email, password, role)
            {
                this.produceLocation = produceLocation;
            }

            public void HarvesterMenu()
            {
                while (true)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("╔═════════════════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║                       TILLERS TILL THE END                          ║");
                    Console.WriteLine("╠═════════════════════════════════════════════════════════════════════╣");
                    Console.WriteLine("║                         HARVESTER PORTAL                            ║");
                    Console.WriteLine("║                                                                     ║");
                    Console.WriteLine("║          __________________________________________________         ║");
                    Console.WriteLine("║         /  _   _   _   _   _   _   _   _   _   _   _   _  /|         ║");
                    Console.WriteLine("║        /________________________________________________/ |         ║");
                    Console.WriteLine("║        |   FARM FRESH PRODUCE  |  HARVEST AND DELIVER   | |         ║");
                    Console.WriteLine("║        |______________________|________________________|/          ║");
                    Console.WriteLine("╠═════════════════════════════════════════════════════════════════════╣");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("║  [1]  View Produce                                                   ║");
                    Console.WriteLine("║  [2]  Create Order                                                   ║");
                    Console.WriteLine("║  [3]  View Ongoing Orders                                            ║");
                    Console.WriteLine("║  [4]  Cancel Order                                                   ║");
                    Console.WriteLine("║  [5]  View Completed Orders                                          ║");
                    Console.WriteLine("║  [0]  Exit                                                           ║");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("╚═════════════════════════════════════════════════════════════════════╝");
                    Console.ResetColor();
                    Console.Write("  Enter your choice: ");

                    string choice = Console.ReadLine() ?? "";
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            ViewProduce();
                            break;

                        case "2":
                            CreateOrder();
                            break;

                        case "3":
                            ViewOngoingOrder();
                            break;

                        case "4":
                            CancelOrder();
                            break;

                        case "5":
                            ViewCompletedOrders();
                            break;

                        case "0":
                            Console.WriteLine("Exiting Order Management...");
                            return;

                        default:
                            Console.WriteLine("Invalid option. Please enter 1 to 5, or 0 to exit.\n");
                            break;
                    }
                    Pause();

                }
            }

            //Order Related Stuff
            public void CreateOrder()
            {
                Console.Clear();
                ShowHarvesterSection("CREATE ORDER");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("|                     PLACE A NEW ORDER                    |");
                Console.WriteLine("+==========================================================+");
                Console.ResetColor();

                if (produceList.Count == 0)
                {
                    ShowHarvesterError("You have no produce listed.");
                    return;
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n  AVAILABLE PRODUCE");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  +--------------------------------------------------------+");
                Console.ResetColor();

                bool found = false;
                foreach (Produce produce in produceList)
                {
                    if (produce.GetAvailabilityStatus() == "Available")
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("  " + produce.GetSummary());
                        Console.ResetColor();
                        found = true;
                    }
                }

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  +--------------------------------------------------------+");
                Console.ResetColor();

                if (!found)
                {
                    ShowHarvesterError("You have no available produce.");
                    return;
                }

                ShowHarvesterPrompt("Enter Produce ID: ");
                if (!int.TryParse(Console.ReadLine(), out int selectedID))
                {
                    ShowHarvesterError("Invalid Produce ID.");
                    return;
                }

                Produce selectedProduce = null;
                foreach (Produce produce in produceList)
                {
                    if (produce.GetProduceID() == selectedID && produce.GetAvailabilityStatus() == "Available")
                    {
                        selectedProduce = produce;
                        break;
                    }
                }

                if (selectedProduce == null)
                {
                    ShowHarvesterError("Produce not found or unavailable.");
                    return;
                }

                ShowHarvesterPrompt("Enter Quantity: ");
                if (!double.TryParse(Console.ReadLine(), out double quantityOrdered) ||
                    quantityOrdered <= 0 || quantityOrdered > selectedProduce.GetQuantity())
                {
                    ShowHarvesterError("Invalid quantity. Please enter a number greater than 0 and within available stock.");
                    return;
                }

                decimal totalPrice = (decimal)quantityOrdered * selectedProduce.GetPricePerUnit();
                if (!selectedProduce.ReduceQuantity(quantityOrdered))
                {
                    ShowHarvesterError("Unable to update produce quantity. Please try again.");
                    return;
                }

                Order newOrder = new Order(nextOrderID, this.userID, selectedProduce.GetProduceID(),
                    quantityOrdered, totalPrice, "Available", DateTime.Now, this.produceLocation, "Waiting");
                OrderManager.AddOrder(newOrder);
                nextOrderID++;

                ShowHarvesterSuccess("Order successfully created!");
                ShowHarvesterOrderCard(newOrder);
            }
            public void ViewOngoingOrder()
            {
                Console.Clear();
                ShowHarvesterSection("ONGOING ORDERS");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("|                    YOUR ACTIVE ORDERS                    |");
                Console.WriteLine("+==========================================================+");
                Console.ResetColor();

                bool found = false;
                foreach (Order order in OrderManager.GetOrders())
                {
                    if (order.GetHarvesterID() == userID &&
                        (order.GetOrderStatus() == "Available" || order.GetOrderStatus() == "Processing" ||
                         order.GetOrderStatus() == "Accepted" || order.GetOrderStatus() == "Ongoing"))
                    {
                        ShowHarvesterOrderCard(order);
                        found = true;
                    }
                }

                if (!found)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\n  +--------------------------------------------------------+");
                    Console.WriteLine("  |              No ongoing orders to display.             |");
                    Console.WriteLine("  +--------------------------------------------------------+");
                    Console.ResetColor();
                }
            }
            public void CancelOrder()
            {
                Console.Clear();
                ShowHarvesterSection("CANCEL ORDER");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("|                 SELECT AN ORDER TO CANCEL                 |");
                Console.WriteLine("+==========================================================+");
                Console.ResetColor();

                bool found = false;
                foreach (Order order in OrderManager.GetOrders())
                {
                    if (order.GetHarvesterID() == userID && order.GetOrderStatus() == "Available")
                    {
                        ShowHarvesterOrderCard(order);
                        found = true;
                    }
                }

                if (!found)
                {
                    ShowHarvesterInfo("There are no available orders to cancel.");
                    return;
                }

                ShowHarvesterPrompt("Enter Order ID to cancel: ");
                if (!int.TryParse(Console.ReadLine(), out int selectedID))
                {
                    ShowHarvesterError("Invalid Order ID.");
                    return;
                }

                Order selectedOrder = null;
                foreach (Order order in OrderManager.GetOrders())
                {
                    if (order.GetOrderID() == selectedID && order.GetHarvesterID() == userID &&
                        order.GetOrderStatus() == "Available")
                    {
                        selectedOrder = order;
                        break;
                    }
                }

                if (selectedOrder == null)
                {
                    ShowHarvesterError("Order not found or cannot be cancelled.");
                    return;
                }

                if (selectedOrder.Cancel())
                {
                    Produce selectedProduce = produceList.FirstOrDefault(p => p.GetProduceID() == selectedOrder.GetProduceID());
                    if (selectedProduce != null)
                    {
                        selectedProduce.RestoreQuantity(selectedOrder.GetQuantityOrdered());
                    }
                    ShowHarvesterSuccess("Order successfully cancelled.");
                    ShowHarvesterInfo("The produce quantity has been restored to your inventory.");
                }
                else
                {
                    ShowHarvesterError("Order cannot be cancelled. It must be within 3 days of creation and still available.");
                }
            }
            public void ViewCompletedOrders()
            {
                Console.Clear();
                ShowHarvesterSection("COMPLETED ORDERS");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("|                  YOUR COMPLETED ORDERS                    |");
                Console.WriteLine("+==========================================================+");
                Console.ResetColor();

                bool found = false;
                foreach (Order order in OrderManager.GetOrders())
                {
                    if (order.GetHarvesterID() == userID && order.GetOrderStatus() == "Completed")
                    {
                        ShowHarvesterOrderCard(order);
                        found = true;
                    }
                }

                if (!found)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                    Console.WriteLine("\n  +--------------------------------------------------------+");
                    Console.WriteLine("  |             No completed orders to display.            |");
                    Console.WriteLine("  +--------------------------------------------------------+");
                    Console.ResetColor();
                }
            }
            //Produce Related Stuff
            public void ViewProduce()
            {
                while (true)
                {
                    Console.Clear();

                    // Header
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("+==========================================================+");
                    Console.WriteLine("|                     HARVESTER PRODUCE                    |");
                    Console.WriteLine("+==========================================================+");
                    Console.ResetColor();

                    // Simple ASCII produce illustration
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("|                                                          |");
                    Console.WriteLine("|       .--.       __       .-..-.       __                |");
                    Console.WriteLine("|      /    \\     /  \\     | || |      /  \\               |");
                    Console.WriteLine("|      \\____/     \\__/     '-' '-'     \\__/               |");
                    Console.WriteLine("|        ||         ||        ||          ||               |");
                    Console.WriteLine("|     FRESH HARVEST - PRODUCE INVENTORY                     |");
                    Console.WriteLine("|                                                          |");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.WriteLine("|                     YOUR PRODUCE LIST                     |");
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.ResetColor();

                    if (produceList.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.WriteLine("|                                                          |");
                        Console.WriteLine("|             You currently have no produce listed.       |");
                        Console.WriteLine("|                                                          |");
                        Console.ResetColor();
                    }
                    else
                    {
                        foreach (Produce produce in produceList)
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("|----------------------------------------------------------|");
                            Console.ResetColor();
                            Console.WriteLine("| " + produce.GetSummary());
                        }

                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("|----------------------------------------------------------|");
                        Console.ResetColor();
                    }

                    // Menu options
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("+==========================================================+");
                    Console.WriteLine("|                      PRODUCE OPTIONS                      |");
                    Console.WriteLine("+==========================================================+");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("|  [1]  Add Produce                                         |");
                    Console.WriteLine("|  [2]  Remove Produce                                      |");
                    Console.WriteLine("|  [3]  Update Produce                                      |");
                    Console.WriteLine("|  [4]  Create Order                                        |");
                    Console.WriteLine("|  [0]  Go Back                                              |");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("+==========================================================+");
                    Console.ResetColor();

                    Console.Write("  Choose an option: ");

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

                        case "0":
                            Console.WriteLine("Returning...");
                            return;

                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid option. Please enter 1 to 4, or 0 to go back.\n");
                            Console.ResetColor();
                            break;
                    }

                    Pause();
                }
            }
            public void AddProduce()
            {
                Console.Clear();
                ShowHarvesterSection("ADD PRODUCE");
                string produceName = "";
                decimal price = 0;
                double quantity = 0;
                DateTime harvestDate = DateTime.Today;
                string availabilityStatus = "Available";

                // Produce Name
                while (true)
                {
                    Console.Write("Enter Produce Name: ");
                    produceName = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(produceName))
                    {
                        ShowHarvesterError("Invalid name. Please enter a produce name.");
                        continue;
                    }

                    break;
                }

                // Price
                while (true)
                {
                    Console.Write("Enter Price per KG: ");
                    string input = Console.ReadLine() ?? "";

                    if (!decimal.TryParse(input, out price) || price <= 0)
                    {
                        ShowHarvesterError("Invalid price. Please enter a number greater than 0.");
                        continue;
                    }

                    break;
                }

                // Quantity
                while (true)
                {
                    Console.Write("Enter Quantity (in KG): ");
                    string input = Console.ReadLine() ?? "";

                    if (!double.TryParse(input, out quantity) || quantity <= 0)
                    {
                        ShowHarvesterError("Invalid quantity. Please enter a number greater than 0.");
                        continue;
                    }

                    break;
                }

                // Harvest Date
                while (true)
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

                    ShowHarvesterError("Invalid date. Please use DD/MM/YYYY.");
                }

                Produce newProduce = new Produce(
                    nextProduceID,
                    Convert.ToInt32(userID),
                    produceName,
                    price,
                    quantity,
                    harvestDate,
                    availabilityStatus
                );

                produceList.Add(newProduce);
                nextProduceID++;

                ShowHarvesterSuccess("Produce successfully added!");
            }
            public void RemoveProduce()
            {
                while (true)
                {
                    Console.Clear();
                    ShowHarvesterSection("REMOVE PRODUCE");

                    if (produceList.Count == 0)
                    {
                        ShowHarvesterError("You currently have no produce listed.");
                        return;
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.WriteLine("|                    YOUR PRODUCE LIST                     |");
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.ResetColor();

                    foreach (Produce produce in produceList)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("| " + produce.GetSummary());
                        Console.ResetColor();
                    }

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Enter Produce ID to remove (0 to go back): ");
                    Console.ResetColor();
                    string input = (Console.ReadLine() ?? "").Trim();

                    if (input == "0")
                    {
                        return;
                    }

                    if (!int.TryParse(input, out int produceID))
                    {
                        ShowHarvesterError("Invalid ID. Enter a numeric Produce ID, or 0 to go back.");
                        Pause();
                        continue;
                    }

                    Produce produceToRemove = produceList.FirstOrDefault(p => p.produceID == produceID);

                    if (produceToRemove == null)
                    {
                        ShowHarvesterError("Produce ID not found. Please select an ID from the list.");
                        Pause();
                        continue;
                    }

                    bool hasActiveOrders = OrderManager.GetOrders().Any(order =>
                        order.GetHarvesterID() == userID &&
                        order.GetProduceID() == produceID &&
                        (order.GetOrderStatus() == "Available" ||
                         order.GetOrderStatus() == "Processing" ||
                         order.GetOrderStatus() == "Accepted" ||
                         order.GetOrderStatus() == "Ongoing"));

                    if (hasActiveOrders)
                    {
                        ShowHarvesterError("Cannot remove produce because it has active orders.");
                        Pause();
                        continue;
                    }

                    produceList.Remove(produceToRemove);
                    ShowHarvesterSuccess("Produce successfully removed!");
                    Pause();
                }
            }
            public void UpdateProduce()
            {
                if (produceList.Count == 0)
                {
                    ShowHarvesterError("You currently have no produce listed.");
                    return;
                }

                while (true)
                {
                    Console.Clear();
                    ShowHarvesterSection("UPDATE PRODUCE");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.WriteLine("|                    YOUR PRODUCE LIST                     |");
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.ResetColor();

                    foreach (Produce produce in produceList)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine(produce.GetSummary());
                        Console.ResetColor();
                    }

                    Console.Write("\nEnter Produce ID to update (or 0 to go back): ");
                    string input = Console.ReadLine() ?? "";

                    if (input.ToUpper() == "0")
                    {
                        return;
                    }

                    if (!int.TryParse(input, out int produceID))
                    {
                        ShowHarvesterError("Invalid ID. Enter a numeric Produce ID, or 0 to go back.");
                        Pause();
                        continue;
                    }

                    Produce selectedProduce = produceList.FirstOrDefault(
                        p => p.produceID == produceID
                    );

                    if (selectedProduce == null)
                    {
                        ShowHarvesterError("Produce ID not found. Please select an ID from the list.");
                        Pause();
                        continue;
                    }

                    selectedProduce.Update();
                    return;
                }
            }
        }
        public class Produce
        {
            public int produceID { get; private set; }
            public int harvesterID { get; private set; }
            public string produceName { get; private set; }
            public decimal pricePerUnit { get; private set; }
            public double quantity { get; private set; }
            public DateTime harvestDate { get; private set; }
            public string availabilityStatus { get; private set; }

            public Produce(int produceID, int harvesterID, string produceName,
                decimal pricePerUnit, double quantity, DateTime harvestDate,
                string availabilityStatus)
            {
                this.produceID = produceID;
                this.harvesterID = harvesterID;
                this.produceName = produceName;
                this.pricePerUnit = pricePerUnit;
                this.quantity = quantity;
                this.harvestDate = harvestDate;
                this.availabilityStatus = availabilityStatus;
            }
            public int GetProduceID()
            {
                return produceID;
            }
            public string GetAvailabilityStatus()
            {
                return availabilityStatus;
            }
            public double GetQuantity()
            {
                return quantity;
            }
            public decimal GetPricePerUnit()
            {
                return pricePerUnit;
            }
            public string GetSummary()
            {
                return $"ID: {produceID} | Name: {produceName} | " +
                       $"Price: {pricePerUnit}/kg | Quantity: {quantity}kg | " +
                       $"Harvest Date: {harvestDate:dd/MM/yyyy} | " +
                       $"Status: {availabilityStatus}";
            }

            public bool ReduceQuantity(double amount)
            {
                if (amount <= 0 || amount > quantity)
                {
                    return false;
                }

                quantity -= amount;

                if (quantity == 0)
                {
                    availabilityStatus = "Out of Stock";
                }

                return true;
            }
            public void RestoreQuantity(double amount)
            {
                if (amount <= 0)
                {
                    return;
                }

                quantity += amount;

                if (quantity > 0)
                {
                    availabilityStatus = "Available";
                }
            }
            public void Update()
            {
                while (true)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("+==========================================================+");
                    Console.WriteLine("|                    TILLERS TILL THE END                  |");
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.WriteLine("|                     EDIT PRODUCE DETAILS                  |");
                    Console.WriteLine("+==========================================================+");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("|                  .-^-._       .-^-._                      |");
                    Console.WriteLine("|                 /     \\     /     \\                     |");
                    Console.WriteLine("|                 \\_____/     \\_____/                     |");
                    Console.WriteLine("|                    ||           ||                        |");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.WriteLine($"|  PRODUCE ID: {produceID,-43}|");
                    Console.WriteLine($"|  NAME: {produceName,-49}|");
                    Console.WriteLine($"|  PRICE: {pricePerUnit + "/kg",-48}|");
                    Console.WriteLine($"|  QUANTITY: {(quantity + "kg"),-45}|");
                    Console.WriteLine($"|  HARVEST DATE: {harvestDate,-41:dd/MM/yyyy}|");
                    Console.WriteLine($"|  STATUS: {availabilityStatus,-47}|");
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("|                    SELECT FIELD TO EDIT                   |");
                    Console.WriteLine("+==========================================================+");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("|  [1]  Produce Name                                        |");
                    Console.WriteLine("|  [2]  Price per KG                                        |");
                    Console.WriteLine("|  [3]  Quantity (in KG)                                    |");
                    Console.WriteLine("|  [4]  Harvest Date                                        |");
                    Console.WriteLine("|  [5]  Availability Status                                 |");
                    Console.WriteLine("|  [0]  Back to Produce Menu                                |");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("+==========================================================+");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("  Select field to edit: ");
                    Console.ResetColor();
                    string choice = Console.ReadLine() ?? "";
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            Console.Write($"Current Name: {produceName}\nEnter new Name (or 0 to cancel): ");
                            string newName = Console.ReadLine() ?? "";
                            if (newName.Trim().ToUpper() == "0") break;
                            if (string.IsNullOrWhiteSpace(newName))
                            {
                                ShowEditError("Invalid name. Please enter a produce name.");
                                break;
                            }
                            if (ConfirmUpdate("Produce Name", produceName, newName.Trim())) produceName = newName.Trim();
                            break;

                        case "2":
                            Console.Write($"Current Price: {pricePerUnit}/kg\nEnter new Price (or 0 to cancel): ");
                            string priceInput = Console.ReadLine() ?? "";
                            if (priceInput.Trim().ToUpper() == "0") break;
                            if (!decimal.TryParse(priceInput, out decimal newPrice) || newPrice <= 0)
                            {
                                ShowEditError("Invalid price. Enter a number greater than 0.");
                                break;
                            }
                            if (ConfirmUpdate("Price", pricePerUnit.ToString(), newPrice.ToString())) pricePerUnit = newPrice;
                            break;

                        case "3":
                            Console.Write($"Current Quantity: {quantity}kg\nEnter new Quantity (or 0 to cancel): ");
                            string quantityInput = Console.ReadLine() ?? "";
                            if (quantityInput.Trim().ToUpper() == "0") break;
                            if (!double.TryParse(quantityInput, out double newQuantity) || newQuantity <= 0)
                            {
                                ShowEditError("Invalid quantity. Enter a number greater than 0.");
                                break;
                            }
                            if (ConfirmUpdate("Quantity", $"{quantity}kg", $"{newQuantity}kg")) quantity = newQuantity;
                            break;

                        case "4":
                            Console.Write($"Current Harvest Date: {harvestDate:dd/MM/yyyy}\nEnter new Harvest Date (DD/MM/YYYY) (or 0 to cancel): ");
                            string dateInput = Console.ReadLine() ?? "";
                            if (dateInput.Trim().ToUpper() == "0") break;
                            if (!DateTime.TryParseExact(dateInput, "dd/MM/yyyy", null,
                                System.Globalization.DateTimeStyles.None, out DateTime newDate))
                            {
                                ShowEditError("Invalid date. Please use DD/MM/YYYY.");
                                break;
                            }
                            if (ConfirmUpdate("Harvest Date", harvestDate.ToString("dd/MM/yyyy"), newDate.ToString("dd/MM/yyyy"))) harvestDate = newDate;
                            break;

                        case "5":
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine("Current Status: " + availabilityStatus);
                            Console.WriteLine("[1] Available");
                            Console.WriteLine("[2] Out of Stock");
                            Console.ResetColor();
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write("Select new status (or 0 to cancel): ");
                            Console.ResetColor();
                            string statusInput = Console.ReadLine() ?? "";
                            if (statusInput.Trim().ToUpper() == "0") break;
                            string newStatus = statusInput == "1" ? "Available" : statusInput == "2" ? "Out of Stock" : "";
                            if (string.IsNullOrEmpty(newStatus))
                            {
                                ShowEditError("Invalid status. Please select 1 or 2.");
                                break;
                            }
                            if (ConfirmUpdate("Availability Status", availabilityStatus, newStatus)) availabilityStatus = newStatus;
                            break;

                        case "0":
                            return;

                        default:
                            ShowEditError("Invalid option. Please enter 1 to 5, or 0 to go back.");
                            break;
                    }

                    Pause();
                }
            }

            private void ShowEditError(string message)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n  [!] " + message + "\n");
                Console.ResetColor();
            }

            private bool ConfirmUpdate(string fieldName, string oldValue, string newValue)
            {
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($"\nConfirm change {fieldName} from '{oldValue}' to '{newValue}'? ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("(Y/N): ");
                    Console.ResetColor();
                    string confirm = (Console.ReadLine() ?? "").Trim().ToUpper();

                    if (confirm == "Y")
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"[+] {fieldName} successfully updated!\n");
                        Console.ResetColor();
                        return true;
                    }
                    else if (confirm == "N")
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.WriteLine("Update cancelled.\n");
                        Console.ResetColor();
                        return false;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[!] Please enter Y or N.");
                        Console.ResetColor();
                    }
                }
            }
        }

        //LGU manipulates Vehicles
        public class LGU : User
        {
            private void ShowLguSection(string title)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("+==========================================================+");
                Console.WriteLine("|                    TILLERS TILL THE END                  |");
                Console.WriteLine("+----------------------------------------------------------+");
                Console.WriteLine("| " + title.PadRight(57) + "|");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("|                 ________________________                 |");
                Console.WriteLine("|                |   LOCAL GOVERNMENT     |                |");
                Console.WriteLine("|                |________________________|                |");
                Console.WriteLine("|                  |  |  |  |  |  |                         |");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("+==========================================================+");
                Console.ResetColor();
            }


            private string psgc_code;
            private string lguLocation;
            public List<Vehicle> vehicleList { get; private set; } = new List<Vehicle>();
            private static int nextVehicleID = 1;

            public LGU(int userID, string name, string contactNumber, string email, string password, string psgc_code, string lguLocation, string role) : base(userID, name, contactNumber, email, password, role)
            {
                this.psgc_code = psgc_code;
                this.lguLocation = lguLocation;
            }

            //TESTER METHOD DELETE ONCE DONE TESTING
            public void AddVehicleForTesting(Vehicle vehicle)
            {
                vehicleList.Add(vehicle);
            }

            public int GetUserID()
            {
                return userID;
            }
            public string GetLGULocation()
            {
                return lguLocation;
            }

            public void LGUMenu()
            {
                while (true)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("╔═════════════════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║                       TILLERS TILL THE END                          ║");
                    Console.WriteLine("╠═════════════════════════════════════════════════════════════════════╣");
                    Console.WriteLine("║                            LGU PORTAL                               ║");
                    Console.WriteLine("║                                                                     ║");
                    Console.WriteLine("║                  ___________________________                        ║");
                    Console.WriteLine("║                 |       LOCAL GOVERNMENT    |                       ║");
                    Console.WriteLine("║                 |___________________________|                       ║");
                    Console.WriteLine("║                    |  |   |   |   |  |                              ║");
                    Console.WriteLine("║                    |__|___|___|___|__|                              ║");
                    Console.WriteLine("╠═════════════════════════════════════════════════════════════════════╣");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("║  [1]  View Available Orders                                          ║");
                    Console.WriteLine("║  [2]  View Accepted Orders                                           ║");
                    Console.WriteLine("║  [3]  Release Order                                                  ║");
                    Console.WriteLine("║  [4]  View Vehicles                                                  ║");
                    Console.WriteLine("║  [5]  View Completed Orders                                          ║");
                    Console.WriteLine("║  [0]  Exit                                                           ║");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("╚═════════════════════════════════════════════════════════════════════╝");
                    Console.ResetColor();
                    Console.Write("  Enter your choice: ");

                    string choice = Console.ReadLine() ?? "";
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            ViewAvailableOrder();
                            break;

                        case "2":
                            ViewAcceptedAvailableOrder();
                            break;

                        case "3":
                            ReleaseOrder();
                            break;

                        case "4":
                            ViewVehicles();
                            break;

                        case "5":
                            ViewCompletedOrders();
                            break;

                        case "0":
                            Console.WriteLine("Exiting LGU Management...");
                            return;

                        default:
                            Console.WriteLine("Invalid option. Please enter 1 to 5, or 0 to exit.\n");
                            break;
                    }
                    Pause();

                }
            }

            //vehicle stuff for Driver
            public List<Vehicle> GetVehicleList()
            {
                return vehicleList;
            }

            //order stuff
            public void ViewAvailableOrder()
            {
                while (true)
                {
                    Console.Clear();
                    ShowLguSection("AVAILABLE ORDERS");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("===== AVAILABLE ORDERS =====");
                    Console.ResetColor();

                    bool found = false;

                    foreach (Order order in OrderManager.GetOrders())
                    {
                        if (order.GetOrderStatus() == "Available")
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine(order.GetSummary());
                            Console.ResetColor();
                            Console.WriteLine("----------------------------");
                            found = true;
                        }
                    }

                    if (!found)
                    {
                        Console.WriteLine("There are currently no available orders.\n");
                        return;
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine("============================");

                    Console.ResetColor();
                    Console.WriteLine("1. Accept Order");
                    Console.WriteLine("2. Exit");
                    Console.Write("Choose an option: ");

                    string choice = Console.ReadLine() ?? "";
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            AcceptAvailableOrder();
                            return;

                        case "2":
                            Console.WriteLine("Returning to LGU Management...\n");
                            return;

                        default:
                            Console.WriteLine("Invalid option. Please enter 1 or 2.\n");
                            break;
                    }
                    Pause();

                }
            }
            public void AcceptAvailableOrder()
            {
                Console.Clear();
                ShowLguSection("ACCEPT ORDER");
                Console.Write("Enter Order ID to accept: ");

                if (!int.TryParse(Console.ReadLine(), out int selectedID))
                {
                    Console.WriteLine("Invalid Order ID.\n");
                    return;
                }

                Order selectedOrder = OrderManager.GetOrders().FirstOrDefault(
                    order => order.GetOrderID() == selectedID &&
                             order.GetOrderStatus() == "Available"
                );

                if (selectedOrder == null)
                {
                    Console.WriteLine("Order not found or is no longer available.\n");
                    return;
                }

                LGU assignedLGU = LGURepository.GetLGUs().FirstOrDefault(
                    lgu => lgu.GetUserID() == userID
                );

                if (assignedLGU == null ||
                    string.IsNullOrWhiteSpace(assignedLGU.GetLGULocation()))
                {
                    Console.WriteLine("Unable to find the LGU's registered location.\n");
                    return;
                }

                if (selectedOrder.AssignToLGU(userID, assignedLGU.GetLGULocation()))
                {
                    Console.WriteLine("\nOrder successfully accepted!");
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine(selectedOrder.GetSummary());
                    Console.ResetColor();
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("Unable to accept order.\n");
                }
            }
            public void ViewAcceptedAvailableOrder()
            {
                while (true)
                {
                    Console.Clear();
                    ShowLguSection("ACCEPTED ORDERS");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("===== YOUR ACCEPTED ORDERS =====");
                    Console.ResetColor();

                    bool found = false;

                    foreach (Order order in OrderManager.GetOrders())
                    {
                        if (order.GetLGUID() == userID &&
                            (order.GetOrderStatus() == "Processing" ||
                             order.GetOrderStatus() == "Accepted" ||
                             order.GetOrderStatus() == "Ongoing"))
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine(order.GetSummary());
                            Console.ResetColor();
                            Console.WriteLine("--------------------------------");
                            found = true;
                        }
                    }

                    if (!found)
                    {
                        Console.WriteLine("You currently have no accepted orders.\n");
                        return;
                    }

                    Console.WriteLine("1. Release Order");
                    Console.WriteLine("2. Exit");
                    Console.Write("Choose an option: ");

                    string choice = Console.ReadLine() ?? "";
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            ReleaseOrder();
                            break;

                        case "2":
                            return;

                        default:
                            Console.WriteLine("Invalid option. Please enter 1 or 2.\n");
                            break;
                    }
                    Pause();

                }
            }
            public void ReleaseOrder()
            {
                Console.Clear();
                ShowLguSection("RELEASE ORDER");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("===== RELEASE ORDER =====");
                Console.ResetColor();

                bool found = false;

                foreach (Order order in OrderManager.GetOrders())
                {
                    if (order.GetLGUID() == userID &&
                        order.GetOrderStatus() == "Processing")
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine(order.GetSummary());
                        Console.ResetColor();
                        Console.WriteLine("----------------------------");
                        found = true;
                    }
                }

                if (!found)
                {
                    Console.WriteLine("You have no orders available for release.\n");
                    return;
                }

                Console.Write("Enter Order ID to release: ");

                if (!int.TryParse(Console.ReadLine(), out int selectedID))
                {
                    Console.WriteLine("Invalid Order ID.\n");
                    return;
                }

                Order selectedOrder = OrderManager.GetOrders().FirstOrDefault(
                    order => order.GetOrderID() == selectedID &&
                             order.GetLGUID() == userID &&
                             order.GetOrderStatus() == "Processing"
                );

                if (selectedOrder == null)
                {
                    Console.WriteLine("Order not found or cannot be released.\n");
                    return;
                }

                if (selectedOrder.ReleaseByLGU(userID))
                {
                    Console.WriteLine("\nOrder successfully released!");
                    Console.WriteLine("Other LGUs can now accept this order.\n");
                }
                else
                {
                    Console.WriteLine("Unable to release order.\n");
                }
            }

            //vehicle stuff for LGU
            public void ViewVehicles()
            {
                while (true)
                {
                    Console.Clear();
                    ShowLguSection("VEHICLE MANAGEMENT");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("===== YOUR VEHICLES =====");
                    Console.ResetColor();

                    if (vehicleList.Count == 0)
                    {
                        Console.WriteLine("You currently have no vehicles registered.\n");
                    }
                    else
                    {
                        foreach (Vehicle vehicle in vehicleList)
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine(vehicle.GetSummary());
                            Console.ResetColor();
                        }
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine("=========================");

                    Console.ResetColor();
                    Console.WriteLine("1. Add Vehicle");
                    Console.WriteLine("2. Remove Vehicle");
                    Console.WriteLine("3. Update Vehicle");
                    Console.WriteLine("4. Exit");
                    Console.Write("Choose an option: ");

                    string choice = Console.ReadLine() ?? "";
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            AddVehicle();
                            break;

                        case "2":
                            RemoveVehicle();
                            break;

                        case "3":
                            UpdateVehicle();
                            break;

                        case "4":
                            Console.WriteLine("Exiting...");
                            return;

                        default:
                            Console.WriteLine("Invalid option. Please enter 1 to 3, or 0 to exit.\n");
                            break;
                    }
                    Pause();

                }
            }
            public void AddVehicle()
            {
                Console.Clear();
                ShowLguSection("ADD VEHICLE");
                string plateNumber = "";
                string model = "";
                string vehicleType = "";
                decimal capacity = 0;
                string vehicleStatus = "Available";

                // Vehicle Plate Number
                while (true)
                {
                    Console.Write("Enter Plate Number: ");
                    plateNumber = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(plateNumber))
                    {
                        Console.WriteLine("Invalid plate number.\n");
                        continue;
                    }

                    break;
                }

                // Vehicle Model
                while (true)
                {
                    Console.Write("Enter Vehicle Model: ");
                    model = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(model))
                    {
                        Console.WriteLine("Invalid vehicle model.\n");
                        continue;
                    }

                    break;
                }

                // Vehicle Type
                while (true)
                {
                    Console.Write("Enter Vehicle Type: ");
                    vehicleType = Console.ReadLine() ?? "";

                    if (string.IsNullOrWhiteSpace(vehicleType))
                    {
                        Console.WriteLine("Invalid vehicle type.\n");
                        continue;
                    }

                    break;
                }

                // Vehicle Capacity
                while (true)
                {
                    Console.Write("Enter Vehicle Capacity (in KG): ");
                    string input = Console.ReadLine() ?? "";

                    if (!decimal.TryParse(input, out capacity) || capacity <= 0)
                    {
                        Console.WriteLine("Invalid capacity. Please enter a positive number.\n");
                        continue;
                    }

                    break;
                }

                Vehicle newVehicle = new Vehicle(
                    userID,
                    nextVehicleID,
                    plateNumber,
                    model,
                    vehicleType,
                    capacity,
                    vehicleStatus
                );

                vehicleList.Add(newVehicle);
                nextVehicleID++;

                Console.WriteLine("\nVehicle successfully registered!\n");
            }
            public void RemoveVehicle()
            {
                while (true)
                {
                    Console.Clear();
                    ShowLguSection("REMOVE VEHICLE");

                    if (vehicleList.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[!] You currently have no vehicles registered.\n");
                        Console.ResetColor();
                        return;
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.WriteLine("|                     YOUR VEHICLES                        |");
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.ResetColor();

                    foreach (Vehicle vehicle in vehicleList)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("| " + vehicle.GetSummary());
                        Console.ResetColor();
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.WriteLine("|  [0]  Go Back to Vehicle Menu                             |");
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("Enter Vehicle ID to remove (0 to go back): ");
                    Console.ResetColor();
                    string input = (Console.ReadLine() ?? "").Trim();

                    if (input == "0") return;

                    if (!int.TryParse(input, out int vehicleID))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[!] Invalid ID. Enter a numeric Vehicle ID, or 0 to go back.\n");
                        Console.ResetColor();
                        Pause();
                        continue;
                    }

                    Vehicle vehicleToRemove = vehicleList.FirstOrDefault(v => v.vehicleID == vehicleID);
                    if (vehicleToRemove == null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[!] Vehicle ID not found. Please select an ID from the list.\n");
                        Console.ResetColor();
                        Pause();
                        continue;
                    }

                    bool isAssigned = DriverManager.GetDrivers().Any(driver =>
                        driver.GetAssignedVehicle() != null && driver.GetAssignedVehicle().vehicleID == vehicleID);
                    bool isInActiveTrip = DriverManager.GetDrivers().Any(driver =>
                        driver.GetCurrentTrip() != null && driver.GetCurrentTrip().vehicleID == vehicleID &&
                        driver.GetCurrentTrip().IsActive());

                    if (isAssigned || isInActiveTrip)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[!] Cannot remove this vehicle because it is assigned to a driver or used in an active trip.\n");
                        Console.ResetColor();
                        Pause();
                        continue;
                    }

                    vehicleList.Remove(vehicleToRemove);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("[+] Vehicle successfully removed!\n");
                    Console.ResetColor();
                    Pause();
                }
            }
            public void UpdateVehicle()
            {
                Console.Clear();
                ShowLguSection("UPDATE VEHICLE");
                if (vehicleList.Count == 0)
                {
                    Console.WriteLine("You currently have no vehicles registered.\n");
                    return;
                }

                while (true)
                {
                    Console.Clear();
                    ShowLguSection("UPDATE VEHICLE");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.WriteLine("|                     YOUR VEHICLES                        |");
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.ResetColor();

                    foreach (Vehicle vehicle in vehicleList)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine(vehicle.GetSummary());
                        Console.ResetColor();
                    }

                    Console.Write("\nEnter Vehicle ID to update (or 0 to go back): ");
                    string idInput = Console.ReadLine() ?? "";

                    if (idInput.ToUpper() == "0")
                    {
                        return;
                    }

                    if (!int.TryParse(idInput, out int vehicleID))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[!] Invalid ID. Enter a numeric Vehicle ID, or 0 to go back.");
                        Console.ResetColor();
                        Pause();
                        continue;
                    }

                    Vehicle selectedVehicle = vehicleList.FirstOrDefault(
                        v => v.vehicleID == vehicleID
                    );

                    if (selectedVehicle == null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[!] Vehicle ID not found. Please select an ID from the list.\n");
                        Console.ResetColor();
                        Pause();
                        continue;
                    }

                    selectedVehicle.Update();
                    return;
                }
            }

            public void ViewCompletedOrders()
            {
                while (true)
                {
                    Console.Clear();
                    ShowLguSection("COMPLETED ORDERS");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("===== COMPLETED ORDERS =====");
                    Console.ResetColor();

                    bool found = false;

                    foreach (Order order in OrderManager.GetOrders())
                    {
                        if (order.GetLGUID() == userID &&
                            order.GetOrderStatus() == "Completed")
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine(order.GetSummary());
                            Console.ResetColor();
                            Console.WriteLine("----------------------------");
                            found = true;
                        }
                    }

                    if (!found)
                    {
                        Console.WriteLine("You currently have no completed orders.\n");
                        return;
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine("============================");

                    Console.ResetColor();
                    Console.WriteLine("1. Manage Transaction and Payment");
                    Console.WriteLine("2. Exit");
                    Console.Write("Choose an option: ");

                    string choice = Console.ReadLine() ?? "";
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            ManageTransactionPayment();
                            break;

                        case "2":
                            return;

                        default:
                            Console.WriteLine("Invalid option. Please enter 1 or 2.\n");
                            break;
                    }
                    Pause();

                }
            }
            public void ManageTransactionPayment()
            {
                Console.Clear();
                ShowLguSection("TRANSACTION AND PAYMENT");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("===== TRANSACTION MANAGEMENT =====");
                Console.ResetColor();

                List<Order> completedOrders = OrderManager.GetOrders()
                    .Where(order => order.GetLGUID() == userID &&
                                    order.GetOrderStatus() == "Completed")
                    .ToList();

                if (completedOrders.Count == 0)
                {
                    Console.WriteLine("You have no completed orders.\n");
                    return;
                }

                foreach (Order order in completedOrders)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine(order.GetSummary());
                    Console.ResetColor();
                    Console.WriteLine("----------------------------");
                }

                Console.Write("Enter Order ID to manage (or 0 to go back): ");
                string input = Console.ReadLine() ?? "";

                if (input.ToUpper() == "0")
                {
                    return;
                }

                if (!int.TryParse(input, out int selectedID))
                {
                    Console.WriteLine("Invalid Order ID.\n");
                    return;
                }

                Order selectedOrder = completedOrders.FirstOrDefault(
                    order => order.GetOrderID() == selectedID
                );

                if (selectedOrder == null)
                {
                    Console.WriteLine("Order not found in your completed orders.\n");
                    return;
                }

                Transaction selectedTransaction = TransactionManager.GetTransactions()
                    .FirstOrDefault(
                        transaction => transaction.GetOrderID() == selectedOrder.GetOrderID()
                    );

                if (selectedTransaction == null)
                {
                    Console.WriteLine("No transaction found for this order.\n");
                    return;
                }

                Console.WriteLine("\n===== TRANSACTION DETAILS =====");
                Console.WriteLine($"Transaction ID: {selectedTransaction.GetTransactionID()}");
                Console.WriteLine($"Order ID: {selectedTransaction.GetOrderID()}");
                Console.WriteLine($"Product Amount: PHP {selectedTransaction.GetProductAmount():N2}");
                Console.WriteLine($"Transport Fee: PHP {selectedTransaction.GetTransportFee():N2}");
                Console.WriteLine($"Total Amount: PHP {selectedTransaction.GetTotalAmount():N2}");
                Console.WriteLine($"Payment Method: {selectedTransaction.GetPaymentMethod()}");
                Console.WriteLine($"Payment Status: {selectedTransaction.GetPaymentStatus()}");
                Console.WriteLine($"Transaction Date: {selectedTransaction.GetTransactionDate():dd/MM/yyyy hh:mm tt}");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("===============================\n");
                Console.ResetColor();

                if (selectedTransaction.GetPaymentStatus() == "Paid")
                {
                    Console.WriteLine("This transaction has already been paid.\n");
                    return;
                }

                Console.WriteLine("1. Record Payment");
                Console.WriteLine("2. Back");
                Console.Write("Choose an option: ");

                string paymentChoice = Console.ReadLine() ?? "";

                if (paymentChoice == "2")
                {
                    return;
                }

                if (paymentChoice != "1")
                {
                    Console.WriteLine("Invalid option.\n");
                    return;
                }

                Console.WriteLine("\n===== PAYMENT METHOD =====");
                Console.WriteLine("1. Cash");
                Console.WriteLine("2. Bank Transfer");
                Console.WriteLine("3. E-Wallet");
                Console.Write("Choose payment method: ");

                string methodChoice = Console.ReadLine() ?? "";

                string paymentMethod;

                switch (methodChoice)
                {
                    case "1":
                        paymentMethod = "Cash";
                        break;

                    case "2":
                        paymentMethod = "Bank Transfer";
                        break;

                    case "3":
                        paymentMethod = "E-Wallet";
                        break;

                    default:
                        Console.WriteLine("Invalid payment method.\n");
                        return;
                }

                if (!selectedTransaction.SetPaymentMethod(paymentMethod))
                {
                    Console.WriteLine("Unable to set payment method.\n");
                    return;
                }
            }

        }
        public class LGURepository
        {
            private static List<LGU> lguList = new List<LGU>();

            private static string filePath = "LGUs.txt";

            public static void Initialize()
            {
                if (!File.Exists(filePath))
                {
                    string[] defaultLGUs =
                    {
                "1,Las Pinas City,09123456789,laspinas@email.com,password123,137601,Las Pinas,LGU",
                "2,Muntinlupa City,09123456788,muntinlupa@email.com,password123,137603,Muntinlupa,LGU",
                "3,Paranaque City,09123456787,paranaque@email.com,password123,137604,Paranaque,LGU",
                "4,Malabon City,09170000004,malabon@example.com,TestPass123,1380400000,Malabon City,LGU",
                "5,Mandaluyong City,09170000005,mandaluyong@example.com,TestPass123,1380500000,Mandaluyong City,LGU",
                "6,Manila City,09170000006,manila@example.com,TestPass123,1380600000,Manila City,LGU",
                "7,Marikina City,09170000007,marikina@example.com,TestPass123,1380700000,Marikina City,LGU",
                "8,Muntinlupa City,09170000008,muntinlupa@example.com,TestPass123,1380800000,Muntinlupa City,LGU",
                "9,Navotas City,09170000009,navotas@example.com,TestPass123,1380900000,Navotas City,LGU",
                "10,Paranaque City,09170000010,paranaque@example.com,TestPass123,1381000000,Paranaque City,LGU"
            };

                    File.WriteAllLines(filePath, defaultLGUs);
                }

                LoadLGUs();
            }

            public static void LoadLGUs()
            {
                lguList.Clear();

                if (!File.Exists(filePath))
                {
                    Console.WriteLine("LGU file not found.");
                    return;
                }

                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] parts = line.Split(',');

                    if (parts.Length != 8 ||
                        !int.TryParse(parts[0], out int lguID))
                    {
                        continue;
                    }

                    LGU newLGU = new LGU(
                        lguID,
                        parts[1],
                        parts[2],
                        parts[3],
                        parts[4],
                        parts[5],
                        parts[6],
                        parts[7]
                    );

                    lguList.Add(newLGU);
                }
            }

            public static IReadOnlyList<LGU> GetLGUs()
            {
                return lguList.AsReadOnly();
            }
        }
        public class Vehicle
        {
            public int lguID { get; private set; }
            public int vehicleID { get; private set; }
            public string plateNumber { get; private set; }
            public string model { get; private set; }
            public string vehicleType { get; private set; }
            public decimal capacity { get; private set; }
            public string vehicleStatus { get; private set; }

            public Vehicle(int lguID, int vehicleID, string plateNumber,
                string model, string vehicleType, decimal capacity,
                string vehicleStatus)
            {
                this.lguID = lguID;
                this.vehicleID = vehicleID;
                this.plateNumber = plateNumber;
                this.model = model;
                this.vehicleType = vehicleType;
                this.capacity = capacity;
                this.vehicleStatus = vehicleStatus;
            }

            public string GetSummary()
            {
                return $"ID: {vehicleID} | Plate: {plateNumber} | " +
                       $"Model: {model} | Type: {vehicleType} | " +
                       $"Capacity: {capacity}kg | Status: {vehicleStatus}";
            }
            public void Update()
            {
                while (true)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("+==========================================================+");
                    Console.WriteLine("|                    TILLERS TILL THE END                  |");
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.WriteLine("|                    EDIT VEHICLE DETAILS                  |");
                    Console.WriteLine("+==========================================================+");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("|                 ________________________                 |");
                    Console.WriteLine("|                |      VEHICLE UNIT      |                |");
                    Console.WriteLine("|                |________________________|                |");
                    Console.WriteLine("|                    O              O                      |");
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.WriteLine($"|  VEHICLE ID: {vehicleID,-43}|");
                    Console.WriteLine($"|  PLATE: {plateNumber,-48}|");
                    Console.WriteLine($"|  MODEL: {model,-48}|");
                    Console.WriteLine($"|  TYPE: {vehicleType,-49}|");
                    Console.WriteLine($"|  CAPACITY: {(capacity + "kg"),-45}|");
                    Console.WriteLine($"|  STATUS: {vehicleStatus,-50}|");
                    Console.WriteLine("+----------------------------------------------------------+");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("|                    SELECT FIELD TO EDIT                   |");
                    Console.WriteLine("+==========================================================+");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("|  [1]  Plate Number                                        |");
                    Console.WriteLine("|  [2]  Vehicle Model                                       |");
                    Console.WriteLine("|  [3]  Vehicle Type                                        |");
                    Console.WriteLine("|  [4]  Capacity (in KG)                                    |");
                    Console.WriteLine("|  [0]  Back to Vehicle Menu                                |");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("+==========================================================+");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("  Select field to edit: ");
                    Console.ResetColor();
                    string choice = Console.ReadLine() ?? "";
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            Console.Write($"Current Plate Number: {plateNumber}\nEnter new Plate Number (or 0 to cancel): ");
                            string newPlate = Console.ReadLine() ?? "";
                            if (newPlate.Trim().ToUpper() == "0") break;
                            if (string.IsNullOrWhiteSpace(newPlate)) { ShowVehicleEditError("Invalid plate number."); break; }
                            if (ConfirmUpdate("Plate Number", plateNumber, newPlate.Trim())) plateNumber = newPlate.Trim();
                            break;
                        case "2":
                            Console.Write($"Current Model: {model}\nEnter new Model (or 0 to cancel): ");
                            string newModel = Console.ReadLine() ?? "";
                            if (newModel.Trim().ToUpper() == "0") break;
                            if (string.IsNullOrWhiteSpace(newModel)) { ShowVehicleEditError("Invalid model."); break; }
                            if (ConfirmUpdate("Vehicle Model", model, newModel.Trim())) model = newModel.Trim();
                            break;
                        case "3":
                            Console.Write($"Current Type: {vehicleType}\nEnter new Type (or 0 to cancel): ");
                            string newType = Console.ReadLine() ?? "";
                            if (newType.Trim().ToUpper() == "0") break;
                            if (string.IsNullOrWhiteSpace(newType)) { ShowVehicleEditError("Invalid vehicle type."); break; }
                            if (ConfirmUpdate("Vehicle Type", vehicleType, newType.Trim())) vehicleType = newType.Trim();
                            break;
                        case "4":
                            Console.Write($"Current Capacity: {capacity}kg\nEnter new Capacity in KG (or 0 to cancel): ");
                            string capacityInput = Console.ReadLine() ?? "";
                            if (capacityInput.Trim().ToUpper() == "0") break;
                            if (!decimal.TryParse(capacityInput, out decimal newCapacity) || newCapacity <= 0)
                            {
                                ShowVehicleEditError("Invalid capacity. Enter a number greater than 0.");
                                break;
                            }
                            if (ConfirmUpdate("Capacity", $"{capacity}kg", $"{newCapacity}kg")) capacity = newCapacity;
                            break;
                        case "0":
                            return;
                        default:
                            ShowVehicleEditError("Invalid option. Please enter 1 to 4, or 0 to go back.");
                            break;
                    }
                    Pause();
                }
            }

            private void ShowVehicleEditError(string message)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n  [!] " + message + "\n");
                Console.ResetColor();
            }

            private bool ConfirmUpdate(string fieldName, string oldValue, string newValue)
            {
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($"\nConfirm change {fieldName} from '{oldValue}' to '{newValue}'? ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("(Y/N): ");
                    Console.ResetColor();
                    string confirm = (Console.ReadLine() ?? "").Trim().ToUpper();
                    if (confirm == "Y")
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"[+] {fieldName} successfully updated!\n");
                        Console.ResetColor();
                        return true;
                    }
                    else if (confirm == "N")
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.WriteLine("Update cancelled.\n");
                        Console.ResetColor();
                        return false;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("[!] Please enter Y or N.");
                        Console.ResetColor();
                    }
                }
            }
            public void SetVehicleStatus(string status)
            {
                vehicleStatus = status;
            }
        }

        //in one trip there can be multiple orders. Trip has a list of orders. Add and remove orders to the trip
        public class Driver : User
        {
            private void ShowDriverSection(string title)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("+==========================================================+");
                Console.WriteLine("|                    TILLERS TILL THE END                  |");
                Console.WriteLine("+----------------------------------------------------------+");
                Console.WriteLine("| " + title.PadRight(57) + "|");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("|                 ______________________                   |");
                Console.WriteLine("|            ____/|_||_||_||_||_||_||_\\`.__               |");
                Console.WriteLine("|           (     DELIVERY AND TRANSPORT    _\\             |");
                Console.WriteLine("|            `--(O)-------------------(O)--'                |");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("+==========================================================+");
                Console.ResetColor();
            }


            private Trip currentTrip = null;
            private string driverLicense;
            private Vehicle assignedVehicle;
            int lguID;
            private List<Trip> tripList = new List<Trip>();
            private static int nextTrip = 1;

            public Driver(int userID, string name, string contactNumber, string email,
                string password, string driverLicense, int lguID, string role) : base(userID, name, contactNumber, email, password, role)
            {
                this.driverLicense = driverLicense;
                this.lguID = lguID;
                DriverManager.AddDriver(this);
            }
            public Vehicle GetAssignedVehicle()
            {
                return assignedVehicle;
            }
            public Trip GetCurrentTrip()
            {
                return currentTrip;
            }
            public void DriverMenu()
            {
                IReadOnlyList<LGU> lguList = LGURepository.GetLGUs();

                LGU assignedLGU = null;

                foreach (LGU lgu in lguList)
                {
                    if (lgu.GetUserID() == lguID)
                    {
                        assignedLGU = lgu;
                        break;
                    }
                }

                if (assignedLGU == null)
                {
                    Console.WriteLine("Assigned LGU not found.\n");
                    return;
                }

                List<Vehicle> vehicleList = assignedLGU.GetVehicleList();

                while (true)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("╔═════════════════════════════════════════════════════════════════════╗");
                    Console.WriteLine("║                       TILLERS TILL THE END                          ║");
                    Console.WriteLine("╠═════════════════════════════════════════════════════════════════════╣");
                    Console.WriteLine("║                           DRIVER PORTAL                             ║");
                    Console.WriteLine("║                                                                     ║");
                    Console.WriteLine("║             _________                                               ║");
                    Console.WriteLine("║        ____/|_||_||_\\`.__                                           ║");
                    Console.WriteLine("║       (    _    _    _ _\\                                           ║");
                    Console.WriteLine("║       =`-(_)--(_)--(_)-'                                            ║");
                    Console.WriteLine("╠═════════════════════════════════════════════════════════════════════╣");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("║  [1]  View Vehicle                                                   ║");
                    Console.WriteLine("║  [2]  View Orders                                                    ║");
                    Console.WriteLine("║  [3]  View Trip Details                                              ║");
                    Console.WriteLine("║  [0]  Exit                                                           ║");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("╚═════════════════════════════════════════════════════════════════════╝");
                    Console.ResetColor();
                    Console.Write("  Enter your choice: ");

                    string choice = Console.ReadLine() ?? "";
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            ViewVehicle(vehicleList);
                            break;

                        case "2":
                            ViewOrders();
                            break;

                        case "3":
                            ViewTripDetails();
                            break;

                        case "0":
                            Console.WriteLine("Exiting Driver Management...");
                            return;

                        default:
                            Console.WriteLine("Invalid option. Please enter 1 to 3, or 0 to exit.\n");
                            break;
                    }
                    Pause();

                }
            }

            //VehicleMenu
            public void ViewVehicle(List<Vehicle> vehicleList)
            {
                while (true)
                {
                    Console.Clear();
                    ShowDriverSection("YOUR VEHICLE");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("╔══════════════════════════════════════════════╗");
                    Console.WriteLine("║                  YOUR VEHICLE                ║");
                    Console.WriteLine("╠══════════════════════════════════════════════╣");
                    Console.ResetColor();

                    if (assignedVehicle == null)
                    {
                        Console.WriteLine("You currently have no vehicle assigned.\n");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine(assignedVehicle.GetSummary());
                        Console.ResetColor();
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("╠══════════════════════════════════════════════╣");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("║  [1]  Select Vehicle                         ║");
                    Console.WriteLine("║  [2]  Release Vehicle                        ║");
                    Console.WriteLine("║  [0]  Back                                   ║");
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("╚══════════════════════════════════════════════╝");
                    Console.ResetColor();
                    Console.Write("  Enter your choice: ");

                    string choice = Console.ReadLine() ?? "";
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            SelectVehicle(vehicleList);
                            break;

                        case "2":
                            ReleaseVehicle();
                            break;

                        case "0":
                            Console.WriteLine("Returning to Driver Menu...");
                            return;

                        default:
                            Console.WriteLine("Invalid option. Please enter 1 or 2, or 0 to go back.\n");
                            break;
                    }
                    Pause();

                }
            }
            public void SelectVehicle(List<Vehicle> vehicleList)
            {
                Console.Clear();
                ShowDriverSection("SELECT VEHICLE");
                if (assignedVehicle != null)
                {
                    Console.WriteLine("You already have a vehicle selected. Release it first.\n");
                    return;
                }
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("===== AVAILABLE VEHICLES =====");
                Console.ResetColor();

                List<Vehicle> availableVehicles = new List<Vehicle>();

                foreach (Vehicle vehicle in vehicleList)
                {
                    if (vehicle.vehicleStatus == "Available")
                    {
                        availableVehicles.Add(vehicle);
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine(vehicle.GetSummary());
                        Console.ResetColor();
                    }
                }

                if (availableVehicles.Count == 0)
                {
                    Console.WriteLine("No available vehicles.\n");
                    return;
                }

                Console.Write("\nEnter Vehicle ID: ");

                if (!int.TryParse(Console.ReadLine(), out int selectedID))
                {
                    Console.WriteLine("Invalid Vehicle ID.\n");
                    return;
                }

                Vehicle selectedVehicle = null;

                foreach (Vehicle vehicle in availableVehicles)
                {
                    if (vehicle.vehicleID == selectedID)
                    {
                        selectedVehicle = vehicle;
                        break;
                    }
                }

                if (selectedVehicle == null)
                {
                    Console.WriteLine("Vehicle not found.\n");
                    return;
                }

                assignedVehicle = selectedVehicle;
                assignedVehicle.SetVehicleStatus("Unavailable");

                Console.WriteLine("Vehicle successfully selected!\n");
            }
            public void ReleaseVehicle()
            {
                Console.Clear();
                ShowDriverSection("RELEASE VEHICLE");
                if (assignedVehicle == null)
                {
                    Console.WriteLine("You currently have no vehicle selected.\n");
                    return;
                }

                if (currentTrip != null && currentTrip.IsActive())
                {
                    Console.WriteLine("You cannot release your vehicle while you have an active trip.\n");
                    return;
                }

                assignedVehicle.SetVehicleStatus("Available");
                assignedVehicle = null;

                Console.WriteLine("Vehicle successfully released!\n");
            }

            //ViewOrderMenu
            public void ViewOrders()
            {
                while (true)
                {
                    Console.Clear();
                    ShowDriverSection("AVAILABLE ORDERS");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("===== AVAILABLE ORDERS =====");
                    Console.ResetColor();

                    List<Order> orders = OrderManager.GetOrders();

                    bool found = false;

                    foreach (Order order in orders)
                    {
                        if (order.GetLGUID() == lguID &&
                            order.GetOrderStatus() == "Processing")
                        {
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            Console.WriteLine(order.GetSummary());
                            Console.ResetColor();
                            Console.WriteLine("----------------------------");
                            found = true;
                        }
                    }

                    if (!found)
                    {
                        Console.WriteLine("There are currently no available orders.\n");
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine("============================");

                    Console.ResetColor();
                    Console.WriteLine("1. Accept Order");
                    Console.WriteLine("2. Exit");

                    Console.Write("Choose an option: ");
                    string choice = Console.ReadLine() ?? "";
                    Console.WriteLine();

                    switch (choice)
                    {
                        case "1":
                            if (found)
                            {
                                AcceptOrders();
                            }
                            else
                            {
                                Console.WriteLine("There are no available orders to accept.\n");
                            }
                            break;

                        case "2":
                            Console.WriteLine("Exiting...");
                            return;

                        default:
                            Console.WriteLine("Invalid option.\n");
                            break;
                    }
                    Pause();

                }
            }
            public void AcceptOrders()
            {
                Console.Clear();
                ShowDriverSection("MANAGE ORDERS");
                if (assignedVehicle == null)
                {
                    Console.WriteLine("Please select a vehicle first.\n");
                    return;
                }

                if (currentTrip != null &&
                    currentTrip.GetTripStatus() != "Preparing")
                {
                    Console.WriteLine("You already have a trip in progress.\n");
                    return;
                }

                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine("===== AVAILABLE ORDERS =====");

                Console.ResetColor();

                bool found = false;

                foreach (Order order in OrderManager.GetOrders())
                {
                    if (order.GetLGUID() == lguID &&
                        order.GetOrderStatus() == "Processing")
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine(order.GetSummary());
                        Console.ResetColor();
                        Console.WriteLine("----------------------------");
                        found = true;
                    }
                }

                if (!found)
                {
                    Console.WriteLine("There are no available orders to accept.\n");
                    return;
                }

                Console.Write("Enter Order ID to accept (or 0 to go back): ");
                string input = Console.ReadLine() ?? "";

                if (input.ToUpper() == "0")
                {
                    return;
                }

                if (!int.TryParse(input, out int selectedID))
                {
                    Console.WriteLine("Invalid Order ID.\n");
                    return;
                }

                Order selectedOrder = OrderManager.GetOrders().FirstOrDefault(
                    order => order.GetOrderID() == selectedID &&
                             order.GetLGUID() == lguID &&
                             order.GetOrderStatus() == "Processing"
                );

                if (selectedOrder == null)
                {
                    Console.WriteLine("Order not found or unavailable.\n");
                    return;
                }

                bool newTripCreated = false;
                Trip targetTrip = currentTrip;

                if (targetTrip == null)
                {
                    targetTrip = new Trip(
                        nextTrip,
                        userID,
                        assignedVehicle.vehicleID,
                        (double)assignedVehicle.capacity,
                        DateTime.MinValue,
                        DateTime.MinValue,
                        0,
                        "Preparing"
                    );

                    newTripCreated = true;
                }

                // Assign the driver first
                if (!selectedOrder.AssignDriver(userID, targetTrip.tripID))
                {
                    Console.WriteLine("Unable to assign order.\n");
                    return;
                }

                // Add the assigned order to the trip
                if (!targetTrip.AddOrder(selectedOrder))
                {
                    selectedOrder.RemoveDriverAssignment(userID, targetTrip.tripID);

                    Console.WriteLine(
                        "Unable to add order. Check the remaining vehicle capacity.\n"
                    );

                    return;
                }

                if (newTripCreated)
                {
                    currentTrip = targetTrip;
                    tripList.Add(currentTrip);
                    nextTrip++;
                }

                Console.WriteLine("\nOrder successfully added to your trip!");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("==============================");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(selectedOrder.GetSummary());
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(currentTrip.GetSummary());
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("==============================\n");
                Console.ResetColor();
            }

            //ViewTripDetails Menu
            public void ViewTripDetails()
            {
                while (true)
                {
                    Console.Clear();
                    ShowDriverSection("TRIP DETAILS");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("===== YOUR TRIPS =====");
                    Console.ResetColor();

                    if (tripList.Count == 0)
                    {
                        Console.WriteLine("You currently have no trips.\n");
                        return;
                    }

                    foreach (Trip trip in tripList)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine(trip.GetSummary());
                        Console.ResetColor();
                        Console.WriteLine("----------------------------");
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine("======================");

                    Console.ResetColor();
                    Console.Write("Enter Trip ID to view details (or 0 to go back): ");

                    string input = Console.ReadLine() ?? "";

                    if (input.ToUpper() == "0")
                    {
                        return;
                    }

                    if (!int.TryParse(input, out int selectedID))
                    {
                        Console.WriteLine("Invalid Trip ID.\n");
                        continue;
                    }

                    Trip selectedTrip = tripList.FirstOrDefault(
                        trip => trip.tripID == selectedID
                    );

                    if (selectedTrip == null)
                    {
                        Console.WriteLine("Trip not found.\n");
                        continue;
                    }

                    while (true)
                    {
                        Console.WriteLine("\n===== TRIP DETAILS =====");
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine(selectedTrip.GetSummary());
                        Console.ResetColor();

                        Console.WriteLine("\n===== ORDERS IN THIS TRIP =====");

                        List<Order> orders = selectedTrip.GetOrders();

                        if (orders.Count == 0)
                        {
                            Console.WriteLine("There are no orders in this trip.");
                        }
                        else
                        {
                            foreach (Order order in orders)
                            {
                                Console.ForegroundColor = ConsoleColor.Cyan;
                                Console.WriteLine(order.GetSummary());
                                Console.ResetColor();
                                Console.WriteLine("----------------------------");
                            }
                        }

                        if (selectedTrip != currentTrip)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("========================");
                            Console.ResetColor();
                            Console.WriteLine("1. Back");
                            Console.Write("Choose an option: ");

                            string backChoice = Console.ReadLine() ?? "";

                            if (backChoice == "1")
                            {
                                return;
                            }

                            Console.WriteLine("Invalid option.\n");
                            continue;
                        }

                        Console.ForegroundColor = ConsoleColor.Yellow;

                        Console.WriteLine("========================");

                        Console.ResetColor();
                        Console.WriteLine("1. Remove Orders");
                        Console.WriteLine("2. Start Trip");
                        Console.WriteLine("3. End Trip");
                        Console.WriteLine("4. Back");
                        Console.Write("Choose an option: ");

                        string choice = Console.ReadLine() ?? "";
                        Console.WriteLine();

                        switch (choice)
                        {
                            case "1":
                                RemoveOrders();
                                break;

                            case "2":
                                StartTrip();
                                break;

                            case "3":
                                EndTrip();
                                break;

                            case "4":
                                return;

                            default:
                                Console.WriteLine("Invalid option. Please enter 1 to 3, or 0 to exit.\n");
                                break;
                        }
                        Pause();

                    }
                }
            }
            public void RemoveOrders()
            {
                Console.Clear();
                ShowDriverSection("REMOVE ORDERS FROM TRIP");
                if (currentTrip == null ||
                    currentTrip.GetTripStatus() != "Preparing")
                {
                    Console.WriteLine("You currently have no preparing trip.\n");
                    return;
                }

                List<Order> orders = currentTrip.GetOrders();

                if (orders.Count == 0)
                {
                    Console.WriteLine("Your trip currently has no orders.\n");
                    return;
                }

                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine("===== YOUR TRIP ORDERS =====");

                Console.ResetColor();

                foreach (Order order in orders)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine(order.GetSummary());
                    Console.ResetColor();
                    Console.WriteLine("----------------------------");
                }

                Console.Write("Enter Order ID to remove (or 0 to go back): ");
                string input = Console.ReadLine() ?? "";

                if (input.ToUpper() == "0")
                {
                    return;
                }

                if (!int.TryParse(input, out int selectedID))
                {
                    Console.WriteLine("Invalid Order ID.\n");
                    return;
                }

                if (currentTrip.RemoveOrder(selectedID))
                {
                    Console.WriteLine("\nOrder successfully removed from your trip!");
                    Console.WriteLine("The order is now available for another Driver under your LGU.\n");
                }
                else
                {
                    Console.WriteLine("Order not found or cannot be removed.\n");
                }
            }
            public void StartTrip()
            {
                Console.Clear();
                ShowDriverSection("START TRIP");
                if (currentTrip == null ||
                    currentTrip.GetTripStatus() != "Preparing")
                {
                    Console.WriteLine("You currently have no preparing trip.\n");
                    return;
                }

                if (currentTrip.GetOrders().Count == 0)
                {
                    Console.WriteLine("Your trip has no orders to start.\n");
                    return;
                }

                currentTrip.StartStatus();

                if (currentTrip.GetTripStatus() != "Ongoing")
                {
                    Console.WriteLine("Unable to start trip.\n");
                    return;
                }

                foreach (Order order in currentTrip.GetOrders())
                {
                    order.SetOrderStatus("Ongoing");
                }

                Console.WriteLine("Trip successfully started!\n");
            }
            public void EndTrip()
            {
                Console.Clear();
                ShowDriverSection("COMPLETE TRIP");
                if (currentTrip == null ||
                    currentTrip.GetTripStatus() != "Ongoing")
                {
                    Console.WriteLine("You currently have no ongoing trip.\n");
                    return;
                }

                currentTrip.EndStatus();

                int transactionsCreated = 0;

                foreach (Order order in currentTrip.GetOrders())
                {
                    order.SetOrderStatus("Completed");

                    if (TransactionManager.CreateTransaction(order))
                    {
                        transactionsCreated++;
                    }
                }

                if (assignedVehicle != null)
                {
                    assignedVehicle.SetVehicleStatus("Available");
                    assignedVehicle = null;
                }

                Console.WriteLine("Trip successfully completed!");
                Console.WriteLine("All orders have been marked as completed.");
                Console.WriteLine($"{transactionsCreated} transaction(s) created.");
                Console.WriteLine("Vehicle has been released.\n");

                currentTrip = null;
            }

        }
        public class DriverManager
        {
            private static List<Driver> driverList = new List<Driver>();

            public static void AddDriver(Driver driver)
            {
                driverList.Add(driver);
            }

            public static List<Driver> GetDrivers()
            {
                return driverList;
            }
        }
        public class Trip
        {
            private List<Order> tripList = new List<Order>();
            public int tripID { get; private set; }
            public int driverID { get; private set; }
            public int vehicleID { get; private set; }
            public double availableCapacity { get; private set; }
            public DateTime departureDate { get; private set; }
            public DateTime arrivalDate { get; private set; }
            public int ordersCount { get; private set; } = 0;
            public string tripStatus { get; private set; }

            public Trip(int tripID, int driverID, int vehicleID, double availableCapacity, DateTime departureDate, DateTime arrivalDate, int ordersCount, string tripStatus)
            {
                this.tripID = tripID;
                this.driverID = driverID;
                this.vehicleID = vehicleID;
                this.availableCapacity = availableCapacity;
                this.departureDate = departureDate;
                this.arrivalDate = arrivalDate;
                this.ordersCount = ordersCount;
                this.tripStatus = tripStatus;
            }

            //getters
            public string GetSummary()
            {
                return $"Trip ID: {tripID}\n" +
                       $"Driver ID: {driverID}\n" +
                       $"Available Capacity: {availableCapacity} kg\n" +
                       $"Departure Date: {departureDate:d}\n" +
                       $"Arrival Date: {arrivalDate:d}\n" +
                       $"Number of Orders: {ordersCount:d}\n" +
                       $"Status: {tripStatus}";
            }
            public List<Order> GetOrders()
            {
                return new List<Order>(tripList);
            }
            public int GetVehicleID()
            {
                return vehicleID;
            }
            public string GetTripStatus()
            {
                return tripStatus;
            }

            //capacity handling
            public bool AddOrder(Order order)
            {
                if (order == null || tripStatus != "Preparing")
                {
                    return false;
                }

                if (order.GetOrderStatus() != "Accepted" ||
                    order.GetDriverID() != driverID ||
                    order.GetTripID() != tripID)
                {
                    return false;
                }

                if (tripList.Any(o => o.GetOrderID() == order.GetOrderID()))
                {
                    return false;
                }

                double quantity = order.GetQuantityOrdered();

                if (quantity <= 0 || quantity > availableCapacity)
                {
                    return false;
                }

                tripList.Add(order);
                availableCapacity -= quantity;
                ordersCount++;

                return true;
            }
            public bool RemoveOrder(int orderID)
            {
                if (tripStatus != "Preparing")
                {
                    return false;
                }

                Order selectedOrder = tripList.FirstOrDefault(
                    order => order.GetOrderID() == orderID
                );

                if (selectedOrder == null)
                {
                    return false;
                }

                // Clear the Driver and Trip assignments
                if (!selectedOrder.RemoveDriverAssignment(driverID, tripID))
                {
                    return false;
                }

                // Restore vehicle capacity
                availableCapacity += selectedOrder.GetQuantityOrdered();
                ordersCount--;

                // Remove order from Trip
                tripList.Remove(selectedOrder);

                return true;
            }
            public bool IsActive()
            {
                return tripStatus == "Preparing" ||
                       tripStatus == "Ongoing";
            }

            //changing trip status
            public void StartStatus()
            {
                if (tripStatus == "Preparing" && ordersCount > 0)
                {
                    tripStatus = "Ongoing";
                    departureDate = DateTime.Now;
                }
            }
            public void EndStatus()
            {
                if (tripStatus == "Ongoing")
                {
                    tripStatus = "Completed";
                    arrivalDate = DateTime.Now;
                }
            }
        }

        public class Order
        {
            private int orderID;
            private int harvesterID;
            private int? driverID;
            private int? lguID = null;
            private int? tripID;
            private int produceID;
            private double quantityOrdered;
            private decimal totalPrice;
            private string orderStatus;
            private DateTime orderDate;
            private DateTime? deliveryDate;
            private string originLocation;
            private string destinationLocation;

            public Order(
                int orderID, int harvesterID, int produceID, double quantityOrdered, decimal totalPrice,
                string orderStatus, DateTime orderDate, string originLocation, string destinationLocation)
            {
                this.orderID = orderID;
                this.harvesterID = harvesterID;
                this.produceID = produceID;
                this.quantityOrdered = quantityOrdered;
                this.totalPrice = totalPrice;
                this.orderStatus = orderStatus;
                this.orderDate = orderDate;
                this.originLocation = originLocation;
                this.destinationLocation = destinationLocation;
            }

            public int GetOrderID()
            {
                return orderID;
            }
            public string GetOrderStatus()
            {
                return orderStatus;
            }
            public decimal GetTotalPrice()
            {
                return totalPrice;
            }
            public void SetOrderStatus(string status)
            {
                orderStatus = status;
            }

            //Harvester things
            public int GetHarvesterID()
            {
                return harvesterID;
            }
            public int GetProduceID()
            {
                return produceID;
            }
            public double GetQuantityOrdered()
            {
                return quantityOrdered;
            }

            //LGU things
            public bool AcceptByLGU()
            {
                if (orderStatus != "Available")
                {
                    return false;
                }

                orderStatus = "Processing";
                return true;
            }
            public int? GetLGUID()
            {
                return lguID;
            }
            public bool AssignToLGU(int selectedLGUID, string selectedDestination)
            {
                if (orderStatus != "Available" ||
                    lguID != null ||
                    string.IsNullOrWhiteSpace(selectedDestination))
                {
                    return false;
                }

                lguID = selectedLGUID;
                destinationLocation = selectedDestination;
                orderStatus = "Processing";

                return true;
            }
            public bool ReleaseByLGU(int selectedLGUID)
            {
                if (lguID != selectedLGUID ||
                    orderStatus != "Processing")
                {
                    return false;
                }

                lguID = null;
                destinationLocation = "Waiting";
                orderStatus = "Available";

                return true;
            }

            //driver things
            public int? GetDriverID()
            {
                return driverID;
            }
            public int? GetTripID()
            {
                return tripID;
            }
            public bool AssignDriver(int driverID, int tripID)
            {
                if (orderStatus != "Processing" ||
                    this.driverID != null ||
                    this.tripID != null)
                {
                    return false;
                }

                this.driverID = driverID;
                this.tripID = tripID;
                orderStatus = "Accepted";

                return true;
            }
            public bool RemoveDriverAssignment(int selectedDriverID, int selectedTripID)
            {
                if (driverID != selectedDriverID ||
                    tripID != selectedTripID ||
                    orderStatus != "Accepted")
                {
                    return false;
                }

                driverID = null;
                tripID = null;
                orderStatus = "Processing";

                return true;
            }


            public string GetSummary()
            {
                return $"Order ID: {orderID}\n" +
                       $"Harvester ID: {harvesterID}\n" +
                       $"Produce ID: {produceID}\n" +
                       $"Quantity Ordered: {quantityOrdered}\n" +
                       $"Total Price: {totalPrice:C}\n" +
                       $"Order Status: {orderStatus}\n" +
                       $"Order Date: {orderDate:d}\n" +
                       $"Origin: {originLocation}\n" +
                       $"Destination: {destinationLocation}";
            }
            public bool Cancel()
            {
                TimeSpan timeDifference = DateTime.Now - orderDate;

                if (timeDifference.TotalDays > 3)
                {
                    return false;
                }

                if (orderStatus != "Available")
                {
                    return false;
                }

                orderStatus = "Cancelled";
                return true;
            }
        }
        public class OrderManager
        {
            private static List<Order> orderList = new List<Order>();

            public static void AddOrder(Order order)
            {
                orderList.Add(order);
            }

            public static List<Order> GetOrders()
            {
                return orderList;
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

            private const decimal BaseFee = 100m;
            private const decimal ReferenceWeight = 100m;

            public Transaction(int transactionID, int orderID, decimal productAmount, decimal orderWeight)
            {
                if (transactionID <= 0 || orderID <= 0)
                {
                    throw new ArgumentException("Invalid transaction or order ID.");
                }

                if (productAmount < 0 || orderWeight <= 0)
                {
                    throw new ArgumentException("Invalid product amount or order weight.");
                }

                this.transactionID = transactionID;
                this.orderID = orderID;
                this.productAmount = productAmount;

                this.transportFee = decimal.Round(
                    BaseFee * (1 + (orderWeight / ReferenceWeight)),
                    2,
                    MidpointRounding.AwayFromZero
                );

                this.totalAmount = decimal.Round(
                    productAmount + transportFee,
                    2,
                    MidpointRounding.AwayFromZero
                );

                this.paymentMethod = "Not Set";
                this.paymentStatus = "Unpaid";
                this.transactionDate = DateTime.Now;
            }

            //Getters
            public int GetTransactionID()
            {
                return transactionID;
            }
            public int GetOrderID()
            {
                return orderID;
            }
            public decimal GetProductAmount()
            {
                return productAmount;
            }
            public decimal GetTransportFee()
            {
                return transportFee;
            }
            public decimal GetTotalAmount()
            {
                return totalAmount;
            }
            public string GetPaymentMethod()
            {
                return paymentMethod;
            }
            public string GetPaymentStatus()
            {
                return paymentStatus;
            }
            public DateTime GetTransactionDate()
            {
                return transactionDate;
            }

            public bool SetPaymentMethod(string method)
            {
                if (paymentStatus != "Unpaid" || string.IsNullOrWhiteSpace(method))
                {
                    return false;
                }

                paymentMethod = method;
                return true;
            }
            public bool MarkAsPaid()
            {
                if (paymentStatus != "Unpaid" || paymentMethod == "Not Set")
                {
                    return false;
                }

                paymentStatus = "Paid";
                return true;
            }


        }
        public class TransactionManager
        {
            private static List<Transaction> transactionList = new List<Transaction>();
            private static int nextTransactionID = 1;

            public static bool CreateTransaction(Order order)
            {
                if (order == null || order.GetOrderStatus() != "Completed")
                {
                    return false;
                }

                // Prevent duplicate transactions
                if (transactionList.Any(t => t.GetOrderID() == order.GetOrderID()))
                {
                    return false;
                }

                decimal orderWeight = (decimal)order.GetQuantityOrdered();

                if (orderWeight <= 0 || order.GetTotalPrice() < 0)
                {
                    return false;
                }

                Transaction transaction = new Transaction(
                    nextTransactionID,
                    order.GetOrderID(),
                    order.GetTotalPrice(),
                    orderWeight
                );

                transactionList.Add(transaction);
                nextTransactionID++;

                return true;
            }
            public static List<Transaction> GetTransactions()
            {
                return new List<Transaction>(transactionList);
            }

        }

        static void Main(string[] args)
        {
            LGURepository.Initialize();

            IReadOnlyList<LGU> lguList = LGURepository.GetLGUs();

            if (lguList.Count == 0)
            {
                Console.WriteLine("No LGUs found.");
                Pause();
                return;
            }

            LGU lguTest = lguList[0];

            Harvester harvesterTest = new Harvester(
                1,
                "Test Harvester",
                "09123456988",
                "testharvester@email.com",
                "password2",
                "Big Farm",
                "harvester"
            );

            Driver driverTest = new Driver(
                2,
                "Test Driver",
                "09123456789",
                "testdriver@email.com",
                "password",
                "DL123456",
                lguTest.GetUserID(),
                "driver"
            );
            harvesterTest.HarvesterMenu();
            lguTest.LGUMenu();
            driverTest.DriverMenu();
            lguTest.LGUMenu();
            harvesterTest.HarvesterMenu();

            /*
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== TILLERS TILL THE END =====");
                Console.WriteLine("1. Log In");
                Console.WriteLine("2. Register");
                Console.WriteLine("3. Exit");
                Console.WriteLine("================================");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        // Login returns the actual Harvester, LGU, or Driver object.
                        User loggedInUser = User.Login();

                        if (loggedInUser == null)
                        {
                            // The user chose to go back from the login screen.
                            break;
                        }

                        Console.Clear();

                        // Open the menu that matches the logged-in user's role.
                        switch (loggedInUser.GetRole().ToLower())
                        {
                            case "harvester":
                                Harvester harvesterUser = loggedInUser as Harvester;

                                if (harvesterUser != null)
                                {
                                    harvesterUser.HarvesterMenu();
                                }
                                else
                                {
                                    Console.WriteLine("Unable to open the Harvester menu.");
                                }
                                break;

                            case "lgu":
                                LGU lguUser = loggedInUser as LGU;

                                if (lguUser != null)
                                {
                                    lguUser.LGUMenu();
                                }
                                else
                                {
                                    Console.WriteLine("Unable to open the LGU menu.");
                                }
                                break;

                            case "driver":
                                Driver driverUser = loggedInUser as Driver;

                                if (driverUser != null)
                                {
                                    driverUser.DriverMenu();
                                }
                                else
                                {
                                    Console.WriteLine("Unable to open the Driver menu.");
                                }
                                break;

                            default:
                                Console.WriteLine("Your account has an unrecognized role.");
                                break;
                        }

                        // Each role menu returns here when the user chooses Exit.
                        loggedInUser.Logout();
                        Pause();
                        break;

                    case "2":
                        User.Registration();
                        break;

                    case "3":
                        Console.Clear();
                        Console.WriteLine("Thank you for using Tillers Till the End.");
                        return;

                    default:
                        Console.WriteLine("Invalid option. Please enter 1, 2, or 3.");
                        Pause();
                        break;
                }
            }*/
        }
    }
}

