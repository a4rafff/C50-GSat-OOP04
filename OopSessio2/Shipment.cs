namespace OopSessio2;

internal abstract class Shipment
{

    private string trackingCode;
    private string description;
    private decimal weight;

    private decimal deliveryFee;

    public DeliveryAddress Destination { get; set; }

   

    public Shipment(string trackingCode)
    {
        TrackingCode = string.IsNullOrWhiteSpace(trackingCode)
        ? "Unknown"
        : trackingCode;
        this.description = "Unknown";
        this.weight = 1;
        this.deliveryFee = 50;
        this.Destination = default;
    }

    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "Unknown" : trackingCode;

        Description = string.IsNullOrWhiteSpace(description) ? "Unknown" : description;

        Weight = weight > 0 ? weight : 1;

        DeliveryFee = deliveryFee > 0 ? deliveryFee : 50;

        Destination = destination;
    }



    public string TrackingCode
    {
        get
        {
            return trackingCode;
        }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                trackingCode = value;
            }
        }

    }



    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                description = value;
            }
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set { weight = value > 0 ? value : weight; }
    }

    public decimal DeliveryFee
    {

        get { return deliveryFee; }
        private set { deliveryFee = value > 0 ? value : deliveryFee; }
    }



    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            deliveryFee = newFee;
        }
    }

    //public virtual void PrintShipment()
    //{
    //    Console.WriteLine($"Tracking Code: {TrackingCode}");
    //    Console.WriteLine($"Description: {Description}");
    //    Console.WriteLine($"Weight: {Weight}");
    //    Console.WriteLine($"Delivery Fee: {DeliveryFee}");
    //    DeliveryAddress.GetFullAddress(Destination);
    //    Console.WriteLine($"Estimated Cost: {EstimatedCost}");
    //}

    public virtual void PrintShipmentName()
    {
    }


    //public virtual decimal EstimatedCost => deliveryFee + ((decimal)weight * 5);

    public abstract decimal EstimatedCost { get; }
    public abstract void PrintShipment();

    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight > 0)
            Weight = newWeight;
    }

    public void UpdateWeight(decimal originalWeight, decimal packingWeight)
    {
        if (originalWeight > 0 && packingWeight >= 0)
            Weight = originalWeight + packingWeight;
    }

}
