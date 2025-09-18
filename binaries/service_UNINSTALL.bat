REM net stop DotNetMQ
REM C:\Windows\Microsoft.NET\Framework\v4.0.30319\installutil -u DotNetMQ.exe

REM https://learn.microsoft.com/en-us/dotnet/core/extensions/windows-service
REM Run PowerShell as an Administrator to create the Windows Service, and use the native Windows Service Control Manager's (sc.exe) create command. 

REM https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2012-r2-and-2012/cc754599(v=ws.11)
REM Sc Commands

REM Stop and Uninstall windows service
C:\WINDOWS\system32\sc.exe stop "DotNetCoreMQ"
C:\WINDOWS\system32\sc.exe delete "DotNetCoreMQ"
