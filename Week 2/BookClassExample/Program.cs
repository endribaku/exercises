

namespace BookClassExample;

class Program
{
    static void Main()
    {
        Console.WriteLine("Library System");
        
        LibrarySystem system = new LibrarySystem();
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("Library System Options");
            Console.WriteLine("1. List all books");
            Console.WriteLine("2. Add a new book");
            Console.WriteLine("3. Borrow a new book");
            Console.WriteLine("4. Return a new book");
            Console.WriteLine("5. Exit");
            
            string option = Console.ReadLine()!;

            switch (option)
            {
                case "1":
                    system.PrintBooks();
                    break;
                case "2":

                    try
                    {
                        Console.WriteLine("Choose the type of book to add, Book or E-Book: ");
                        Console.WriteLine("1) Book");
                        Console.WriteLine("2) E-Book");

                        string bookOption = Console.ReadLine()!;
                        Console.WriteLine(bookOption);

                        Console.WriteLine("Enter the name of the book you want to add: ");
                        string bookName = Console.ReadLine()!; 

                        Console.WriteLine("Enter the number of the author of the book you want to add: ");
                        Console.WriteLine("0) Enter new Author");
                        system.PrintAuthors();

                        string authorOption = Console.ReadLine()!;


                        Author author;
                        if (authorOption == "0")
                        {
                            Console.WriteLine("Enter the first name of the author you want to add: ");
                            string authorFirstName = Console.ReadLine()!;
                            Console.WriteLine("Enter the last name of the author you want to add: ");
                            string authorLastName = Console.ReadLine()!;
                            author = new Author(authorFirstName, authorLastName);
                        }
                        else
                        {
                            try
                            {
                                author = system.GetAuthor(int.Parse(authorOption));
                                Console.WriteLine("The author is " + author);
                            }
                            catch (Exception)
                            {
                                Console.WriteLine("Invalid authorOption");
                                break;
                            }
                        }

                        switch (bookOption)
                        {
                            case "1":
                                system.AddBook(new Book(Generators.Generators.GenerateFakeIsbn13(), bookName, author));
                                break;
                            case "2":
                                Console.WriteLine("Enter the format of the E-book you want to add: ");
                                string ebookFormat = Console.ReadLine()!;
                                system.AddBook(new EBook(Generators.Generators.GenerateFakeIsbn13(), bookName, author,
                                    ebookFormat));
                                break;
                            default:
                                Console.WriteLine("Invalid bookOption");
                                break;
                        }

                        break;
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.Message);
                        break;
                    }
                case "3":
                    Console.WriteLine("Enter the number of the book you want to borrow:: ");
                    int borrowedCount = system.PrintNonBorrowedBooks();
                    if (borrowedCount == 0)
                    {
                        Console.WriteLine("No books to borrow");
                        break;
                    }
                    string borrowBookIndex = Console.ReadLine()!;
                    try
                    {
                        bool isBorrowed = system.BorrowBook(int.Parse(borrowBookIndex));
                        if (isBorrowed)
                        {
                            Console.WriteLine("The book is borrowed");
                        }
                        else
                        {
                            Console.WriteLine("The book is not borrowed");
                        }

                        break;
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Invalid bookOption");
                        break;
                    }
                case "4":
                    Console.WriteLine("Enter the number of the book you want to return: ");
                    int nonBorrowedCount = system.PrintBorrowedBooks();
                    if (nonBorrowedCount == 0)
                    {
                        Console.WriteLine("No books to return");
                        break;
                    }
                    string returnBookIndex = Console.ReadLine()!;
                    try
                    {
                        bool isReturned = system.ReturnBook(int.Parse(returnBookIndex));
                        if (isReturned)
                        {
                            Console.WriteLine("The book is returned");
                        }
                        else
                        {
                            Console.WriteLine("The book is not returned");
                        }
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Invalid bookIndex");
                    }
                    break;
                case "5":
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("Invalid option");
                    break;
            }
            
        }
    }
    



}