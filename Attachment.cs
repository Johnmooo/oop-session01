using System;

// Q1
struct DeliveryAddress
{
    public string City, Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int building)
    {
        City = city;
        Street = street;
        BuildingNumber = building;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}

// Q2
class Shipment
{
    public string TrackingCode;
    public string Description;
    public double Weight;
    public decimal DeliveryFee;
    public DeliveryAddress Destination;

    public decimal EstimatedCost
    {
        get { return DeliveryFee + (decimal)Weight * 5; }
    }

    // 3
    public Shipment(string code)
    {
        TrackingCode = code;
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;
        Destination = new DeliveryAddress("Unknown", "Unknown", 0);
    }
    public Shipment(string code, string desc,
                    double w, decimal fee,
                    DeliveryAddress dest)
    {
        TrackingCode = code;
        Description = desc;
        Weight = w;
        DeliveryFee = fee;
        Destination = dest;
    }

    //  4
    public void UpdateDeliveryFee(decimal fee)
    {
        if (fee > 0)
            DeliveryFee = fee;
    }

    public void PrintShipment()
    {
        Console.WriteLine($"Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight}");
        Console.WriteLine($"Fee: {DeliveryFee}");
        Console.WriteLine($"Address: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        Console.WriteLine();
    }
}

// 5
class DeliveryCenter
{
    Shipment[] shipments = new Shipment[10];
    int count = 0;

    public void AddShipment(Shipment s)
    {
        if (count < 10)
            shipments[count++] = s;
    }

    public Shipment GetShipment(int index)
    {
        return shipments[index];
    }

    public Shipment Search(string code)
    {
        foreach (Shipment s in shipments)
        {
            if (s != null && s.TrackingCode == code)
                return s;
        }
        return null;
    }
}

// Q6
class Program
{
    static void Main()
    {
        DeliveryCenter center = new DeliveryCenter();

        for (int i = 0; i < 3; i++)
        {
            Console.Write("Code: ");
            string code = Console.ReadLine();

            Console.Write("Description: ");
            string desc = Console.ReadLine();

            center.AddShipment(
                new Shipment(
                    code,
                    desc,
                    5,
                    100,
                    new DeliveryAddress("Cairo", "Street", 1)
                ));
        }

        Console.WriteLine("\nAll Shipments");

        for (int i = 0; i < 3; i++)
            center.GetShipment(i).PrintShipment();

        Console.Write("\nSearch Code: ");
        string codeSearch = Console.ReadLine();

        Shipment result = center.Search(codeSearch);

        if (result != null)
            result.PrintShipment();
        else
            Console.WriteLine("Shipment Not Found");

        DeliveryAddress original =
            new DeliveryAddress("Cairo", "Tahrir", 15);

        DeliveryAddress copy = original;
        copy.BuildingNumber = 20;

        Console.WriteLine("\nOriginal Address:");
        Console.WriteLine(original.GetFullAddress());

        Console.WriteLine("Copied Address:");
        Console.WriteLine(copy.GetFullAddress());
    }
}