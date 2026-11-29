public class UserMonika
{
    public string Name { get; set; }
    public UserMonika(string name)
    {
        Name = name;
    }
    public void ShowUserDetails()
    {
        Console.WriteLine($"User Name: {Name}");
    }
    
    public class AdminPanel : UserMonika
    {
        public AdminPanel(string name) : base(name)
        {
        }
        public void ShowAdminDetails()
        {
            Console.WriteLine("Admin approved a user");
        }
    }
    public class SalesPerson : UserMonika
    {
        public SalesPerson(string name) : base(name)
        {
        }
        public void ShowSalesPersonDetails()
        {
            Console.WriteLine("Salesperson created a sale");
        }
    }
    public class Test
    {
        public static void Main(string[] args)
        {
            AdminPanel objAdminPanel = new AdminPanel("Monika");
            objAdminPanel.ShowUserDetails();
            objAdminPanel.ShowUserDetails();

            SalesPerson objSalesPerson = new SalesPerson("Haidar");
            objSalesPerson.ShowUserDetails();
            objSalesPerson.ShowSalesPersonDetails();



        }
    }
}