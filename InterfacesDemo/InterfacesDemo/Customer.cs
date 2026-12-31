using System;
using System.Collections.Generic;
using System.Text;

namespace InterfacesDemo
{
    internal class Customer : ICustomer //implementing interface on Customer class, ctrl + "." > implement interface on pop up
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        string Email { get; set; }
        string PhoneNumber { get; set; }
        DateTime DateOfBirth { get; }
        string Address { get; set; }

        public Customer(int id, string firstName, string lastName, string email, string phoneNumber, DateTime dateOfBirth, string address)
                {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            PhoneNumber = phoneNumber;
            DateOfBirth = dateOfBirth;
            Address = address;
                }

        public int GetAge()
        {
            var today = DateTime.Today;
            var age = today.Year - DateOfBirth.Year;
            if (DateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }

        public string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }

        public void UpdateContactInfo(string email, string phoneNumber)
        {
            Email = email;
            PhoneNumber= phoneNumber;
        }

        public void PrintCustomerDetails()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {GetFullName}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Phone Number: {PhoneNumber}");
            Console.WriteLine($"Age: {GetAge}");
            Console.WriteLine($"Address: {Address}");

        }
    }
}
