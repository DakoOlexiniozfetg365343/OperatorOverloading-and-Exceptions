namespace ConsoleApp9.Tasks.Task3;

public class Book
{
    private string _title;
    private string _author;
    private int _yearOfPublishing;
    
    public string Title
    {
        get =>  _title;

        init {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Invalud title");
            
            _title = value;
        }
    }

    public string Author
    {
        get =>  _author;
        
        init {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Invalid author");
            
            _author = value;
        }
    }

    public int YearOfPublishing
    {
        get =>  _yearOfPublishing;

        init
        {
            if(value < 0 || value > DateTime.Now.Year)
                throw new ArgumentException("Invalid year of publishing");
            
            _yearOfPublishing = value;
        }
    }

    public Book(string title, string author, int yearOfPublishing)
    {
        Title = title;
        Author = author;
        YearOfPublishing = yearOfPublishing;
    }

    public void PrintBook()
    {
        Console.WriteLine("Title: "  + Title);
        Console.WriteLine("Author: "  + Author);
        Console.WriteLine("Year of Publishing: "  + YearOfPublishing);
    }
    
    public override bool Equals(object? obj)
    {
        if (obj is not Book other) return false;

        return Title == other.Title
               && Author == other.Author
               && YearOfPublishing == other.YearOfPublishing;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Title, Author, YearOfPublishing);
    }

    public override string ToString()
    {
        return $"Title: {Title} , Author: {Author}, Year of Publishing: {YearOfPublishing}";
    }
}