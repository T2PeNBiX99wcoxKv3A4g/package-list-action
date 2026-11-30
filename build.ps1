# Compiles the listing builder.
#
# The listing workflows run the published release, so this is only for local work: it builds
# and leaves the binary in PackageBuilder/bin/<configuration>/net11.0/.
$ErrorActionPreference = 'Stop'

& dotnet build (Join-Path $PSScriptRoot 'PackageBuilder/PackageBuilder.csproj') @args
exit $LASTEXITCODE
