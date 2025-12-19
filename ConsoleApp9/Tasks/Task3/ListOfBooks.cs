namespace ConsoleApp9.Tasks.Task3;

public class ListOfBooks
{
    private List<Book> _books;

    public List<Book> Books
    {
        get =>  _books;

        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _books = value;
        }
    }
    

    public static ListOfBooks operator +(ListOfBooks listOfBooks, Book book)
    {
        ArgumentNullException.ThrowIfNull(listOfBooks);
        ArgumentNullException.ThrowIfNull(book);
        listOfBooks._books.Add(book);
        return listOfBooks;
    }

    public static ListOfBooks operator -(ListOfBooks listOfBooks, Book book)
    {
        ArgumentNullException.ThrowIfNull(listOfBooks);
        ArgumentNullException.ThrowIfNull(book);
        if(!listOfBooks._books.Contains(book))
            throw new ArgumentException("not existing book");
        listOfBooks._books.Remove(book);
        
        return listOfBooks;
    }

    public bool Contains(Book book)
    {
        ArgumentNullException.ThrowIfNull(book);
        return _books.Contains(book);
    }
    
    
    public ListOfBooks()
    {
        _books = new List<Book>();
    }
    
    public ListOfBooks(List<Book> books)
    {
        Books = books;
    }

    public Book this[int index]
    {
        get
        {
            if(index < 0 || index >= _books.Count)
                throw new IndexOutOfRangeException("Index is not valid");
            return _books[index];
        }

        set
        {
            if(index < 0 || index >= _books.Count)
                throw new IndexOutOfRangeException("Index is not valiid");
            ArgumentNullException.ThrowIfNull(value);
            _books[index] = value;
        }
    }

    public void PrintBooks() { foreach(var book in _books) Console.WriteLine(book.ToString()); }
    
}