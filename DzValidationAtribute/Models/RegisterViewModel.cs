using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace DzValidationAtribute.Models
{
    public class RegisterViewModel
    {
        [Key]
        public int Id { get; set; }

        [ValidateNever]
        public bool TermsOfService { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [Compare("ConfirmPassword", ErrorMessage = "Passwords do not match.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm your password.")]
        public string ConfirmPassword { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string EmailAddress { get; set; }

        [Phone(ErrorMessage = "Invalid phone number.")]
        public string PhoneNumber { get; set; }

        [Range(18, 100, ErrorMessage = "Age must be between 18 and 100.")]
        public int Age { get; set; }

        [Remote(action: "IsUsernameAvailable", controller: "Accaunt",
            ErrorMessage = "Username is already taken.")]
        [RegularExpression(@"^[a-zA-Z0-9_]+$",
            ErrorMessage = "Only letters, numbers and _ allowed.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        public string LastName { get; set; }

        [Url(ErrorMessage = "Invalid URL.")]
        public string Url { get; set; }
    }
}