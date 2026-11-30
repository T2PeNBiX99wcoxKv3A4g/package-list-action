# Runs the listing build.
#
# A thin wrapper around `dotnet run` for local work; the published releases are what the
# listing workflows run. The working directory is left alone so relative paths keep the
# meaning the caller gave them.
$ErrorActionPreference = 'Stop'

& dotnet run --project (Join-Path $PSScriptRoot 'PackageBuilder/PackageBuilder.csproj') -- @args
exit $LASTEXITCODE
