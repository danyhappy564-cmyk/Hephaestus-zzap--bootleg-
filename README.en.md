<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** alexkarpen (Alexandros)
- **Original Repository:** Hephaestus
- **Original Link:** [https://github.com/alexkarpen/Hephaestus](https://github.com/alexkarpen/Hephaestus)
- **License:** MIT (listed in the original `package.json`)

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (6 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# Hephaestus

Adds the trader "Hephaestus", who sells **your saved weapon presets as finished guns**. The price is the sum of all part prices minus a discount. The default is 90% off, paid in euros.

**Current target: SPT 5.0**

On SPT 4.1, use the [previous release (v1.2.0)](https://github.com/danyhappy564-cmyk/Hephaestus-zzap--bootleg-/releases/tag/v1.2.0). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/Hephaestus-zzap--bootleg-/tree/refs/heads/4.1).

Original: [alexkarpen/Hephaestus](https://github.com/alexkarpen/Hephaestus) (MIT). The F12 settings screen was added in this fork.

## How to use

1. Build a gun in the weapon preset screen and save it.
2. Open the trader **Hephaestus** and your saved presets are for sale from loyalty level 1, with a stock of 2000.

If a preset you just saved is missing, leave the trader screen and open it again. Equipment and magazine presets are not sold.

## Settings

A change in F12 is saved to the server's `config.json` after a moment and shows up when you reopen the trader. If several people share a server, it applies to everyone.

| F12 entry | `config.json` | Default | Meaning |
|---|---|---|---|
| Discount (%) | `discount` | 90 | 0 is the full price, 100 is almost free |
| Currency | `currency` | euros | Euros / roubles / dollars. The file uses the item ID |
| Fallback cost | `cost` | 123 | Used when no part price could be found |
| Debug log | `debugLogging` | off | One line in the server window each time the stock is built |
| Language | (F12 only) | auto | Text of the F12 screen. Auto follows the game language |
| Server | (F12 only) | | Result of the last save, read only |

When editing the file, leave the lines that start with `HELP_` as they are. They are explanations.

## Install

Extract `Hephaestus-2.0.0.zip` into the SPT folder.

| Part | Location |
|---|---|
| Server (required) | `SPT_Runtime/user/mods/Hephaestus/` |
| F12 screen (optional) | `BepInEx/plugins/HephaestusClient.dll` |

The `user/` folder of this repository keeps the original code. Do not install it.

## Build

```
dotnet build Hephaestus/Hephaestus.csproj -c Release
dotnet run --project tests/Hephaestus.Tests -c Release -- Hephaestus
```

The first line also builds the F12 screen and creates `release/Hephaestus-<version>.zip`. The second line runs the tests. No game install needed.

## License

MIT. The original work belongs to alexkarpen.
