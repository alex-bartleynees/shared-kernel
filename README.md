# SharedKernel

Shared kernel packages for the DopamineKick ecosystem. This repository contains reusable framework code (DDD term: shared kernel) across bounded contexts and services.

## Packages

- **SharedKernel.Abstractions** — result types, endpoint definitions, auditing contracts, telemetry, and messaging abstractions.
- **SharedKernel.Infrastructure** — RabbitMQ publisher/consumer, entity interceptors, async utilities, and messaging infrastructure.

## Authentication

Restore from GitHub Packages requires a GitHub token with `packages:read` scope. Set up in your environment:

```bash
export GITHUB_TOKEN=<your_token>
```

The `nuget.config` in consuming repositories will use `GITHUB_TOKEN` from the environment.

## Versioning

Versions are determined by git tags via [MinVer](https://github.com/adamralph/minver):

- Tag `v1.2.3` → package version `1.2.3`
- Commits after a tag get an automatic `-preview.N` suffix

To release:

```bash
git tag v1.0.0
git push --tags
```

GitHub Actions will automatically build and publish to GitHub Packages on tag push.

## Development

```bash
dotnet restore
dotnet build
dotnet pack -c Release
```

## License

MIT
