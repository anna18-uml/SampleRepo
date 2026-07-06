# SampleRepo

Simple .NET 8 sample repository with:

- `SampleApp`: console app with a couple of methods to test.
- `SampleApp.Tests`: xUnit test project for `Program.Add` and `Program.IsEven`.
- GitHub Actions CI workflow that restores, builds, and tests on pushes and pull requests.

## Project Structure

```
SampleRepo/
├── .github/workflows/ci.yml
├── SampleApp/
│   ├── Program.cs
│   └── SampleApp.csproj
├── SampleApp.Tests/
│   ├── ProgramTests.cs
│   └── SampleApp.Tests.csproj
└── SampleRepo.sln
```

## Run Locally

```bash
dotnet restore SampleRepo.sln
dotnet build SampleRepo.sln --configuration Release
dotnet test SampleRepo.sln --configuration Release
```
