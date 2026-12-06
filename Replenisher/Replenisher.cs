using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using TShockAPI;
using Terraria;
using Terraria.ID;
using TerrariaApi.Server;

namespace Replenisher
{
    /// <summary>
    /// Replenisher —— 重新生成世界的一些资源（矿石/箱子/罐子/生命水晶/祭坛/陷阱/树/金字塔/浮空岛）。
    /// 适配 TShock 6.1.0（Terraria 1.4.5.6）与 TShock 6.2.1（Terraria 1.4.5.8）。
    /// </summary>
    [ApiVersion(2, 1)]
    public class Replenisher : TerrariaPlugin
    {
        private const int TIMEOUT = 10000;

        private Config config = new Config();
        private DateTime lastRunUtc = DateTime.UtcNow;
        private int refillRunning;

        public override string Name => "Replenisher";

        public override Version Version => new Version(1, 2, 1);

        public override string Author => "omni/升级ByCai（适配 1.4.5.6 / 1.4.5.8）";

        public override string Description => "重新生成世界的一些资源!!";

        public Replenisher(Main game) : base(game)
        {
        }

        public override void Initialize()
        {
            Commands.ChatCommands.Add(new Command("tshock.world.causeevents", Replen, "replen"));
            Commands.ChatCommands.Add(new Command("tshock.world.causeevents", ConfigReload, "replenreload"));
            // 自动补齐挂在 GameUpdate 上，和旧版插件一致：只会在主线程执行 WorldGen，
            // 避免后台线程操作世界数据导致服端崩溃。
            ServerApi.Hooks.GameUpdate.Register(this, OnUpdate);

            if (!ReadConfig())
            {
                TShock.Log.ConsoleError("[Replenisher] 配置文件读取失败，本次使用内置默认配置。");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ServerApi.Hooks.GameUpdate.Deregister(this, OnUpdate);
            }
            base.Dispose(disposing);
        }

        #region 自动补齐

        /// <summary>
        /// GameUpdate 钩子驱动（主线程执行，和旧版插件行为一致）。
        /// </summary>
        private void OnUpdate(EventArgs args)
        {
            TryAutoRefill();
        }

        /// <summary>
        /// 自动补齐入口：GameUpdate 与兜底线程都会调用，用互斥保证同一时刻只有一轮生成在跑。
        /// </summary>
        private void TryAutoRefill()
        {
            if (System.Threading.Interlocked.CompareExchange(ref refillRunning, 1, 0) != 0)
            {
                return;
            }

            try
            {
                if (!config.AutomaticallRefill)
                {
                    return;
                }

                int interval = Math.Max(1, config.AutoRefillTimerInMinutes);
                if ((DateTime.UtcNow - lastRunUtc).TotalMinutes < interval)
                {
                    return;
                }
                lastRunUtc = DateTime.UtcNow;

                if (config.ReplenChests)
                {
                    TShock.Log.ConsoleInfo("[Replenisher] 正在自动生成箱子...");
                    int n = Generate(GenType.箱子, config.ChestAmount, 0, null);
                    TShock.Log.ConsoleInfo($"[Replenisher] 箱子补齐完成：{n}/{config.ChestAmount}");
                }

                if (config.ReplenLifeCrystals)
                {
                    TShock.Log.ConsoleInfo("[Replenisher] 正在自动生成生命水晶...");
                    int n = Generate(GenType.生命水晶, config.LifeCrystalAmount, 0, null);
                    TShock.Log.ConsoleInfo($"[Replenisher] 生命水晶补齐完成：{n}/{config.LifeCrystalAmount}");
                }

                if (config.ReplenOres)
                {
                    foreach (string oreName in config.OreToReplen.ToArray())
                    {
                        if (!TryGetTileId(oreName, out ushort oreId))
                        {
                            TShock.Log.ConsoleError($"[Replenisher] 无法识别矿石类型：{oreName}");
                            continue;
                        }
                        TShock.Log.ConsoleInfo($"[Replenisher] 正在自动生成矿石 {oreName}...");
                        int n = Generate(GenType.矿石, config.OreAmount, oreId, null);
                        TShock.Log.ConsoleInfo($"[Replenisher] 矿石 {oreName} 补齐完成：{n}/{config.OreAmount}");
                    }
                }

                if (config.ReplenPots)
                {
                    TShock.Log.ConsoleInfo("[Replenisher] 正在自动生成罐子...");
                    int n = Generate(GenType.罐子, config.PotsAmount, 0, null);
                    TShock.Log.ConsoleInfo($"[Replenisher] 罐子补齐完成：{n}/{config.PotsAmount}");
                }

                if (config.ReplenTrees)
                {
                    TShock.Log.ConsoleInfo("[Replenisher] 正在自动生成树...");
                    int n = Generate(GenType.树, config.TreesAmount, 0, null);
                    TShock.Log.ConsoleInfo($"[Replenisher] 树补齐完成：{n}/{config.TreesAmount} 批");
                }
            }
            catch (Exception ex)
            {
                // 后台线程里的异常绝不能往外抛，否则会像 MissingFieldException 一样拖死整个服端进程。
                TShock.Log.Error($"[Replenisher] 自动补齐异常：{ex}");
            }
            finally
            {
                System.Threading.Interlocked.Exchange(ref refillRunning, 0);
            }
        }

