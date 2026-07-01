using System;
using System.Net;
using System.Threading.Tasks;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog;
using NLog.Config;
using NLog.Targets;
using NLog.Web;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.MSSqlServer;
using Serilog.Sinks.MSSqlServer.Sinks.MSSqlServer.Options;

namespace GVEX.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {           
            Log.Logger = new LoggerConfiguration()
               .MinimumLevel.Debug()
               .WriteTo.Console()
               .WriteTo.Debug()
               .CreateLogger();

            #region Sentry/NLog


            var logger = LogManager.GetCurrentClassLogger();

            

            #endregion

            try
            {
                logger.Debug("Starting web host");
                await CreateHostBuilder(args).Build().RunAsync();
            }
            catch (Exception ex)
            {
                //NLog: catch setup errors
                logger.Error(ex, "Stopped program because of exception");
                throw;
            }
            finally
            {
                // Ensure to flush and stop internal timers/threads before application-exit (Avoid segmentation fault on Linux)
                Log.CloseAndFlush();
                //LogManager.Shutdown();
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .UseServiceProviderFactory(new AutofacServiceProviderFactory())
                .ConfigureLogging(options => options.ClearProviders())
                .UseSerilog((hostingContext, loggerConfiguration) =>
                {
                    loggerConfiguration
                        .Enrich.FromLogContext();

                    //Log requests
                    // loggerConfiguration.LogActionRequestsToSqlServer("Data Source=DESKTOP-1A1K7C5;Initial Catalog=morexlus_db;User Id=sa;Password=123456;");


                    //Log other logs/exceptions
                    //loggerConfiguration
                    //     .WriteTo.Logger(subLoggerConfiguration =>
                    //     {
                    //         var options = new ColumnOptions();
                    //         options.Store.Remove(StandardColumn.Properties);
                    //         options.Store.Add(StandardColumn.LogEvent);

                    //         subLoggerConfiguration
                    //             .WriteTo.MSSqlServer(
                    //                 connectionString: "Data Source=morexplus.com;Initial Catalog=morexlus_db;User Id=morexlus_usr;Password=Moslem@Vahidi@110;Timeout=600;",
                    //                 //connectionString: "Data Source=DESKTOP-1A1K7C5;Initial Catalog=morexlus_db;User Id=sa;Password=123456;",
                    //                 sinkOptions: new SinkOptions { AutoCreateSqlTable = true, TableName = "Logs" },
                    //                 restrictedToMinimumLevel: LogEventLevel.Warning,
                    //                 columnOptions: options);
                    //     });
                })
                 .UseNLog()
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.ConfigureLogging(options => options.ClearProviders());
                    webBuilder.UseNLog();
                    webBuilder.UseStartup<Startup>();
                });

        private static void UsingCodeConfiguration()
        {
            // Other overloads exist, for example, configure the SDK with only the DSN or no parameters at all.
            var config = new LoggingConfiguration();

            config.AddSentry(options =>
            {
                options.Layout = "${message}";
                options.BreadcrumbLayout = "${logger}: ${message}"; // Optionally specify a separate format for breadcrumbs

                options.MinimumBreadcrumbLevel = NLog.LogLevel.Debug; // Debug and higher are stored as breadcrumbs (default is Info)
                options.MinimumEventLevel = NLog.LogLevel.Error; // Error and higher is sent as event (default is Error)

                // If DSN is not set, the SDK will look for an environment variable called SENTRY_DSN. If
                // nothing is found, SDK is disabled.
                options.Dsn = "https://a48f67497c814561aca2c66fa5ee37fc:a5af1a051d6f4f09bdd82472d5c2629d@sentry.io/1340240";

                options.AttachStacktrace = true;
                options.SendDefaultPii = true; // Send Personal Identifiable information like the username of the user logged in to the device

                options.IncludeEventDataOnBreadcrumbs = true; // Optionally include event properties with breadcrumbs
                options.ShutdownTimeoutSeconds = 5;

                options.AddTag("logger", "${logger}");  // Send the logger name as a tag

                options.HttpProxy = new WebProxy("http://127.0.0.1:8118", true) { UseDefaultCredentials = true };
                // Other configuration
            });

            config.AddTarget(new DebuggerTarget("Debugger"));
            config.AddTarget(new ColoredConsoleTarget("Console"));

            config.AddRuleForAllLevels("Console");
            config.AddRuleForAllLevels("Debugger");

            LogManager.Configuration = config;
        }
    }
}
