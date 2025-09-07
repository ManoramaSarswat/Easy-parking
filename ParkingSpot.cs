namespace ParkingLotDesign
{
    class ParkingSpot
    {
        private readonly int _spotId;
        private readonly VehicleType _spotType;

        private bool _isOccupied;
        private Vehicle _parkedVehicle;
        private readonly object _lock = new object();

        public ParkingSpot(int spotId, VehicleType spotSize)
        {
            this._spotId = spotId;
            this._spotType = spotSize;
            this._isOccupied = false;
            this._parkedVehicle = null;
        }

        public int GetSpotId()
        {
            return _spotId;
        }

        public VehicleType GetSpotType()
        {
            return _spotType;
        }

        public bool IsOccupied()
        {
            lock (_lock)
            {
                return _isOccupied;
            }
        }

        public bool IsSpotAvailable()
        {
            return _isOccupied;
        }

        public void ParkVehicle(Vehicle vehicle) {
            lock (_lock) {
                this._parkedVehicle = vehicle;
                this._isOccupied = true;
            }
        }

        public void UnParkVehicle(int vehicleId) {
            lock (_lock) {
                this._parkedVehicle = null;
                this._isOccupied = false;
            }
        }

    }
}
