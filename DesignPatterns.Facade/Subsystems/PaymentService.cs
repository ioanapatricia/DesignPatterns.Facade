namespace DesignPatterns.Facade.Subsystems
{
    class PaymentService
    {
        public bool Charge(string customerId, decimal amount)
        {
            Console.WriteLine($"Charged ${amount} to customer {customerId}");
            return true;
        }
    }
}
