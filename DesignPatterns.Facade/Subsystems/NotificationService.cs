namespace DesignPatterns.Facade.Subsystems
{
    class NotificationService
    {
        public void SendConfirmation(string email, string trackingCode)
        {
            Console.WriteLine($"Email sent to {email} | Tracking: {trackingCode}");
        }
    }
}
