@echo off
REM Deletes all data, then loads the demo samples (asks first).
dotnet run --project "%~dp0EquipTrack\EquipTrack\EquipTrack.csproj" -- --reseed
pause
