# VPM Package Automation

Builds a [VPM repository listing](https://vcc.docs.vrchat.com/vpm/repos) from the GitHub
releases of one or more repositories, together with the data file the listing page renders.

The shared `vpm_listing.yml` release workflow runs this: it downloads the published binary,
runs it against the repository that triggered the workflow, and deploys the result to GitHub
Pages alongside the listing frontend.

## How it is distributed

Every push publishes a release with two self-contained single files, so nothing has to be
built or installed where the listing is generated:

```
package-list-action-linux-x64.zip
package-list-action-win-x64.zip
```

The workflows fetch `releases/latest/download/package-list-action-linux-x64.zip` and run
`./package-list-action` directly. `ci_version` pins a specific tag when needed.

## Usage

```
package-list-action [options]

  --root <dir>                          Directory this repository was checked out into
  --list-publish-directory <dir>        Where the generated listing is written
  --current-package-name <id>           Package folder under Packages/, when there is no source.json
  --current-listing-url <url>           Published listing used to skip already hashed zips
  --package-listing-source-filename <f> Listing source file name (default: source.json)
  --package-listing-source-folder <dir> Directory holding the listing source (default: the parent of --root)
  --package-listing-suffix <text>       Suffix for the generated listing name and id
```

Example, the way the workflow calls it:

```bash
./package-list-action --root ci --list-publish-directory "$GITHUB_WORKSPACE/Website"
```

## Where the inputs come from

`<source folder>/source.json` describes the listing and which releases belong in it:

```jsonc
{
  "name": "Example VPM Repository",
  "id": "io.github.example.vpm",
  "url": "https://example.github.io/VPM/index.json",
  "author": { "name": "Example", "email": "example@example.com", "url": "https://github.com/example" },
  "description": "Packages by Example",
  "infoLink": { "url": "https://github.com/example/VPM", "text": "View on GitHub" },
  "bannerUrl": "banner.png",

  // zips listed explicitly
  "packages": [ { "id": "com.example.package", "releases": [ "https://…/com.example.package-1.0.0.zip" ] } ],

  // every *.zip in every release of these repositories
  "githubRepos": [ "example/VPM.SomePackage" ],

  // packages taken from another VPM repository
  "vpmPackages": { "com.example.other": { "source": "https://example.com/index.json", "includePrerelease": false } }
}
```

A repository without `source.json` (a single-package repository) is built from
`Packages/<--current-package-name>/package.json` instead.

## What it writes

`index.json` — the repository listing VPM clients read:

```jsonc
{ "name": …, "author": "<string>", "url": …, "id": …, "packages": { "<id>": { "versions": { "<version>": { …manifest… } } } } }
```

`site.json` — the same data shaped for the listing page, including the package type:

```jsonc
{ "listing": { "url": …, "name": …, "description": …, "author": { … }, "infoLink": { … }, "bannerImage": true, "bannerImageUrl": … },
  "packages": { "<id>": { "name": …, "displayName": …, "description": …, "version": …, "type": "Avatar|World|Any",
                          "zipUrl": …, "author": { … }, "dependencies": { … }, "keywords": [ … ], "license": …, "licensesUrl": … } } }
```

## Behaviour worth knowing

- Releases are listed through the GitHub API; every `*.zip` asset is a candidate package.
- Zips that the currently published listing already contains are **kept as they are**: their
  manifest, hash and URL are reused instead of downloading and hashing them again. Only new
  releases are fetched, which keeps a listing build to seconds.
- Downloads send `GITHUB_TOKEN` and retry `408`, `429`, `5xx` and rate limited `403` with
  `3s` / `9s` / `27s` backoff. A real failure reports the status code, e.g.
  `Could not download <url> (404 Not Found) after 1 attempt(s)`.
- `type` is derived from the dependency closure inside the listing itself (`com.vrchat.avatars`
  or `com.vrchat.worlds` reachable), so it needs no local VRChat installation.
- Local disk paths (`localPath`) are not written to the listing.

## Environment

| Variable | Meaning |
|---|---|
| `GITHUB_ACTIONS=true` | CI mode: read the published listing, and take the source folder from the parent of `--root` |
| `GITHUB_REPOSITORY` | `owner/name`, used to derive the default listing URL |
| `GITHUB_TOKEN` | GitHub API and release asset downloads |

## Working on this repository

```bash
./build.sh          # compiles; the binary lands in PackageBuilder/bin/Debug/net11.0/
./build.ps1         # same, on Windows
./build.cmd         # same, whichever shell you use
```

To run a build locally against a checkout of the repository you want a listing for:

```bash
dotnet run --project PackageBuilder -- --root <checkout> --list-publish-directory <output> \
  --current-package-name <package id>
```

## Layout

| Path | Contents |
|---|---|
| `PackageBuilder/Program.cs` | entry point, logging, exit code |
| `PackageBuilder/ListingBuildSettings.cs` | command line and environment |
| `PackageBuilder/Build.cs` | the listing build itself, plus the `site.json` output |
| `PackageBuilder/Build.*.cs` | GitHub lookups, downloads and retries, extra VPM sources, helpers |
| `PackageBuilder/Vpm/` | the VPM model: manifest, repository index, versions, package type |
| `PackageBuilder/SiteListing.cs` | the shape of `site.json` |

## License

See [License.md](License.md).
