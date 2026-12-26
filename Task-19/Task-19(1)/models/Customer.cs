
namespace CourierManagement.Models
{
    // Positional Record
    public record Customer(
        int CustomerId,
        string CustomerName,
        string Email,
        string PhoneNumber,
        string Address
    );
}
