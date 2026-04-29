using System;

namespace ECommerceSystem
{
    // ==========================================
    // BASE COMPONENT
    // ==========================================
    public interface IProduct
    {
        string GetName();
        double GetPrice();
    }

    // ==========================================
    // TASK 1: CREATIONAL - FACTORY PATTERN
    // Goal: Centralize product creation.
    // ==========================================
    public class Electronics : IProduct
    {
        public string GetName() => "High-End Laptop";
        public double GetPrice() => 1500.00;
    }

    public class Clothing : IProduct
    {
        public string GetName() => "Cotton T-Shirt";
        public double GetPrice() => 25.00;
    }

    public static class ProductFactory
    {
        // The Factory method creates objects without exposing the instantiation logic
        public static IProduct CreateProduct(string type)
        {
            return type.ToLower() switch
            {
                "electronics" => new Electronics(),
                "clothing" => new Clothing(),
                _ => throw new ArgumentException("Unknown product type")
            };
        }
    }

    // ==========================================
    // TASK 2: STRUCTURAL - DECORATOR PATTERN
    // Goal: Add discounts dynamically without altering the product classes.
    // ==========================================

    // Base Decorator
    public abstract class ProductDecorator : IProduct
    {
        protected IProduct _product;

        public ProductDecorator(IProduct product)
        {
            _product = product;
        }

        public virtual string GetName() => _product.GetName();
        public virtual double GetPrice() => _product.GetPrice();
    }

    // Concrete Decorator: Percentage Discount
    public class SeasonalDiscountDecorator : ProductDecorator
    {
        private readonly double _discountPercentage;

        public SeasonalDiscountDecorator(IProduct product, double percentage) : base(product)
        {
            _discountPercentage = percentage;
        }

        public override string GetName() => $"{_product.GetName()} ({_discountPercentage}% Off)";
        public override double GetPrice() => _product.GetPrice() * (1 - _discountPercentage / 100);
    }

    // ==========================================
    // TASK 3: BEHAVIORAL - STRATEGY PATTERN
    // Goal: Swap payment methods at runtime.
    // ==========================================
    public interface IPaymentStrategy
    {
        void ProcessPayment(double amount);
    }

    public class CreditCardPayment : IPaymentStrategy
    {
        public void ProcessPayment(double amount) => Console.WriteLine($"Processing ${amount:F2} via Credit Card.");
    }

    public class PayPalPayment : IPaymentStrategy
    {
        public void ProcessPayment(double amount) => Console.WriteLine($"Processing ${amount:F2} via PayPal.");
    }

    // The Context class that uses the Strategy
    public class OrderCheckout
    {
        private IPaymentStrategy _paymentMethod;

        public void SetPaymentMethod(IPaymentStrategy paymentMethod)
        {
            _paymentMethod = paymentMethod;
        }

        public void Checkout(double finalAmount)
        {
            if (_paymentMethod == null)
            {
                throw new InvalidOperationException("Please select a payment method before checking out.");
            }
            _paymentMethod.ProcessPayment(finalAmount);
        }
    }

    // ==========================================
    // MAIN EXECUTION (Putting it all together)
    // ==========================================
    class Program
    {
        static void Main()
        {
            Console.WriteLine("--- E-Commerce System Started ---\n");

            // 1. FACTORY IN ACTION: Creating a product
            IProduct myItem = ProductFactory.CreateProduct("electronics");
            Console.WriteLine($"Added to cart: {myItem.GetName()} | Price: ${myItem.GetPrice()}");

            // 2. DECORATOR IN ACTION: Applying a 10% discount
            IProduct discountedItem = new SeasonalDiscountDecorator(myItem, 10);
            Console.WriteLine($"Applied Discount: {discountedItem.GetName()} | New Price: ${discountedItem.GetPrice()}");

            // 3. STRATEGY IN ACTION: Selecting payment method and checking out
            OrderCheckout checkoutSystem = new OrderCheckout();

            // User chooses PayPal
            checkoutSystem.SetPaymentMethod(new PayPalPayment());

            Console.WriteLine("\n--- Processing Order ---");
            checkoutSystem.Checkout(discountedItem.GetPrice());

            Console.WriteLine("\nOrder Complete! Press any key to exit.");
            Console.ReadKey();
        }
    }
}