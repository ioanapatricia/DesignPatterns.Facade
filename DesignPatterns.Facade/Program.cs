using DesignPatterns.Facade;

var orders = new OrderFacade();
orders.PlaceOrder(productId: 42, quantity: 2, customerId: "C001", email: "user@example.com", price: 59.99m);
