# Changelog

This page lists the changes in each version of MaxDurabilityRepair.

[简体中文](zh-CN.md) | English

## 1.0.1 - 2026-12-24

### Improvements

- **Current durability on its own**: With `RepairDurability` on, items that have not lost any maximum durability can also have their current durability fully repaired, without reducing the maximum. The option is then named **Repair durability**.

## 1.0.0 - 2026-12-23

First release, for SPT 5.0.x and game client 1.3.5.1.48982.

### New features

- **Maximum durability repair**: Outside a raid, right-click an item you own to restore its maximum durability to the factory value for roubles. The menu shows the price, and by default selecting the option pays immediately.
- **Parts included**: Repairing armor, rigs or helmets covers the plates and built-in armor in their slots.
- **Price settings**: The default price is 5 times the base repair cost. The multiplier can be changed.
- **Current durability repair**: With `RepairDurability` on, current durability is also fully repaired, for an additional charge at Prapor's regular repair price. Off by default.
- **Free repair**: With `Free` on, repairs cost nothing. Off by default.
- **Confirmation dialog**: With `ShowConfirmation` on, a confirmation dialog is shown before repairing. Off by default.
- **English and Chinese**: Text is shown in Chinese when the game language is Chinese, and in English otherwise.
