namespace CourierManagement.Interfaces
{
    public interface ITrackable
    {
        void TrackShipment();

        string GetCurrentLocation();
    }
}