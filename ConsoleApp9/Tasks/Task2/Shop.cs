using System.Text.RegularExpressions;

namespace ConsoleApp9.Tasks.Task2;

public class Shop
    {
        private string _phoneNumberOfShop;
        private string _emailOfShop;
        private string _nameOfShop;
        private string _descriptionOfShop;
        private string _addressOfShop;
        private double _areaOfShop;
        
        private static readonly Regex PhoneRegex =
            new(@"^\+380\d{9}$");
        private static readonly Regex EmailRegex =
            new(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");

        public string NameOfShop
        {
            get => _nameOfShop;

            init
            {
                if(string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name of shop is invalid");
                
                _nameOfShop = value;
            }
        }

        public string AddressOfShop
        {
            get => _addressOfShop;

            init
            {
                if(string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Address of shop is invalid");
                
                _addressOfShop =  value;
            }
        }

        public string DescriptionOfProfileShop
        {
            get => _descriptionOfShop;

            init
            {
                if(string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description of shop is invalid");
                
                _descriptionOfShop = value;
            }
        }
        public string PhoneNumberOfShop{
            get => _phoneNumberOfShop;

            init
            {
                if(string.IsNullOrWhiteSpace(value) || !PhoneRegex.IsMatch(value))
                    throw new ArgumentException("Invalid phone number format!");
                    
                _phoneNumberOfShop = value;
            }
            
        }
        public string EmailOfShop{
            get => _emailOfShop;
            init
            {
                if (string.IsNullOrWhiteSpace(value) || !EmailRegex.IsMatch(value))
                    throw new ArgumentException("Invalid email format!");
                    
                _emailOfShop = value;
            }
        }

        public double AreaOfShop
        {
            get => _areaOfShop;
            set
            {
                if(value < 0)
                    throw new ArgumentException("Area of shop is invalid");
                
                _areaOfShop = value;
            }
        }

        public static Shop operator +(Shop shop, double areaToAdd)
        {
            if(areaToAdd < 0)
                throw new ArgumentException("number is less than 0");

            shop.AreaOfShop += areaToAdd;
            return shop;
        }

        public static Shop operator -(Shop shop, double areaToSubtract)
        {
            if(areaToSubtract < 0 || areaToSubtract > shop.AreaOfShop)
                throw new ArgumentException("number is less than 0 or greater than area of shop");
            
            shop.AreaOfShop -= areaToSubtract;
            return shop;
        }

        public static bool operator ==(Shop first, Shop second)
        {
            if (ReferenceEquals(first, second)) return true;
            if (first is null || second is null) return false;
            return first.AreaOfShop == second.AreaOfShop;
        }

        public static bool operator !=(Shop first, Shop second)
        {
            return !(first == second);
        }

        public static bool operator <(Shop shop, double valueToCompare)
        {
            ArgumentNullException.ThrowIfNull(shop);
            return shop.AreaOfShop < valueToCompare;
        }
        
        public static bool operator >(Shop shop, double valueToCompare)
        {
            ArgumentNullException.ThrowIfNull(shop);
            return shop.AreaOfShop >  valueToCompare;
        }

        public override bool Equals(object obj)
        {
            if(obj is not Shop other) return false;
            return AreaOfShop == other.AreaOfShop;
        }

        public override int GetHashCode()
        {
            return AreaOfShop.GetHashCode();
        }
        public Shop(){}

        public Shop(string name, string address, string description, string phoneNumber, string email,double areaOfShop)
        {
            NameOfShop = name;
            AddressOfShop = address;
            DescriptionOfProfileShop = description;
            PhoneNumberOfShop = phoneNumber;
            EmailOfShop = email;
            AreaOfShop = areaOfShop;
            
        }

        public void PrintInformation()
        {
            Console.WriteLine("Name: " + NameOfShop);
            Console.WriteLine("Address: " + AddressOfShop);
            Console.WriteLine("Description: " + DescriptionOfProfileShop);
            Console.WriteLine("Phone Number: " + PhoneNumberOfShop);
            Console.WriteLine("Email: " + EmailOfShop);
            Console.WriteLine("Area: " + AreaOfShop);
        }
    }