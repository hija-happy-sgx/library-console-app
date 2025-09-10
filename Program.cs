using System;
using System.Runtime.CompilerServices;

namespace Library
{
    class Program
    {
        static Storage str = new Storage();
      static Library library = new Library();
        static User user = new User();
        static UserRegisterHandler UserUpdate = new UserRegisterHandler();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("***************MAIN MENU***************");
                Console.WriteLine("1. User Login");
                Console.WriteLine("2. Admin Login");
                Console.WriteLine("3. Exit");
                Console.Write("Enter choice: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        UserRegisterHandler.ShowUserLoginOptions();
                        //ShowUserMenu();
                        break;

                    case "2":
                        ShowAdminMenu();
                        break;

                    case "3":
                        Console.WriteLine("Exiting...");
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Press Enter to continue...");
                        Console.ReadLine();
                        break;
                }
            }
        }

      public  static void ShowUserMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("******* USER MENU **********");
                //Console.WriteLine("1. Add User");
                Console.WriteLine("1. View Books");
                Console.WriteLine("2. Search Book");
                Console.WriteLine("3. Search Book by starting letter");
                Console.WriteLine("4. Borrow Book");
                Console.WriteLine("5. Return Book");
                Console.WriteLine("6. Logout");
                Console.Write("Enter choice: ");

                //int choice = int.Parse(Console.ReadLine());
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        library.ViewBooks();
                        break;
                    case "2":
                        library.SearchBooksVerbatim();
                        break;
                    case "3":
                        library.SearchBooksByStartText();
                        break;
                    case "4":
                        Library.BorrowBook(user);
                        break;
                    case "5":
                        Library.ReturnBook(user);
                        break;
                    case "6":
                        return; 
                    default:
                        Console.WriteLine($"You chose option {choice} in User Menu which doesnt exsist. Choose a valid one.");
                        Console.WriteLine("Press Enter to continue...");
                        Console.ReadLine();
                        break;
                }

            }



        }
        

        static void ShowAdminMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("*** ADMIN MENU ***");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. View All Books");
                Console.WriteLine("3. Delete Book");
                Console.WriteLine("4. Remove User");
                Console.WriteLine("5. View Users");
                Console.WriteLine("6. Logout ");
                Console.Write("Enter choice: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        library.AddBook();
                        break;
                    case "2":
                        library.ViewBooks();
                        break;
                    case "3":
                        library.DeleteBook();
                        break;
                    case "4":
                        UserUpdate.DeleteUser();
                        break;
                    case "5":
                        UserUpdate.ViewUser();
                        break;
                     case "6":
                        return;
                    default:
                        Console.WriteLine($"You chose option {choice} in User Menu.");
                        Console.WriteLine("Press Enter to continue...");
                        Console.ReadLine();
                        break;
                }

                
            }
        }
    }
}
