REM C:\Windows\Microsoft.NET\Framework\v4.0.30319\installutil DotNetMQ.exe
REM net start DotNetMQ

REM https://learn.microsoft.com/en-us/dotnet/core/extensions/windows-service
REM Run PowerShell as an Administrator to create the Windows Service, and use the native Windows Service Control Manager's (sc.exe) create command. 

C:\WINDOWS\system32\sc.exe config "DotNetCoreMQ" binPath="%cd%\DotNetMQ.exe --contentRoot %cd%\"