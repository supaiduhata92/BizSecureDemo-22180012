namespace BizSecureDemo22180012.Models
{
    public class AppUser
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        // Brute-force protection
        public int? FailedLogins { get; set; }
        public DateTime? LockoutUntilUtc { get; set; }

    }
}
