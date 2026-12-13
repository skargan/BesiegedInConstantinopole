@echo off
setlocal
cd /d "%~dp0"
for %%B in (Routine Version-51) do (
    if exist "Builds\%%B\Saving Constantinople.exe" (
        start "" /D "%~dp0Builds\%%B" "%~dp0Builds\%%B\Saving Constantinople.exe" %*
        exit /b 0
    )
)
echo Build the Windows player via Build / Routine Windows Player in Unity.
exit /b 1
