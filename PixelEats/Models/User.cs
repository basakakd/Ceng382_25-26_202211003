using System.ComponentModel.DataAnnotations.Schema;

namespace PixelEats.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = "User";

        public string Address { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string District { get; set; } = string.Empty;

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public bool IsEmailVerified { get; set; } = false;

        public string VerificationCode { get; set; } = string.Empty;

        public string? ResetPasswordToken { get; set; }

        public DateTime? ResetPasswordTokenExpiry { get; set; }

        [NotMapped]
        public double DistanceKm { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}