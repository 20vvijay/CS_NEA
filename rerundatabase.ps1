$env:STOCKROUTE_DB_PASSWORD = "gA8@&tu3x;8"

dotnet run build --project .\DatabaseScriptExecuter\DatabaseScriptExecuter.csproj

dotnet run drop --project .\DatabaseScriptExecuter\DatabaseScriptExecuter.csproj

dotnet run create --project .\DatabaseScriptExecuter\DatabaseScriptExecuter.csproj

dotnet run insert --project .\DatabaseScriptExecuter\DatabaseScriptExecuter.csproj

