using System;
using System.Collections.Generic;
using System.Text;

namespace InterfacesDemo
{
    public interface ICustomer
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        string Email { get; set; }
        string PhoneNumber { get; set; }
        DateTime DateOfBirth {  get; }
        string Address { get; set; }

        void UpdateContactInfo(string email, string phoneNumber);
        string GetFullName();
        int GetAge();
    }
}
