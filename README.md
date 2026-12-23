# MaxDurabilityRepair

MaxDurabilityRepair 是一个 SPT mod，可在右键菜单中花费卢布，恢复武器、护甲等物品失去的耐久上限。

简体中文 | [English](README.en.md)

<p align="center">
  <img src="icon.png" alt="盾牌轮廓内有一个向上箭头的 mod 头像" width="128">
</p>

## 特性

- 右键菜单直接显示修复价格，确认后才扣款。
- 耐久上限恢复到物品的出厂值，当前耐久不变。
- 对护甲、胸挂或头盔操作时，一并修复插槽中的插板和内置护甲。放在格子里的物品不受影响。
- 价格倍率可以调整。
- 界面文字支持中文和英文，跟随游戏语言。
- 原版商人维修照常使用。

## 系统要求

下表列出适用的版本。

| 组件 | 版本 |
| --- | --- |
| SPT | 5.0.x |
| 游戏客户端 | 1.3.5.1.48982 |
| BepInEx（IL2CPP） | 6.0.0-be.94 |
| .NET SDK | 10，仅编译时需要 |

客户端插件与服务端 mod 需要同时安装。

## 快速开始

### 编译

编译前至少启动过一次游戏，以便 BepInEx 生成 interop 程序集。在仓库根目录中运行以下命令，将 `<游戏目录>` 替换为 `EscapeFromTarkov.exe` 所在目录的绝对路径，将 `<SPT 目录>` 替换为 `SPT.Server.exe` 所在目录的绝对路径。

```powershell
dotnet build Client -c Release "-p:GameDir=<游戏目录>"
dotnet build Server -c Release "-p:SptDir=<SPT 目录>"
```

### 安装

1. 更新已有版本时，先退出游戏和服务端，并备份 `config.json`。
2. 将 `Client/bin/Release/net10.0/MaxDurabilityRepair.dll` 复制到 `<游戏目录>/BepInEx/plugins/MaxDurabilityRepair/`。
3. 将 `Server/bin/Release/net10.0/` 中的 `MaxDurabilityRepair.Server.dll` 和 `config.json` 复制到 `<SPT 目录>/user/mods/MaxDurabilityRepair/`。
4. 启动或重启服务端和游戏。

### 使用

1. 在战局外右键单击自己的物品，选择**修复耐久上限**。
2. 核对恢复的点数和价格，然后确认。

耐久上限没有损失时，菜单不显示该选项。卢布不足时，该选项不可用。

## 配置

配置文件为 `<SPT 目录>/user/mods/MaxDurabilityRepair/config.json`，修改后需要重启服务端和游戏。

| 配置项 | 含义 | 默认值 |
| --- | --- | --- |
| `PriceMultiplier` | 价格倍率 | `5` |
| `FallbackRepairCost` | 基础维修费为 0 的物品采用的单价，例如近战武器和防毒面具 | `50` |

价格为“失去的上限点数 × 基础维修费 × `PriceMultiplier`”。例如，M4A1 的基础维修费为 166，恢复 25 点上限需要 20,750 卢布。

## 限制

不支持多选批量修复。游戏语言不是中文时，界面文字均显示为英文。

## 许可证

本项目采用 [GPL-3.0](LICENSE) 许可证。
