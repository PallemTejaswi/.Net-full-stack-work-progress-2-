namespace CourierManagement.Interfaces
{
    public interface IMeasurable
    {
        double CalculateVolume();

        double CalculateVolumetricWeight();

        void DisplayDimensions();
    }
}