using FluentMigrator.Runner;
using FluentMigrator.Runner.Initialization;
using HW.CentralConfig.Package.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace PackMyMeds.Database.Migrations;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        try
        {
            if (args.Length > 0)
            {
                foreach (string connectionName in args)
                {
                    await RunMigrationsAsync(connectionName);
                }
            }
            else
            {
                await RunMigrationsAsync();
            }

            return 0;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Migration application failed");
            Console.Error.WriteLine(ex);

            return -1;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }

    internal static async Task RunMigrationsAsync(
        string connectionName = "CallQualityDb")
    {
        Log.Information(
            "Starting migrations for {ConnectionName}",
            connectionName);

        using IHost host = await CreateHostAsync(connectionName);

        using IServiceScope scope = host.Services.CreateScope();

        Directory.SetCurrentDirectory(AppContext.BaseDirectory);

        Log.Information(
            "Running migrations for {ConnectionName}",
            connectionName);

        UpdateDatabase(scope.ServiceProvider);

        Log.Information(
            "Finished migrations for {ConnectionName}",
            connectionName);
    }

    private static async Task<IHost> CreateHostAsync(
        string connectionName)
    {
        HostApplicationBuilder builder =
            Host.CreateApplicationBuilder();


        await builder.AddCentralConfigAsync();

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .Enrich.FromLogContext()
            .CreateLogger();

        Log.Information(
            "Central Config loaded for {ConnectionName}",
            connectionName);

        string? connectionString =
            builder.Configuration.GetConnectionString(connectionName);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Connection string '{connectionName}' was not found.");
        }

        Log.Information(
            "Connection string {ConnectionName} was found",
            connectionName);

        builder.Services
            .AddFluentMigratorCore()
            .ConfigureRunner(runnerBuilder => runnerBuilder
                .AddSqlServer()
                .WithGlobalConnectionString(connectionString)
                .ScanIn(typeof(Program).Assembly)
                .For.Migrations())
            .AddLogging(loggingBuilder =>
                loggingBuilder.AddFluentMigratorConsole())
            .Configure<RunnerOptions>(options =>
            {
                options.Tags = [connectionName];
                options.IncludeUntaggedMigrations = false;
                options.IncludeUntaggedMaintenances = false;
            })
            .AddSingleton<Serilog.ILogger>(Log.Logger);

        IHost host = builder.Build();

        Log.Information("Migration services built successfully");

        return host;
    }

    private static void UpdateDatabase(
        IServiceProvider serviceProvider)
    {
        IMigrationRunner runner =
            serviceProvider.GetRequiredService<IMigrationRunner>();

        Log.Information("Running MigrateUp");

        runner.MigrateUp();

        Log.Information("MigrateUp completed successfully");
    }
}