# MaxDurabilityRepair

MaxDurabilityRepair is an SPT mod that adds a context menu option to restore the lost maximum durability of weapons, armor and other items for roubles.

[简体中文](README.md) | English

<p align="center">
  <img src="icon.png" alt="Mod icon: an upward arrow inside a shield outline" width="128">
</p>

## Features

- Shows the price in the context menu and charges only after confirmation.
- Restores maximum durability to the factory value. Current durability does not change.
- Repairs the plates and built-in armor inserts in the slots of armor, rigs and helmets. Items stored in the grids are not affected.
- Lets you adjust the price multiplier.
- Supports English and Chinese, following the game language.
- Leaves regular trader repairs unchanged.

## Requirements

The following versions are supported.

| Component | Version |
| --- | --- |
| SPT | 5.0.x |
| Game client | 1.3.5.1.48982 |
| BepInEx (IL2CPP) | 6.0.0-be.94 |
| .NET SDK | 10, only for building |

Both the client plugin and the server mod are required.

## Quick start

### Build

Start the game at least once before building so that BepInEx generates the interop assemblies. Run the following commands in the repository root. Replace `<game folder>` with the absolute path of the folder that contains `EscapeFromTarkov.exe`, and `<SPT folder>` with the absolute path of the folder that contains `SPT.Server.exe`.

```powershell
dotnet build Client -c Release "-p:GameDir=<game folder>"
dotnet build Server -c Release "-p:SptDir=<SPT folder>"
```

### Install

1. When updating an existing version, exit the game and the server first, and back up `config.json`.
2. Copy `Client/bin/Release/net10.0/MaxDurabilityRepair.dll` to `<game folder>/BepInEx/plugins/MaxDurabilityRepair/`.
3. Copy `MaxDurabilityRepair.Server.dll` and `config.json` from `Server/bin/Release/net10.0/` to `<SPT folder>/user/mods/MaxDurabilityRepair/`.
4. Start or restart the server and the game.

### Use

1. Outside a raid, right-click an item you own and select **Repair max durability**.
2. Check the points to restore and the price, then confirm.

The option is hidden when no maximum durability has been lost, and disabled when you do not have enough roubles.

## Configuration

The configuration file is `<SPT folder>/user/mods/MaxDurabilityRepair/config.json`. Restart the server and the game after changing it.

| Setting | Description | Default |
| --- | --- | --- |
| `PriceMultiplier` | Price multiplier | `5` |
| `FallbackRepairCost` | Unit price for items whose base repair cost is 0, such as melee weapons and gas masks | `50` |

The price is the lost maximum durability × the base repair cost × `PriceMultiplier`. For example, the M4A1 has a base repair cost of 166, so restoring 25 points costs 20,750 roubles.

## Limitations

Repairing multiple selected items at once is not supported. In-game text is shown in English for every game language other than Chinese.

## License

This project is licensed under [GPL-3.0](LICENSE).
