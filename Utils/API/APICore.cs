namespace Utils.API
{
    public abstract record APICore
    {
        private const string GameServerUrl = "http://localhost:8000";
        public static string GetURL => GameServerUrl;
    }
}