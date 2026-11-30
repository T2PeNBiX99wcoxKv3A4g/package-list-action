#!/usr/bin/env bash
# Runs the listing build.
#
# A thin wrapper around `dotnet run` for local work; the published releases are what the
# listing workflows run. The caller passes the same options either way, and the working
# directory is left alone so relative paths keep the meaning the caller gave them.
set -euo pipefail

SCRIPT_DIR=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)

exec dotnet run --project "$SCRIPT_DIR/PackageBuilder/PackageBuilder.csproj" -- "$@"
