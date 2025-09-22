class EBook : Book {
    public string FileFormat {get; set;}

    public EBook(string isbn, string title, Author author, string format): base(isbn, title, author)
    {
        this.FileFormat = format;
    }


    public override string ToString() {
        return $"{base.ToString()} Format: {FileFormat}";
    }

}