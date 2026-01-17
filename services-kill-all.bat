@echo off
echo Stopping all microservices...

echo Killing Yarp Gateway...
taskkill /F /FI "IMAGENAME eq cmd.exe" /FI "WINDOWTITLE eq Yarp Gateway Service (7000)  - dotnet  run --launch-profile http" /T

echo Killing Course Api Services...
taskkill /F /FI "IMAGENAME eq cmd.exe" /FI "WINDOWTITLE eq Course Api Service 1 (7001)  - dotnet  run --launch-profile http-port-7001" /T
taskkill /F /FI "IMAGENAME eq cmd.exe" /FI "WINDOWTITLE eq Course Api Service 2 (7002)  - dotnet  run --launch-profile http-port-7002" /T

echo Killing Student Api Services...
taskkill /F /FI "IMAGENAME eq cmd.exe" /FI "WINDOWTITLE eq Stable Student Api Service (7003)  - dotnet  run --launch-profile http-7003-stable-version" /T
taskkill /F /FI "IMAGENAME eq cmd.exe" /FI "WINDOWTITLE eq Canary Student Api Service (7004)  - dotnet  run --launch-profile http-7004-canary-version" /T

echo All services stopped.