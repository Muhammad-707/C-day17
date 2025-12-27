
public interface Readable
{
    void Read();
}

public interface Borrowable
{
    void Borrow();
    void ReturnBook();
}

public abstract class AbstractBook : Readable
{
    string Title;
    string Author;

    public void Read()
    {
        Console.WriteLine("The book is being read");
    }
}

public class Book : AbstractBook, Borrowable
{
    public void Borrow()
    {
        Console.WriteLine("The book has been borrowed");
    }

    public void ReturnBook()
    {
        Console.WriteLine("The book has been returned");
    }
}
