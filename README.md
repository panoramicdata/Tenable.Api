# Tenable.Api

[![NuGet](https://img.shields.io/nuget/v/Tenable.Api.svg)](https://www.nuget.org/packages/Tenable.Api)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET 11.0](https://img.shields.io/badge/.NET-11.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![CI](https://github.com/panoramicdata/Tenable.Api/actions/workflows/ci.yml/badge.svg)](https://github.com/panoramicdata/Tenable.Api/actions/workflows/ci.yml)
[![Codacy Badge](https://app.codacy.com/project/badge/Grade/dac52d414a71429f946c2b13288f2d12)](https://app.codacy.com/gh/panoramicdata/Tenable.Api/dashboard)
[![Codacy Coverage](https://app.codacy.com/project/badge/Coverage/dac52d414a71429f946c2b13288f2d12)](https://app.codacy.com/gh/panoramicdata/Tenable.Api/dashboard)

> **Need help with APIs or .NET?** Panoramic Data are experts in APIs and .NET, and we can help with your development. [Contact us](https://www.panoramicdata.com/contact-us) or see our [software services](https://www.panoramicdata.com/services/software).

A typed, modern .NET client for the [Tenable REST APIs](https://developer.tenable.com/reference/navigate), built on Refit
and System.Text.Json: Attack Surface Management (ASM), Vulnerability Management, Platform and Settings, Web App
Scanning, MSSP, Exposure Management, PCI ASV, Identity Exposure, Enclave Security and Downloads.

Supports .NET 11.0.

Tenable.Api is an independent open-source project by Panoramic Data Limited. It is not made, endorsed or supported by
Tenable, Inc. Tenable, Tenable One, Nessus and Tenable Identity Exposure are trademarks of Tenable, Inc.

> **Not verified against a live Tenable tenant.** There is no public Tenable sandbox, and none of the maintainers has
> had access to a tenant while building this package, so no operation has been run against a real Tenable API yet.

## Installation

```shell
dotnet add package Tenable.Api
```

## Quick start

```csharp
using Tenable.Api;

using var asm = new TenableAsmClient(new TenableAsmClientOptions { ApiKey = "<ASM API key>" });
var tags = await asm.Tags.ListAsync(null, cancellationToken);
```
