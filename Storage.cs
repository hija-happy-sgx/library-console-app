using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Library
{ 
    public class Storage
    {
        private readonly string folder = @"C:\BooksData";
        private readonly string fileName = "books.json";
        private readonly string fileName_user = "users.json";   

        // to save data into separte json
        //public void SaveBookToFile(Book book)
        //{
        //    string folder = @"C:\BooksData";

        //    // Ensure the folder exists, if not it will create, if yes it will save in the same dir
        //    Directory.CreateDirectory(folder);

        //    // make safe file name based on title
        //    string safeTitle = string.Join("_", book.BookName.Split(Path.GetInvalidFileNameChars()));
        //    string finalPath = Path.Combine(folder, $"{safeTitle}.json");
        //    string tempPath = Path.Combine(folder, "temp.json");

        //    // Serialize to JSON
        //    string json = JsonSerializer.Serialize(book, new JsonSerializerOptions { WriteIndented = true });

        //    // Write to temp file first
        //    File.WriteAllText(tempPath, json);

        //    // Copy temp to final (overwrite if exists)
        //    File.Copy(tempPath, finalPath, true);

        //    // Delete temp file
        //    File.Delete(tempPath);
        //}

        public void SaveBookToFile(Book newBook)
        {
            // Ensure folder exists
            Directory.CreateDirectory(folder);

            string finalPath = Path.Combine(folder, fileName);
            string tempPath = Path.Combine(folder, "temp.json");

            List<Book> allBooks = new List<Book>();

            // If file already exists, read the existing list
            if (File.Exists(finalPath))
            {
                string existingJson = File.ReadAllText(finalPath);
                if (!string.IsNullOrWhiteSpace(existingJson))
                {
                    try
                    {
                        allBooks = JsonSerializer.Deserialize<List<Book>>(existingJson) ?? new List<Book>();
                    }
                    catch
                    {
                        Console.WriteLine("Warning: Failed to parse existing JSON. Starting fresh.");
                    }
                }
            }

            // Add the new book to the list
            allBooks.Add(newBook);

            // Serialize the updated list
            string updatedJson = JsonSerializer.Serialize(allBooks, new JsonSerializerOptions { WriteIndented = true });

            // Write to temp file
            File.WriteAllText(tempPath, updatedJson);

            // Overwrite final file safely
            File.Copy(tempPath, finalPath, true);

            // Delete temp file
            File.Delete(tempPath);
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"✅ Book added and saved to {finalPath}");
            Console.ResetColor();
        }

        public void SaveUserToFile(User user)
        {
           
            Directory.CreateDirectory(folder);
            string filePath = Path.Combine(folder, fileName_user);
            string tempPath = Path.Combine(folder, "temp.json");

            List<User> UserList = new List<User>();

            if (File.Exists(filePath))
            {
                string existingJson = File.ReadAllText(filePath);
                if (!string.IsNullOrWhiteSpace(existingJson))
                {
                    try
                    {
                        UserList = JsonSerializer.Deserialize<List<User>>(existingJson) ?? new List<User>();
                    }

                    catch
                    {
                        Console.WriteLine("Error in Parsing the JSON");
                    }
                }
            }
                
            var existingUser = UserList.FirstOrDefault(u => u.UserName == user.UserName);
            if (existingUser != null)
            {
                existingUser.Password = user.Password; 
                existingUser.borrow = user.borrow;
            }
            else
            {
                UserList.Add(user); 
            }
            string updatedJson = JsonSerializer.Serialize(UserList, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(tempPath, updatedJson);
                File.Copy(tempPath, filePath, true);
                File.Delete(tempPath);
                //Console.WriteLine($"[SAVE] Received User - Username: {user?.UserName}, Password: {user?.Password}");
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"✅ User added and saved to {filePath}");
                Console.ResetColor();
            }

        public List<Book> LoadBooksFromFile()
        {
            string folder = "C:\\BooksData";
            string filePath = Path.Combine(folder, "books.json");

            if (!File.Exists(filePath))
                return new List<Book>();

            string json = File.ReadAllText(filePath);
            if (string.IsNullOrWhiteSpace(json))
                return new List<Book>();

            try
            {
                return JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
            }
            catch
            {
                Console.WriteLine(" Error reading book file.");
                return new List<Book>();
            }
        }

    }


}

