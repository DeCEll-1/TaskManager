cd ..
dotnet ef migrations add InitialCreate --project TaskManager.Infrastructure --startup-project TaskManager.API --output-dir Persistence/Migrations
@REM as the generated migrations dont use file scope namespaces, dotnet format is used to automatically fix that
dotnet format
pause