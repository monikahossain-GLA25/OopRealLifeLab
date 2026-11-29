public class Customer
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public Customer(string name) : this(name , "Not Provided")
    {
      
       
    }
    public Customer(string name, string email) 
    {
        Name = 
        Email = email;
    }
    public void ShowDetails()
    {
        Console.WriteLine($"Name: {Name}, Email: {Email}, Phone Number: {PhoneNumber}");
    }
    public static void Main(string[] args)
    {
        Customer objCustomer = new Customer("Monika");
        Customer customer2 = new Customer("Hossain", "monikahossain25@gail.com");
         objCustomer.ShowDetails();
           customer2.ShowDetails();
    }
}