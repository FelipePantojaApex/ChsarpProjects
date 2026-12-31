namespace InterfacesDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //instance from Interface ICustomer to create a new customer using Customer Class
            ICustomer customer = new Customer(1,"Ritu","Zora","domain@gmail.com","6861234567",new DateTime(1985,5,15),"123 Main St");

            Console.WriteLine($"Customer Full Name: {customer.GetFullName}");

            //only for testing purposes
            Customer customer2 = new Customer(1, "Ritu", "Zora", "domain@gmail.com", "6861234567", new DateTime(1985, 5, 15), "123 Main St");
            customer2.PrintCustomerDetails();
         }
    }
}
