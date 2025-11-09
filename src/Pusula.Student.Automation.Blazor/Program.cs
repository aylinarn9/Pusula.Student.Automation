using Elastic.Ingest.Elasticsearch;
using Elastic.Serilog.Sinks;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Pusula.Student.Automation.Blazor.Services;
using Serilog;
using Serilog.Events;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Blazor;

public class Program
{
  
    public async static Task<int> Main(string[] args)
    {

        Log.Logger = new LoggerConfiguration()
#if DEBUG
            .MinimumLevel.Debug()
#else
            .MinimumLevel.Information()
#endif
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
            .Enrich.FromLogContext()

            //bu kýsým elastic için
            /* .WriteTo.Async(c => c.File("Logs/logs.txt"))
                             .WriteTo.Elasticsearch(
                              new ElasticsearchSinkOptions(new Uri(configuration["ElasticSearch:Url"]!))
                             {
                                 AutoRegisterTemplate = true,
                                 AutoRegisterTemplateVersion = AutoRegisterTemplateVersion.ESv8,
                                 indexFormat: "pusula-student-automation-log-{0:yyyy.MM}"
                             })*/


            /*.WriteTo.Elasticsearch(
                new[] { new Uri(configuration["ElasticSearch:Url"]!) },
                opts =>
                {
                    opts.Index = $"pusula-student-automation-log-{DateTime.UtcNow:yyyy.MM}";
                    opts.MinimumLevel = LogEventLevel.Information;
                    opts.BootstrapMethod = BootstrapMethod.Failure;
                })*/


            .WriteTo.Async(c => c.Console())
            .CreateLogger();

        try
        {
            Log.Information("Starting web host.");
            var builder = WebApplication.CreateBuilder(args);
            
            builder.Host.AddAppSettingsSecretsJson()
                .UseAutofac()
                .UseSerilog();
            builder.Services.AddScoped<LoginRedirectService>();
            await builder.AddApplicationAsync<AutomationBlazorModule>();
            var app = builder.Build();
            await app.InitializeApplicationAsync();
            await app.RunAsync();
            return 0;
        }
        catch (Exception ex)
        {
            if (ex is HostAbortedException)
            {
                throw;
            }

            Log.Fatal(ex, "Host terminated unexpectedly!");
            return 1;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}
