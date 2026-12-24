# MaxDurabilityRepair

武器和护甲多次维修后，耐久上限会逐渐下降，原版游戏无法恢复。MaxDurabilityRepair 是一个 SPT mod，可在右键菜单中花费卢布，将耐久上限恢复到出厂值。

简体中文 | [English](README.en.md)

<p align="center">
  <img src="icon.png" alt="盾牌轮廓内有一个向上箭头的 mod 头像" width="128">
</p>

## 特性

- **右键修复**：选项位于**修理**下方，直接显示价格，单击即可修复。
- **部件一并修复**：修复护甲、胸挂或头盔时，包含插槽中的插板和内置护甲，不影响放在格子里的物品。
- **可选功能**：支持同时修满当前耐久、免费修复和修复前确认，默认均关闭。
- **价格可调**：默认价格为基础维修费的 5 倍，倍率可以修改。
- **中英文界面**：游戏语言为中文时显示中文，其他语言显示英文。

原版的商人维修和维修包不受影响。

## 系统要求

下表列出适用的版本。

| 组件 | 版本 |
| --- | --- |
| SPT | 5.0.x |
| 游戏客户端 | 1.3.5.1.48982 |
| BepInEx（IL2CPP） | 6.0.0-be.94 |
| .NET SDK | 10，仅编译时需要 |

## 快速开始

本 mod 由客户端插件和服务端 mod 组成，两者需要同时安装。下文的 `<游戏目录>` 指 `EscapeFromTarkov.exe` 所在的目录，`<SPT 目录>` 指 `SPT.Server.exe` 所在的目录，均使用绝对路径。

### 安装

1. 在[发布页](https://github.com/YuriRevinor/Tarkov-MaxDurabilityRepair/releases)下载 `MaxDurabilityRepair-<版本号>.zip`。
2. 将压缩包解压到 `<游戏目录>`，使其中的 `BepInEx` 和 `SPT_Runtime` 与现有的同名文件夹合并。
3. 启动或重启服务端和游戏。

`SPT.Server.exe` 不在 `<游戏目录>/SPT_Runtime` 中时，将压缩包内的 `SPT_Runtime/user` 合并到 `<SPT 目录>/user`。

更新时，先退出游戏和服务端，并备份 `config.json`。解压会覆盖该文件，完成后再将备份放回，其中缺少的配置项采用默认值。

### 使用

> [!IMPORTANT]
> 默认不显示确认框，单击选项后立即扣款并修复。需要先确认时，开启 [`ShowConfirmation`](#客户端配置)。

在战局外右键单击自己的物品，选择**修复耐久上限**。

- 耐久上限没有损失时，菜单不显示该选项。开启 `RepairDurability` 后，当前耐久有损失时也会显示。
- 卢布不足时，价格显示为红色，选项不可用。
- 物品没有**修理**选项时，该选项位于**投保**上方。

## 配置

确认框由客户端配置控制，价格与修复范围由服务端配置控制。

### 客户端配置

配置文件为 `<游戏目录>/BepInEx/config/com.yurir.maxdurabilityrepair.cfg`，安装后首次启动游戏时生成。修改后需要重启游戏。

| 配置项 | 含义 | 默认值 |
| --- | --- | --- |
| `ShowConfirmation` | 修复前显示确认框 | `false` |

### 服务端配置

配置文件为 `<SPT 目录>/user/mods/MaxDurabilityRepair/config.json`。修改后需要重启服务端和游戏。

| 配置项 | 含义 | 默认值 |
| --- | --- | --- |
| `PriceMultiplier` | 恢复耐久上限的价格倍率 | `5` |
| `FallbackRepairCost` | 基础维修费为 0 的物品改用的单价，例如近战武器和防毒面具 | `50` |
| `RepairDurability` | 同时修满当前耐久，上限没有损失时也可修复，另外收费 | `false` |
| `Free` | 免费修复，忽略价格配置 | `false` |

开启 `RepairDurability` 后，上限与当前耐久都有损失的物品显示**修复耐久与上限**，只有当前耐久损失的物品显示**修复耐久**。这种修复不会降低耐久上限。

### 计价方式

总价由以下两部分相加，护甲等物品按部件分别计算。

- **耐久上限**：失去的上限点数 × 基础维修费 × `PriceMultiplier`。
- **当前耐久**：仅在开启 `RepairDurability` 时收取，按 Prapor 的正常维修价格计算，点数为出厂上限与当前耐久之差。

下表以基础维修费为 166 的 M4A1 为例。耐久上限为 75，当前耐久为 60，出厂上限为 100，Prapor 好感等级为 1，其他设置为默认值。

| 修复内容 | 计算 | 价格 |
| --- | --- | --- |
| 仅耐久上限 | 25 × 166 × 5 | 20,750 卢布 |
| 耐久上限与当前耐久 | 20,750 + 40 × 166 × 3.8 | 45,982 卢布 |

## 从源码编译

编译需要 BepInEx 生成的 interop 程序集，因此至少先启动过一次游戏。在仓库根目录中运行以下命令。

```powershell
dotnet build Client -c Release "-p:GameDir=<游戏目录>"
dotnet build Server -c Release "-p:SptDir=<SPT 目录>"
```

产物位于 `Client/bin/Release/net10.0/` 和 `Server/bin/Release/net10.0/`。将 `MaxDurabilityRepair.dll` 复制到 `<游戏目录>/BepInEx/plugins/MaxDurabilityRepair/`，将 `MaxDurabilityRepair.Server.dll` 和 `config.json` 复制到 `<SPT 目录>/user/mods/MaxDurabilityRepair/`。

## 限制

- 仅在战局外可用。
- 不支持多选批量修复。

各版本的变化见[更新日志](changelog/zh-CN.md)。

## 许可证

本项目采用 [GPL-3.0](LICENSE) 许可证。
