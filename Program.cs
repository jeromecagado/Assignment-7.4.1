namespace Assignment_7._4._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ParkingSystem carpark = new ParkingSystem(1, 1, 0);
            Console.WriteLine($"{carpark.AddCar(1)}");
            Console.WriteLine($"{carpark.AddCar(2)}");
            Console.WriteLine($"{carpark.AddCar(3)}");
            Console.WriteLine($"{carpark.AddCar(1)}");
        }
    }
}
