public interface IVehicle
{
    void Drive();
    bool Refuel(int amount);
}

public class Car : IVehicle
{
    int gasoline;

    public Car(int gasoline)
    {
        this.gasoline = gasoline;
    }

    public void Drive()
    {
        if (gasoline > 0)
        {
            Console.WriteLine("Driving");
        }
    }

    public bool Refuel(int amount)
    {
        gasoline += amount;
        return true;
    }
}