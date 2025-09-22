

using System.Dynamic;

class Book
{
    
    public string ISBN { get; set; }
    public string Title { get; set; }
    public Author Author { get; set; }
    public bool IsBorrowed { get; set; }

    
    public Book(string ISBN, string Title, Author author)
    {
        this.ISBN = ISBN;
        this.Title = Title;
        this.Author = author;
        this.IsBorrowed = false;
    }

    public override string ToString()
    {
        string isBorrowed = IsBorrowed ? "Yes" : "No";
        return $"Title: {Title}  Author: {Author.ToString()}  Borrowed: {isBorrowed}";
    }

    public void Borrow() { IsBorrowed = true; }
    public void Return() { IsBorrowed = false; }
}