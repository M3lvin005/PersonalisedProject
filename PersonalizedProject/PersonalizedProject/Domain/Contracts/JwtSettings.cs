namespace PersonalizedProject.Domain.Contracts
{
    public class JwtSettings
    {
        public string? key { get; set; }
        public string ValidIssuer { get; set; }
        public string ValidAudience { get; set; }
        public double Expires { get; set; }
    }
}
