namespace MiningObservatory.API.Helper
{
    public class CorsOptionsDto
    {
        public List<string> AllowedOrigins { get; set; } = new();
    }


    public class CloudflareTurnstileOptions
    {
        public string SecretKey { get; set; }
    }

    public class TurnstileResponse
    {
        public bool success { get; set; }
        // You can add other fields if you want (e.g. challenge_ts, hostname, etc.)
    }

}
