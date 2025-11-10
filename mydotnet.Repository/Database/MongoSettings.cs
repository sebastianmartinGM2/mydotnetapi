namespace mydotnet.Repository.Database;

public sealed class MongoSettings
{
    public string ConnectionString { get; init; } = string.Empty;
    public string Database { get; init; } = string.Empty;

    // Load settings from environment variables and optional .env file
    public static MongoSettings FromEnvironment(string? envFilePath = null)
    {
        // Try to load .env if present
        try
        {
            if (!string.IsNullOrWhiteSpace(envFilePath))
            {
                DotNetEnv.Env.Load(envFilePath);
            }
            else
            {
                // Load default .env if exists in current directory
                if (System.IO.File.Exists(".env"))
                {
                    DotNetEnv.Env.Load();
                }
            }
        }
        catch
        {
            // Ignore load errors; fall back to environment variables
        }

        var connectionString =
            Environment.GetEnvironmentVariable("MONGO_CONNECTION_STRING")
            ?? Environment.GetEnvironmentVariable("MONGO__CONNECTIONSTRING")
            ?? string.Empty;

        var database =
            Environment.GetEnvironmentVariable("MONGO_DATABASE")
            ?? Environment.GetEnvironmentVariable("MONGO__DATABASE")
            ?? string.Empty;

        return new MongoSettings
        {
            ConnectionString = connectionString,
            Database = database
        };
    }
}
