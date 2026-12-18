

namespace OopSessio2;

internal class Driver
{

    public int DriverId { get; set; }
    public string FullName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;

    public Driver(int driverId, string fullName, string phoneNumber)
    {
        DriverId = driverId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }

    public override string ToString()
    {
        return $"Driver :{FullName}";
    }



}
