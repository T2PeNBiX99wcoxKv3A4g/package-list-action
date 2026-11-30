$ErrorActionPreference = 'Stop'

$framework = 'net10.0'
if ((& dotnet --list-sdks) -match '(?m)^11\.') { $framework = 'net11.0' }

& dotnet run --project (Join-Path $PSScriptRoot 'PackageBuilder/PackageBuilder.csproj') --framework $framework -- @args
exit $LASTEXITCODE
