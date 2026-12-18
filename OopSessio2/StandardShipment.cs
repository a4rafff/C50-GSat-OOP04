
namespace OopSessio2;

internal class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode , string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine("StandardShipment");
    }

    public override void PrintShipmentName()
    {
        Console.WriteLine("Standard Shipment Printed Successfully.");
    }
}
