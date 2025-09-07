// See https://aka.ms/new-console-template for more information
using ParkingLotDesign;
using ParkingLotDesign.Strategy;

var  parkingLot = ParkingLot.GetInstance(20000);

parkingLot.SetParkingStrategy(new NearestParkingStrategy());
parkingLot.SetFeeStrategy(new VehicleBaseStrategy());

Console.WriteLine($"available spots : {parkingLot.DisplayAvailability()}");

var bike = new Bike(123, ParkingLotDesign.VehicleType.SMALL);
var car = new Car(456, VehicleType.MEDIUM);
var truck = new Truck(789, VehicleType.LARGE);

var bikeTkt = parkingLot.ParkVehicle(bike);
var carTkt = parkingLot.ParkVehicle(car);
var truckTkt = parkingLot.ParkVehicle(truck);

Console.WriteLine($"available spots after parking : {parkingLot.DisplayAvailability()}");

if (truckTkt != null)
{
    var fee = parkingLot.UnparkVehicle(truckTkt.GetVehicle().GetVehicleId());

    if (fee != null )
    {
        Console.WriteLine($"vehicle parking fee: {fee}");
    }
}


Console.WriteLine($"available spots after one vehicle leaves : {parkingLot.DisplayAvailability()}");


