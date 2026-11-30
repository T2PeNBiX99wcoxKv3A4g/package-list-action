#!/usr/bin/env bash
# Runs the listing build.
#
# This is a thin wrapper around `dotnet run`; the caller passes the same options it always
# has (optionally prefixed by the old target name BuildRepoListing).
set -euo pipefail

cd "$(dirname "$0")"

FRAMEWORK="net10.0"
if dotnet --list-sdks | grep -q '^11\.'; then
  FRAMEWORK="net11.0"
fi

exec dotnet run --project PackageBuilder/PackageBuilder.csproj --framework "$FRAMEWORK" -- "$@"
