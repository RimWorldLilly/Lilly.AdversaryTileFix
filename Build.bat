@echo off
setlocal

rem Build.bat is located in the mod root.
set "MOD_ROOT=%~dp0"

rem Template layout: RimWorld\Mods\<ModName>\Build.bat
for %%I in ("%MOD_ROOT%..\..") do set "GAME_ROOT=%%~fI"
for %%I in ("%MOD_ROOT%..\..\..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll") do set "HARMONY_PATH=%%~fI"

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

dotnet build "%MOD_ROOT%Source\Mod.csproj" -c Release -p:GameRoot="%GAME_ROOT%" -p:HarmonyPath="%HARMONY_PATH%"
if errorlevel 1 exit /b %errorlevel%

echo.
echo Build complete. Output: "%MOD_ROOT%Assemblies\Lilly.AdversaryTileFix.dll"
endlocal
