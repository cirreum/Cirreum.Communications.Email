# Cirreum.Communications.Email 2.0.0-preview.1 — the email contracts on .NET 11

The first preview of Cirreum.Communications.Email 2.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`.** `net10.0` applications stay on 1.x, which continues to be serviced.

**The `IEmailService` documentation says what a failure looks like.** A message that fails validation, or that
the provider refuses, is an unsuccessful result and is not thrown. The documentation said the opposite.

**`EmailMessage.IdempotencyKey` no longer promises deduplication.** It depends on the provider.

## Compatibility

Breaking: see [MIGRATION-v2.md](MIGRATION-v2.md). This is a prerelease; the 2.0.0 surface may still change
before GA.

## See also

- [MIGRATION-v2.md](MIGRATION-v2.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 2.0.0 change across the previews.
