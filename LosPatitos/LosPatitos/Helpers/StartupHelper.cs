namespace LosPatitos.Helpers
{
    public class StartupHelper
    {
        public static string JwtKey { get; set; } = "claveprueba1234567890";
        public static string JwtIssuer { get; set; } = "LosPatitosApp";
        public static string JwtAudience { get; set; } = "LosPatitosApp";
    }
}
