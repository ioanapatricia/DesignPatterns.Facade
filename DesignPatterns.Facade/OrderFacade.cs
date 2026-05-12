using DesignPatterns.Facade.Subsystems;

namespace DesignPatterns.Facade
{
    class OrderFacade
    {
        private readonly InventoryService _inventory = new();
        private readonly PaymentService _payment = new();
        private readonly ShippingService _shipping = new();
        private readonly NotificationService _notification = new();

        public bool PlaceOrder(int productId, int quantity, string customerId, string email, decimal price)
        {
            if (!_inventory.Reserve(productId, quantity))
                return false;

            if (!_payment.Charge(customerId, price))
                return false;

            var trackingCode = _shipping.CreateLabel(productId);
            _notification.SendConfirmation(email, trackingCode);

            Console.WriteLine("Order placed successfully!");
            return true;
        }
    }
}
