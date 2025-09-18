REM https://learn.microsoft.com/en-us/dotnet/core/extensions/windows-service
REM Run PowerShell as an Administrator to create the Windows Service, and use the native Windows Service Control Manager's (sc.exe) create command. 

REM https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2012-r2-and-2012/cc754599(v=ws.11)
REM Sc Commands

REM To configure the recovery options, your terminal session needs to run as an Administrator.
C:\WINDOWS\system32\sc.exe failure "DotNetCoreMQ" reset= 0 actions= restart/60000/restart/60000/run/1000

REM Displays the actions
C:\WINDOWS\system32\sc.exe qfailure "DotNetCoreMQ"
