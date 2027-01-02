# Workflows

Check and release Unity, Godot and .NET projects with a few lines: reusable GitHub Actions workflows.

[![Tests](https://github.com/grovegs/workflows/actions/workflows/tests.yml/badge.svg)](https://github.com/grovegs/workflows/actions/workflows/tests.yml)
[![Latest Release](https://img.shields.io/github/v/release/grovegs/workflows)](https://github.com/grovegs/workflows/releases/latest)

## Features

- **Multi-Engine Support**: Unity, Godot and .NET projects
- **Mobile Builds**: Android and iOS, with code signing
- **Automated Testing**: Run unit tests and validation across all platforms
- **Code Formatting**: Automatic formatting for C#, YAML, JSON, Markdown, and Shell scripts
- **Package Management**: Create NuGet packages, Unity packages, and Godot addons
- **Distribution**: Publish to Firebase, TestFlight, NuGet, and GitHub Releases
- **Caching**: Caches for Unity, Godot, .NET, and build dependencies
- **Version Management**: Automatic version bumping and changelog generation

## Requirements

**GitHub Runners:**

- `ubuntu-latest` - For .NET, Android, Godot, and package builds
- `macos-latest` - Required for iOS and macOS builds

**Additional Requirements:**

- Secrets configured for signing (keystores, certificates, provisioning profiles)
- Unity license keys for engine-specific builds
- `global.json` file for .NET and Godot C# projects

## Installation

These workflows are designed to be used directly in your GitHub repositories. No installation is required - simply reference the workflows in your workflow files.

### Basic Usage

Add workflows to your `.github/workflows` directory:

```yaml
name: Release

on:
  push:
    branches: [main]

jobs:
  release:
    uses: grovegs/workflows/.github/workflows/project-release.yml@v3
    with:
      project-name: "My Game"
      godot-project: games/MyGame
      version-type: minor
      global-json-file: global.json
    secrets:
      github-token: ${{ secrets.GITHUB_TOKEN }}
      firebase-credentials: ${{ secrets.FIREBASE_CREDENTIALS }}
      firebase-app-id-android: ${{ secrets.FIREBASE_APP_ID_ANDROID }}
      android-keystore: ${{ secrets.ANDROID_KEYSTORE }}
      android-keystore-user: ${{ secrets.ANDROID_KEYSTORE_USER }}
      android-keystore-password: ${{ secrets.ANDROID_KEYSTORE_PASSWORD }}
```

## Quick Start

### Godot Game Project Example

Build and release a Godot project:

```yaml
name: Release Godot Game

on:
  workflow_dispatch:
    inputs:
      version-type:
        description: "Version bump type"
        required: true
        type: choice
        default: auto
        options:
          - auto
          - major
          - minor
          - patch

permissions:
  contents: write

jobs:
  release:
    uses: grovegs/workflows/.github/workflows/project-release.yml@v3
    with:
      project-name: My Game
      godot-project: games/MyGame
      version-type: ${{ inputs.version-type }}
      global-json-file: global.json
      tester-groups: qa-team
      publish-github: true
      publish-firebase: true
      publish-discord: true
    secrets:
      github-token: ${{ secrets.GITHUB_TOKEN }}
      discord-webhook: ${{ secrets.DISCORD_WEBHOOK }}
      firebase-credentials: ${{ secrets.FIREBASE_CREDENTIALS }}
      firebase-app-id-android: ${{ secrets.FIREBASE_APP_ID_ANDROID }}
      firebase-app-id-ios: ${{ secrets.FIREBASE_APP_ID_IOS }}
      android-keystore: ${{ secrets.ANDROID_KEYSTORE }}
      android-keystore-user: ${{ secrets.ANDROID_KEYSTORE_USER }}
      android-keystore-password: ${{ secrets.ANDROID_KEYSTORE_PASSWORD }}
      ios-team-id: ${{ secrets.IOS_TEAM_ID }}
      ios-certificate: ${{ secrets.IOS_CERTIFICATE }}
      ios-certificate-password: ${{ secrets.IOS_CERTIFICATE_PASSWORD }}
      ios-provisioning-profile: ${{ secrets.IOS_PROVISIONING_PROFILE }}
      ios-api-key: ${{ secrets.APPLE_API_KEY }}
      ios-api-key-id: ${{ secrets.APPLE_API_KEY_ID }}
      ios-api-issuer-id: ${{ secrets.APPLE_API_ISSUER_ID }}
```

### Unity Game Project Example

Build and release a Unity project:

```yaml
name: Release Unity Game

on:
  workflow_dispatch:
    inputs:
      version-type:
        required: true
        type: choice
        default: auto
        options: [auto, major, minor, patch]

permissions:
  contents: write

jobs:
  release:
    uses: grovegs/workflows/.github/workflows/project-release.yml@v3
    with:
      project-name: My Unity Game
      unity-project: projects/MainGame
      version-type: ${{ inputs.version-type }}
      publish-github: true
      publish-firebase: true
      publish-testflight: true
    secrets:
      github-token: ${{ secrets.GITHUB_TOKEN }}
      unity-email: ${{ secrets.UNITY_EMAIL }}
      unity-password: ${{ secrets.UNITY_PASSWORD }}
      unity-license-key: ${{ secrets.UNITY_LICENSE_KEY }}
      firebase-credentials: ${{ secrets.FIREBASE_CREDENTIALS }}
      firebase-app-id-android: ${{ secrets.FIREBASE_APP_ID_ANDROID }}
      firebase-app-id-ios: ${{ secrets.FIREBASE_APP_ID_IOS }}
      android-keystore: ${{ secrets.ANDROID_KEYSTORE }}
      android-keystore-user: ${{ secrets.ANDROID_KEYSTORE_USER }}
      android-keystore-password: ${{ secrets.ANDROID_KEYSTORE_PASSWORD }}
      ios-team-id: ${{ secrets.IOS_TEAM_ID }}
      ios-certificate: ${{ secrets.IOS_CERTIFICATE }}
      ios-certificate-password: ${{ secrets.IOS_CERTIFICATE_PASSWORD }}
      ios-provisioning-profile: ${{ secrets.IOS_PROVISIONING_PROFILE }}
      ios-api-key: ${{ secrets.APPLE_API_KEY }}
      ios-api-key-id: ${{ secrets.APPLE_API_KEY_ID }}
      ios-api-issuer-id: ${{ secrets.APPLE_API_ISSUER_ID }}
```

### .NET Package Example

Build and publish a NuGet package:

```yaml
name: Release Package

on:
  workflow_dispatch:
    inputs:
      version-type:
        required: true
        type: choice
        default: auto
        options: [auto, major, minor, patch]

permissions:
  contents: write

jobs:
  release:
    uses: grovegs/workflows/.github/workflows/package-release.yml@v3
    with:
      package-name: My Library
      dotnet-project: src/Core
      version-type: ${{ inputs.version-type }}
      global-json-file: global.json
      publish-github: true
      publish-nuget: true
    secrets:
      github-token: ${{ secrets.GITHUB_TOKEN }}
      nuget-api-key: ${{ secrets.NUGET_API_KEY }}
```

### Godot Addon Package Example

Package and release a Godot addon:

```yaml
name: Release Godot Package

on:
  workflow_dispatch:
    inputs:
      version-type:
        required: true
        type: choice
        default: auto
        options: [auto, major, minor, patch]

permissions:
  contents: write

jobs:
  release:
    uses: grovegs/workflows/.github/workflows/package-release.yml@v3
    with:
      package-name: My Godot Plugin
      dotnet-project: src/Core
      godot-addon: addons/my-plugin
      version-type: ${{ inputs.version-type }}
      global-json-file: global.json
      publish-github: true
      publish-nuget: true
    secrets:
      github-token: ${{ secrets.GITHUB_TOKEN }}
      nuget-api-key: ${{ secrets.NUGET_API_KEY }}
```

## Available Workflows

### Project Workflows

**project-release.yml** - Build and release game projects

- Supports: Godot and Unity projects
- Platforms: Android (APK/AAB), iOS (IPA)
- Publishing: Firebase, TestFlight, Google Play, GitHub Releases
- Inputs:
  - `project-name` - Project name
  - `version-type` - auto, major, minor, or patch. Auto reads the commits since the previous release: `feat:` and breaking changes bump minor, anything else bumps patch, and major is only bumped when chosen
  - `version-suffix` - Prerelease suffix such as `dev` for Development releases, shown in the tag and release name. The app's store version and build number use the version without it
  - `godot-project` - Path to Godot project
  - `godot-android-preset-name`, `godot-ios-preset-name` - Godot export preset for each platform, such as `Android Production` and `iOS Production`. Each falls back to `godot-preset-name` (default: `Default`)
  - `unity-project` - Path to Unity project
  - `global-json-file` - Path to global.json
  - `tester-groups` - Firebase tester groups
  - `build-android` - Enable Android builds
  - `build-ios` - Enable iOS builds
  - `publish-github` - Publish to GitHub
  - `publish-firebase` - Publish to Firebase
  - `publish-testflight` - Publish to TestFlight
  - `publish-googleplay` - Build Android as AAB and publish it to the Google Play internal testing track, the counterpart of TestFlight. Needs the `googleplay-credentials` secret, the base64 of a service account JSON key. The package name is read from the build
  - `publish-discord` - Send Discord notifications

**Several projects in one input**

The path inputs of the check, test and format workflows (`dotnet-project`, `dotnet-test-project`, `godot-project`, `unity-project` and `unity-package`) take one path, or a JSON list of paths. A list runs one job for each path, and a failing one does not stop the others. Unity projects run one after another, so they never hold the license at the same time.

```yaml
with:
  dotnet-test-project: '["tests/MyPackage.Tests", "tests/MyPackage.Generator.Tests"]'
```

The release workflows take a single path.

**project-tests.yml** - Run tests for game projects

- Inputs:
  - `dotnet-test-project` - Path to .NET test project
  - `godot-project` - Path to Godot project
  - `unity-project` - Path to Unity project. Submodules are checked out, and when the project has a NuGetForUnity `packages.config` its packages are restored before the tests run
  - `unity-path` - Directory of pre-installed Unity editors
  - `unity-test-modes` - Unity test platforms to run (default: `EditMode,PlayMode`)
  - `unity-graphics` - Set to `true` when the runner has a graphics device, so tests in the `Graphics` category run (default: `false`)
  - `unity-test-retries` - Times to run a Unity test mode again when tests fail (default: `0`)
  - `unity-test-timeout` - Seconds each Unity test run may take (default: `3600`)
  - `global-json-file` - Path to global.json
- Secrets:
  - `unity-email`, `unity-password`, `unity-license-key` - Unity license for the Unity tests, returned when they end

**project-format.yml** - Format the code of a game project

- Commits the result to the branch of the pull request. Call it before `project-checks.yml`, see [Code Formatting](#code-formatting)
- Inputs:
  - `files` - File patterns to format using Prettier
  - `dotnet-project` - Path to .NET project or solution. Every project in the solution is formatted, tests included
  - `unity-project` - Path to Unity project. Its own C# is formatted, which is every folder that matches `Assets/Project*`, and third-party code is left alone. It covers spacing, line endings and encoding by the `.editorconfig`, without a `.csproj`
  - `global-json-file` - Path to global.json, needed for C#
- Outputs:
  - `committed` - Whether the format was committed, which starts the workflow again on the new commit
- Secrets: `client-id`, `app-private-key` - GitHub App with write access to contents

**project-checks.yml** - Checks and tests for a game project in one call

- Changes no file and does not look at the format. Call `project-format.yml` before it, see [Code Formatting](#code-formatting)
- Calls `project-tests.yml`, so a repository needs one caller with one trigger for everything
- Ends with a `Checks Passed` job that fails when any other job failed or was cancelled, and passes when they passed or were skipped. Require this one check in a branch ruleset: its name is the caller's job name followed by `/ Checks Passed`, the same in every repository that names its caller job alike, whichever tests it runs. The caller must run on every pull request, without a `paths` filter, or the required check never reports; use `test-paths` to skip tests
- Inputs:
  - `agent-skills` - Directory to check for agent skills with a front matter that does not load, such as `.claude/skills`
  - `unity-project`, `unity-package-skills` - Unity project and the directory that holds the skills copied from its packages, such as `.claude/skills`. With both, the copies are synced again and the check fails when they differ from what is checked in or come from a package version that is no longer installed
  - `dotnet-test-project`, `godot-project`, `unity-project` and the `unity-*` options - Passed to `project-tests.yml`. Tests only run for the ones that are given
  - `global-json-file` - Path to global.json
  - `runs-on` - Runner for the checks
  - `tests-runs-on` - Runner for the tests. Empty uses `runs-on`
  - `test-paths` - File patterns, one per line, such as `src/**`. On a pull request the tests run only when a changed file matches one. The other checks always run
- Secrets: the same as `project-tests.yml`

### Package Workflows

**package-release.yml** - Build and publish packages

- Supports: .NET projects, Godot addons, Unity packages
- Publishing: NuGet, GitHub Releases
- Inputs:
  - `package-name` - Package name
  - `version-type` - auto, major, minor, or patch. Auto reads the commits since the previous release: breaking changes bump major from 1.0.0 on and minor before it, `feat:` bumps minor, and anything else bumps patch
  - `version-suffix` - Prerelease suffix such as `dev` for Development releases, which gives `1.2.0-dev`. A stable package can't depend on a prerelease one
  - `dotnet-project` - Path to .NET project
  - `godot-addon` - Path to Godot addon
  - `unity-package` - Path to Unity package. The release fails before packing when a file in it has no `.meta` file
  - `global-json-file` - Path to global.json
  - `directory-build-props` - Path to Directory.Build.props
  - `readme-file`, `license-file` - Paths to the README and the license, copied into the Godot addon and the Unity package
  - `agent-skills` - Path to the folder of agent skills such as `skills`. Each skill is written into the Godot addon and the Unity package as its `SKILL.md` followed by `godot.md` or `unity.md`, when there is one, and the release commit carries the result
  - `publish-github` - Publish to GitHub
  - `publish-nuget` - Publish to NuGet
  - `publish-discord` - Send Discord notifications
  - `skip-unchanged` - Skip the release when nothing under `src` changed since the previous release, for scheduled releases. Development releases compare against the latest version tag, Production releases against the latest stable tag
- Outputs:
  - `has-changes` - Whether the release ran

**package-tests.yml** - Run tests for packages

- Inputs:
  - `dotnet-test-project` - Path to .NET test project
  - `global-json-file` - Path to global.json

**package-format.yml** - Format the code of a package

- Commits the result to the branch of the pull request. Call it before `package-checks.yml`, see [Code Formatting](#code-formatting)
- Inputs:
  - `files` - File patterns to format using Prettier
  - `dotnet-project` - Path to .NET project or solution. Every project in the solution is formatted, tests included
  - `unity-package` - Path to the Unity package whose C# is formatted. It covers spacing, line endings and encoding by the `.editorconfig`, without a `.csproj`
  - `global-json-file` - Path to global.json, needed for C#
- Outputs:
  - `committed` - Whether the format was committed, which starts the workflow again on the new commit
- Secrets: `client-id`, `app-private-key` - GitHub App with write access to contents

**package-checks.yml** - Checks and tests for a package in one call

- Changes no file and does not look at the format. Call `package-format.yml` before it, see [Code Formatting](#code-formatting)
- Calls `package-tests.yml` and `project-tests.yml`, so a repository needs one caller with one trigger for everything
- Agent skills are always checked: every `SKILL.md` in the repository must have a front matter that loads. A repository without skills passes
- Ends with a `Checks Passed` job that fails when any other job failed or was cancelled, and passes when they passed or were skipped. Require this one check in a branch ruleset: its name is the caller's job name followed by `/ Checks Passed`, the same in every repository that names its caller job alike, whichever tests it runs. The caller must run on every pull request, without a `paths` filter, or the required check never reports; use `test-paths` to skip tests
- Inputs:
  - `unity-package` - Path to a Unity package to check for missing and orphaned `.meta` files. Unity ignores files without a `.meta` in git packages
  - `dotnet-test-project` - .NET test project, passed to `package-tests.yml`
  - `godot-project`, `unity-project` and the `unity-*` options - Sandbox project that runs the engine tests, passed to `project-tests.yml`. Leave them out for a package that has none, such as a public package that must not use a Unity license
  - `global-json-file` - Path to global.json
  - `runs-on` - Runner for the checks and the .NET tests
  - `tests-runs-on` - Runner for the Godot and Unity tests. Empty uses `runs-on`
  - `test-paths` - File patterns, one per line, such as `src/**`. On a pull request the tests run only when a changed file matches one. The other checks always run
- Secrets: the same as `project-tests.yml`, only needed for Unity tests

```yaml
on:
  push:
    branches:
      - main
  pull_request:

jobs:
  checks:
    uses: grovegs/workflows/.github/workflows/package-checks.yml@v3
    with:
      files: "**/*.{json,md}"
      dotnet-project: .
      dotnet-test-project: tests/MyPackage.Tests
      global-json-file: global.json
      test-paths: |
        src/**
        tests/**
```

### Pull Request Workflows

**pull-request-title.yml** - Check that a pull request title follows Conventional Commits

- Squash merges use the title as the commit message, which drives versions and changelogs
- Call it from a workflow that runs on `pull_request` with the `opened`, `edited`, `synchronize` and `reopened` types

### Repository Maintenance Workflows

**stale-branches.yml** - Delete stale remote branches

- Inputs:
  - `exclude-branches` - Newline-separated branch name patterns to keep, default `main` and `develop`
  - `stale-days` - Delete branches whose last commit is this many days old, default `30`
  - `dry-run` - List the branches without deleting them
- Protected branches, the default branch and branches with an open pull request are always kept
- Run it weekly, like Dependabot. The caller must grant `contents: write` and `pull-requests: read`

```yaml
on:
  schedule:
    - cron: "0 3 * * 1"
  workflow_dispatch:
    inputs:
      dry-run:
        type: boolean
        default: true

jobs:
  delete-stale-branches:
    uses: grovegs/workflows/.github/workflows/stale-branches.yml@v3
    permissions:
      contents: write
      pull-requests: read
    with:
      dry-run: ${{ inputs.dry-run == true }}
```

## Advanced Usage

### Conditional Platform Builds

Disable specific platforms:

```yaml
jobs:
  release:
    uses: grovegs/workflows/.github/workflows/project-release.yml@v3
    with:
      project-name: My Game
      godot-project: games/MyGame
      version-type: patch
      build-android: true
      build-ios: false
    secrets:
      github-token: ${{ secrets.GITHUB_TOKEN }}
```

### Selective Publishing

Choose specific publishing targets:

```yaml
jobs:
  release:
    uses: grovegs/workflows/.github/workflows/project-release.yml@v3
    with:
      project-name: My Game
      godot-project: games/MyGame
      version-type: minor
      publish-firebase: true
      publish-testflight: false
    secrets:
      github-token: ${{ secrets.GITHUB_TOKEN }}
      firebase-credentials: ${{ secrets.FIREBASE_CREDENTIALS }}
      firebase-app-id-android: ${{ secrets.FIREBASE_APP_ID_ANDROID }}
      firebase-app-id-ios: ${{ secrets.FIREBASE_APP_ID_IOS }}
```

### Package with Godot Addon

```yaml
jobs:
  release:
    uses: grovegs/workflows/.github/workflows/package-release.yml@v3
    with:
      package-name: My SDK
      dotnet-project: src/Core
      godot-addon: addons/my-plugin
      unity-package: Packages/com.example.package
      version-type: minor
      global-json-file: global.json
    secrets:
      github-token: ${{ secrets.GITHUB_TOKEN }}
```

### Automated Testing on Pull Requests

```yaml
name: Test

on:
  pull_request:
    branches: [main, develop]

jobs:
  test:
    uses: grovegs/workflows/.github/workflows/project-tests.yml@v3
    with:
      godot-project: games/MyGame
      dotnet-test-project: tests/MyGame.Tests
      global-json-file: global.json
```

### Code Formatting

Format first, then check. `package-format.yml`, or `project-format.yml` for a game, commits the result as `style: format code`, and the workflow runs again on the new commit, so the checks are left to that run:

```yaml
name: ✅ Checks

on:
  pull_request:

concurrency:
  group: checks-${{ github.ref }}
  cancel-in-progress: true

permissions:
  contents: read

jobs:
  format:
    name: Format Package
    uses: grovegs/workflows/.github/workflows/package-format.yml@v3
    with:
      files: "**/*.{json,md}"
      dotnet-project: src/MyProject
      unity-package: src/MyProject.Unity/Packages/com.example.myproject
      global-json-file: global.json
    secrets:
      client-id: ${{ secrets.CLIENT_ID }}
      app-private-key: ${{ secrets.APP_PRIVATE_KEY }}

  checks:
    name: Check Package
    needs: format
    if: needs.format.outputs.committed != 'true'
    uses: grovegs/workflows/.github/workflows/package-checks.yml@v3
    with:
      dotnet-test-project: tests/MyProject.Tests
      global-json-file: global.json
```

Require `Format Package / Format Code` and `Check Package / Checks Passed` in a branch ruleset, or the same two with `Project` for a game.

It cannot commit to a pull request from a fork or without the secrets, and fails there when a file is not formatted. On a push it only warns. Files in `.github/workflows` need the `workflows` permission of the GitHub App.

## Configuration Files

### global.json

Required for all .NET-based projects (Godot C#, .NET packages):

```json
{
  "sdk": {
    "rollForward": "major",
    "version": "8.0.401"
  },
  "msbuild-sdks": {
    "Godot.NET.Sdk": "4.3.0"
  }
}
```

### Unity Build Profiles

Unity projects must use Build Profiles for each platform and environment:

- `Android Development`
- `Android Production`
- `iOS Development`
- `iOS Production`

### Godot Export Presets

Godot projects must have export presets configured in `export_presets.cfg`:

- `Android Development`
- `Android Production`
- `iOS Development`
- `iOS Production`

## Workflow Outputs Pattern

All workflows follow a consistent pattern:

### Project Workflow Pattern

1. **Prepare Release** - Bump version and generate changelog
2. **Build Projects** - Build each project for each platform using matrix strategy
3. **Upload Artifacts** - Upload build files to GitHub artifacts
4. **Publish** - Distribute builds to Firebase/TestFlight and create GitHub release
5. **Notify** - Send Discord notifications

### Package Workflow Pattern

1. **Prepare Release** - Bump version and generate changelog
2. **Pack Projects** - Build and package each project using matrix strategy
3. **Upload Artifacts** - Upload packages to GitHub artifacts
4. **Publish** - Publish packages to NuGet and create GitHub release
5. **Commit Changes** - Commit version changes back to repository
6. **Notify** - Send Discord notifications

## Troubleshooting

### Common Issues

#### Android build fails with keystore error

Keystore must be base64 encoded:

```bash
base64 -i your-keystore.jks | pbcopy # macOS
base64 -i your-keystore.jks          # Linux
```

Then add as a secret: `ANDROID_KEYSTORE`

#### iOS build fails with provisioning profile error

Missing or incorrect provisioning profile configuration.

Ensure all iOS secrets are properly configured:

```yaml
IOS_TEAM_ID: Your Apple Developer Team ID
IOS_CERTIFICATE: Base64-encoded .p12 certificate
IOS_CERTIFICATE_PASSWORD: Certificate password
IOS_PROVISIONING_PROFILE: Base64-encoded .mobileprovision file
```

For TestFlight uploads, also configure:

```yaml
APPLE_API_KEY: Base64-encoded App Store Connect API .p8 key
APPLE_API_KEY_ID: API Key ID
APPLE_API_ISSUER_ID: API Issuer ID
```

#### Version not bumping correctly

Missing or incorrect Git tags.

Ensure your repository has at least one Git tag in semantic versioning format:

```bash
git tag v0.1.0
git push origin v0.1.0
```

#### Cache not working or builds are slow

Git LFS files are cached on GitHub-hosted runners without any setup. The Unity `Library` folder is cached only when you ask for it in `project-release.yml`:

```yaml
with:
  unity-cache: true
```

### Getting More Help

If you encounter issues not listed here:

1. Check [existing issues](https://github.com/grovegs/workflows/issues)
2. Open a [new issue](https://github.com/grovegs/workflows/issues/new) with:
   - Workflow name and version
   - Complete workflow file
   - Error logs
3. Contact us at [hello@grove.gs](mailto:hello@grove.gs)

## Contributing

Contributions are welcome. Please read the [contribution guide](https://github.com/grovegs/.github/blob/main/CONTRIBUTING.md) first.

### Development Setup

```bash
# Clone the repository
git clone https://github.com/grovegs/workflows.git

# Navigate to directory
cd workflows

# Test workflows using sandbox applications
gh workflow run tests.yml
```

### Testing Workflows

All workflow changes must be tested using the sandbox applications:

- `sandbox/GodotApplication/` - Godot C# project
- `sandbox/ConsoleApplication/` - .NET console application

The `tests.yml` workflow validates all workflows automatically.

## Support

- 🐛 [Issue Tracker](https://github.com/grovegs/workflows/issues) - Report bugs or request features
- 📧 [hello@grove.gs](mailto:hello@grove.gs) - Email support
- 🌐 [grove.gs](https://grove.gs) - Official website

## License

Copyright © Grove Games. This project is open source under the [MIT license](LICENSE).

[![Grove Games](https://raw.githubusercontent.com/grovegs/.github/main/images/grove-games.svg)](https://grove.gs)
