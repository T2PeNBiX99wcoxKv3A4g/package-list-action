#!/usr/bin/env bash
# Runs the listing build.
#
# This is a thin wrapper around `dotnet run`; the caller passes the same options it always
# has (optionally prefixed by the old target name BuildRepoListing).
set -euo pipefail

cd "$(dirname "$0")"

exec dotnet run --project PackageBuilder/PackageBuilder.csproj -- "$@"
