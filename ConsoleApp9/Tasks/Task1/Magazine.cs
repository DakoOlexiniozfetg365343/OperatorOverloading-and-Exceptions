namespace ConsoleApp9.Tasks.Task1;
using System.Text.RegularExpressions;

public class Magazine
        {
            private int _yearOfPublishing;
            private string _phoneNumber;
            private string _magazineDescription;
            private string _emailOfMagazine;
            private string _nameOfMagazine;
            private int _employeesCount;
            private static readonly Regex PhoneRegex =
                new(@"^\+380\d{9}$");
            private static readonly Regex EmailRegex =
                new(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");

            public int EmployeesCount
            {
                get => _employeesCount;

                set
                {
                    if(value < 0)
                        throw new ArgumentException("Invalid employees!");
                    
                    _employeesCount = value;
                }
            }
            
            public string NameOfMagazine
            {
                get => _nameOfMagazine;
                set
                {
                    if(string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("Invalid name of magazine!");
                    
                    _nameOfMagazine = value;
                }
            }

            public int YearOfPublishing
            {
                get => _yearOfPublishing;
                set
                {
                    if (value <= 0 || value > DateTime.Now.Year)
                        throw new ArgumentException("Invalid year of publishing!");

                    _yearOfPublishing = value;
                }
            }

            public string MagazineDescription
            {
                get => _magazineDescription;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("Invalid description!");
                    _magazineDescription = value;
                }
            }

            public string PhoneNumber
            {
                get => _phoneNumber;

                set
                {
                    if(string.IsNullOrWhiteSpace(value) || !PhoneRegex.IsMatch(value))
                        throw new ArgumentException("Invalid phone number format!");
                    
                    _phoneNumber = value;
                }
            }

            public string EmailOfMagazine
            {
                get => _emailOfMagazine;
                set
                {
                    if (string.IsNullOrWhiteSpace(value) || !EmailRegex.IsMatch(value))
                        throw new ArgumentException("Invalid email format!");
                    
                    _emailOfMagazine = value;
                }
            }

            public static Magazine operator +(Magazine magazine, int employeesToAdd)
            {
                if(employeesToAdd < 0)
                    throw new ArgumentException("Invalid employees!");
                
                magazine.EmployeesCount += employeesToAdd;
                return magazine;
            }

            public static Magazine operator -(Magazine magazine, int employeesToRemove)
            {
                if(employeesToRemove < 0 ||  employeesToRemove > magazine.EmployeesCount)
                    throw new ArgumentException("Invalid employees!");
                
                magazine.EmployeesCount -= employeesToRemove;
                return magazine;
            }
            
            public static bool operator ==(Magazine first, Magazine second)
            {
                if (ReferenceEquals(first, second)) return true;
                if (first is null || second is null) return false;
                return first.EmployeesCount == second.EmployeesCount;
            }
            
            public static bool operator !=(Magazine first, Magazine second)
            {
                return !(first == second);
            }

            public static bool operator <(Magazine magazine, int numberToCompare)
            {
                ArgumentNullException.ThrowIfNull(magazine);
                return magazine.EmployeesCount < numberToCompare;
            }
            
            public static bool operator >(Magazine magazine, int numberToCompare)
            {
               // if (first is null) throw new ArgumentNullException(nameof(first)); це якось довше писати тому я пишу за новим синтаксисом
                ArgumentNullException.ThrowIfNull(magazine);
                return magazine.EmployeesCount > numberToCompare;
            }

            public override bool Equals(object obj)
            {
                if (obj is not Magazine other) return false;
                return EmployeesCount == other.EmployeesCount;
            } 
            
            public override int GetHashCode()
            {
                return EmployeesCount.GetHashCode();
            }
            
            
            public Magazine(){}
            

            public Magazine(string name, int year, string description, string phone,string email,int  employeesCount)
            {
                NameOfMagazine = name;
                YearOfPublishing = year;
                MagazineDescription = description;
                PhoneNumber = phone;
                EmailOfMagazine = email;
                EmployeesCount = employeesCount;
            }

            public void PrintInformation()
            {
                Console.WriteLine("Name: " + NameOfMagazine);
                Console.WriteLine("Year: " + YearOfPublishing);
                Console.WriteLine("Description: " + MagazineDescription);
                Console.WriteLine("Phone Number: " + PhoneNumber);
                Console.WriteLine("Email: " + EmailOfMagazine);
                Console.WriteLine($"Employees: {EmployeesCount}");
            }
}