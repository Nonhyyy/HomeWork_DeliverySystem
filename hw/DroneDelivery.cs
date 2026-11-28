namespace hw;

public class DroneDelivery : IDelivery
{
    public string Name  => "Дроном";
    public double Price { get; private set; }
    public double MaxAltitude {get; set;}
    
    public DroneDelivery(double maxAltitude)
    {
        MaxAltitude = maxAltitude;
    }
    
    public void CalculatePrice(double distance)
    {
        Price = distance * 100;
        Console.WriteLine($"Стоимость доставки способом доставки {Name}, на расстояние {distance} стоит: {Price}");

    }

    public void Deliver()
    {
        Console.WriteLine($"Доставка методом доставки {Name}, с максимальной высотой полета {MaxAltitude} выполнена успешно");
    }
}