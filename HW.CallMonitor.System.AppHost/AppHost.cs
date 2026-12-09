using HW.CallMonitor.System.AppHost;
using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var sqlPassword = builder.AddParameter("SqlPassword", "x699QEqrlUb4v4gO");

var sql = builder.AddSqlServer("Call-Monitor-Sql")
                 .WithPassword(sqlPassword)
                 .WithHostPort(57225);




if (Environment.GetEnvironmentVariable("API_INTEGRATION_TEST_RUN") is not "true")
{
    sql = sql.WithLifetime(ContainerLifetime.Persistent)
             .WithDataVolume("Call-Monitor-dbs");
}

var adUsers = sql.AddDatabase("ADUsersDb", "ADUsers").WithCreationScript(SQLScripts.ADUsers);
var callQuality = sql.AddDatabase("CallQualityDb", "CallQualitySystem").WithCreationScript(SQLScripts.CallQuality);


// direct db connections
//var adUsers = builder.AddConnectionString("ADUsersDb");
//var callQuality = builder.AddConnectionString("CallQualityDb");


var migrations = builder.AddProject<Projects.HW_Database_Migrations>("hw-database-migrations")
                 .WithReference(adUsers)
                 .WithReference(callQuality)
                 .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
                 .WithEnvironment("DOTNET_ENVIRONMENT", "Development")
                 .WithArgs("ADUsersDb", "CallQualityDb")
                 .WaitFor(callQuality).WaitFor(adUsers);


builder.AddProject<Projects.CallQuality>("hw-CallQuality")
    .WithExplicitStart()
    .WithReference(callQuality)
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithEnvironment("DOTNET_ENVIRONMENT", "Development");

builder.AddProject<Projects.CallQuality_Worker>("hw-CallQuality-Worker")
    .WithExplicitStart()
    .WithReference(callQuality)
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", "Development")
    .WithEnvironment("DOTNET_ENVIRONMENT", "Development");




builder.Build().Run();


