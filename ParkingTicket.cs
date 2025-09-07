namespace ParkingLotDesign
{
    class ParkingTicket
    {
        private readonly string _ticketId;
        private readonly Vehicle _vehicle;
        private readonly ParkingSpot _spot;
        private readonly DateTime _entryTime;
        private DateTime _exitTime;

        public ParkingTicket(Vehicle vehicle, ParkingSpot spot)
        {
            this._ticketId = Guid.NewGuid().ToString();
            this._vehicle = vehicle;
            this._spot = spot;
            this._entryTime = DateTime.UtcNow;
        }

        public string GetTicketId()
        {
            return _ticketId;
        }

        public Vehicle GetVehicle() {
            return _vehicle;
        }

        public ParkingSpot GetSpot() {
            return _spot;
        }

        public DateTime GetEntryTime() {
            return _entryTime;
        }

        public DateTime GetExitTime() {
            return _exitTime;
        }

        public void SetExitTime()
        {
            this._exitTime = DateTime.UtcNow;
        }
    }
}
