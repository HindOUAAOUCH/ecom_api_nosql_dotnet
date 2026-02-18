namespace ECOM_API_NOSQL_DOTNET.Settings
{
    public class MongoDbConfiguration
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string Database { get; set; } = string.Empty;
        public Dictionary<string, string> Collections { get; set; } = new();
    }
}