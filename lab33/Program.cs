using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== SRP Example ===");
        Invoice invoice = new Invoice
        {
            Id = 1,
            Items = new List<Item>
            {
                new Item { Name = "Laptop", Price = 1000 },
                new Item { Name = "Mouse", Price = 50 }
            },
            TaxRate = 0.2
        };

        InvoiceCalculator calculator = new InvoiceCalculator();
        double total = calculator.CalculateTotal(invoice);
        Console.WriteLine($"Invoice total: {total}");

        InvoiceRepository repo = new InvoiceRepository();
        repo.Save(invoice);

        Console.WriteLine("\n=== OCP Example ===");
        List<IDiscountStrategy> discounts = new List<IDiscountStrategy>
        {
            new RegularDiscount(),
            new SilverDiscount(),
            new GoldDiscount(),
            new PlatinumDiscount()
        };

        double amount = 1000;
        foreach (var discount in discounts)
        {
            Console.WriteLine($"{discount.GetType().Name}: {discount.ApplyDiscount(amount)}");
        }

        Console.WriteLine("\n=== ISP Example ===");
        HumanWorker human = new HumanWorker();
        human.Work();
        human.Eat();
        human.Sleep();

        RobotWorker robot = new RobotWorker();
        robot.Work();

        Console.WriteLine("\n=== DIP Example ===");
        INotificationService emailService = new EmailService();
        INotificationService smsService = new SmsService();

        Notification notifyEmail = new Notification(emailService);
        Notification notifySms = new Notification(smsService);

        notifyEmail.Send("Hello via Email!");
        notifySms.Send("Hello via SMS!");
    }
}

// ========== SRP (Single Responsibility Principle) ==========
public class Item
{
    public string Name { get; set; }
    public double Price { get; set; }
}

public class Invoice
{
    public int Id { get; set; }
    public List<Item> Items { get; set; }
    public double TaxRate { get; set; }
}

public class InvoiceCalculator
{
    public double CalculateTotal(Invoice invoice)
    {
        double subTotal = 0;
        foreach (var item in invoice.Items)
        {
            subTotal += item.Price;
        }
        return subTotal + (subTotal * invoice.TaxRate);
    }
}

public class InvoiceRepository
{
    public void Save(Invoice invoice)
    {
        Console.WriteLine($"Invoice {invoice.Id} saved to database.");
    }
}

// ========== OCP (Open/Closed Principle) ==========
public interface IDiscountStrategy
{
    double ApplyDiscount(double amount);
}

public class RegularDiscount : IDiscountStrategy
{
    public double ApplyDiscount(double amount) => amount;
}

public class SilverDiscount : IDiscountStrategy
{
    public double ApplyDiscount(double amount) => amount * 0.9;
}

public class GoldDiscount : IDiscountStrategy
{
    public double ApplyDiscount(double amount) => amount * 0.8;
}

public class PlatinumDiscount : IDiscountStrategy
{
    public double ApplyDiscount(double amount) => amount * 0.7;
}

// ========== ISP (Interface Segregation Principle) ==========
public interface IWorkable
{
    void Work();
}

public interface IEatable
{
    void Eat();
}

public interface ISleepable
{
    void Sleep();
}

public class HumanWorker : IWorkable, IEatable, ISleepable
{
    public void Work()
    {
        Console.WriteLine("Human is working.");
    }

    public void Eat()
    {
        Console.WriteLine("Human is eating.");
    }

    public void Sleep()
    {
        Console.WriteLine("Human is sleeping.");
    }
}

public class RobotWorker : IWorkable
{
    public void Work()
    {
        Console.WriteLine("Robot is working.");
    }
}

// ========== DIP (Dependency Inversion Principle) ==========
public interface INotificationService
{
    void Send(string message);
}

public class EmailService : INotificationService
{
    public void Send(string message)
    {
        Console.WriteLine($"Отправка Email: {message}");
    }
}

public class SmsService : INotificationService
{
    public void Send(string message)
    {
        Console.WriteLine($"Отправка SMS: {message}");
    }
}

public class Notification
{
    private readonly INotificationService _service;

    public Notification(INotificationService service)
    {
        _service = service;
    }

    public void Send(string message)
    {
        _service.Send(message);
    }
}
