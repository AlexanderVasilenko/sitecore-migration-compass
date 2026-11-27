# Releasing

Releases are cut from tags. The release workflow builds, tests, packs the
global tool, publishes it to NuGet and creates a GitHub release with the
package attached.

## One-time setup

1. Create an API key on nuget.org scoped to push the `SitecoreMigrationCompass`
   package (or to push new packages, for the first release).
2. Add it to the repository as the Actions secret `NUGET_API_KEY`
   (Settings, Secrets and variables, Actions). Without the secret the workflow
   still creates the GitHub release, and skips the NuGet push.

If nuget.org rejects the package id, change `PackageId` in
`src/Compass.Cli/Compass.Cli.csproj` and the install commands in the README.

## Cutting a release

1. Update `CHANGELOG.md` and the `Version` in `Directory.Build.props`.
2. Regenerate the sample output if rules changed (see CONTRIBUTING.md).
3. Commit, then tag and push:

   ```bash
   git tag v0.1.0
   git push origin v0.1.0
   ```

4. Check the Release workflow run, the GitHub release and the NuGet listing.
   Then install it fresh to be sure:

   ```bash
   dotnet tool install --global SitecoreMigrationCompass
   compass --version
   ```
