using System.ComponentModel.DataAnnotations;

namespace Mushka.Api.Orders.Models;

public class OrderCustomerRequestModel
{
    [Required]
    public string FirstName { get; set; }

    [Required]
    public string LastName { get; set; }

    [Required]
    public string Phone { get; set; }

    public string Email { get; set; }
}
