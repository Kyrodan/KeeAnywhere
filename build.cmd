@echo off
set version=2.4.0-unstable
set zip="packages\7-Zip.CommandLine.18.1.0\tools\7za.exe"
set msbuildcmd="C:\Program Files\Microsoft Visual Studio\2022\Community\Common7\Tools\VsMSBuildCmd.bat"

if not exist %msbuildcmd% goto error
call %msbuildcmd%

:cleanup
if not exist build mkdir build
del /s /f /q build\*

if not exist build\dist mkdir build\dist

:build
rem the C# Dev Kit of VS Code injects its MSBuild targets into its terminals; they need .NET 10 and break this MSBuild
set CustomAfterMicrosoftCommonTargets=
set CustomAfterMicrosoftCommonCrossTargetingTargets=

rem restore NuGet packages (packages.config) via MSBuild
msbuild KeeAnywhere.sln -t:restore -p:RestorePackagesConfig=true
if %errorlevel% NEQ 0 goto error
msbuild KeeAnywhere.sln /p:Configuration=Release /t:Clean,Build /fl /flp:logfile=build\build.log
if %errorlevel% NEQ 0 goto error

:test
dotnet test KeeAnywhere.Tests\KeeAnywhere.Tests.csproj --configuration Release --no-build
if %errorlevel% NEQ 0 goto error

:package_plgx
copy KeeAnywhere\bin\Release\KeeAnywhere.plgx build\dist\KeeAnywhere-%version%.plgx
if %errorlevel% NEQ 0 goto error

:package_zip
cd KeeAnywhere\bin\Release
..\..\..\%zip% a -tzip ..\..\..\build\dist\KeeAnywhere-%version%.zip -x!*.plgx -x!*.pdb -x!*.xml -x!*.config -x!KeePass.*
rem check the result of 7-Zip, not of the following cd
set ziperror=%errorlevel%
cd ..\..\..
if %ziperror% NEQ 0 goto error

:package_chocolatey
xcopy /s /i chocolatey build\chocolatey
if %errorlevel% NEQ 0 goto error
rem the Chocolatey package contains the DLL version (content of the ZIP file)
%zip% x build\dist\KeeAnywhere-%version%.zip -obuild\chocolatey\tools\KeeAnywhere
if %errorlevel% NEQ 0 goto error
choco pack build\chocolatey\keepass-plugin-keeanywhere.nuspec --version %version% --outputdirectory build\dist  
if %errorlevel% NEQ 0 goto error

:final
goto end

:error
echo !
echo !
echo !
echo Fehler im Buildvorgang
echo !
echo !
echo !
pause
exit /b 1

:end
pause
