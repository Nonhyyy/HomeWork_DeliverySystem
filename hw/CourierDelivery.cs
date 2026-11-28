namespace hw;

public class CourierDelivery : IDelivery
{
    public string Name => "Курьером";
    public double Price { get; private set; }
    public string CourierName {get; set;}
    
    public CourierDelivery(string courierName)
    {
        CourierName = courierName;
    }
    
    public void CalculatePrice(double distance)
    {
        Price = distance * 50;
        Console.WriteLine($"Стоимость доставки способом доставки {Name}, на расстояние {distance} стоит: {Price}");

    }

    public void Deliver()
    {
        Console.WriteLine($"Доставка методом доставки {Name}, курьером {CourierName} выполнена успешно");
    }
}