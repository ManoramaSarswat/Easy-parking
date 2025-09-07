using ParkingLotDesign;
using ParkingLotDesign.Strategy;
using System.Collections.Concurrent;

class ParkingLot
{
    private IParkingStrategy parkingStrategy;
    private IFeeStrategy feeStrategy;
    private static ParkingLot parkingLotInstance;
    private readonly object mainLock = new object();
    private static readonly object instanceLock = new object();
    private readonly List<ParkingSpot> spots = new();
    private readonly ConcurrentDictionary<int, ParkingTicket> activeTickets = new();
    private readonly HashSet<ParkingSpot> availableSpots = new();

    private ParkingLot(int totalSpots)
    {
        this.parkingStrategy = new NearestParkingStrategy();
        this.feeStrategy = new FixedFeeStrategy();

        for (int i = 1; i <= totalSpots; i++)
        {
            var spot = new ParkingSpot(i, VehicleType.SMALL);
            availableSpots.Add(spot);
            spots.Add(spot);
        }
    }

    public static ParkingLot GetInstance(int totalSpots)
    {
        if (parkingLotInstance == null)
        {
            lock (instanceLock)
            {
                parkingLotInstance ??= new ParkingLot(totalSpots);
            }
        }

        return parkingLotInstance;
    }

    public void SetParkingStrategy(IParkingStrategy _parkingStrategy)
    {
        this.parkingStrategy = _parkingStrategy;
    }

    public void SetFeeStrategy(IFeeStrategy _feeStrategy)
    {
        this.feeStrategy= _feeStrategy;
    }

    public ParkingTicket? ParkVehicle(Vehicle vehicle)
    {
        lock (mainLock)
        {
            var spot = parkingStrategy.FindSpot(vehicle, spots);
            if (spot != null)
            {

                spot.ParkVehicle(vehicle);
                var ticket = new ParkingTicket(vehicle, spot);
                activeTickets.TryAdd(vehicle.GetVehicleId(), ticket);
                return ticket;
            }
            else
            {
                Console.WriteLine($"no available spot for vehicle {vehicle.GetVehicleId()}");
                return null;
            }
        }
    }

    public double? UnparkVehicle(int vehicleId)
    {
        lock(mainLock) {
            if (activeTickets.TryRemove(vehicleId, out ParkingTicket parkingTicket))
            {
                parkingTicket.GetSpot().UnParkVehicle(vehicleId);
                parkingTicket.SetExitTime();
                var fee = feeStrategy.GetParkingFees(parkingTicket);
                return fee;
            }
            else
            {
                Console.WriteLine($"ticket not fond for {vehicleId}");
                return null;
            }
        }
    }

    public int DisplayAvailability()
    {
        return availableSpots.Count - activeTickets.Count;
    }
}
