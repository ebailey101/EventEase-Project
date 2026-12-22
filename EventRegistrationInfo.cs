using System.ComponentModel.DataAnnotations;

namespace EventEase.Models;

public sealed class EventRegistrationInfo
{
    [Required(ErrorMessage = "Enter your name.")]
    [StringLength(100)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(254)]
    public string Email { get; set; } = "";

    public bool Attended { get; set; }
}
