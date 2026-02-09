using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace UserService.Models;

public enum AppRole
{
    Client,
    Provider
}

public class User : IdentityUser
{
    [MaxLength(120)]
    public string? FullName { get; set; }

    public AppRole Role { get; set; } = AppRole.Client;

    [MaxLength(200)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(20)]
    public string? PostalCode { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }
}
