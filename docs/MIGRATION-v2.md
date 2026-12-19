# Cirreum.Communications.Email v1 → v2 Migration

## Why v2

v2 is the package's move to .NET 11. It also states the contract of `IEmailService` as it is meant to
work: a failed send is a result, not an exception.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on 1.x. |

## New Capabilities

None.

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Build.** No type or member was removed or renamed.
3. **Check the result of each send.** If you rely on an `InvalidOperationException` for an invalid message,
   read `EmailResult.Success` and `EmailResult.ValidationErrors`.
4. **If you implement `IEmailService`,** compare it with the updated documentation: failures are results,
   an invalid address does not stop the others, and cancellation is thrown.

## What Didn't Change

- The `IEmailService` signatures and every model.
- `default(EmailAddress).ToString()` returns an empty string. It returned null.

## Downstream Package Impact

`Cirreum.Communications.Email.SendGrid` moves to `net11.0` with its own major. It builds without changes.
