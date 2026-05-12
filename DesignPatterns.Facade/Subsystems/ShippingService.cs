namespace DesignPatterns.Facade.Subsystems
{
    class ShippingService
    {
        public string CreateLabel(int orderId)
        {
            Console.WriteLine($"Shipping label created for order #{orderId}");
            return "TRACK-9981";
        }
    }
}