        #endregion

        #region 配置文件

        private static string ConfigPath => Path.Combine(TShock.SavePath, "ReplenisherConfig.json");

        private bool ReadConfig()
        {
            try
            {
                if (!File.Exists(ConfigPath))
                {
                    TShock.Log.ConsoleError("[Replenisher] 配置文件未找到，正在创建 ReplenisherConfig.json ...");
                    config = new Config();
                    CreateConfig();
                    return true;
                }

                string text = File.ReadAllText(ConfigPath);
                Config loaded = JsonConvert.DeserializeObject<Config>(text);
                if (loaded == null)
                {
                    throw new JsonSerializationException("配置文件内容为空或格式不正确。");
                }
                loaded.Normalize();
                config = loaded;
                return true;
            }
            catch (JsonSerializationException ex)
            {
                TShock.Log.ConsoleError("[Replenisher] 配置文件 JSON 有误，请修正或删除后让插件重新生成。");
                TShock.Log.ConsoleError(ex.Message);
            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError("[Replenisher] 配置文件读取失败：" + ex.Message);
            }
            return false;
        }

        private void CreateConfig()
        {
            try
            {
                File.WriteAllText(ConfigPath, JsonConvert.SerializeObject(config, Formatting.Indented));
            }
            catch (Exception ex)
            {
                TShock.Log.ConsoleError("[Replenisher] 配置文件写入失败：" + ex.Message);
            }
        }

        private void ConfigReload(CommandArgs args)
        {
            if (ReadConfig())
            {
                args.Player?.SendSuccessMessage("[Replenisher] 配置文件已重载!");
            }
            else
            {
                args.Player?.SendErrorMessage("[Replenisher] 配置文件重载失败，请查看日志获取详情!");
            }
        }

        #endregion

        #region 命令

