# Changelog

## [0.1.4](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/compare/v0.1.3..v0.1.4) - 2026-11-30

### Action

- Update version and update `CHANGELOG.md` - ([8d45787](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/8d457874451692d8b12162e991bc175c72a199b1))

### Build

- Compile in the build scripts instead of running - ([b7d4c7d](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/b7d4c7d2edca2e7c795b9eb0710c51f456e5a64f))


## [0.1.3](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/compare/v0.1.2..v0.1.3) - 2026-11-30

### Action

- Update version and update `CHANGELOG.md` - ([3e28284](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/3e28284efe8df2d25a75992b1e630bfd0e88274f))

### Build

- Keep the caller's working directory in the wrappers - ([135b4e7](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/135b4e737a86dfc6492c7a5c592fd62dc1e9d4b5))


## [0.1.2](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/compare/v0.1.1..v0.1.2) - 2026-11-30

### ⚙️ Miscellaneous Tasks

- Drop the upstream CLA assistant - ([2b21b7c](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/2b21b7c02380a1fbc642d494dc5bdf94b843e996))
- Clean up package builder formatting and syntax - ([dd8a37d](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/dd8a37dcd5f848d14e16545f11646834c889a371))

### Action

- Update version and update `CHANGELOG.md` - ([7fd3e93](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/7fd3e9376ebc6baee9bc442e50143a0cf44bcc55))


## [0.1.1](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/compare/v0.1.0..v0.1.1) - 2026-11-30

### 🐛 Bug Fixes

- *(listing)* Read the zip entry exactly and drop unreachable code - ([4deda73](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/4deda730be9e759d334037ca1e5b977980343102))

### Action

- Update version and update `CHANGELOG.md` - ([030ed7f](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/030ed7f4b76766b4b3a92851c96736cbd3861fb7))

## New Contributors ❤️

* @github-actions[bot] made their first contribution

## [0.1.0] - 2026-11-30

### ⛰️  Features

- Publish the site data as JSON instead of rendering a template - ([8c49478](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/8c494784464d12ebe99ec2840238c74563348a4d))
- Include packages from other vpm repository - ([965b2e5](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/965b2e5ef4bb9a1518b39ebb71ba6604203fb502))

### 🐛 Bug Fixes

- *(listing)* Keep published packages in the generated listing - ([f29162d](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/f29162d20682d789a2a23fe1c10704a16091b9ff))
- *(listing)* Use VPMVersion for the vpmPackages version check - ([e76ca31](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/e76ca3141801c0dc7e5af06a29e41d400bedbc48))
- *(listing)* Skip published zips and retry failed downloads - ([084a69e](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/084a69e620bead985e7a7cd6091d527395388e7d))
- Drop the split that was committed with a stale Build.cs - ([3dc2c67](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/3dc2c67da15f22319d72e13d1cffd9589d821008))
- We should show vpmDependencies instead of dependencies in warning - ([35a00df](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/35a00dfc277a913ba03e87875a6c7655b3b52edf))
- We should see vpmDependencies - ([161e401](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/161e40157667d25c44ce3d41972e3513c6bdaf7c))
- Warning message incorrect - ([fdf3170](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/fdf31702384ac5723f4c4a7ff16ebe72bd7b2119))

### 🚜 Refactor

- Split the build into one file per job - ([2630540](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/2630540ab5ecc5f086f31091a88ee05efbb5db04))
- Split the build into one file per job - ([e9d8d85](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/e9d8d85b8637a6f83df744246800506b9c6379f8))
- Build the listing without vpm-core-lib - ([74aeead](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/74aeead381342bf805118b5c454edd5f0ef75b64))

### ⚙️ Miscellaneous Tasks

- Grant the release workflow the package feed permission - ([ab40aa6](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/ab40aa6b5921514b28c19826bdc767979570439d))
- Simplify using declarations in build script - ([8a3482d](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/8a3482d30cca5350fad9626bb2b9b4f704f48e70))
- Drop the editorconfig - ([c004358](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/c004358c4cb0ca11d852f3937e2b378f2607e0c3))
- Set the root namespace to the namespace the sources use - ([60df119](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/60df1197c192a18a9ca06598eefeb48b97ae5073))
- Clean up build script formatting and usings - ([52a540e](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/52a540e8b034572dba7baf87a01e4602d931aa96))
- Use collection expressions and remove unused usings - ([aa03ba8](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/aa03ba80e58267d5c1ac30edd2e0f009c052ffba))
- Ignore build output, IDE state and local tool files - ([05b2e6c](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/05b2e6c81ecdc97506d98332e454d0784d354402))
- Target net10.0 and net11.0 - ([b6bdcdc](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/b6bdcdc0ee63cbddc4eec274460c7314d6f4c2b1))
- Add a solution, drop EOL targets and update dependencies - ([c5595f6](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/c5595f6ab5be9f28500893e1bd58520b18a975ec))
- Add warning for missing dependency packages - ([19c64f2](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/19c64f257aa8d23b0dd487323e2350af2eb1db64))
- Add log for each added packages - ([1710251](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/17102518c551f749ae3ca4a7f44b7344a0d03899))
- Make source repository one element - ([c01aa42](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/c01aa4289fd945366c2784da28d4e6f5456b0871))

### Build

- Ship the listing builder as a released binary - ([4b03b98](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/4b03b98985db5a2d7fcd5690ea130908e4541e93))
- Trim release builds fully - ([c08659a](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/c08659a9e24f22f1aab3cdc2de6d1beb6f7af8e9))
- Replace Nuke with a plain console entry point - ([ebfcb22](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/ebfcb22d3b0ee043a2887cd6bf2853f20f097c5b))

### Merge

- Use .NET 10 when the SDK is installed ([#32](https://github.com//issues/32)) - ([cdbb42f](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/cdbb42f8cdaea44942b027374434bb691ac6515d))
- Include packages from other VPM repositories ([#23](https://github.com//issues/23)) - ([67ed3d2](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/67ed3d225ff9e18f69c70ee239171131ff3f4b38))
- Tolerate a manifest without an author object ([#14](https://github.com//issues/14)) - ([594506f](https://github.com/T2PeNBiX99wcoxKv3A4g/package-list-action/commit/594506f2c96e3c42e70d94bb5be7f45465291b81))

## New Contributors ❤️

* @opencode-agent[bot] made their first contribution
* @T2PeNBiX99wcoxKv3A4g made their first contribution
* @anatawa12 made their first contribution
* @orels1 made their first contribution
* @JLChnToZ made their first contribution
* @Happyrobot33 made their first contribution
* @momo-the-monster made their first contribution

<!-- generated by git-cliff -->
