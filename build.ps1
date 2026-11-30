$ErrorActionPreference = 'Stop'

& dotnet run --project (Join-Path $PSScriptRoot 'PackageBuilder/PackageBuilder.csproj') -- @args
exit $LASTEXITCODE
