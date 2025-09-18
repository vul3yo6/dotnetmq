REM C:\Windows\Microsoft.NET\Framework\v4.0.30319\installutil DotNetMQ.exe
REM net start DotNetMQ

REM https://learn.microsoft.com/en-us/dotnet/core/extensions/windows-service
REM Run PowerShell as an Administrator to create the Windows Service, and use the native Windows Service Control Manager's (sc.exe) create command. 

REM https://learn.microsoft.com/en-us/previous-versions/windows/it-pro/windows-server-2012-r2-and-2012/cc754599(v=ws.11)
REM Sc Commands

REM Install windows service
C:\WINDOWS\system32\sc.exe create "DotNetCoreMQ" binpath="%cd%\DotNetMQ.exe --contentRoot %cd%\" 


REM Change start type, displayname and description
C:\WINDOWS\system32\sc.exe config "DotNetCoreMQ" start="auto" displayname="DotNetMQ v2"
C:\WINDOWS\system32\sc.exe description "DotNetCoreMQ" "A Message Broker for integration of applications."

REM Displays the actions
C:\WINDOWS\system32\sc.exe qfailure "DotNetCoreMQ"

REM Start windows service
C:\WINDOWS\system32\sc.exe start "DotNetCoreMQ"