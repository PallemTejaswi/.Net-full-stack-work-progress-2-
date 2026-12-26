
using System;

namespace CourierManagement.Models
{
    // Positional Record
    public record TrackingDetails(
        int TrackingId,
        string CurrentLocation,
        string DeliveryStatus,
        DateTime UpdatedDate
    );
}
