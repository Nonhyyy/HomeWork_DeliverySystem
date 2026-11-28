using hw;

List<IDelivery> deliveries = new List<IDelivery>()
{
    new CourierDelivery("Артем"),
    new CarDelivery("Лада"),
    new DroneDelivery(1000)
};

IDelivery cheapest = deliveries[0];

foreach (var delivery in deliveries)
{
    Console.WriteLine(delivery.Name);
    delivery.CalculatePrice(10);
    delivery.Deliver();
    
    if (delivery.Price < cheapest.Price)
    {
        cheapest = delivery;
    }
}

Console.WriteLine($"Самый дешевый способ доставки на 10 км, это доставка способом {cheapest.Name}. Цена: {cheapest.Price} рублей");

