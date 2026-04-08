namespace ConsoleApp12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Inventory<Product> productInventory = new Inventory<Product>();

            Product p1 = new Product { Name = "Laptop", Price = 1500 };
            Product p2 = new Product { Name = "Phone", Price = 800 };
            Product p3 = new Product { Name = "Tablet", Price = 600 };


            productInventory.AddItem(p1);
            productInventory.AddItem(p2);
            productInventory.AddItem(p3);


            productInventory.RemoveItem(p1);

            Console.WriteLine("Products");
            productInventory.GetAllItems();


            var foundProduct = productInventory.FindByIndex(0);
            Console.WriteLine(" Tapilan product:" + foundProduct);

            Inventory<User> userInventory = new Inventory<User>();
            User u1 = new User { Username = "Ali", Age = 19 };
            User u2 = new User { Username = "Inci", Age = 20 };
            User u3 = new User { Username = "Xedice", Age = 25 };

            userInventory.AddItem(u1);
            userInventory.AddItem(u2);
            userInventory.AddItem(u3);

            Console.WriteLine("Users:");
            userInventory.GetAllItems();


             var foundUser = userInventory.FindByIndex(1);
            Console.WriteLine("Tapilan User:" + foundUser );

        }
    }
}
