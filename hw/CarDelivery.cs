namespace hw;

public class CarDelivery : IDelivery
{
    public string Name => "На машине";
    public double Price { get; private set; }
    public string CarMark { get; set; }
    
    public CarDelivery(string carMark)
    {
        CarMark = carMark;
    }

    public void CalculatePrice(double distance)
    {
        Price = distance * 30 + 200;
        Console.WriteLine($"Стоимость доставки способом доставки {Name}, на расстояние {distance} стоит: {Price}");
    }

    public void Deliver()
    {
        Console.WriteLine($"Доставка методом доставки {Name}, маркой автомобиля {CarMark} выполнена успешно");
    }
}