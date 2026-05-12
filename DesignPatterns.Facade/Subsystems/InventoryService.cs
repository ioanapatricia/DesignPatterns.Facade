namespace DesignPatterns.Facade.Subsystems
{
    class InventoryService
    {
        public bool Reserve(int productId, int quantity)
        {
            Console.WriteLine($"Reserved {quantity}x product #{productId}");
            return true;
        }
    }
}
