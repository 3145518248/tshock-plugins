# Replenisher（适配 TShock 6.1.0 / 6.2.1）

原插件 Replenisher 1.2.0（作者 omni，升级 ByCai）的 1.4.5.6 / 1.4.5.8 适配版，版本号 1.2.1。

## 功能

定时或手动补齐世界资源：矿石、箱子、罐子、生命水晶、祭坛、陷阱、树、金字塔、浮空岛。

## 安装

把 `Replenisher.dll`（可选 `Replenisher.pdb`）放进服端 `ServerPlugins/` 后重启服端。
1.4.5.6 用 TShock 6.1.0 版本，1.4.5.8 用 TShock 6.2.1 版本，两个 dll 不通用。

## 命令

| 命令 | 说明 | 权限 |
| --- | --- | --- |
| `/replen` | 显示用法 | tshock.world.causeevents |
| `/replen <类型> <数量> [矿石英文名]` | 立即生成，例如 `/replen 矿石 10 Copper` | tshock.world.causeevents |
| `/replenreload` | 重载配置文件 | tshock.world.causeevents |

类型：`矿石`、`箱子`、`罐子`、`生命水晶`、`祭坛`、`陷阱`、`树`、`金字塔`、`浮空岛`。
`/replen 箱子 0` 表示只清理空箱子、不新建。

## 配置文件

`tshock/ReplenisherConfig.json`，首次启动自动生成：

```json
{
  "GenerateInProtectedAreas": false,
  "AutomaticallRefill": true,
  "AutoRefillTimerInMinutes": 30,
  "ReplenOres": true,
  "OreToReplen": [ "Copper", "Iron" ],
  "OreAmount": 10,
  "ReplenChests": true,
  "ChestAmount": 10,
  "ReplenPots": true,
  "PotsAmount": 10,
  "ReplenLifeCrystals": true,
  "LifeCrystalAmount": 10,
  "ReplenTrees": true,
  "TreesAmount": 30
}
```

- `GenerateInProtectedAreas`：是否允许在保护区（领地）内生成。
- `AutomaticallRefill`：是否开启自动补齐（原插件字段名拼写就是 AutomaticallRefill）。
- `AutoRefillTimerInMinutes`：自动补齐间隔（分钟），小于 1 会按 30 处理。
- 其余为各类资源的开关与每次生成数量。

## 1.4.5.6 / 1.4.5.8 适配说明

- `[ApiVersion(2, 1)]` 两代通用，TShock 6.1.0 与 6.2.1 都能加载。
- `RegionManager.InAreaRegion` 现在返回 `IEnumerable<Region>`，用 `.Any()` 判断。
- `Item` 没有 `netID` 字段，改用 `item.type`。
- 矿石名解析从反射 `TileID` 字段改为 `TileID.Search.TryGetId(name, out id)`，同时兼容小写/首字母大写。
- 清理空箱子按 `item.type != 0 && item.stack > 0` 判非空。
- 生成仍走 `WorldGen.*` 系列 API（OreRunner / AddBuriedChest / PlacePot / AddLifeCrystal / Place3x2 / placeTrap / AddTrees / FloatingIsland / Pyramid），两代签名一致。
- 工程需要引用 `ModFramework.dll`（`Main.tile` 的 `ICollection<>` 类型来自它），否则编译报 CS0012。

## 已知限制

自动补齐挂在 `ServerApi.Hooks.GameUpdate` 钩子上，和旧版插件一致，只在主线程执行 `WorldGen`。
部分环境（例如 proot 里的无头服端、没有玩家在线时）该钩子可能不触发，自动补齐就不会跑；
此时用 `/replen` 手动生成，行为与旧版插件相同，不会崩服。

> 不要改成后台线程 / Timer 直接生成：`WorldGen` 不是线程安全的，本机实测会触发
> `*** stack smashing detected ***: terminated` 直接把服端打挂，16MB 大栈线程也一样。

## 构建

在本开发工作区内（`Directory.Build.props` 提供 net9.0 与库路径）：

```bash
# 1.4.5.6（TShock 6.1.0）
cd /root/workspace/tshock && ./build.sh src/Replenisher/Replenisher.csproj

# 1.4.5.8（TShock 6.2.1）
source ./env.sh && dotnet build src/Replenisher/Replenisher.csproj -c Release \
  -p:TShockLibs=$PWD/libs1458 -p:ServerDir=$PWD/server1458
```

## 测试记录

1.4.5.6 与 1.4.5.8 各跑一轮无头服端回归：插件加载、配置生成与 /replenreload、
全部 9 种类型的 /replen 生成、空箱子清理均正常，进程无异常存活。
