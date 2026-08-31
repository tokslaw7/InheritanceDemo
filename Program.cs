namespace InheritanceDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Random random = new Random();
            Person P = new Person();
            //P.UUID = Guid.NewGuid().ToString();
            P.UUID = random.Next(1000).ToString();
            Console.WriteLine("Enter first name...");
            P.FirstName = Console.ReadLine();
            Console.WriteLine("Enter last name...");
            P.LastName = Console.ReadLine();
            Console.WriteLine("Enter date of birth in mm/dd/yyyy format...");
            P.DateOfBirth = DateOnly.Parse(Console.ReadLine());
            Console.WriteLine("Enter email...");
            P.Email = Console.ReadLine();
            Console.WriteLine("Enter address...");
            P.Address = Console.ReadLine();

            Console.WriteLine($"Name:{P.FirstName}, {P.LastName}, Id:{P.UUID}, DOB:{P.DateOfBirth}, Email:{P.Email}, Address:{P.Address}");

            P.DisplayInfo();
        }
    }
}
