$timestamp = Get-Date -Format "yyyyMMddHHmmss"
$migrationName = $timestamp + "_tododb"

dotnet ef migrations add $migrationName --context PrimaryDbContext --output-dir ./Infrastructure/Data/Migrations