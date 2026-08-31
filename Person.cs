using System;
using System.Collections.Generic;
using System.Text;


//namespace can be changed to Models
namespace InheritanceDemo
{
    //default accessor for class is internal in .exe applications like console applications. In .dll applications, the default accessor is public.
     class Person
    {
        public string UUID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; } 
        public DateOnly DateOfBirth { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine("I am a person.");
        }
       
        //default constructor
        public Person()
        {

        }
        //constructor example
        public Person(string id, string fname,string lname)
        {
            UUID = id;
            FirstName = fname;
            LastName = lname;
        }

        public Person(string id, string fname, string lname, DateOnly dob, string email, string address)
        {
            UUID = id;
            FirstName = fname;
            LastName = lname;
            DateOfBirth = dob;
            Email = email;
            Address = address;
        }

    }
}
