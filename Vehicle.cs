using ParkingLotDesign;

abstract class Vehicle
{
    protected readonly int _vehicleId;
    protected readonly VehicleType _vehicleType;

    public Vehicle(int vehicleId, VehicleType vehicleType)
    {
        _vehicleId = vehicleId;
        _vehicleType = vehicleType;
    }
    public int GetVehicleId()
    {
        return _vehicleId;
    }

    public VehicleType GetVehicleType()
    {
        return _vehicleType;
    }
}

class Bike : Vehicle
{
    public Bike(int vehicleId, VehicleType vehicleType) : base(vehicleId, vehicleType)
    {
    }
}

class Car : Vehicle
{
    public Car(int vehicleId, VehicleType vehicleType) : base(vehicleId, vehicleType)
    {
    }
}

class Truck : Vehicle
{
    public Truck(int vehicleId, VehicleType vehicleType) : base(vehicleId, vehicleType)
    {
    }
}
