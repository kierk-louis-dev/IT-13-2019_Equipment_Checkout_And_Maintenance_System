@echo off
REM Deletes all data; only the default accounts remain (asks first).
dotnet run --project "%~dp0EquipTrack\EquipTrack\EquipTrack.csproj" -- --clear
pause
