# Cirreum.Communications.Email Changelog

All notable changes to **Cirreum.Communications.Email** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

Releases up to and including 1.0.113 predate this file and are not recorded here.

---

## [Unreleased]

## [1.0.114] - 2026-12-02

### Breaking

- **`EmailResult.CirreumelationId` is renamed `EmailResult.CorrelationId`.** The original name was
  a find-and-replace error. Code that reads or sets the property needs the new name; there is no
  other change in behaviour. Released as a patch because the property has never carried a value
  from any provider.

### Fixed

- Corrected the same misspelling in the `EmailMessage.CustomArgs` documentation and in the
  README sample.
