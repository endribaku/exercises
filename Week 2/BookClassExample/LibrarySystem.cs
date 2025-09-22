

class LibrarySystem
{
    private List<Author> authors = new List<Author>();
    private List<Book> books = new List<Book>();

    public void AddAuthor(Author author) {authors.Add(author); }

    public void AddBook(Book book)
    {
        if (!authors.Contains(book.Author))
        {
            authors.Add(book.Author); 
        }
        books.Add(book);
    }

    public void PrintAuthors()
    {
        for (int i = 0; i < authors.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {authors[i]}");
        }
    }

    public void PrintBooks()
    {
        for (int i = 0; i < books.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {books[i]}");
        }
    }

    public int PrintBorrowedBooks()
    {
        List<Book> borrowedBooks = GetBorrowedBooks();
        for (int i = 0; i < borrowedBooks.Count(); i++)
        {
            Console.WriteLine($"{i + 1}. {borrowedBooks.ElementAt(i)}");
        }
        return borrowedBooks.Count;
    }

    public int PrintNonBorrowedBooks()
    {
        List<Book> nonBorrowedBooks = GetNonBorrowedBooks();
        for (int i = 0; i < nonBorrowedBooks.Count(); i++)
        {
            Console.WriteLine($"{i + 1}. {nonBorrowedBooks.ElementAt(i)}");
        }
        
        return nonBorrowedBooks.Count;
    }

    public bool BorrowBook(int index)
    {
        List<Book> nonBorrowedBooks = GetNonBorrowedBooks();
        Book book = nonBorrowedBooks.ElementAt(index - 1);
        if (!nonBorrowedBooks.Contains(book))
        {
            Console.WriteLine($"Book {book.Title} was not borrowed. It is not in the library or it has been borrowed.");
            return false;
        }
        book.IsBorrowed = true;
        return true;
    }

    public bool ReturnBook(int index)
    {
        List<Book> borrowedBooks = GetBorrowedBooks();
        Book book = borrowedBooks.ElementAt(index - 1);
        if (!borrowedBooks.Contains(book))
        {
            Console.WriteLine($"Book {book.Title} was not borrowed. It is not in the library.");
            return false;
        }
        book.IsBorrowed = false;
        return true;
    }

    public Book GetBook(int index) // for now method of selecting a book is by the index in the list
    {
        if (index < 0 || index > books.Count)
        {
            return null;
        }
        return books[index - 1];
    }

    public Author GetAuthor(int index) // for now method of selecting an author is by the index in the list
    {
        if (index < 0 || index > authors.Count)
        {
            return null;
        }
        return authors[index - 1];
    }


    private List<Book> GetBorrowedBooks()
    {
        return books.FindAll(b => b.IsBorrowed);
    }

    private List<Book> GetNonBorrowedBooks()
    {
        return books.FindAll(b => !b.IsBorrowed);
    }
    
    

}
