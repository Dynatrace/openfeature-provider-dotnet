# Changelog

## [0.2.1](https://github.com/Dynatrace/openfeature-provider-dotnet/compare/v0.2.0...v0.2.1) (2026-12-07)


### 🧹 Chore

* remove one-off release-as overrides ([#35](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/35)) ([0782364](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/0782364a95650f3a4674ff5986cb9800d6f38a9e))

## [0.2.0](https://github.com/Dynatrace/openfeature-provider-dotnet/compare/v0.1.0-alpha...v0.2.0) (2026-12-03)


### ✨ New Features

* read provider config from environment variables (ref: AI-1638) ([#27](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/27)) ([8855bf3](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/8855bf3e705bdd15938f42b29a23124b13989411))
* send per-evaluation flag version in metrics ([#31](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/31)) ([71dd2a7](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/71dd2a71a0e147970c7e96a064b4c0dcff57bc15))


### 🐛 Bug Fixes

* Bump coverlet.collector from 6.0.4 to 10.1.1 ([#26](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/26)) ([791ace3](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/791ace30bf65fd5eda9570e1c0c702bc3ef619ee))
* Bump Microsoft.NET.Test.Sdk from 17.14.2 to 18.12.0 ([#21](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/21)) ([8ed35ff](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/8ed35ffa507e2cbaf65f51e084e0dd4291ff7dce))
* Bump the minor-and-patch group with 1 update ([#25](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/25)) ([51357a0](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/51357a00a7ce9a607d34f8c304da5c76fbbaf7a3))
* Bump the minor-and-patch group with 2 updates ([#29](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/29)) ([2c1ee61](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/2c1ee61cfe05762ad0734d12c1fbbfec7ff044e0))
* Bump the minor-and-patch group with 4 updates ([#19](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/19)) ([b6f75e0](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/b6f75e0bc48de2754f5643eab4582c1d7d7488b6))
* **deps:** bump OpenFeature.Providers.Flagd.Core to 2.0.2 ([#15](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/15)) ([b6ab3bb](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/b6ab3bb73b364ffe9ebf8e59904d6cf2f7ae6937))
* e2e background steps adjustments ([#30](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/30)) ([a4cdfbe](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/a4cdfbe26d69a7171c7d32dfb545ac4838f7391d))


### 🧹 Chore

* drop alpha prerelease; release-as next minor ([#32](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/32)) ([b59f1de](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/b59f1de18d42d71dfae679f38301dc01cc319a2b))
* fix ci dead-end if no releases ([#24](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/24)) ([6510deb](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/6510deb5686422aae3898eab8ec1c411e7ae06a1))

## [0.1.0-alpha](https://github.com/Dynatrace/openfeature-provider-dotnet/compare/v0.0.2-alpha...v0.1.0-alpha) (2026-10-30)


### ⚠ BREAKING CHANGES

* update flagd-core to the latest major ([#11](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/11))

### ✨ New Features

* implement SSE ([#8](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/8)) ([9c7a48a](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/9c7a48a90f64230db7c633a822c135e2a5bca844))
* update flagd-core to the latest major ([#11](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/11)) ([99c8034](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/99c8034712110b86d31c4a4094646376bdc6431f))

## [0.0.2-alpha](https://github.com/Dynatrace/openfeature-provider-dotnet/compare/v0.0.1-alpha...v0.0.2-alpha) (2026-10-26)


### ✨ New Features

* initial .NET provider with flagd-core and CDN polling ([#2](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/2)) ([0d0adf1](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/0d0adf1bae51e707a832066cf8047821930dd13a))
* metrics ([#5](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/5)) ([4964342](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/49643428caeac26f0585089389d1968b52b7495d))


### 🧹 Chore

* add e2e tests, ref: AI-1428 ([#9](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/9)) ([25dde3c](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/25dde3c8f6ffbb846d5180570c007367d0ee8433))
* publish to NuGet via OIDC trusted publishing ([#10](https://github.com/Dynatrace/openfeature-provider-dotnet/issues/10)) ([a34e6ca](https://github.com/Dynatrace/openfeature-provider-dotnet/commit/a34e6cac6da64cecd612ed6d1c61ae355e6c408b))
