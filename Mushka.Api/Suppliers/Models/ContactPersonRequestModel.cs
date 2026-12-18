using System;
using System.ComponentModel.DataAnnotations;

namespace Mushka.Api.Suppliers.Models;

public class ContactPersonRequestModel
{
    [Required]
    public string Name { get; set; }

    public string Email { get; set; }

    public string Phones { get; set; }
}
