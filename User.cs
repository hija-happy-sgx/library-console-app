using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Library
{
    public class User
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public List<BorrowedBook> borrow = new List<BorrowedBook>();
    }

    public class UserRegisterHandler
    {

        static List<User> users = new List<User>();
        public static void ShowUserLoginOptions()
        {
            string[] options = {
        "Enter Username and Password",
        "New User Register",
        "Back to Main Menu"
             };

            int selectedIndex = 0;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("************* USER LOGIN ************");

                for (int i = 0; i < options.Length; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"> {options[i]}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"  {options[i]}");
                    }
                }

                ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                switch (keyInfo.Key)
                {
                    case ConsoleKey.UpArrow:
                        selectedIndex = (selectedIndex == 0) ? options.Length - 1 : selectedIndex - 1;
                        break;
                    case ConsoleKey.DownArrow:
                        selectedIndex = (selectedIndex == options.Length - 1) ? 0 : selectedIndex + 1;
                        break;
                    case ConsoleKey.Enter:
                        switch (selectedIndex)
                        {
                            case 0:
                                HandleUserLogin();
                                break;
                            case 1:
                                HandleUserRegistration();
                                break;
                            case 2:
                                return; // back to main menu
                        }
                        break;
                }
            }
        }

        static void HandleUserLogin()
        {
            Console.Clear();
            Console.Write("Enter username: ");
            string username = Console.ReadLine();
            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            string folder = "C:\\BooksData";
            string filePath = Path.Combine(folder, "users.json");

            List<User> usersFromFile = new List<User>();

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    try
                    {
                        usersFromFile = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
                    }
                    catch
                    {
                        Console.WriteLine("⚠️ Error reading user data.");
                        Console.ReadKey();
                        return;
                    }
                }
            }

            // to find user from file
            User loggedInUser = usersFromFile.FirstOrDefault(u =>
                u.UserName == username && u.Password == password);

            if (loggedInUser != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Login successful! Press any key...");
                Console.ResetColor();
                Console.ReadKey();

                // ✅ Pass logged-in user to menu
                Program.ShowUserMenu();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Invalid credentials. Press any key...");
                Console.ResetColor();
                Console.ReadKey();
            }
        }

        static void HandleUserRegistration()
        {
        
            Console.Clear();
            Console.WriteLine("********* NEW USER REGISTRATION *********");
            Storage storage = new Storage();
            User user = new User();
            Console.Write("Enter new username: ");
            user.UserName= Console.ReadLine();

            Console.Write("Enter new password: ");
            user.Password = Console.ReadLine();
            Console.WriteLine($"DEBUG - Username: {user.UserName}, Password: {user.Password}");

            users.Add(user);

            storage.SaveUserToFile(user);
            Console.WriteLine("User registered successfully. Press any key to return...");
            Console.ReadKey();
        }

        public void ViewUser()
        {
            Console.WriteLine("------ View Users ------");
            string folder = @"C:\BooksData";
            string fileName = "users.json";

 
            string filePath = Path.Combine(folder, fileName);

            if (!File.Exists(filePath))
            {
                Console.WriteLine("No Users Found");
            }
            else
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    List<User> userFromFile = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
                    if (userFromFile.Count == 0)
                    {
                        Console.WriteLine("No Users Fund");
                    }

                    else
                    {
                        foreach(User u in userFromFile)
                        {
                            Console.WriteLine("User" + u.UserName);
                            Console.WriteLine("-----*----*-----*----------");
                        }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Error Reading User Info", e.Message);

                }
            }

            Console.WriteLine("Please press any key to continue...");
            Console.ReadKey();
        }



        public void DeleteUser()
        {
            Console.WriteLine("Enter the user to be removed");
            string deleteTerm = Console.ReadLine().ToLower();

            string folder = @"C:\BooksData";
            string filePath = Path.Combine(folder, "users.json");


            if (!File.Exists(filePath))
            {
                Console.WriteLine("No users available to delete.");
            }
            else
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    List<User> userFromtheFile = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();

                    // Find the first matching book
                    User userToDelete = userFromtheFile.FirstOrDefault(b =>
                        b.UserName.ToLower().Contains(deleteTerm));

                    if (userToDelete != null)
                    {
                        Console.WriteLine("You are going to delete the user details:");
                        Console.WriteLine("UserName: " + userToDelete.UserName);
             
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("ARE YOU SURE YOU WANT TO DELETE (y/n)? ");
                        Console.ResetColor();

                        string ans = Console.ReadLine();

                        if (ans.Equals("y", StringComparison.OrdinalIgnoreCase))
                        {
                            userFromtheFile.Remove(userToDelete);

                            // Save updated list back to the file
                            string updatedJson = JsonSerializer.Serialize(userFromtheFile, new JsonSerializerOptions { WriteIndented = true });
                            File.WriteAllText(filePath, updatedJson);

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("user deleted successfully.");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.WriteLine("Deletion canceled by admin.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No matching User found to delete.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error accessing User file: " + ex.Message);
                }
            }


            Console.WriteLine("Please press any key to continue...");
            Console.ReadKey();
        }



    }
}
