namespace ConsoleApp9.Tasks.Task6;

public class Product
{
    private string _nameOfProduct;
    private int _amountOfProduct;
    private double _priceOfProduct;

    public string Name
    {
        get =>  _nameOfProduct;

        set
        {
            if(string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("NameOfProduct can't be null or empty");
            
            _nameOfProduct = value;
        }
    }
    
    public int Amount
    {
        get =>  _amountOfProduct;

        set
        {
            if(value < 0)
                throw new ArgumentException("Amount cant be nigaTive");
            
            _amountOfProduct = value;
        }
    }
    
    public double Price
    {
        get =>  _priceOfProduct;

        set
        {
            if(value < 0)
                throw new ArgumentException("Price cant be NigaTive");
            
            _priceOfProduct = value;
        }
    }

    public Product(string name, int amount, double price)
    {
        Name = name;
        Amount = amount;
        Price = price;
    }

    public static Product operator +(Product product, int amountToAdd)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (amountToAdd < 0)
            throw new ArgumentException("amount cant be negative");

        product.Amount += amountToAdd;
        return product;
    }
    
    public static Product operator -(Product product, int amountToSubtract)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (amountToSubtract < 0 ||  amountToSubtract > product.Amount)
            throw new ArgumentException("amount cant be negative or greater than amount of product");

        product.Amount -= amountToSubtract;
        return product;
    }

    public static bool operator <(Product first, Product second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return first.Amount <  second.Amount;
    }
    public static bool operator >(Product first, Product second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return  first.Amount > second.Amount;
    }

    public static bool operator ==(Product first, Product second)
    {
        if(ReferenceEquals(first,second)) return true;
        if (first is null | second is null) return false;
        return first.Price == second.Price;
    }
    public static bool operator !=(Product first, Product second)
    {
        return !(first == second);
    }

    public override bool Equals(object obj)
    {
        if (obj is not Product other) return false;
        return Price == other.Price;
    }
    
    public override int GetHashCode()
    {
        return Price.GetHashCode();
    }
    
}