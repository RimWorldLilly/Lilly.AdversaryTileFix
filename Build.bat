@echo off
setlocal

set "ROOT=%~dp0"
set "GAME_ROOT=Y:\SteamLibrary\steamapps\common\RimWorld"
set "HARMONY_PATH=%GAME_ROOT%\Mods\Harmony\Current\Assemblies\0Harmony.dll"

if not exist "%GAME_ROOT%\RimWorldWin64_Data\Managed\Assembly-CSharp.dll" (
    echo ERROR: RimWorld Assembly-CSharp.dll not found under:
    echo   %GAME_ROOT%
    exit /b 1
)

if not exist "%HARMONY_PATH%" (
    echo ERROR: Harmony 0Harmony.dll not found:
    echo   %HARMONY_PATH%
    echo Edit Build.bat and set HARMONY_PATH to your installed Harmony assembly.
    exit /b 1
)

dotnet build "%ROOT%Source\Mod.csproj" -c Release -p:GameRoot="%GAME_ROOT%" -p:HarmonyPath="%HARMONY_PATH%"
if errorlevel 1 exit /b %errorlevel%

echo.
echo Build complete. Output: "%ROOT%Assemblies\Lilly.AdversaryTileFix.dll"
endlocal