        public void Replen(CommandArgs args)
        {
            try
            {
                if (args.Parameters.Count < 2)
                {
                    args.Player?.SendErrorMessage("用法: /replen <矿石|箱子|罐子|生命水晶|祭坛|陷阱|树|金字塔|浮空岛> <数量> [矿石类型英文名]");
                    args.Player?.SendInfoMessage("例: /replen 矿石 20 Copper   /replen 罐子 10   /replen 箱子 0(清理空箱子)");
                    return;
                }

                if (!Enum.TryParse(args.Parameters[0], true, out GenType type))
                {
                    args.Player?.SendErrorMessage($"未知的资源类型：{args.Parameters[0]}");
                    return;
                }

                if (!int.TryParse(args.Parameters[1], out int amount) || amount < 0)
                {
                    args.Player?.SendErrorMessage($"数量必须是大于等于 0 的整数：{args.Parameters[1]}");
                    return;
                }

                ushort oreId = 0;
                if (type == GenType.矿石 && amount > 0)
                {
                    if (args.Parameters.Count < 3)
                    {
                        args.Player?.SendErrorMessage("请输入有效的矿石类型（英文，如 Copper、Iron、Gold、Meteorite）。");
                        return;
                    }
                    if (!TryGetTileId(args.Parameters[2], out oreId))
                    {
                        args.Player?.SendErrorMessage($"无法识别矿石类型：{args.Parameters[2]}");
                        return;
                    }
                }

                if (type == GenType.树 && args.Parameters.Count >= 3)
                {
                    args.Player?.SendInfoMessage("注意: 输入的数字不是树的总数, 指要生成的树的批次数。");
                }

                int done = Generate(type, amount, oreId, args);

                if (done >= amount)
                {
                    args.Player?.SendSuccessMessage($"{type} 生成成功!（{done}/{amount}）");
                }
                else
                {
                    args.Player?.SendErrorMessage($"部分 {type} 生成失败, 但成功生成 {done} 个 {type}。");
                }
            }
            catch (Exception ex)
            {
                TShock.Log.Error($"[Replenisher] /replen 执行异常：{ex}");
                args.Player?.SendErrorMessage("[Replenisher] 执行出错，详情见服端日志。");
            }
        }

        #endregion

        #region 生成逻辑

        private static bool InProtectedArea(int x, int y)
        {
            try
            {
                return TShock.Regions.InAreaRegion(x, y).Any();
            }
            catch
            {
                return false;
            }
        }

        /// <summary>把英文 TileID 名解析成 tile id，兼容大小写、空格与下划线。</summary>
        private static bool TryGetTileId(string name, out ushort id)
        {
            id = 0;
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            string key = name.Trim().Replace(" ", "").Replace("_", "").FirstCharToUpper();
            foreach (string candidate in new[] { key, name.Trim() })
            {
                try
                {
                    if (TileID.Search.TryGetId(candidate, out int found) && found > 0)
                    {
                        id = (ushort)found;
                        return true;
                    }
                }
                catch
                {
                    // 忽略非法键，继续尝试下一个写法。
                }
            }
            return false;
        }

