namespace hw;

public interface IDelivery
{
    string Name { get;}
    double Price { get;}
    void CalculatePrice(double distance);
    void Deliver();
}