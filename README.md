# gha-playground

Playground for GitHub Actions with a multi-area .NET 10 code base:
**build once → test only what is affected → package apps from the same binaries.**

## Structure

| Folder | Content | Depends on | Output |
|---|---|---|---|
| `Platform/` | `Platform.Core`, `Platform.Mathematics` + Unit/Integration tests | – | `Platform/bin/<Config>/` |
| `Common/` | `Common.Domain`, `Common.Reporting` + Unit/Integration tests | Platform | `Common/bin/<Config>/` |
| `Application1/` | WPF app (`net10.0-windows`), `Application1.Core` + Unit/Integration/**Slow** tests | Common, Platform | `Application1/bin/<Config>/` |
| `Application2/` | Console app, `Application2.Core` + Unit/Integration tests | Common, Platform | `Application2/bin/<Config>/` |
| `Application3/` | Console app, `Application3.Geometry` + Unit/Integration tests | Platform | `Application3/bin/<Config>/` |

* All projects of one folder build into **one shared bin** (set in `<Area>/Directory.Build.props`).
* NuGet versions are managed centrally in the root `Directory.Packages.props` (CPM).
* Test projects are recognised by name: `*.UnitTests`, `*.IntegrationTests`, `*.SlowTests`. The xUnit packages are added automatically.
* Each app has its own solution (`ApplicationN/ApplicationN.slnx`), which includes the Platform/Common libraries it uses.

## CI (`.github/workflows/ci.yml`)

```
changes ──► build (windows, once) ──► test (matrix, ubuntu, prebuilt DLLs) ──► package (per app)
                                                                         └──► ci-result (gate)
```

1. **changes**: `.github/scripts/detect-changes.sh` maps changed files to areas:

   | Changed | Built & tested | Packaged |
   |---|---|---|
   | `Platform/**` | Platform, Common, App1, App2, App3 | App1, App2, App3 |
   | `Common/**` | Common, App1, App2 | App1, App2 |
   | `ApplicationN/**` | ApplicationN | ApplicationN |
   | `*.md` | nothing | – |
   | anything else (root props, `.github/`, `build.proj`, …) | everything | all |

   `workflow_dispatch` and the nightly schedule always run everything.
   **Very slow tests** (`Application1.SlowTests`) only run on pushes to `main`, nightly and manual runs.
2. **build**: one `dotnet build build.proj` for the affected areas (`build.proj` uses Microsoft.Build.Traversal and globs `<Area>/**/*.csproj`). It then runs `dotnet publish --no-build` for each affected app and uploads `binaries` + `publish` as artifacts.
3. **test**: one matrix job per area × test kind. It downloads the binaries and runs `dotnet test <Area>/bin/Release/*.<Kind>.dll`. There is no rebuild.
4. **package**: once tests pass, uploads `ApplicationN-1.0.<run>` (exe plus every required DLL). It downloads as a zip.

## Local usage

```bash
dotnet build build.proj                                    # everything
dotnet build build.proj -p:Areas=Application3              # one area (+ referenced libraries)
Areas="Common;Application1" dotnet build build.proj        # several areas (env var avoids ';' escaping)
dotnet build Application1/Application1.slnx                # via the app solution

dotnet test Platform/bin/Debug/Platform.UnitTests.dll      # run tests from built binaries
.github/scripts/detect-changes.sh                          # with CHANGED_FILES="Common/x.cs" EVENT_NAME=pull_request BASE_SHA=x
```
