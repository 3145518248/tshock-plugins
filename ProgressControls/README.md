# ProgressControls（计划书）—— TShock 6.1.0 / 6.2.1（Terraria 1.4.5.6 / 1.4.5.8）适配版

原插件：`ProgressControls.dll` v1.1.0.1（Author z枳 羽学，net9.0，反编译源码 3531 行）。
本工程按 `hooks.md` 的 API 适配，业务逻辑与原版一致；同一份 dll 在 **1.4.5.6（TShock 6.1.0）** 与 **1.4.5.8（TShock 6.2.1）** 两代服端都实测通过。

## 构建

```bash
cd /root/workspace/tshock
source ./env.sh

# 1.4.5.6 目标（引用 libs/，部署到 server/ServerPlugins）
./build.sh src/ProgressControlsPlugin/ProgressControlsPlugin.csproj

# 1.4.5.8 目标（引用 libs1458/，部署到 server1458/ServerPlugins）
dotnet build src/ProgressControlsPlugin/ProgressControlsPlugin.csproj -c Release \
  -p:TShockLibs=$PWD/libs1458 -p:ServerDir=$PWD/server1458 -o /tmp/out158
```

## 1.4.5.8 修复（用户报"不适配"的根因）

用户服端实际是 **TShock 6.2.1.0 / Terraria 1.4.5.8**。插件能加载，但约 8 秒后服务器被 TShock 主动结束：

```
[Server API] Error The process will terminate.
Exception: System.MissingFieldException: Field not found: 'Terraria.Netplay.Disconnect'.
   at ProgressControl.PControl.thread_autoFun(Object obj)
HResult: -2146233071
```

原因：1.4.5.8 把 `Terraria.Netplay.Disconnect`（以及 `ClientLoopThreadRunning`）改成了 `volatile`，
字段签名多了 `modreq(IsVolatile)`。用 1.4.5.6 的 `OTAPI.dll` 编译出的 `ldsfld` 引用签名不带该 modreq，
运行时按签名精确匹配 → `MissingFieldException`；它发生在后台线程里就是未处理异常，整个进程退出。

修复：

1. 新增 `Compat/NetCompat.cs`：用反射缓存 `FieldInfo` 读取 `Netplay.Disconnect`，5 处 `!Netplay.Disconnect` 全部换成 `!NetCompat.ServerClosing`，两版都能跑；
2. 新增 `GuardThread`：`thread_auto` / `thread_reset` / `thread_reload` / `thread_com` 四个线程入口统一 try/catch + `TShock.Log.Error`，插件线程再出异常也只结束该线程，不会拖死整个服务器。

## 依赖变化（为什么不带 GetText.dll 也能跑）

| 原依赖 | 适配后 |
| --- | --- |
| `GetText.Catalog` + 反射 `TShockAPI.I18n.TranslationCultureInfo` + 内嵌 `i18n.*.mo` | 删除；新增 `Compat/I18nShim.cs` 直通实现（`Localizer.I18n`） |
| `GetText.FormattableStringAdapter` | 新增 `Compat/GetTextShim.cs` 同名结构体 + 隐式转换，398 处 `I18n.GetString(...)` 调用点保持原样 |
| `ModFramework`（`Main.tile` 的 `TileProvider`/`ConstileationProvider` 判断） | 引用服端自带 `bin/ModFramework.dll`（`Private=false`），不打包 |
| `Terraria.Lang.GetNPCNameValue` | 两版都可用，保留 |
| `TShockAPI.LinqExt.ForEach` | 保留 |
| `ConfigFile<TShockSettings>.Write` | `TShockConfig : ConfigFile<TShockSettings>`，保留 |

## 修正项

1. 反编译产物 `[assembly: ...]` / `[module: ...]` 属性删除（避免与 SDK 生成冲突）。
2. `//IL_xxxx` 注释行删除。
3. `FormattableStringAdapter.op_Implicit("x")`（C# 不允许显式调用运算符）→ `(FormattableStringAdapter)("x")`，共 151 处。
4. `new ReloadEventD(...)` → `new GeneralHooks.ReloadEventD(...)`（6.1.0 起是嵌套类）。
5. `((TerrariaPlugin)this).Dispose(disposing)` → `base.Dispose(disposing)`（基类方法是 protected）。
6. `preTime.Split(RuntimeHelpers.CreateSpan<char>(...))`（反编译伪代码）→ `preTime.Split(new char[2] { ':', '.' })`（与帮助文本“冒号可用小数点代替”一致）。
7. `ICollection<ITile> tile = Main.tile` → `ModFramework.ICollection<ITile>`（OTAPI 里 `Main.tile` 用的是 ModFramework 集合类型）。
8. `Netplay.Disconnect` 直接字段访问 → `NetCompat.ServerClosing` 反射读取（1.4.5.8 的 volatile 坑）。
9. 四个后台线程入口加 `GuardThread` 兜底，异常不再终止服务器进程。

## 命令与配置

命令：`/pco`（help / now / delfile / copy / mess / npc ... / com ... / reload ... / reset ...），
权限：`pco.npc`、`pco.com`、`pco.reload`、`pco.reset`、`pco.admin`，`CheckPerm` 控制越权检查。

配置：`tshock/ProgressControl.json`，字段名与旧版一致（中文 `JsonProperty` 名，可直接沿用旧配置）。

## 验证（本机实测，两代服端各跑 50+ 秒）

1.4.5.8 / TShock 6.2.1.0：

```
[Server API] Info Plugin ProgressControls v1.1.0.1 (by z枳 羽学) initiated.
Listening on port 7777
Server executed: /pco help.        -> 23 行帮助
Server executed: /pco.             -> NPC进度控制未开启 / 世界自动重置未开启 / ...
Server executed: /pco reset help.  -> 12 行重置计划帮助
（无 Exception / MissingField / terminate，进程存活）
```

1.4.5.6 / TShock 6.1.0.0：同样加载、命令正常、无异常、进程存活（回归通过）。
`tshock/ProgressControl.json` 首次启动自动生成，三个自动化开关默认关闭。

## 已知差异

- 不再内嵌 en-US / es-ES / ru-RU 翻译（随 GetText 一起去掉），非中文客户端统一显示中文原文。
- `/pco reset hand`、`/pco reload hand` 沿用原逻辑：`Process.Start(Environment.ProcessPath, ...)` 拉起新进程后 `Environment.Exit(0)`，单进程前台运行时需要外部守护（tmux/systemd）才能自动拉起。
- `/pco delfile`、`/pco copy` 会按配置文件里的路径删除/复制文件，使用前确认 `ProgressControl.json` 中的路径。
