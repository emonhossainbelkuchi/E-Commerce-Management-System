using E_Commerce_project0._1.Repository_Factory;
using E_Commerce_project0._1.Tests;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_project0._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\t*********************** E-Commerce management Project  ***************************");
            Console.WriteLine("\n===================================Factory pattern ====================================================");
            IRepofactory repoFactory = new RepoFactory();
            FactoryPattern test = new FactoryPattern(repoFactory);
            test.Run();

            Console.WriteLine("\n===================================Method pattern ====================================================");

            MethodPattern test2 = new MethodPattern();
            test2.Run(repoFactory);
            Console.ReadLine();


            Console.ReadKey();
        }
    }

    //public enum OrderStatus
    //{
    //    Pending = 1,
    //    Processing = 2,
    //    Shipped = 3,
    //    Delivered = 4,
    //    Cancelled = 5,
    //    Returned = 6
    //}

    //public enum PaymentStatus
    //{
    //    Unpaid = 1,   
    //    Paid = 2,    
    //    Failed = 3,  
    //    Refunded = 4  
    //} 

    //public enum PaymentMethod
    //{
    //    CashOnDelivery = 1,
    //    Bkash = 2,
    //    Nagad = 3,
    //    CreditCard = 4
    //}
    //public enum ProductCondition
    //{
    //    New = 1,
    //    Used = 2,
    //    Refurbished = 3
    //}

    //public abstract class Base
    //{
    //    public int ID { get; set; }
    //}

    //public class Product : Base
    //{
    //    public string ProductName { get; set; }
    //    public string ProDescription { get; set; }
    //    public double Price { get; set; }
    //    public int  StockQuantity { get; set; }
    //    public bool IsAvailable => StockQuantity > 0; 
    //    public virtual Category Category { get; set; }
    //}

    //public class Category : Base
    //{
    //    public string CategoryName { get; set; }
    //}

    //public class Customer : Base
    //{
    //    public string FullName { get; set; }
    //    public string MobileNo { get; set; }
    //    public string Email { get; set; }
    //    public string Password { get; set; }
    //    public string Address { get; set; }
    //}

    //public class CartDetail : Base    //product Details CartDetail
    //{
    //    public virtual Product Product { get; set; } 
    //    public double UnitPrice { get; set; }
    //    public int Quantity { get; set; }
    //    public double TotalPrice => UnitPrice * Quantity;
    //}


    //public class ShoppingCart : Base
    //{
    //    public virtual Customer Customer { get; set; }

    //}

    //public class Order : Base
    //{
    //    public virtual Product Product { get; set; }
    //    public virtual Customer Customer { get; set; }
    //    public DateTime OrderDate { get; set; }
    //    public int Quantity { get; set; }
    //    public double TotalAmount { get; set; }
    //    public OrderStatus orderStatus { get; set; }
    //    public PaymentStatus PaymentStatus { get; set; }
    //    public PaymentMethod PaymentMethod { get; set; }
    //}

    //public class OrderItem : Base
    //{
    //    public virtual Order Order { get; set; } 
    //    public virtual Product Product { get; set; }
    //    public virtual CartDetail Quantity { get; set; }
    //    //public double PricePerUnit { get; set; } 
    //}


    //public interface IRepository<T> where T : Base
    //{
    //    List<T> GetAll();
    //    T GetById(int id);
    //    void AddRange(IEnumerable<T> range);
    //    void Add(T Item);
    //    void Update(T Item);
    //    void Delete(int Id);
    //}

    //public class ProductRepository<T> : IRepository<T> where T : Base
    //{
    //    private readonly List<T> items = new List<T>();
    //    public void Add(T Item)
    //    {
    //        this.items.Add(Item);
    //    }
    //    public void AddRange(IEnumerable<T> range)
    //    {
    //        foreach (var  item in range)
    //        {
    //            this.items.Add(item);
    //        }
    //    }
    //    public void Delete(int Id)
    //    {
    //        var itemToRemove = this.items.FirstOrDefault(i => i.ID == Id);
    //        if ( itemToRemove != null )
    //        {
    //            this.items.Remove(itemToRemove);
    //        }
    //    }
    //    public List<T> GetAll()
    //    {
    //        return this.items.ToList();
    //    }

    //    public T GetById(int id)
    //    {
    //        return this.items.FirstOrDefault(i => i.ID == id);
    //    }

    //    public void Update(T Item)
    //    {
    //        int index = this.items.FindIndex(s => s.ID == Item.ID);
    //        if (index != -1)
    //        {
    //            this.items[index] = Item;
    //        }
    //        else
    //        {
    //            Console.WriteLine("Item not found to update!");
    //        }
    //    }
    //}
    //public interface IRepofactory 
    //{
    //    IRepository<T> createRepo <T>() where T : Base;
    //}
    //public class RepoFactory : IRepofactory
    //{
    //    public IRepository<T> createRepo<T>() where T : Base
    //    {
    //        return new ProductRepository<T>();
    //    }
    //}

    //public class FactoryPattern
    //{
    //    IRepofactory factory;
    //    public FactoryPattern ( IRepofactory facotry)
    //    {
    //        this.factory = facotry;
    //    }

    //    public void Run()
    //    {

    //        IRepository<Category> categorylist = factory.createRepo<Category>();
    //        categorylist.AddRange(new Category[]
    //        {
    //            new Category { ID = 1, CategoryName = "Electronics" },
    //            new Category { ID = 2, CategoryName = "Home Appliances" },
    //            new Category { ID = 3, CategoryName = "Fashion" },
    //            new Category { ID = 4, CategoryName = "Books" },
    //            new Category { ID = 5, CategoryName = "Toys" }
    //        });

    //        Console.WriteLine("=========================== All Product Category ====================\n");
    //        categorylist.GetAll().ForEach(c =>
    //        {
    //            Console.WriteLine($"ID: {c.ID}, Name: {c.CategoryName}");
    //        });
    //        Console.WriteLine("\n");

    //        Console.WriteLine("=========================== Search Product Category  ID = 2 ====================\n");
    //        var scategory = categorylist.GetById(2);
    //        Console.WriteLine($"ID: {scategory.ID}, Name: {scategory.CategoryName}");
    //        Console.WriteLine("\n");


    //        Console.WriteLine("========================== Add new Category ID = 6 ============================\n");
    //        categorylist.Add(new Category { ID = 6, CategoryName = "Sports" });
    //        categorylist.GetAll().ForEach(c =>
    //        {
    //            Console.WriteLine($"ID: {c.ID}, Name: {c.CategoryName}");
    //        });
    //        Console.WriteLine("\n");

    //        Console.WriteLine("============================ Update category ID = 6 ========================\n");
    //        categorylist.Update(new Category { ID = 6, CategoryName = "Sports & Outdoors" });
    //        categorylist.GetAll().ForEach(c =>
    //        {
    //            Console.WriteLine($"ID: {c.ID}, Name: {c.CategoryName}");
    //        });
    //        Console.WriteLine("\n");


    //        Console.WriteLine("============================ Delete category ID = 6 ========================\n");
    //        categorylist.Delete(6);
    //        categorylist.GetAll().ForEach(c =>
    //        {
    //            Console.WriteLine($"ID: {c.ID}, Name: {c.CategoryName}");
    //        });
    //        Console.WriteLine("\n");



    //        IRepository<Product> productlist = factory.createRepo<Product>();
    //        productlist.AddRange(new Product[]
    //        {
    //            new Product { ID = 1, ProductName = "Laptop", ProDescription = "A high-performance laptop", Price = 60999.99, StockQuantity = 10 , Category = categorylist.GetById(1) },
    //            new Product { ID = 2, ProductName = "Smartphone", ProDescription = "A latest model smartphone", Price = 40499.99, StockQuantity = 20 ,Category = categorylist.GetById(1) },
    //            new Product { ID = 3, ProductName = "Led TV", ProDescription = "Smart Led TV with soundbox", Price = 50199.99, StockQuantity = 30 , Category = categorylist.GetById(1)},
    //            new Product { ID = 4, ProductName = "Toys Car", ProDescription = "Noise-cancelling Car", Price = 8999.99, StockQuantity = 40 , Category = categorylist.GetById(5)},
    //            new Product {ID = 5, ProductName = "Microwave/Electric", ProDescription = "A stylish smart Microwave", Price = 14999.99, StockQuantity = 50, Category = categorylist.GetById(2) }
    //        });

    //        Console.WriteLine("=========================== All Product Information ====================\n");
    //        productlist.GetAll().ForEach(p =>
    //        {
    //            Console.WriteLine($"ID: {p.ID}, Name: {p.ProductName}, Description: {p.ProDescription}, Price: {p.Price}, Stock: {p.StockQuantity}, Available: {p.IsAvailable} , Category : {p.Category.CategoryName}");
    //        });
    //        Console.WriteLine("\n");


    //        Console.WriteLine("=========================== Get Product By ID = 1 ====================\n");

    //        var sproduct = productlist.GetById(1);
    //        Console.WriteLine($"ID: {sproduct.ID}, Name: {sproduct.ProductName}, Description: {sproduct.ProDescription}, Price: {sproduct.Price}, Stock: {sproduct.StockQuantity}, Available: {sproduct.IsAvailable} , Category : {sproduct.Category.CategoryName}");
    //        Console.WriteLine("\n");

    //        Console.WriteLine("========================== Add new Product ID = 6 ============================\n");
    //        productlist.Add(new Product { ID = 6, ProductName = "Tablet", ProDescription = "A powerful tablet for work and play", Price = 69999.99, StockQuantity = 12, Category = categorylist.GetById(1) });
    //        productlist.GetAll().ForEach(p =>
    //        {
    //            Console.WriteLine($"ID: {p.ID}, Name: {p.ProductName}, Description: {p.ProDescription}, Price: {p.Price}, Stock: {p.StockQuantity}, Available: {p.IsAvailable} , Category : {p.Category.CategoryName}");
    //        });
    //        Console.WriteLine("\n");

    //        Console.WriteLine("============================ Update Product ID = 6 ========================\n");
    //        productlist.Update(new Product { ID = 6, ProductName = "Tablet Pro", ProDescription = "An upgraded powerful tablet for work and play", Price = 79999.99, StockQuantity = 20, Category = categorylist.GetById(1) });
    //        productlist.GetAll().ForEach(p =>
    //        {
    //            Console.WriteLine($"ID: {p.ID}, Name: {p.ProductName}, Description: {p.ProDescription}, Price: {p.Price}, Stock: {p.StockQuantity}, Available: {p.IsAvailable} , Category : {p.Category.CategoryName}");
    //        });
    //        Console.WriteLine("\n");

    //        Console.WriteLine("============================ Delete Product ID = 6 ========================\n");
    //        productlist.Delete(6);
    //        productlist.GetAll().ForEach(p =>
    //        {
    //            Console.WriteLine($"ID: {p.ID}, Name: {p.ProductName}, Description: {p.ProDescription}, Price: {p.Price}, Stock: {p.StockQuantity}, Available: {p.IsAvailable} , Category : {p.Category.CategoryName}");
    //        });

    //        Console.WriteLine("\n============================  Complete Product Karbar ========================\n");



    //            IRepository<Customer> customerlist = factory.createRepo<Customer>();
    //            customerlist.AddRange(new Customer[]
    //            {
    //            new Customer { ID = 1, FullName = "Nazmul Hossain", MobileNo = "1234567890", Email = "abc@.com", Password = "password123", Address = "123 Main St Dhanmondi" },
    //            new Customer {ID = 2, FullName = "Alamin Khan", MobileNo = "0987654321", Email = "tyui@.com", Password = "password456", Address = "456 Elm St Gulshan" },
    //            new Customer { ID = 3, FullName = "ARabbi Hossain", MobileNo = "5555555555", Email = "qwer@.com", Password = "password789", Address = "789 Oak St Banani" },
    //            new Customer { ID = 4, FullName = "Mehedi Hasan", MobileNo = "1111111111", Email = "asdf@.com", Password = "password321", Address = "321 Pine St Mirpur" }
    //            });

    //            Console.WriteLine("=========================== All Customer Information ====================\n");
    //            customerlist.GetAll().ForEach(c =>
    //            {
    //                Console.WriteLine($"ID: {c.ID}, Name: {c.FullName}, Mobile: {c.MobileNo}, Email: {c.Email}, Password : {c.Password} , Address: {c.Address}");
    //            });
    //            Console.WriteLine("\n");
    //            Console.WriteLine("=========================== Get Customer By ID = 1 ====================\n");
    //            var scustomer = customerlist.GetById(1);
    //            Console.WriteLine($"ID: {scustomer.ID}, Name: {scustomer.FullName}, Mobile: {scustomer.MobileNo}, Email: {scustomer.Email}, Password : {scustomer.Password}, Address: {scustomer.Address}");
    //            Console.WriteLine("\n");
    //            Console.WriteLine("========================== Add new Customer ID = 5 ============================\n");
    //            customerlist.Add(new Customer { ID = 5, FullName = "Uday Mia ", MobileNo = "2222222222", Email = "zxcv@.com", Password = "password654", Address = "654 Cedar St Uttara" });
    //            customerlist.GetAll().ForEach(c =>
    //            {
    //                Console.WriteLine($"ID: {c.ID}, Name: {c.FullName}, Mobile: {c.MobileNo}, Email: {c.Email}, Password : {c.Password} Address: {c.Address}");
    //            });
    //            Console.WriteLine("\n");


    //            Console.WriteLine("============================ Update Customer ID = 5 ========================\n");
    //            customerlist.Update(new Customer { ID = 5, FullName = "Raju Hasan ", MobileNo = "567893456", Email = "zxcv@.com", Password = "password654", Address = "654 Cedar St Gazipur" });
    //            customerlist.GetAll().ForEach(c =>
    //             {
    //                 Console.WriteLine($"ID: {c.ID}, Name: {c.FullName}, Mobile: {c.MobileNo}, Email: {c.Email}, Password : {c.Password} Address: {c.Address}");
    //             });

    //            Console.WriteLine("\n");
    //            Console.WriteLine("============================ Delete Customer ID = 5 ========================\n");
    //            customerlist.Delete(5);
    //            customerlist.GetAll().ForEach(c =>
    //            {
    //                Console.WriteLine($"ID: {c.ID}, Name: {c.FullName}, Mobile: {c.MobileNo}, Email: {c.Email}, Password : {c.Password} Address: {c.Address}");
    //            });
    //            Console.WriteLine("\n");
    //            Console.WriteLine("============================  Complete Customer Karbar ========================\n");


    //            IRepository<CartDetail> cartdetaillist = factory.createRepo<CartDetail>();
    //            cartdetaillist.AddRange(new CartDetail[]
    //            {
    //                new CartDetail { ID = 1, Product = productlist.GetById(1), UnitPrice = 60999.99, Quantity = 10 },
    //                new CartDetail { ID = 2, Product = productlist.GetById(2), UnitPrice = 40499.99, Quantity = 20 },
    //                new CartDetail {ID = 3, Product = productlist.GetById(3), UnitPrice = 50199.99, Quantity = 30 },
    //                new CartDetail { ID = 4, Product = productlist.GetById(4), UnitPrice = 8999.99, Quantity = 40 },
    //                new CartDetail { ID = 5, Product = productlist.GetById(5), UnitPrice = 14999.99, Quantity = 50 }
    //            });
    //            Console.WriteLine("=========================== All Cart Details Information ====================\n");

    //            cartdetaillist.GetAll().ForEach(cd =>
    //            {
    //                Console.WriteLine($"ID: {cd.ID}, Product: {cd.Product.ID}, ProductName : {cd.Product.ProductName} Unit Price: {cd.UnitPrice}, Quantity: {cd.Quantity}, Total Price: {cd.TotalPrice}");
    //            });
    //            Console.WriteLine("\n");

    //            Console.WriteLine("=========================== All Cart Details Search ID = 2 ====================\n");
    //            var scartdetail = cartdetaillist.GetById(2);
    //            Console.WriteLine($"ID: {scartdetail.ID}, Product: {scartdetail.Product.ID}, ProductName : {scartdetail.Product.ProductName} Unit Price: {scartdetail.UnitPrice}, Quantity: {scartdetail.Quantity}, Total Price: {scartdetail.TotalPrice}");
    //            Console.WriteLine("\n");


    //            Console.WriteLine("========================== Add new Cart Detail ID = 6 ============================\n");
    //            cartdetaillist.Add(new CartDetail { ID = 6, Product = productlist.GetById(1), UnitPrice = 60999.99, Quantity = 5 });
    //            cartdetaillist.GetAll().ForEach(cd =>
    //            {
    //                Console.WriteLine($"ID: {cd.ID}, Product: {cd.Product.ID}, ProductName : {cd.Product.ProductName} Unit Price: {cd.UnitPrice}, Quantity: {cd.Quantity}, Total Price: {cd.TotalPrice}");
    //            });

    //            Console.WriteLine("\n");
    //            Console.WriteLine("============================ Update Cart Detail ID = 6 ========================\n");
    //            cartdetaillist.Update(new CartDetail { ID = 6, Product = productlist.GetById(5), UnitPrice = 14999.99, Quantity = 60 });
    //            cartdetaillist.GetAll().ForEach(cd =>
    //            {
    //                Console.WriteLine($"ID: {cd.ID}, Product: {cd.Product.ID}, ProductName : {cd.Product.ProductName} Unit Price: {cd.UnitPrice}, Quantity: {cd.Quantity}, Total Price: {cd.TotalPrice}");
    //            });
    //            Console.WriteLine("\n");
    //            Console.WriteLine("============================ Delete Cart Detail ID = 6 ========================\n");
    //            cartdetaillist.Delete(6);
    //            cartdetaillist.GetAll().ForEach(cd =>
    //            {
    //                Console.WriteLine($"ID: {cd.ID}, Product: {cd.Product.ID}, ProductName : {cd.Product.ProductName} Unit Price: {cd.UnitPrice}, Quantity: {cd.Quantity}, Total Price: {cd.TotalPrice}");
    //            });
    //            Console.WriteLine("\n");
    //            Console.WriteLine("============================  Complete Cart Detail Karbar ========================\n");



    //            IRepository<ShoppingCart> shoppingcaetlist = factory.createRepo<ShoppingCart>();
    //            shoppingcaetlist.AddRange(new ShoppingCart[]
    //            {
    //            new ShoppingCart { ID = 1, Customer = customerlist.GetById(1) },
    //            new ShoppingCart { ID = 2, Customer = customerlist.GetById(2) },
    //            new ShoppingCart { ID = 3, Customer = customerlist.GetById(3) },
    //            new ShoppingCart { ID = 4, Customer = customerlist.GetById(4) }
    //            });
    //            Console.WriteLine("=========================== All Shopping Cart Information ====================\n");
    //            shoppingcaetlist.GetAll().ForEach(sc =>
    //            {
    //                Console.WriteLine($"ID: {sc.ID}, Customer: {sc.Customer.ID}, CustomerName : {sc.Customer.FullName} , CustomerAddress : {sc.Customer.Address} Email : {sc.Customer.Email} Password : {sc.Customer.Password}");
    //            });
    //            Console.WriteLine("\n");


    //            Console.WriteLine("=========================== All Shopping Cart Search ID = 2 ====================\n");
    //            var sshoppingcart = shoppingcaetlist.GetById(2);
    //            Console.WriteLine($"ID: {sshoppingcart.ID}, Customer: {sshoppingcart.Customer.ID}, CustomerName : {sshoppingcart.Customer.FullName} , CustomerAddress : {sshoppingcart.Customer.Address} Email : {sshoppingcart.Customer.Email} Password : {sshoppingcart.Customer.Password}");
    //            Console.WriteLine("\n");


    //            Console.WriteLine("========================== Add new Shopping Cart ID = 5 ============================\n");
    //            shoppingcaetlist.Add(new ShoppingCart { ID = 5, Customer = customerlist.GetById(1) });
    //            shoppingcaetlist.GetAll().ForEach(sc =>
    //            {
    //                Console.WriteLine($"ID: {sc.ID}, Customer: {sc.Customer.ID}, CustomerName : {sc.Customer.FullName} , CustomerAddress : {sc.Customer.Address} Email : {sc.Customer.Email} Password : {sc.Customer.Password}");
    //            });
    //            Console.WriteLine("\n");


    //            Console.WriteLine("============================ Update Shopping Cart ID = 5 ========================\n");
    //            shoppingcaetlist.Update(new ShoppingCart { ID = 5, Customer = customerlist.GetById(2) });
    //            shoppingcaetlist.GetAll().ForEach(sc =>
    //            {
    //                Console.WriteLine($"ID: {sc.ID}, Customer: {sc.Customer.ID}, CustomerName : {sc.Customer.FullName} , CustomerAddress : {sc.Customer.Address} Email : {sc.Customer.Email} Password : {sc.Customer.Password}");
    //            });
    //            Console.WriteLine("\n");

    //            Console.WriteLine("============================ Delete Shopping Cart ID = 5 ========================\n");
    //            shoppingcaetlist.Delete(5);
    //            shoppingcaetlist.GetAll().ForEach(sc =>
    //            {
    //                Console.WriteLine($"ID: {sc.ID}, Customer: {sc.Customer.ID}, CustomerName : {sc.Customer.FullName} , CustomerAddress : {sc.Customer.Address} Email : {sc.Customer.Email} Password : {sc.Customer.Password}");
    //            });
    //            Console.WriteLine("\n");

    //        Console.WriteLine("=========================== Product Order Information ====================\n");



    //        IRepository<Order> orderlist = factory.createRepo<Order>();

    //        void PlaceOrder(int prodId, int qty, int custId)
    //        {
    //            // 1. Input parameter diye product/customer load korun
    //            var targetProduct = productlist.GetById(prodId);
    //            var targetCustomer = customerlist.GetById(custId);

    //            // 2. Load kora dynamic data-gulo check korun (purono variable noy)
    //            if (targetProduct != null && targetCustomer != null)
    //            {
    //                if (targetProduct.StockQuantity >= qty)
    //                {
    //                    targetProduct.StockQuantity -= qty;

    //                    var newOrder = new Order
    //                    {
    //                        ID = orderlist.GetAll().Count + 1,
    //                        Product = targetProduct, // Dynamic product
    //                        Quantity = qty,
    //                        Customer = targetCustomer, // Dynamic customer
    //                        OrderDate = DateTime.Now,
    //                        TotalAmount = targetProduct.Price * qty,
    //                        orderStatus = OrderStatus.Pending,
    //                        PaymentStatus = PaymentStatus.Unpaid,
    //                        PaymentMethod = PaymentMethod.CashOnDelivery
    //                    };

    //                    orderlist.Add(newOrder);
    //                    Console.WriteLine($"Order Success for {targetProduct.ProductName}!");
    //                }
    //                else
    //                {
    //                    Console.WriteLine($"Insufficient Stock for {targetProduct.ProductName}!");
    //                }
    //            }
    //            else
    //            {
    //                Console.WriteLine("Invalid Product or Customer ID!");
    //            }
    //        }


    //        PlaceOrder(1, 10 , 2);    ////productid, quantity , customerid
    //       PlaceOrder(2, 20 , 3);
    //        PlaceOrder(3, 30, 1);
    //        PlaceOrder(4, 40, 4);

    //        Console.WriteLine("=========================== All Order Information ====================\n");
    //        orderlist.GetAll().ForEach(o =>
    //        {
    //            Console.WriteLine($"OrderID : {o.ID}, P.ID : {o.Product.ID} ProductName : {o.Product.ProductName},Quantity : {o.Quantity} , CustomerName : {o.Customer.FullName}, OrderDate: {o.OrderDate}, TotalAmount: {o.TotalAmount}, OrderStatus: {o.orderStatus}, PaymentStatus: {o.PaymentStatus}, PaymentMethod: {o.PaymentMethod}");
    //        });
    //        Console.WriteLine("\n");
    //        Console.WriteLine("============================  Complete Order Karbar ========================\n");
    //        Console.WriteLine("=========================== All Product Information ====================\n");
    //        productlist.GetAll().ForEach(p =>
    //        {
    //            Console.WriteLine($"ID: {p.ID}, Name: {p.ProductName}, Description: {p.ProDescription}, Price: {p.Price}, Stock: {p.StockQuantity}, Available: {p.IsAvailable} , Category : {p.Category.CategoryName}");
    //        });
    //        Console.WriteLine("\n");




    //        IRepository<OrderItem> orderitemlist = factory.createRepo<OrderItem>();
    //        orderitemlist.AddRange(new OrderItem[]
    //        {
    //            new OrderItem() {ID=1,Order = orderlist.GetById(1), Product = productlist.GetById(1), Quantity = cartdetaillist.GetById(1) },
    //            new OrderItem() {ID=2,Order = orderlist.GetById(2), Product = productlist.GetById(2), Quantity = cartdetaillist.GetById(2) },
    //            new OrderItem() {ID=3,Order = orderlist.GetById(3), Product = productlist.GetById(3), Quantity = cartdetaillist.GetById(3) }
    //        });
    //        Console.WriteLine("=========================== All OrderItemList Information ====================\n");
    //        orderitemlist.GetAll().ForEach(o =>
    //        {
    //            Console.WriteLine($"OrderlistID : {o.ID} ProductID : {o.Order.ID} productName :{o.Product.ProductName} UnitPrice : {o.Quantity.UnitPrice} Quantity : {o.Product.StockQuantity} ");
    //        }); Console.WriteLine("\n");
    //    }
    }



    //public class  MethodPattern
    //{
    //    public void Run (IRepofactory factory)
    //    {
    //        IRepository<Category> categorylist = factory.createRepo<Category>();
    //        categorylist.AddRange(new Category[]
    //        {
    //            new Category { ID = 1, CategoryName = "Electronics" },
    //            new Category { ID = 2, CategoryName = "Home Appliances" },
    //            new Category { ID = 3, CategoryName = "Fashion" },
    //            new Category { ID = 4, CategoryName = "Books" },
    //            new Category { ID = 5, CategoryName = "Toys" }
    //        });

    //        Console.WriteLine("=========================== All Product Category ====================\n");
    //        categorylist.GetAll().ForEach(c =>
    //        {
    //            Console.WriteLine($"ID: {c.ID}, Name: {c.CategoryName}");
    //        });
    //        Console.WriteLine("\n");

    //        Console.WriteLine("=========================== Search Product Category  ID = 2 ====================\n");
    //        var scategory = categorylist.GetById(2);
    //        Console.WriteLine($"ID: {scategory.ID}, Name: {scategory.CategoryName}");
    //        Console.WriteLine("\n");


    //        Console.WriteLine("========================== Add new Category ID = 6 ============================\n");
    //        categorylist.Add(new Category { ID = 6, CategoryName = "Sports" });
    //        categorylist.GetAll().ForEach(c =>
    //        {
    //            Console.WriteLine($"ID: {c.ID}, Name: {c.CategoryName}");
    //        });
    //        Console.WriteLine("\n");

    //        Console.WriteLine("============================ Update category ID = 6 ========================\n");
    //        categorylist.Update(new Category { ID = 6, CategoryName = "Sports & Outdoors" });
    //        categorylist.GetAll().ForEach(c =>
    //        {
    //            Console.WriteLine($"ID: {c.ID}, Name: {c.CategoryName}");
    //        });
    //        Console.WriteLine("\n");


    //        Console.WriteLine("============================ Delete category ID = 6 ========================\n");
    //        categorylist.Delete(6);
    //        categorylist.GetAll().ForEach(c =>
    //        {
    //            Console.WriteLine($"ID: {c.ID}, Name: {c.CategoryName}");
    //        });
    //        Console.WriteLine("\n");



    //        IRepository<Product> productlist = factory.createRepo<Product>();
    //        productlist.AddRange(new Product[]
    //        {
    //            new Product { ID = 1, ProductName = "Laptop", ProDescription = "A high-performance laptop", Price = 60999.99, StockQuantity = 10 , Category = categorylist.GetById(1) },
    //            new Product { ID = 2, ProductName = "Smartphone", ProDescription = "A latest model smartphone", Price = 40499.99, StockQuantity = 20 ,Category = categorylist.GetById(1) },
    //            new Product { ID = 3, ProductName = "Led TV", ProDescription = "Smart Led TV with soundbox", Price = 50199.99, StockQuantity = 30 , Category = categorylist.GetById(1)},
    //            new Product { ID = 4, ProductName = "Toys Car", ProDescription = "Noise-cancelling Car", Price = 8999.99, StockQuantity = 40 , Category = categorylist.GetById(5)},
    //            new Product {ID = 5, ProductName = "Microwave/Electric", ProDescription = "A stylish smart Microwave", Price = 14999.99, StockQuantity = 50, Category = categorylist.GetById(2) }
    //        });

    //        Console.WriteLine("=========================== All Product Information ====================\n");
    //        productlist.GetAll().ForEach(p =>
    //        {
    //            Console.WriteLine($"ID: {p.ID}, Name: {p.ProductName}, Description: {p.ProDescription}, Price: {p.Price}, Stock: {p.StockQuantity}, Available: {p.IsAvailable} , Category : {p.Category.CategoryName}");
    //        });
    //        Console.WriteLine("\n");


    //        Console.WriteLine("=========================== Get Product By ID = 1 ====================\n");

    //        var sproduct = productlist.GetById(1);
    //        Console.WriteLine($"ID: {sproduct.ID}, Name: {sproduct.ProductName}, Description: {sproduct.ProDescription}, Price: {sproduct.Price}, Stock: {sproduct.StockQuantity}, Available: {sproduct.IsAvailable} , Category : {sproduct.Category.CategoryName}");
    //        Console.WriteLine("\n");

    //        Console.WriteLine("========================== Add new Product ID = 6 ============================\n");
    //        productlist.Add(new Product { ID = 6, ProductName = "Tablet", ProDescription = "A powerful tablet for work and play", Price = 69999.99, StockQuantity = 12, Category = categorylist.GetById(1) });
    //        productlist.GetAll().ForEach(p =>
    //        {
    //            Console.WriteLine($"ID: {p.ID}, Name: {p.ProductName}, Description: {p.ProDescription}, Price: {p.Price}, Stock: {p.StockQuantity}, Available: {p.IsAvailable} , Category : {p.Category.CategoryName}");
    //        });
    //        Console.WriteLine("\n");

    //        Console.WriteLine("============================ Update Product ID = 6 ========================\n");
    //        productlist.Update(new Product { ID = 6, ProductName = "Tablet Pro", ProDescription = "An upgraded powerful tablet for work and play", Price = 79999.99, StockQuantity = 20, Category = categorylist.GetById(1) });
    //        productlist.GetAll().ForEach(p =>
    //        {
    //            Console.WriteLine($"ID: {p.ID}, Name: {p.ProductName}, Description: {p.ProDescription}, Price: {p.Price}, Stock: {p.StockQuantity}, Available: {p.IsAvailable} , Category : {p.Category.CategoryName}");
    //        });
    //        Console.WriteLine("\n");

    //        Console.WriteLine("============================ Delete Product ID = 6 ========================\n");
    //        productlist.Delete(6);
    //        productlist.GetAll().ForEach(p =>
    //        {
    //            Console.WriteLine($"ID: {p.ID}, Name: {p.ProductName}, Description: {p.ProDescription}, Price: {p.Price}, Stock: {p.StockQuantity}, Available: {p.IsAvailable} , Category : {p.Category.CategoryName}");
    //        });

    //        Console.WriteLine("\n============================  Complete Product Karbar ========================\n");



    //        IRepository<Customer> customerlist = factory.createRepo<Customer>();
    //        customerlist.AddRange(new Customer[]
    //        {
    //            new Customer { ID = 1, FullName = "Nazmul Hossain", MobileNo = "1234567890", Email = "abc@.com", Password = "password123", Address = "123 Main St Dhanmondi" },
    //            new Customer {ID = 2, FullName = "Alamin Khan", MobileNo = "0987654321", Email = "tyui@.com", Password = "password456", Address = "456 Elm St Gulshan" },
    //            new Customer { ID = 3, FullName = "ARabbi Hossain", MobileNo = "5555555555", Email = "qwer@.com", Password = "password789", Address = "789 Oak St Banani" },
    //            new Customer { ID = 4, FullName = "Mehedi Hasan", MobileNo = "1111111111", Email = "asdf@.com", Password = "password321", Address = "321 Pine St Mirpur" }
    //        });

    //        Console.WriteLine("=========================== All Customer Information ====================\n");
    //        customerlist.GetAll().ForEach(c =>
    //        {
    //            Console.WriteLine($"ID: {c.ID}, Name: {c.FullName}, Mobile: {c.MobileNo}, Email: {c.Email}, Password : {c.Password} , Address: {c.Address}");
    //        });
    //        Console.WriteLine("\n");
    //        Console.WriteLine("=========================== Get Customer By ID = 1 ====================\n");
    //        var scustomer = customerlist.GetById(1);
    //        Console.WriteLine($"ID: {scustomer.ID}, Name: {scustomer.FullName}, Mobile: {scustomer.MobileNo}, Email: {scustomer.Email}, Password : {scustomer.Password}, Address: {scustomer.Address}");
    //        Console.WriteLine("\n");
    //        Console.WriteLine("========================== Add new Customer ID = 5 ============================\n");
    //        customerlist.Add(new Customer { ID = 5, FullName = "Uday Mia ", MobileNo = "2222222222", Email = "zxcv@.com", Password = "password654", Address = "654 Cedar St Uttara" });
    //        customerlist.GetAll().ForEach(c =>
    //        {
    //            Console.WriteLine($"ID: {c.ID}, Name: {c.FullName}, Mobile: {c.MobileNo}, Email: {c.Email}, Password : {c.Password} Address: {c.Address}");
    //        });
    //        Console.WriteLine("\n");


    //        Console.WriteLine("============================ Update Customer ID = 5 ========================\n");
    //        customerlist.Update(new Customer { ID = 5, FullName = "Raju Hasan ", MobileNo = "567893456", Email = "zxcv@.com", Password = "password654", Address = "654 Cedar St Gazipur" });
    //        customerlist.GetAll().ForEach(c =>
    //        {
    //            Console.WriteLine($"ID: {c.ID}, Name: {c.FullName}, Mobile: {c.MobileNo}, Email: {c.Email}, Password : {c.Password} Address: {c.Address}");
    //        });

    //        Console.WriteLine("\n");
    //        Console.WriteLine("============================ Delete Customer ID = 5 ========================\n");
    //        customerlist.Delete(5);
    //        customerlist.GetAll().ForEach(c =>
    //        {
    //            Console.WriteLine($"ID: {c.ID}, Name: {c.FullName}, Mobile: {c.MobileNo}, Email: {c.Email}, Password : {c.Password} Address: {c.Address}");
    //        });
    //        Console.WriteLine("\n");
    //        Console.WriteLine("============================  Complete Customer Karbar ========================\n");


    //        IRepository<CartDetail> cartdetaillist = factory.createRepo<CartDetail>();
    //        cartdetaillist.AddRange(new CartDetail[]
    //        {
    //                new CartDetail { ID = 1, Product = productlist.GetById(1), UnitPrice = 60999.99, Quantity = 10 },
    //                new CartDetail { ID = 2, Product = productlist.GetById(2), UnitPrice = 40499.99, Quantity = 20 },
    //                new CartDetail {ID = 3, Product = productlist.GetById(3), UnitPrice = 50199.99, Quantity = 30 },
    //                new CartDetail { ID = 4, Product = productlist.GetById(4), UnitPrice = 8999.99, Quantity = 40 },
    //                new CartDetail { ID = 5, Product = productlist.GetById(5), UnitPrice = 14999.99, Quantity = 50 }
    //        });
    //        Console.WriteLine("=========================== All Cart Details Information ====================\n");

    //        cartdetaillist.GetAll().ForEach(cd =>
    //        {
    //            Console.WriteLine($"ID: {cd.ID}, Product: {cd.Product.ID}, ProductName : {cd.Product.ProductName} Unit Price: {cd.UnitPrice}, Quantity: {cd.Quantity}, Total Price: {cd.TotalPrice}");
    //        });
    //        Console.WriteLine("\n");

    //        Console.WriteLine("=========================== All Cart Details Search ID = 2 ====================\n");
    //        var scartdetail = cartdetaillist.GetById(2);
    //        Console.WriteLine($"ID: {scartdetail.ID}, Product: {scartdetail.Product.ID}, ProductName : {scartdetail.Product.ProductName} Unit Price: {scartdetail.UnitPrice}, Quantity: {scartdetail.Quantity}, Total Price: {scartdetail.TotalPrice}");
    //        Console.WriteLine("\n");


    //        Console.WriteLine("========================== Add new Cart Detail ID = 6 ============================\n");
    //        cartdetaillist.Add(new CartDetail { ID = 6, Product = productlist.GetById(1), UnitPrice = 60999.99, Quantity = 5 });
    //        cartdetaillist.GetAll().ForEach(cd =>
    //        {
    //            Console.WriteLine($"ID: {cd.ID}, Product: {cd.Product.ID}, ProductName : {cd.Product.ProductName} Unit Price: {cd.UnitPrice}, Quantity: {cd.Quantity}, Total Price: {cd.TotalPrice}");
    //        });

    //        Console.WriteLine("\n");
    //        Console.WriteLine("============================ Update Cart Detail ID = 6 ========================\n");
    //        cartdetaillist.Update(new CartDetail { ID = 6, Product = productlist.GetById(5), UnitPrice = 14999.99, Quantity = 60 });
    //        cartdetaillist.GetAll().ForEach(cd =>
    //        {
    //            Console.WriteLine($"ID: {cd.ID}, Product: {cd.Product.ID}, ProductName : {cd.Product.ProductName} Unit Price: {cd.UnitPrice}, Quantity: {cd.Quantity}, Total Price: {cd.TotalPrice}");
    //        });
    //        Console.WriteLine("\n");
    //        Console.WriteLine("============================ Delete Cart Detail ID = 6 ========================\n");
    //        cartdetaillist.Delete(6);
    //        cartdetaillist.GetAll().ForEach(cd =>
    //        {
    //            Console.WriteLine($"ID: {cd.ID}, Product: {cd.Product.ID}, ProductName : {cd.Product.ProductName} Unit Price: {cd.UnitPrice}, Quantity: {cd.Quantity}, Total Price: {cd.TotalPrice}");
    //        });
    //        Console.WriteLine("\n");
    //        Console.WriteLine("============================  Complete Cart Detail Karbar ========================\n");



    //        IRepository<ShoppingCart> shoppingcaetlist = factory.createRepo<ShoppingCart>();
    //        shoppingcaetlist.AddRange(new ShoppingCart[]
    //        {
    //            new ShoppingCart { ID = 1, Customer = customerlist.GetById(1) },
    //            new ShoppingCart { ID = 2, Customer = customerlist.GetById(2) },
    //            new ShoppingCart { ID = 3, Customer = customerlist.GetById(3) },
    //            new ShoppingCart { ID = 4, Customer = customerlist.GetById(4) }
    //        });
    //        Console.WriteLine("=========================== All Shopping Cart Information ====================\n");
    //        shoppingcaetlist.GetAll().ForEach(sc =>
    //        {
    //            Console.WriteLine($"ID: {sc.ID}, Customer: {sc.Customer.ID}, CustomerName : {sc.Customer.FullName} , CustomerAddress : {sc.Customer.Address} Email : {sc.Customer.Email} Password : {sc.Customer.Password}");
    //        });
    //        Console.WriteLine("\n");


    //        Console.WriteLine("=========================== All Shopping Cart Search ID = 2 ====================\n");
    //        var sshoppingcart = shoppingcaetlist.GetById(2);
    //        Console.WriteLine($"ID: {sshoppingcart.ID}, Customer: {sshoppingcart.Customer.ID}, CustomerName : {sshoppingcart.Customer.FullName} , CustomerAddress : {sshoppingcart.Customer.Address} Email : {sshoppingcart.Customer.Email} Password : {sshoppingcart.Customer.Password}");
    //        Console.WriteLine("\n");


    //        Console.WriteLine("========================== Add new Shopping Cart ID = 5 ============================\n");
    //        shoppingcaetlist.Add(new ShoppingCart { ID = 5, Customer = customerlist.GetById(1) });
    //        shoppingcaetlist.GetAll().ForEach(sc =>
    //        {
    //            Console.WriteLine($"ID: {sc.ID}, Customer: {sc.Customer.ID}, CustomerName : {sc.Customer.FullName} , CustomerAddress : {sc.Customer.Address} Email : {sc.Customer.Email} Password : {sc.Customer.Password}");
    //        });
    //        Console.WriteLine("\n");


    //        Console.WriteLine("============================ Update Shopping Cart ID = 5 ========================\n");
    //        shoppingcaetlist.Update(new ShoppingCart { ID = 5, Customer = customerlist.GetById(2) });
    //        shoppingcaetlist.GetAll().ForEach(sc =>
    //        {
    //            Console.WriteLine($"ID: {sc.ID}, Customer: {sc.Customer.ID}, CustomerName : {sc.Customer.FullName} , CustomerAddress : {sc.Customer.Address} Email : {sc.Customer.Email} Password : {sc.Customer.Password}");
    //        });
    //        Console.WriteLine("\n");

    //        Console.WriteLine("============================ Delete Shopping Cart ID = 5 ========================\n");
    //        shoppingcaetlist.Delete(5);
    //        shoppingcaetlist.GetAll().ForEach(sc =>
    //        {
    //            Console.WriteLine($"ID: {sc.ID}, Customer: {sc.Customer.ID}, CustomerName : {sc.Customer.FullName} , CustomerAddress : {sc.Customer.Address} Email : {sc.Customer.Email} Password : {sc.Customer.Password}");
    //        });
    //        Console.WriteLine("\n");

    //        Console.WriteLine("=========================== Product Order Information ====================\n");



    //        IRepository<Order> orderlist = factory.createRepo<Order>();

    //        void PlaceOrder(int prodId, int qty, int custId)
    //        {
    //            // 1. Input parameter diye product/customer load korun
    //            var targetProduct = productlist.GetById(prodId);
    //            var targetCustomer = customerlist.GetById(custId);

    //            // 2. Load kora dynamic data-gulo check korun (purono variable noy)
    //            if (targetProduct != null && targetCustomer != null)
    //            {
    //                if (targetProduct.StockQuantity >= qty)
    //                {
    //                    targetProduct.StockQuantity -= qty;

    //                    var newOrder = new Order
    //                    {
    //                        ID = orderlist.GetAll().Count + 1,
    //                        Product = targetProduct, // Dynamic product
    //                        Quantity = qty,
    //                        Customer = targetCustomer, // Dynamic customer
    //                        OrderDate = DateTime.Now,
    //                        TotalAmount = targetProduct.Price * qty,
    //                        orderStatus = OrderStatus.Pending,
    //                        PaymentStatus = PaymentStatus.Unpaid,
    //                        PaymentMethod = PaymentMethod.CashOnDelivery
    //                    };

    //                    orderlist.Add(newOrder);
    //                    Console.WriteLine($"Order Success for {targetProduct.ProductName}!");
    //                }
    //                else
    //                {
    //                    Console.WriteLine($"Insufficient Stock for {targetProduct.ProductName}!");
    //                }
    //            }
    //            else
    //            {
    //                Console.WriteLine("Invalid Product or Customer ID!");
    //            }
    //        }


    //        PlaceOrder(1, 10, 2);    ////productid, quantity , customerid
    //        PlaceOrder(2, 20, 3);
    //        PlaceOrder(3, 30, 1);
    //        PlaceOrder(4, 40, 4);

    //        Console.WriteLine("=========================== All Order Information ====================\n");
    //        orderlist.GetAll().ForEach(o =>
    //        {
    //            Console.WriteLine($"OrderID : {o.ID}, P.ID : {o.Product.ID} ProductName : {o.Product.ProductName},Quantity : {o.Quantity} , CustomerName : {o.Customer.FullName}, OrderDate: {o.OrderDate}, TotalAmount: {o.TotalAmount}, OrderStatus: {o.orderStatus}, PaymentStatus: {o.PaymentStatus}, PaymentMethod: {o.PaymentMethod}");
    //        });
    //        Console.WriteLine("\n");
    //        Console.WriteLine("============================  Complete Order Karbar ========================\n");
    //        Console.WriteLine("=========================== All Product Information ====================\n");
    //        productlist.GetAll().ForEach(p =>
    //        {
    //            Console.WriteLine($"ID: {p.ID}, Name: {p.ProductName}, Description: {p.ProDescription}, Price: {p.Price}, Stock: {p.StockQuantity}, Available: {p.IsAvailable} , Category : {p.Category.CategoryName}");
    //        });
    //        Console.WriteLine("\n");




    //        IRepository<OrderItem> orderitemlist = factory.createRepo<OrderItem>();
    //        orderitemlist.AddRange(new OrderItem[]
    //        {
    //            new OrderItem() {ID=1,Order = orderlist.GetById(1), Product = productlist.GetById(1), Quantity = cartdetaillist.GetById(1) },
    //            new OrderItem() {ID=2,Order = orderlist.GetById(2), Product = productlist.GetById(2), Quantity = cartdetaillist.GetById(2) },
    //            new OrderItem() {ID=3,Order = orderlist.GetById(3), Product = productlist.GetById(3), Quantity = cartdetaillist.GetById(3) }
    //        });
    //        Console.WriteLine("=========================== All OrderItemList Information ====================\n");
    //        orderitemlist.GetAll().ForEach(o =>
    //        {
    //            Console.WriteLine($"OrderlistID : {o.ID} ProductID : {o.Order.ID} productName :{o.Product.ProductName} UnitPrice : {o.Quantity.UnitPrice} Quantity : {o.Product.StockQuantity} ");
    //        }); Console.WriteLine("\n");
    //    }
    //}

