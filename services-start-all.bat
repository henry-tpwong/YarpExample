@echo off
:: 關閉命令顯示

:: -- Gateway --
start "" cmd /k "title Yarp Gateway Service (7000) & cd /d ApiGateway && dotnet run --launch-profile http"

:: -- Course Api --
start "" cmd /k "title Course Api Service 1 (7001) & cd /d CourseApi && dotnet run --launch-profile http-port-7001"
start "" cmd /k "title Course Api Service 2 (7002) & cd /d CourseApi && dotnet run --launch-profile http-port-7002"

:: -- Student Api --
start "" cmd /k "title Stable Student Api Service (7003) & cd /d StudentApi && dotnet run --launch-profile http-7003-stable-version"
start "" cmd /k "title Canary Student Api Service (7004) & cd /d StudentApi && dotnet run --launch-profile http-7004-canary-version"

:: 如果完全不想停住，也可以把這行拿掉
:: pause