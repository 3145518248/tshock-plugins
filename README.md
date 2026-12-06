# TShock 插件（1.4.5.6 / 1.4.5.8 适配版）

本仓库收录按 TShock 插件钩子/API 适配到两代服端的插件源码：

| 插件 | 作用 | 适配服端 |
| --- | --- | --- |
| **ProgressControls**（计划书） | 进度控制：管理世界进度、事件与 BOSS 相关控制 | 同一份 dll 在 TShock 6.1.0 与 6.2.1 都可用 |
| **Replenisher** | 定时或手动补齐世界资源（矿石/箱子/罐子/生命水晶/祭坛/陷阱/树/金字塔/浮空岛） | 分 1.4.5.6、1.4.5.8 两份 dll，不通用 |

## 版本矩阵

| Terraria | TShock | 插件产物 |
| --- | --- | --- |
| 1.4.5.6 | 6.1.0 | ProgressControls.dll（通用）、Replenisher.dll（1.4.5.6 版） |
| 1.4.5.8 | 6.2.1 | ProgressControls.dll（通用）、Replenisher.dll（1.4.5.8 版） |

两个插件都用 `[ApiVersion(2, 1)]`，TShock 6.1.0 / 6.2.1 均可加载。

## 目录

```
ProgressControls/
  ProgressControls.cs            主插件（反编译后按 hooks.md 适配）
  ProgressControlsPlugin.csproj
  Compat/NetCompat.cs            反射读 Netplay.Disconnect（1.4.5.8 volatile 兼容）
  Compat/GetTextShim.cs
  Compat/I18nShim.cs
  README.md                      适配说明与 1.4.5.8 崩溃根因
Replenisher/
  Replenisher.cs                 主插件（只挂 GameUpdate 主线程钩子）
  Config.cs / GenType.cs / Extensions.cs
  Replenisher.csproj
  README.md                      命令、配置字段、适配说明
```

## 编译准备

csproj 通过两个 MSBuild 属性定位依赖，默认：

- `TShockLibs` = 仓库外同级目录 `libs/`（1.4.5.6）或 `libs1458/`（1.4.5.8）
- `ServerDir` = 仓库外同级目录 `server/`（1.4.5.6）或 `server1458/`（1.4.5.8）

需要的引用（全部 `Private=false`，不打进产物）：

- `TShockAPI.dll`、`TerrariaServer.dll`、`OTAPI.dll`、`Newtonsoft.Json.dll` — 放在 `libs/` 或 `libs1458/`
- `ModFramework.dll`、`OTAPI.Runtime.dll` — 取自服端 `server/bin/`（`Main.tile` 等类型需要它，否则 CS0012）

目录布局示例：

```
<work>/
  libs/          1.4.5.6 的引用 dll
  libs1458/      1.4.5.8 的引用 dll
  server/        1.4.5.6 服端（含 bin/、ServerPlugins/、worlds/、tshock/）
  server1458/    1.4.5.8 服端
  src/           本仓库内容
```

构建目标框架为 `net9.0`，需要 .NET SDK 9。

## 编译命令

```bash
# 1.4.5.6（TShock 6.1.0）：引用 libs/，产物部署到 server/ServerPlugins
dotnet build ProgressControls/ProgressControlsPlugin.csproj -c Release \
  -p:TShockLibs=$PWD/libs -p:ServerDir=$PWD/server

dotnet build Replenisher/Replenisher.csproj -c Release \
  -p:TShockLibs=$PWD/libs -p:ServerDir=$PWD/server

# 1.4.5.8（TShock 6.2.1）：引用 libs1458/，产物部署到 server1458/ServerPlugins
dotnet build Replenisher/Replenisher.csproj -c Release \
  -p:TShockLibs=$PWD/libs1458 -p:ServerDir=$PWD/server1458
```

`DeployPlugin` 目标会在 Build 之后把 `$(TargetDir)*.dll`/`*.pdb` 拷到 `$(ServerPluginsDir)`。

## 跨版本注意

- **1.4.5.8 把 `Terraria.Netplay.Disconnect`、`ClientLoopThreadRunning` 改成了 `volatile`**，
  用 1.4.5.6 的 OTAPI 编译出的 `ldsfld` 在 6.2.1 上会抛
  `System.MissingFieldException: Field not found: 'Terraria.Netplay.Disconnect'`；
  后台线程里没人捕获就会 `[Server API] Error The process will terminate.` 直接结束服端。
  ProgressControls 用 `Compat/NetCompat.cs` 反射读取，并给线程入口加了防护。
- **Replenisher 只在 `ServerApi.Hooks.GameUpdate` 里做世界生成**。原版用后台线程/定时器，
  在 proot 等受限环境下会触发 `*** stack smashing detected ***: terminated`，已移除，勿改回。
- 服端 `ServerPlugins/` 里必须保留 `TShockAPI.dll`、`LazyAPI.dll`、`linq2db.dll`。

## 版权

适配版源码基于原插件（ProgressControls 作者 z枳 羽学；Replenisher 作者 omni/升级 ByCai）整理，
版权归原作者；本仓库仅做 TShock 版本适配，未改变业务逻辑。
