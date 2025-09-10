using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace Library
{
    public class Library
    {
        Storage storage = new Storage();
        //private string filePath = "books.txt";
        static List<Book> books = new List<Book>();
        private List<BorrowedBook> borrow = new List<BorrowedBook>();
        static List<Book> libraryBooks = new List<Book>();

        public void AddBook()
        {
            Book book = new Book();
            Console.WriteLine("Enter the Book Title:");
            book.BookName = Console.ReadLine();
            Console.WriteLine("ADDED THE BOOK TITLED: " + book.BookName);

            Console.WriteLine("Enter the Author Name:");
            book.Author = Console.ReadLine();
            Console.WriteLine("ADDED THE BOOK AUTHOR: " + book.Author);

            Console.WriteLine("Enter the ISBN:");
            book.ISBN = Console.ReadLine();
            Console.WriteLine("ADDED THE BOOK ISBN: " + book.ISBN);

            books.Add(book);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("BOOK ADDED SUCCESSFULLY");
            Console.ResetColor();

            storage.SaveBookToFile(book);
            //File.AppendAllText(filePath, book.ToString() + Environment.NewLine);
            Console.WriteLine("Book Added Successfully to the path");

            Console.Write("Please Press any key to continue");
            Console.ReadKey();
        }

        public void ViewBooks()
        {
            Console.WriteLine("------ View Books ------");
            string folder = @"C:\BooksData";
            string filePath = Path.Combine(folder, "books.json");

            if (!File.Exists(filePath))
            {
                Console.WriteLine("No books available in the library");

            }

            else
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    List<Book> booksFromFile = JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
                    if (booksFromFile.Count == 0)
                    {
                        Console.WriteLine("No books available in the library.");
                    }
                    else
                    {
                        foreach (Book b in booksFromFile)
                        {
                            Console.WriteLine("Title : " + b.BookName);
                            Console.WriteLine("Author: " + b.Author);
                            Console.WriteLine("ISBN  : " + b.ISBN);
                            Console.WriteLine("-----*----*-----*----------");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error reading books from file: " + ex.Message);
                }
            }

            Console.WriteLine("Please press any key to continue...");
            Console.ReadKey();
        }

        public void DeleteBook()
        {
            Console.WriteLine("Enter the book title, author, ISBN to delete OR type 'all' to delete all books:");
            string deleteTerm = Console.ReadLine().ToLower();

            string folder = @"C:\BooksData";
            string filePath = Path.Combine(folder, "books.json");

            if (!File.Exists(filePath))
            {
                Console.WriteLine("No books available to delete.");
            }
            else
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    List<Book> booksFromFile = JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();

                    if (deleteTerm.Equals("all",StringComparison.OrdinalIgnoreCase))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("THIS WILL DELETE ALL BOOKS FROM THE FILE. ARE YOU SURE? (y/n): ");
                        Console.ResetColor();
                        string confirmAll = Console.ReadLine();

                        if (confirmAll.Equals("y", StringComparison.OrdinalIgnoreCase))
                        {
                            booksFromFile.Clear(); // remove all books
                            string updatedJson = JsonSerializer.Serialize(booksFromFile, new JsonSerializerOptions { WriteIndented = true });
                            File.WriteAllText(filePath, updatedJson);

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("All books deleted successfully.");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.WriteLine("Deletion canceled.");
                        }
                    }
                    else
                    {
                        // Delete a single book
                        Book bookToDelete = booksFromFile.FirstOrDefault(b =>
                            b.BookName.ToLower().Contains(deleteTerm) ||
                            b.Author.ToLower().Contains(deleteTerm) ||
                            b.ISBN.ToLower().Contains(deleteTerm));

                        if (bookToDelete != null)
                        {
                            Console.WriteLine("You are going to delete the following book:");
                            Console.WriteLine($"Title : {bookToDelete.BookName}");
                            Console.WriteLine($"Author: {bookToDelete.Author}");
                            Console.WriteLine($"ISBN  : {bookToDelete.ISBN}");

                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("ARE YOU SURE YOU WANT TO DELETE THIS BOOK? (y/n): ");
                            Console.ResetColor();
                            string ans = Console.ReadLine();

                            if (ans.Equals("y", StringComparison.OrdinalIgnoreCase))
                            {
                                booksFromFile.Remove(bookToDelete);

                                string updatedJson = JsonSerializer.Serialize(booksFromFile, new JsonSerializerOptions { WriteIndented = true });
                                File.WriteAllText(filePath, updatedJson);

                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("✅ Book deleted successfully.");
                                Console.ResetColor();
                            }
                            else
                            {
                                Console.WriteLine("❌ Deletion canceled.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("❌ No matching book found to delete.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("⚠️ Error accessing books file: " + ex.Message);
                }
            }

            Console.WriteLine("Please press any key to continue...");
            Console.ReadKey();
        }

        public static void BorrowBook(User user)
        {
            Console.Clear();
            Console.WriteLine("*********** AVAILABLE BOOKS ***********");

            string bookFilePath = Path.Combine("C:\\BooksData", "books.json");

            List<Book> availableBooks = new List<Book>();

            if (File.Exists(bookFilePath))
            {
                string json = File.ReadAllText(bookFilePath);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    availableBooks = JsonSerializer.Deserialize<List<Book>>(json) ?? new List<Book>();
                }
            }

            if (availableBooks.Count == 0)
            {
                Console.WriteLine("No books available.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("| No |           Book Title           |   Author   |");
            Console.WriteLine("---------------------------------------------------");

            for (int i = 0; i < availableBooks.Count; i++)
            {

                Console.WriteLine("---------------------------------------------------");


                Console.Write("Select a book number to borrow: ");
                if (int.TryParse(Console.ReadLine(), out int bookIndex) &&
                    bookIndex >= 1 && bookIndex <= availableBooks.Count)
                {
                    Book selectedBook = availableBooks[bookIndex - 1];

                    // add to user's borrowed list
                    user.borrow.Add(new BorrowedBook
                    {
                        Book = selectedBook
                    });


                    availableBooks.RemoveAt(bookIndex - 1);

                    //save updated book list to file
                    string updatedJson = JsonSerializer.Serialize(availableBooks, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(bookFilePath, updatedJson);

                    // save updated user to file (if you're tracking borrowed books per user)
                    new Storage().SaveUserToFile(user);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"✅ You borrowed '{selectedBook.BookName}'.");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(" Invalid selection.");
                    Console.ResetColor();
                }

                Console.WriteLine("Press any key to return...");
                Console.ReadKey();
            }

        }
   
    public static void ReturnBook(User user)
        {
            Console.Clear();
            Console.WriteLine("*********** RETURN BORROWED BOOK ***********");

            if (user.borrow.Count == 0)
            {
                Console.WriteLine("You have no borrowed books.");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("| No |           Book Title           |   Author   |");
            Console.WriteLine("---------------------------------------------------");

            for (int i = 0; i < user.borrow.Count; i++)
            {
                Console.WriteLine($"| {i + 1,-2} | {user.borrow[i].Book.BookName,-25} | {user.borrow[i].Book.Author,-10} |");
            }

            Console.WriteLine("---------------------------------------------------");

            Console.Write("Select a book number to return: ");
            if (int.TryParse(Console.ReadLine(), out int bookIndex) &&
                bookIndex >= 1 && bookIndex <= user.borrow.Count)
            {
                BorrowedBook borrowedBook = user.borrow[bookIndex - 1];
                Book returnedBook = borrowedBook.Book;

                // add back to available books list
                books.Add(returnedBook);

                // remove from user's borrowed list
                user.borrow.RemoveAt(bookIndex - 1);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($" You returned '{returnedBook.BookName}'.");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Invalid selection.");
            }

            Console.WriteLine("Press any key to return...");
            Console.ReadKey();
        }

        public void SearchBooksByStartText()
        {
            List<Book> books = storage.LoadBooksFromFile();

            Console.Write("Enter the starting text of title or author: ");
            string input = Console.ReadLine().ToLower();

            var matchingBooks = books.Where(b =>
                b.BookName.ToLower().StartsWith(input) ||
                b.Author.ToLower().StartsWith(input)).ToList();

            if (matchingBooks.Any())
            {
                Console.WriteLine("📚 Books found:");
                foreach (var b in matchingBooks)
                {
                    Console.WriteLine($"Title: {b.BookName}, Author: {b.Author}, ISBN: {b.ISBN}");
                }
            }
            else
            {
                Console.WriteLine("❌ No books found starting with that text.");
            }

            Console.Write("Press any key to continue...");
            Console.ReadKey();
        }


        public void SearchBooksVerbatim()
        {
            List<Book> books = storage.LoadBooksFromFile();

            Console.Write("Enter the exact title or author: ");
            string input = Console.ReadLine().Trim().ToLower();

            var matchingBooks = books.Where(b =>
                b.BookName.ToLower() == input ||
                b.Author.ToLower() == input).ToList();

            if (matchingBooks.Any())
            {
                Console.WriteLine("📚 Exact Match Found:");
                foreach (var b in matchingBooks)
                {
                    Console.WriteLine($"Title: {b.BookName}, Author: {b.Author}, ISBN: {b.ISBN}");
                }
            }
            else
            {
                Console.WriteLine("❌ No exact match found.");
            }

            Console.Write("Press any key to continue...");
            Console.ReadKey();
        }


    }



}