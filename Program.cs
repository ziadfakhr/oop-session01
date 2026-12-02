
using System;
using System.Globalization;

//Theoretical section ---------------->

#region question 1
public struct DeliveryAddresstheo
{
    public string City;
    public string Street;
}

// point a ---------> 
//  DeliveryAddress is a struct ---> Value Type
// Copying it creates a separate copy, so modifying the copy does not affect the original.
// عشان هي فاليو تايب ف هياخد نسخه من المتغير خاصه بيه والتعديل فيه مش هيأثر علي الاصلي 

#endregion

//################################################################


#region question 2 
public class Customertheo
{
    public string Name;
}

// point b ---------> 
// Customer is a class (Reference Type).
// Copying it copies the reference, so both variables point to the same object.
// بمعني ان الكاستومر ريفرنس تايب عشان كدا لما ياخد نسخه من المتغير ويعدل فيها المتغير الاصلي هيتغير كمان 

#endregion
//##########################################################################











// practical section ---------------->
// Question 1 - DeliveryAddress Struct


#region Question 1 - DeliveryAddress

public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}

#endregion

// ####################################


// Question 2, 3, 4 - Shipment Class


#region Question 2, 3, 4 - Shipment

public class Shipment
{
    
    private string _description;
    private double _weight;

    // Properties

    public string TrackingCode { get; private set; }

    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    public double Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    public decimal DeliveryFee { get; private set; }

    public DeliveryAddress Destination { get; set; }

    // Calculated Property

    public decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + ((decimal)Weight * 5m);
        }
    }

    // Constructor Overloading

    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50m, default)
    {
    }

    public Shipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("Invalid Tracking Code");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Invalid Description");

        if (weight <= 0)
            throw new ArgumentOutOfRangeException(nameof(weight));

        if (deliveryFee <= 0)
            throw new ArgumentOutOfRangeException(nameof(deliveryFee));

        TrackingCode = trackingCode;
        _description = description;
        _weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    // Methods

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void PrintShipment()
    {
        Console.WriteLine($"TrackingCode: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"DeliveryFee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}

#endregion

// ########################################


// Question 5 - DeliveryCenter Class


#region Question 5 - DeliveryCenter

public class DeliveryCenter
{
    private Shipment?[] _shipments = new Shipment?[10];

    // Integer Indexer

    public Shipment? this[int index]
    {
        get
        {
            if (index >= 0 && index < _shipments.Length)
                return _shipments[index];

            return null;
        }

        set
        {
            if (index >= 0 && index < _shipments.Length)
                _shipments[index] = value;
        }
    }

    // String Indexer

    public Shipment? this[string trackingCode]
    {
        get
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return null;

            foreach (Shipment? shipment in _shipments)
            {
                if (shipment != null &&
                    shipment.TrackingCode.Equals(
                        trackingCode,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return shipment;
                }
            }

            return null;
        }
    }

    // Add Shipment Method

    public bool AddShipment(Shipment? shipment)
    {
        if (shipment == null)
            return false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }
}

#endregion

// ###################################


// Question 6 - Main Application


#region Question 6 - Main

class Program
{
    static void Main()
    {
        // Create DeliveryCenter

        DeliveryCenter center = new DeliveryCenter();

        // Read Three Shipments

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"\n--- Enter Shipment {i + 1} Data ---");

            Console.Write("TrackingCode: ");
            string trackingCode = ReadNonEmptyString();

            Console.Write("Description: ");
            string description = ReadNonEmptyString();

            Console.Write("Weight: ");
            double weight = ReadPositiveDouble();

            Console.Write("DeliveryFee: ");
            decimal deliveryFee = ReadPositiveDecimal();

            Console.Write("City: ");
            string city = ReadNonEmptyString();

            Console.Write("Street: ");
            string street = ReadNonEmptyString();

            Console.Write("Building Number: ");
            int buildingNumber = ReadInteger();

            DeliveryAddress address =
                new DeliveryAddress(city, street, buildingNumber);

            Shipment shipment = new Shipment(
                trackingCode,
                description,
                weight,
                deliveryFee,
                address
            );

            if (center.AddShipment(shipment))
                Console.WriteLine("Shipment added successfully.");
            else
                Console.WriteLine("Delivery Center is full.");
        }

        // Print All Shipments Using Integer Indexer

        Console.WriteLine("\n--- All Shipments ---");

        for (int i = 0; i < 3; i++)
        {
            Shipment? shipment = center[i];

            if (shipment != null)
            {
                shipment.PrintShipment();
                Console.WriteLine();
            }
        }

        // Search Using String Indexer

        Console.Write("\nEnter a tracking code to search: ");

        string searchCode = ReadNonEmptyString();

        Shipment? foundShipment = center[searchCode];

        if (foundShipment != null)
        {
            Console.WriteLine(
                $"Shipment found: {foundShipment.TrackingCode} - " +
                $"{foundShipment.Description}"
            );
        }
        else
        {
            Console.WriteLine("Shipment not found.");
        }

        // Struct Copy Test

        Console.WriteLine("\n--- Struct Copy Test ---");

        DeliveryAddress originalAddress =
            new DeliveryAddress("Cairo", "Tahrir Street", 15);

        DeliveryAddress copiedAddress = originalAddress;

        copiedAddress.Street = "Makram Ebeid Street";
        copiedAddress.BuildingNumber = 20;

        Console.WriteLine(
            $"Original Address: {originalAddress.GetFullAddress()}"
        );

        Console.WriteLine(
            $"Copied Address: {copiedAddress.GetFullAddress()}"
        );
    }

    // Input Validation Methods

    static string ReadNonEmptyString()
    {
        string input;

        do
        {
            input = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(input))
                Console.Write("Value cannot be empty. Try again: ");

        } while (string.IsNullOrWhiteSpace(input));

        return input;
    }

    static double ReadPositiveDouble()
    {
        double value;

        while (!double.TryParse(Console.ReadLine(),NumberStyles.Float,CultureInfo.InvariantCulture,out value) || value <= 0)
        {
            Console.Write("Enter a number greater than 0: ");
        }
        
        return value;
    }

    static decimal ReadPositiveDecimal()
    {
        decimal value;

        while (!decimal.TryParse(Console.ReadLine(),NumberStyles.Number,CultureInfo.InvariantCulture,out value) || value <= 0)
        {
            Console.Write("Enter a number greater than 0: ");
        }

        return value;
    }

    static int ReadInteger()
    {
        int value;

        while (!int.TryParse(Console.ReadLine(), out value))
        {
            Console.Write("Enter a valid integer: ");
        }

        return value;
    }
}

#endregion

// ############################
