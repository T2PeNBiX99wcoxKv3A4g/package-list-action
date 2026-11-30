#!/usr/bin/env bash
# Compiles the listing builder.
#
# The listing workflows run the published release, so this is only for local work: it builds
# and leaves the binary in PackageBuilder/bin/<configuration>/net11.0/.
set -euo pipefail

SCRIPT_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)

exec dotnet build "$SCRIPT_DIR/PackageBuilder/PackageBuilder.csproj" "$@"
