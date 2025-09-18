using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Configuration;
using Microsoft.Extensions.Logging.EventLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Text;

[assembly: log4net.Config.XmlConfigurator(ConfigFile = "DotNetMQ.dll.config", Watch = true)]
namespace DotNetMQ
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            // https://stackoverflow.com/questions/75229793/host-createdefaultbuilder-vs-host-createapplicationbuilder-in-net-platform-exte
            // This method (Host.CreateApplicationBuilder) is introduced in newer versions of .NET (e.g., .NET 6 and later)

            // https://github.com/dotnet/AspNetCore.Docs/issues/23387
            // workaround solved the issue about "System.IO.FileNotFoundException: Could not find file 'C:\WINDOWS\system32\MDSSettings.xml'."

            var builder = Host.CreateApplicationBuilder();

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                builder.Services.AddWindowsService(options =>
                {
                    options.ServiceName = "DotNetCoreMQ";
                });

                // For creating source and logs
                //if (EventLog.SourceExists("Application") == false) 
                //{ 
                //    EventLog.CreateEventSource("Application", "DotNetCoreMQ"); 
                //}

                LoggerProviderOptions.RegisterProviderOptions<EventLogSettings, EventLogLoggerProvider>(builder.Services);
                //builder.Logging.AddEventLog(eventLogSettings =>
                //{
                //    eventLogSettings.SourceName = "Application";
                //    eventLogSettings.LogName = "DotNetCoreMQ";
                //});
            }

            builder.Services.AddHostedService<DotNetMqBackgroundService>();
            builder.Services.AddLogging(builder =>
                {
                    builder.AddProvider(new Log4NetLoggerProvider());
                    // Optional: Configure minimum log level for the ILogger interface
                    //builder.SetMinimumLevel(LogLevel.Debug);
                });

            IHost host = builder.Build();
            host.Run();
        }
    }
}