        /// <summary>按类型生成资源；args 为 null 表示自动补齐（不回聊天）。</summary>
        private int Generate(GenType type, int amount, ushort oreType, CommandArgs args)
        {
            if (type == GenType.箱子 && amount == 0)
            {
                return ClearEmptyChests(args);
            }

            if (amount <= 0)
            {
                return 0;
            }

            int done = 0;
            for (int i = 0; i < TIMEOUT && done < amount; i++)
            {
                bool ok = false;
                try
                {
                    int x = WorldGen.genRand.Next(1, Main.maxTilesX);
                    int y = 0;

                    switch (type)
                    {
                        case GenType.矿石:
                        {
                            y = WorldGen.genRand.Next(Math.Max(1, (int)Main.worldSurface - 12), Main.maxTilesY);
                            if (InProtectedArea(x, y) && !config.GenerateInProtectedAreas)
                            {
                                break;
                            }
                            if (oreType == TileID.Meteorite)
                            {
                                y = WorldGen.genRand.Next(Main.maxTilesY - 200, Main.maxTilesY);
                            }
                            WorldGen.OreRunner(x, y, 2.0, amount, oreType);
                            ok = true;
                            break;
                        }

                        case GenType.箱子:
                        {
                            y = WorldGen.genRand.Next((int)(Main.worldSurface * 0.9), Main.maxTilesY);
                            if (InProtectedArea(x, y) && !config.GenerateInProtectedAreas)
                            {
                                break;
                            }
                            ok = WorldGen.AddBuriedChest(x, y, 0, false, -1, false, 0);
                            break;
                        }

                        case GenType.罐子:
                        {
                            y = WorldGen.genRand.Next(Math.Max(1, (int)Main.worldSurface - 12), Main.maxTilesY);
                            if (InProtectedArea(x, y) && !config.GenerateInProtectedAreas)
                            {
                                break;
                            }
                            ok = WorldGen.PlacePot(x, y, (ushort)TileID.Pots, 0);
                            break;
                        }

                        case GenType.生命水晶:
                        {
                            y = WorldGen.genRand.Next(Math.Max(1, (int)Main.worldSurface - 12), Main.maxTilesY);
                            if (InProtectedArea(x, y) && !config.GenerateInProtectedAreas)
                            {
                                break;
                            }
                            ok = WorldGen.AddLifeCrystal(x, y);
                            break;
                        }

                        case GenType.祭坛:
                        {
                            y = WorldGen.genRand.Next(Math.Max(1, (int)Main.worldSurface - 12), Main.maxTilesY);
                            if (InProtectedArea(x, y) && !config.GenerateInProtectedAreas)
                            {
                                break;
                            }
                            WorldGen.Place3x2(x, y, (ushort)TileID.DemonAltar, 0);
                            ok = IsTile(x, y, TileID.DemonAltar);
                            break;
                        }

                        case GenType.陷阱:
                        {
                            y = WorldGen.genRand.Next(Math.Max(1, (int)Main.worldSurface - 12), Main.maxTilesY);
                            if (InProtectedArea(x, y) && !config.GenerateInProtectedAreas)
                            {
                                break;
                            }
                            ok = WorldGen.placeTrap(x, y, -1);
                            break;
                        }

                        case GenType.树:
                        {
                            WorldGen.AddTrees(false);
                            ok = true;
                            break;
                        }

                        case GenType.浮空岛:
                        {
                            y = WorldGen.genRand.Next((int)(Main.worldSurface * 0.22), (int)(Main.worldSurface * 0.35));
                            if (InProtectedArea(x, y) && !config.GenerateInProtectedAreas)
                            {
                                break;
                            }
                            WorldGen.FloatingIsland(x, y);
                            ok = true;
                            break;
                        }

                        case GenType.金字塔:
                        {
                            y = WorldGen.genRand.Next((int)(Main.worldSurface * 0.9), (int)(Main.worldSurface * 1.2));
                            if (InProtectedArea(x, y) && !config.GenerateInProtectedAreas)
                            {
                                break;
                            }
                            ok = x <= Main.maxTilesX - WorldGen.oceanDistance
                                 && x >= WorldGen.oceanDistance
                                 && WorldGen.Pyramid(x, y);
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    ok = false;
                    TShock.Log.ConsoleError($"[Replenisher] 生成 {type} 时出错：{ex.Message}");
                }

                if (ok)
                {
                    done++;
                }
            }

            return done;
        }

        private int ClearEmptyChests(CommandArgs args)
        {
            int total = 0;
            int removed = 0;
            try
            {
                Chest[] chests = Main.chest;
                if (chests == null)
                {
                    return 0;
                }

                for (int i = 0; i < chests.Length; i++)
                {
                    Chest chest = chests[i];
                    if (chest == null)
                    {
                        continue;
                    }
                    total++;

                    bool hasItem = false;
                    if (chest.item != null)
                    {
                        foreach (Item item in chest.item)
                        {
                            if (item != null && item.type != 0 && item.stack > 0)
                            {
                                hasItem = true;
                                break;
                            }
                        }
                    }

                    if (!hasItem)
                    {
                        WorldGen.KillTile(chest.x, chest.y, false, false, false);
                        Main.chest[i] = null;
                        removed++;
                    }
                }
            }
            catch (Exception ex)
            {
                TShock.Log.Error($"[Replenisher] 清理空箱子异常：{ex}");
            }

            string msg = $"已从 {total} 个箱子中，清除 {removed} 个空箱子。";
            if (args?.Player != null)
            {
                args.Player.SendSuccessMessage("[Replenisher] " + msg);
            }
            else
            {
                TShock.Log.ConsoleInfo("[Replenisher] " + msg);
            }
            return removed;
        }

        private static bool IsTile(int x, int y, int type)
        {
            try
            {
                if (x < 0 || y < 0 || x >= Main.maxTilesX || y >= Main.maxTilesY)
                {
                    return false;
                }
                return Main.tile[x, y] != null && Main.tile[x, y].type == type;
            }
            catch
            {
                return false;
            }
        }

        #endregion
    }
}
