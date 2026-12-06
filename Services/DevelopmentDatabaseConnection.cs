using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Npgsql;

namespace Stage.Services;

public sealed class DevelopmentDatabaseConnection : IDisposable
{
    private readonly NpgsqlDataSource? _dataSource;

    public DevelopmentDatabaseConnection()
    {
#if DEBUG
        LoadLaunchSettings();
        var connectionString = GetSetting("APP_GESTION_FINANCE_CONNECTION_STRING");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = "localhost",
                Port = 5432,
                Database = "app_gestion_finance",
                Username = "postgres",
                Timeout = 5,
                CommandTimeout = 5,
                ApplicationName = "Stage-Development"
            };

            var password = GetSetting("APP_GESTION_FINANCE_PASSWORD");
            if (!string.IsNullOrWhiteSpace(password))
            {
                builder.Password = password;
            }

            connectionString = builder.ConnectionString;
        }

        _dataSource = NpgsqlDataSource.Create(connectionString);
#else
        _dataSource = null;
        throw new InvalidOperationException("La connexion locale est réservée aux builds de développement.");
#endif
    }

#if DEBUG
    private static readonly Dictionary<string, string> LaunchSettings = new(StringComparer.OrdinalIgnoreCase);

    private static string? GetSetting(string name) =>
        Environment.GetEnvironmentVariable(name) ??
        (LaunchSettings.TryGetValue(name, out var value) ? value : null);

    private static void LoadLaunchSettings()
    {
        var workingDirectory = Directory.GetCurrentDirectory();
        var paths = new[]
        {
            Path.Combine(workingDirectory, "Properties", "launchSettings.json"),
            Path.Combine(workingDirectory, "Services", "Properties", "launchSettings.json")
        };

        foreach (var path in paths)
        {
            if (!File.Exists(path))
            {
                continue;
            }

            var json = File.ReadAllText(path);
            JsonDocument document;
            try
            {
                document = JsonDocument.Parse(json);
            }
            catch (JsonException)
            {
                document = JsonDocument.Parse($"{{{json}}}");
            }

            using (document)
            {
                LoadEnvironmentVariables(document.RootElement);
            }
        }
    }

    private static void LoadEnvironmentVariables(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        if (element.TryGetProperty("environmentVariables", out var directVariables) &&
            directVariables.ValueKind == JsonValueKind.Object)
        {
            AddVariables(directVariables);
        }

        if (element.TryGetProperty("profiles", out var profiles) &&
            profiles.ValueKind == JsonValueKind.Object)
        {
            foreach (var profile in profiles.EnumerateObject())
            {
                if (profile.Value.TryGetProperty("environmentVariables", out var profileVariables) &&
                    profileVariables.ValueKind == JsonValueKind.Object)
                {
                    AddVariables(profileVariables);
                }
            }
        }
    }

    private static void AddVariables(JsonElement variables)
    {
        foreach (var variable in variables.EnumerateObject())
        {
            if (variable.Value.ValueKind == JsonValueKind.String &&
                variable.Name.StartsWith("APP_GESTION_FINANCE_", StringComparison.OrdinalIgnoreCase))
            {
                LaunchSettings[variable.Name] = variable.Value.GetString() ?? string.Empty;
            }
        }
    }
#endif

    public async Task VerifyConnectionAsync(CancellationToken cancellationToken = default)
    {
        var dataSource = _dataSource
            ?? throw new InvalidOperationException("La source PostgreSQL n’est pas configurée.");

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT 1";
        await command.ExecuteScalarAsync(cancellationToken);
    }

    public ValueTask<NpgsqlConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        var dataSource = _dataSource
            ?? throw new InvalidOperationException("La source PostgreSQL n’est pas configurée.");

        return dataSource.OpenConnectionAsync(cancellationToken);
    }

    public void Dispose() => _dataSource?.Dispose();
}
