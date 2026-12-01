@echo off
setlocal

set "ROOT=%~dp0"
rem Expected layout: RimWorld\Mods\Lilly.AdversaryTileFix\Build.bat
for %%I in ("%ROOT%..\..") do set "GAME_ROOT=%%~fI"
set "HARMONY_PATH=%GAME_ROOT%\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll"

if not exist "%GAME_ROOT%\Assembly-CSharp.dll" (
    echo ERROR: RimWorld Assembly-CSharp.dll not found:
    echo   %GAME_ROOT%\Assembly-CSharp.dll
    exit /b 1
)

if not exist "%HARMONY_PATH%" (
    echo ERROR: Harmony 0Harmony.dll not found:
    echo   %HARMONY_PATH%
    exit /b 1
)

dotnet build "%ROOT%Source\Mod.csproj" -c Release -p:GameRoot="%GAME_ROOT%" -p:HarmonyPath="%HARMONY_PATH%"
if errorlevel 1 exit /b %errorlevel%

echo.
echo Build complete. Output: "%ROOT%Assemblies\Lilly.AdversaryTileFix.dll"
endlocal
