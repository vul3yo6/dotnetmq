using MDS;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DotNetMQ
{
    internal sealed class DotNetMqBackgroundService : BackgroundService
    {
        private readonly ILogger<DotNetMqBackgroundService> _logger;
        private MDSServer _mdsServer;
        public DotNetMqBackgroundService(ILogger<DotNetMqBackgroundService> logger)
        {
            _logger = logger;
        }

        private string GetAssemblyLocation(Assembly? assembly)
        {
            if (assembly == null)
            {
                return "assembly is null";
            }

            string location = assembly.Location;
            if (string.IsNullOrEmpty(location))
            {
                return "location is null or empty";
            }

            var directoryInfo = (new FileInfo(location)).Directory;
            if (directoryInfo == null)
            {
                return "directoryInfo is null";
            }

            return directoryInfo.FullName;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("DotNetCoreMQ start");

            //_logger.LogInformation("GeneralHelper.GetCurrentDirectory(): {path}", GeneralHelper.GetCurrentDirectory());
            //_logger.LogInformation("(new FileInfo(Assembly.GetExecutingAssembly().Location)).Directory.FullName: {path}", GetAssemblyLocation(Assembly.GetExecutingAssembly()));
            //_logger.LogInformation("(new FileInfo(Assembly.GetCallingAssembly().Location)).Directory.FullName: {path}", GetAssemblyLocation(Assembly.GetCallingAssembly()));
            //_logger.LogInformation("(new FileInfo(Assembly.GetEntryAssembly().Location)).Directory.FullName: {path}", GetAssemblyLocation(Assembly.GetEntryAssembly()));
            //_logger.LogInformation("Directory.GetCurrentDirectory(): {path}", Directory.GetCurrentDirectory());
            //_logger.LogInformation("AppContext.BaseDirectory: {path}", AppContext.BaseDirectory);

            try
            {
                _mdsServer = new MDSServer();
                _mdsServer.Start();

                while (!stoppingToken.IsCancellationRequested)
                {
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
            }
            catch (OperationCanceledException)
            {
                // When the stopping token is canceled, for example, a call made from services.msc,
                // we shouldn't exit with a non-zero exit code. In other words, this is expected...
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "{Message}", ex.Message);

                // Terminates this process and returns an exit code to the operating system.
                // This is required to avoid the 'BackgroundServiceExceptionBehavior', which
                // performs one of two scenarios:
                // 1. When set to "Ignore": will do nothing at all, errors cause zombie services.
                // 2. When set to "StopHost": will cleanly stop the host, and log errors.
                //
                // In order for the Windows Service Management system to leverage configured
                // recovery options, we need to terminate the process with a non-zero exit code.
                Environment.Exit(1);
            }
            finally
            {
                _logger.LogInformation("DotNetCoreMQ stop");
                _mdsServer.Stop(true);
            }
        }
    }
}
