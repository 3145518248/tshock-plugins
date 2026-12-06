using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Threading;
using GetText;
using Localizer;
using Microsoft.Xna.Framework;
using Newtonsoft.Json;
using Rests;
using TShockAPI;
using TShockAPI.Configuration;
using TShockAPI.DB;
using TShockAPI.Hooks;
using Terraria;
using Terraria.ID;
using TerrariaApi.Server;

namespace ProgressControl
{
	public class Config
	{
		public static string configPath = Path.Combine(TShock.SavePath, "ProgressControl.json");

		[JsonProperty("开服日期", Order = -15)]
		public DateTime StartServerDate;

		[JsonProperty("是否启用自动重置世界", Order = -15)]
		public bool OpenAutoReset;

		[JsonProperty("多少小时后开始自动重置世界", Order = -15)]
		public double HowLongTimeOfAotuResetServer;

		[JsonProperty("重置是否重置玩家数据", Order = -14)]
		public bool ResetTSCharacter;

		[JsonProperty("重置前是否删除地图", Order = -14)]
		public bool DeleteWorldForReset;

		[JsonProperty("NPC死亡次数触发执行指令", Order = -14)]
		public Dictionary<int, ArrayList> NpcKillCountForAutoReset;

		[JsonProperty("重置前执行的指令", Order = -14)]
		public HashSet<string> CommandForBeforeResetting;

		[JsonProperty("重置前删除哪些数据库表", Order = -14)]
		public HashSet<string> DeleteSQLiteForBeforeResetting;

		[JsonProperty("重置前删除哪些文件或文件夹", Order = -14)]
		public HashSet<string> DeleteFileForBeforeResetting;

		[JsonProperty("重置后的地图大小_小1_中2_大3", Order = -13)]
		public int MapSizeForAfterReset;

		[JsonProperty("重置后的地图难度_普通0_专家1_大师2_旅途3", Order = -13)]
		public int MapDifficultyForAfterReset;

		[JsonProperty("重置后的地图种子", Order = -13)]
		public string WorldSeedForAfterReset;

		[JsonProperty("重置后的地图名称", Order = -13)]
		public string WorldNameForAfterReset;

		[JsonProperty("你提供用于重置的地图名称", Order = -13)]
		public HashSet<string> ExpectedUsageWorldFileNameForAotuReset;

		[JsonProperty("地图存放目录", Order = -13)]
		public string WorldPath;

		[JsonProperty("上次重启服务器的日期", Order = -11)]
		public DateTime LasetServerRestartDate;

		[JsonProperty("是否启用自动重启服务器", Order = -11)]
		public bool AutoRestartServer;

		[JsonProperty("多少小时后开始自动重启服务器", Order = -11)]
		public double HowLongTimeOfRestartServer;

		[JsonProperty("重启前执行的指令", Order = -11)]
		public HashSet<string> CommandForBeforeRestart;

		[JsonProperty("是否自动控制NPC进度", Order = -10)]
		public bool OpenAutoControlProgressLock;

		[JsonProperty("Boss封禁时长距开服日期", Order = -10)]
		public Dictionary<string, double> ProgressLockTimeForStartServerDate;

		[JsonProperty("NPC封禁时长距开服日期_ID和单位小时", Order = -10)]
		public Dictionary<int, double> CustomNPCIDLockTimeForStartServerDate;

		[JsonProperty("上次自动执行指令的日期", Order = -9)]
		public DateTime LasetAutoCommandDate;

		[JsonProperty("是否启用自动执行指令", Order = -9)]
		public bool OpenAutoCommand;

		[JsonProperty("多少小时后开始自动执行指令", Order = -9)]
		public double HowLongTimeOfAutoCommand;

		[JsonProperty("自动执行的指令_不需要加斜杠", Order = -9)]
		public HashSet<string> AutoCommandList;

		[JsonProperty("执行指令时是否发广播", Order = -9)]
		public bool AutoCommandOfBroadcast;

		[JsonProperty("越权检查", Order = -9)]
		public bool CheckPerm;

		[JsonProperty("是否关闭ServerLog写入功能(Windows千万别开)", Order = -9)]
		public bool ServerLogWriterEnabledForAotuResetting;

		[JsonProperty("指令功能_删除哪些文件或文件夹", Order = -8)]
		public HashSet<string> Command_PcoDelFile_DeletePath;

		[JsonProperty("指令功能_要复制的文件或文件夹", Order = -8)]
		public HashSet<string> Command_PcoCopy_CopyPath;

		[JsonProperty("指令功能_复制目标目录", Order = -8)]
		public string Command_PcoCopy_PastePath { get; set; }

		[JsonProperty("指令功能_文件是否允许覆盖", Order = -8)]
		public bool Command_PcoCopy_CoverFile { get; set; } = true;

		public static Config LoadConfigFile()
		{
			if (!Directory.Exists(TShock.SavePath))
			{
				Directory.CreateDirectory(TShock.SavePath);
			}
			if (!File.Exists(configPath))
			{
				Config config = new Config
				{
					NpcKillCountForAutoReset = new Dictionary<int, ArrayList> { 
					{
						398,
						new ArrayList { 3, "pco reset hand", "bc 击杀月总3次自动重置" }
					} },
					CommandForBeforeResetting = new HashSet<string>
					{
						"clall", "zout all", "wat clearall", "pbreload", "pco copy", "礼包 重置", "礼包重置", "pvp reset", "派系 reset", "bwl reload",
						"task clear", "task reset", "rpg reset", "bank reset", "deal reset", "skill reset", "level reset", "replenreload", "重读多重限制", "重读阶段库存",
						"clearbuffs all", "重读物品超数量封禁", "重读自定义怪物血量", "重读禁止召唤怪物表", "zresetallplayers", "clearallplayersplus", "reload"
					},
					DeleteSQLiteForBeforeResetting = new HashSet<string>
					{
						"HousingDistrict", "TerrariaRobot死亡统计", "Warps", "渡劫表", "RememberedPos", "Zhipm_PlayerBackUp", "Zhipm_PlayerExtra", "Research", "使用日志", "区域执行指令",
						"Economics", "Economicsskill", "Regions", "RPG", "Skill", "Permabuff", "Permabuffs", "Onlineduration", "Onlybaniplist", "Stronger",
						"Synctable", "Task", "TaskKillnpc", "TaskTallk", "OnlineDuration", "WeaponPlusDBcostCoin", "WeaponPlusdbbasedOnEconomics"
					},
					DeleteFileForBeforeResetting = new HashSet<string> { "tshock/backups/*.bak", "tshock/logs/*.log", "tshock/Watcher/logs/*.log", "tshock/检查背包/检查日志/*.txt" },
					ProgressLockTimeForStartServerDate = new Dictionary<string, double>
					{
						{ "史莱姆王", 0.0 },
						{ "克苏鲁之眼", 0.0 },
						{ "世界吞噬者", 24.0 },
						{ "克苏鲁之脑", 24.0 },
						{ "蜂后", 42.0 },
						{ "巨鹿", 36.0 },
						{ "骷髅王", 48.0 },
						{ "血肉墙", 72.0 },
						{ "史莱姆皇后", 84.0 },
						{ "双子魔眼", 96.0 },
						{ "毁灭者", 102.0 },
						{ "机械骷髅王", 108.0 },
						{ "猪龙鱼公爵", 120.0 },
						{ "世纪之花", 132.0 },
						{ "光之女皇", 138.0 },
						{ "石巨人", 150.0 },
						{ "拜月教教徒", 162.0 },
						{ "四柱", 164.0 },
						{ "月亮领主", 170.0 }
					},
					Command_PcoCopy_CopyPath = new HashSet<string> { "world/SFE4.wld" }
				};
				File.WriteAllText(configPath, JsonConvert.SerializeObject((object)config, (Formatting)1));
			}
			Config result;
			try
			{
				result = JsonConvert.DeserializeObject<Config>(File.ReadAllText(configPath));
			}
			catch
			{
				TSPlayer.All.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("ProgressControl.json 反序列化失败，可能有填写错误或配置文件需要更新，已对配置文件作了更新处理")));
				Console.WriteLine(I18n.GetString((FormattableStringAdapter)("ProgressControl.json 反序列化失败，可能有填写错误或配置文件需要更新，已对配置文件作了更新处理")));
				result = PControl.config;
				PControl.config.SaveConfigFile();
			}
			return result;
		}

		public void SaveConfigFile()
		{
			File.WriteAllText(configPath, JsonConvert.SerializeObject((object)this, (Formatting)1));
		}

		public static void SaveTConfig()
		{
			((ConfigFile<TShockSettings>)(object)TShock.Config).Write(Path.Combine(TShock.SavePath, "config.json"));
		}

		public Config()
		{
			StartServerDate = DateTime.Now;
			OpenAutoReset = false;
			HowLongTimeOfAotuResetServer = 176.0;
			ResetTSCharacter = true;
			DeleteWorldForReset = true;
			NpcKillCountForAutoReset = new Dictionary<int, ArrayList>();
			CommandForBeforeResetting = new HashSet<string>();
			DeleteSQLiteForBeforeResetting = new HashSet<string>();
			DeleteFileForBeforeResetting = new HashSet<string>();
			MapSizeForAfterReset = 3;
			MapDifficultyForAfterReset = 2;
			WorldSeedForAfterReset = "";
			WorldNameForAfterReset = "SFE4";
			ExpectedUsageWorldFileNameForAotuReset = new HashSet<string>();
			WorldPath = "./world/";
			LasetServerRestartDate = DateTime.Now;
			AutoRestartServer = false;
			HowLongTimeOfRestartServer = 0.0;
			CommandForBeforeRestart = new HashSet<string>();
			OpenAutoControlProgressLock = false;
			ProgressLockTimeForStartServerDate = new Dictionary<string, double>();
			CustomNPCIDLockTimeForStartServerDate = new Dictionary<int, double>();
			LasetAutoCommandDate = DateTime.Now;
			OpenAutoCommand = false;
			HowLongTimeOfAutoCommand = 0.0;
			AutoCommandList = new HashSet<string>();
			AutoCommandOfBroadcast = true;
			CheckPerm = true;
			ServerLogWriterEnabledForAotuResetting = false;
			Command_PcoDelFile_DeletePath = new HashSet<string>();
			Command_PcoCopy_CopyPath = new HashSet<string>();
			Command_PcoCopy_PastePath = "tshock/Zhipm/";
			Command_PcoCopy_CoverFile = true;
		}

		public string path()
		{
			if (!string.IsNullOrWhiteSpace(WorldPath))
			{
				return WorldPath;
			}
			return Main.WorldPath;
		}

		public string AddNumberFile(string? name, string willDelete = "")
		{
			int num = 1;
			if (string.IsNullOrWhiteSpace(name))
			{
				name = "World";
			}
			while (File.Exists(path() + "/" + name + ((num == 1) ? "" : ((object)num))?.ToString() + ".wld") && name + ((num == 1) ? "" : ((object)num)) != willDelete)
			{
				num++;
			}
			if (!(name + ((num == 1) ? "" : ((object)num)) != willDelete))
			{
				return willDelete;
			}
			return name + ((num == 1) ? "" : ((object)num));
		}
	}
	[ApiVersion(2, 1)]
	public class PControl : TerrariaPlugin
	{
		private class CountDown
		{
			public bool enable;

			public int time;
		}

		public static Config config = new Config();

		internal static readonly string p_npc = "pco.npc";

		internal static readonly string p_com = "pco.com";

		internal static readonly string p_reload = "pco.reload";

		internal static readonly string p_reset = "pco.reset";

		internal static readonly string p_admin = "pco.admin";

		private static readonly CountDown countdownRestart = new CountDown();

		private static readonly CountDown countdownReset = new CountDown();

		private static readonly CountDown countdownCom = new CountDown();

		private static long Timer = 0L;

		private static readonly Dictionary<int, bool> NpcAndKillCountTrigger = new Dictionary<int, bool>();

		private readonly Thread thread_auto = new Thread(GuardThread("auto", thread_autoFun));

		private Thread? thread_reset;

		private Thread? thread_reload;

		private Thread? thread_com;

		public override string Author => "z枳 羽学";

		public override string Description => I18n.GetString((FormattableStringAdapter)("计划书"));

		public override string Name => Assembly.GetExecutingAssembly().GetName().Name;

		public override Version Version => new Version(1, 1, 0, 1);

		private static int AvoidTime => 5;

		/// <summary>
		/// 插件线程兜底：任何未捕获异常只结束该线程并写日志，绝不能让 Terraria 进程退出。
		/// （1.4.5.8 上 MissingFieldException 曾导致整个服务器被 TShock 终止。）
		/// </summary>
		private static ParameterizedThreadStart GuardThread(string name, ParameterizedThreadStart body)
		{
			return delegate(object? obj)
			{
				try
				{
					body(obj);
				}
				catch (Exception ex)
				{
					try
					{
						TShock.Log.Error("[ProgressControls] " + name + " 线程异常终止：" + ex);
					}
					catch
					{
					}
				}
			};
		}

		private static void thread_autoFun(object? obj)
		{
			while (!NetCompat.ServerClosing)
			{
				try
				{
					Thread.Sleep(1000);
					Timer++;
				}
				catch
				{
				}
				if (config.OpenAutoReset && Timer >= 60 * AvoidTime && !countdownReset.enable)
				{
					TimeSpan timeSpan = config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer) - DateTime.Now;
					int num = ((timeSpan.TotalSeconds % 1.0 >= 0.5) ? ((int)timeSpan.TotalSeconds + 1) : ((int)timeSpan.TotalSeconds));
					if (num >= 18000)
					{
						if (num % 3600 == 0)
						{
							TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("世界将于{0}后重置", HoursToM(timeSpan.TotalHours, "EA00FF"))));
							Console.WriteLine(I18n.GetString((FormattableString)$"世界将于{HoursToM(timeSpan.TotalHours)}后重置"));
						}
					}
					else if (num >= 3600)
					{
						if (num % 1800 == 0)
						{
							TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("世界将于{0}后重置", HoursToM(timeSpan.TotalHours, "EA00FF"))));
							Console.WriteLine(I18n.GetString((FormattableString)$"世界将于{HoursToM(timeSpan.TotalHours)}后重置"));
						}
					}
					else if (num >= 600)
					{
						if (num % 600 == 0)
						{
							TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("世界将于{0}后重置", HoursToM(timeSpan.TotalHours, "EA00FF"))));
							Console.WriteLine(I18n.GetString((FormattableString)$"世界将于{HoursToM(timeSpan.TotalHours)}后重置"));
						}
					}
					else if (num >= 60)
					{
						if (num % 60 == 0)
						{
							TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("世界将于{0}后重置", HoursToM(timeSpan.TotalHours, "EA00FF"))));
							Console.WriteLine(I18n.GetString((FormattableString)$"世界将于{HoursToM(timeSpan.TotalHours)}后重置"));
						}
					}
					else
					{
						if (num < 0)
						{
							ResetGame();
							break;
						}
						TSPlayer.All.SendInfoMessage(I18n.GetString((FormattableString)$"世界将于 [c/EA00FF:{timeSpan.Seconds}] 秒后重置"));
						Console.WriteLine(I18n.GetString((FormattableString)$"世界将于 {timeSpan.Seconds} 秒后重置"));
					}
				}
				if (config.AutoRestartServer && Timer >= 60 * AvoidTime && !countdownRestart.enable)
				{
					TimeSpan timeSpan2 = config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer) - DateTime.Now;
					int num2 = ((timeSpan2.TotalSeconds % 1.0 >= 0.5) ? ((int)timeSpan2.TotalSeconds + 1) : ((int)timeSpan2.TotalSeconds));
					if (num2 >= 18000)
					{
						if (num2 % 3600 == 0)
						{
							TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("服务器将于{0}后重启", HoursToM(timeSpan2.TotalHours, "FF9000"))));
							Console.WriteLine(I18n.GetString((FormattableString)$"服务器将于{HoursToM(timeSpan2.TotalHours)}后重启"));
						}
					}
					else if (num2 >= 3600)
					{
						if (num2 % 1800 == 0)
						{
							TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("服务器将于{0}后重启", HoursToM(timeSpan2.TotalHours, "FF9000"))));
							Console.WriteLine(I18n.GetString((FormattableString)$"服务器将于{HoursToM(timeSpan2.TotalHours)}后重启"));
						}
					}
					else if (num2 >= 600)
					{
						if (num2 % 600 == 0)
						{
							TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("服务器将于{0}后重启", HoursToM(timeSpan2.TotalHours, "FF9000"))));
							Console.WriteLine(I18n.GetString((FormattableString)$"服务器将于{HoursToM(timeSpan2.TotalHours)}后重启"));
						}
					}
					else if (num2 >= 60)
					{
						if (num2 % 60 == 0)
						{
							TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("服务器将于{0}后重启", HoursToM(timeSpan2.TotalHours, "FF9000"))));
							Console.WriteLine(I18n.GetString((FormattableString)$"服务器将于{HoursToM(timeSpan2.TotalHours)}后重启"));
						}
					}
					else
					{
						if (num2 < 0)
						{
							RestartGame();
							break;
						}
						TSPlayer.All.SendInfoMessage(I18n.GetString((FormattableString)$"世界将于 [c/FF9000:{timeSpan2.Seconds}] 秒后重启"));
						Console.WriteLine(I18n.GetString((FormattableString)$"世界将于 {timeSpan2.Seconds} 秒后重启"));
					}
				}
				if (config.OpenAutoCommand && Timer >= 60 && !countdownCom.enable && (DateTime.Now - config.LasetAutoCommandDate).TotalHours >= config.HowLongTimeOfAutoCommand)
				{
					ActiveCommands();
				}
			}
		}

		private static void thread_resetFun(object? obj)
		{
			while (countdownReset.time >= 0 && !NetCompat.ServerClosing && countdownReset.enable)
			{
				if (countdownReset.time >= 18000)
				{
					if (countdownReset.time % 3600 == 0)
					{
						TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("服务器将在{0}后重置", HoursToM((double)countdownReset.time * 1.0 / 3600.0, "EA00FF"))));
						Console.WriteLine(I18n.GetString((FormattableString)$"服务器将在{HoursToM((double)countdownReset.time * 1.0 / 3600.0)}后重置"));
					}
				}
				else if (countdownReset.time >= 3600)
				{
					if (countdownReset.time % 1800 == 0)
					{
						TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("服务器将在{0}后重置", HoursToM((double)countdownReset.time * 1.0 / 3600.0, "EA00FF"))));
						Console.WriteLine(I18n.GetString((FormattableString)$"服务器将在{HoursToM((double)countdownReset.time * 1.0 / 3600.0)}后重置"));
					}
				}
				else if (countdownReset.time >= 600)
				{
					if (countdownReset.time % 600 == 0)
					{
						TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("服务器将在{0}后重置", HoursToM((double)countdownReset.time * 1.0 / 3600.0, "EA00FF"))));
						Console.WriteLine(I18n.GetString((FormattableString)$"服务器将在{HoursToM((double)countdownReset.time * 1.0 / 3600.0)}后重置"));
					}
				}
				else if (countdownReset.time >= 60)
				{
					if (countdownReset.time % 60 == 0)
					{
						TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("服务器将在{0}后重置", HoursToM((double)countdownReset.time * 1.0 / 3600.0, "EA00FF"))));
						Console.WriteLine(I18n.GetString((FormattableString)$"服务器将在{HoursToM((double)countdownReset.time * 1.0 / 3600.0)}秒后重置"));
					}
				}
				else if (countdownReset.time >= 20)
				{
					if (countdownReset.time % 5 == 0)
					{
						TSPlayer.All.SendInfoMessage(I18n.GetString((FormattableString)$"服务器将在 [c/EA00FF:{countdownReset.time}] 秒后重置"));
						Console.WriteLine(I18n.GetString((FormattableString)$"服务器将在 {countdownReset.time} 秒后重置"));
					}
				}
				else
				{
					if (countdownReset.time < 1)
					{
						ResetGame();
						break;
					}
					TSPlayer.All.SendInfoMessage(I18n.GetString((FormattableString)$"服务器将在 [c/EA00FF:{countdownReset.time}] 秒后重置"));
					Console.WriteLine(I18n.GetString((FormattableString)$"服务器将在 {countdownReset.time} 秒后重置"));
				}
				countdownReset.time--;
				Thread.Sleep(1000);
			}
		}

		private static void thread_reloadFun(object? obj)
		{
			while (countdownRestart.time >= 0 && !NetCompat.ServerClosing && countdownRestart.enable)
			{
				if (countdownRestart.time >= 18000)
				{
					if (countdownRestart.time % 3600 == 0)
					{
						TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("服务器将在{0}后重启", HoursToM((double)countdownRestart.time * 1.0 / 3600.0, "FF9000"))));
						Console.WriteLine(I18n.GetString((FormattableString)$"服务器将在{HoursToM((double)countdownRestart.time * 1.0 / 3600.0)}后重启"));
					}
				}
				else if (countdownRestart.time >= 3600)
				{
					if (countdownRestart.time % 1800 == 0)
					{
						TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("服务器将在{0}后重启", HoursToM((double)countdownRestart.time * 1.0 / 3600.0, "FF9000"))));
						Console.WriteLine(I18n.GetString((FormattableString)$"服务器将在{HoursToM((double)countdownRestart.time * 1.0 / 3600.0)}后重启"));
					}
				}
				else if (countdownRestart.time >= 600)
				{
					if (countdownRestart.time % 600 == 0)
					{
						TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("服务器将在{0}后重启", HoursToM((double)countdownRestart.time * 1.0 / 3600.0, "FF9000"))));
						Console.WriteLine(I18n.GetString((FormattableString)$"服务器将在{HoursToM((double)countdownRestart.time * 1.0 / 3600.0)}后重启"));
					}
				}
				else if (countdownRestart.time >= 60)
				{
					if (countdownRestart.time % 60 == 0)
					{
						TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("服务器将在{0}后重启", HoursToM((double)countdownRestart.time * 1.0 / 3600.0, "FF9000"))));
						Console.WriteLine(I18n.GetString((FormattableString)$"服务器将在{HoursToM((double)countdownRestart.time * 1.0 / 3600.0)}后重启"));
					}
				}
				else if (countdownRestart.time >= 20)
				{
					if (countdownRestart.time % 5 == 0)
					{
						TSPlayer.All.SendInfoMessage(I18n.GetString((FormattableString)$"服务器将在 [c/FF9000:{countdownRestart.time}] 秒后重启"));
						Console.WriteLine(I18n.GetString((FormattableString)$"服务器将在 {countdownRestart.time} 秒后重启"));
					}
				}
				else
				{
					if (countdownRestart.time < 1)
					{
						RestartGame();
						break;
					}
					TSPlayer.All.SendInfoMessage(I18n.GetString((FormattableString)$"服务器将在 [c/FF9000:{countdownRestart.time}] 秒后重启"));
					Console.WriteLine(I18n.GetString((FormattableString)$"服务器将在 {countdownRestart.time} 秒后重启"));
				}
				countdownRestart.time--;
				Thread.Sleep(1000);
			}
		}

		private static void thread_comFun(object? obj)
		{
			while (countdownCom.time >= 0 && !NetCompat.ServerClosing && countdownCom.enable)
			{
				if (countdownCom.time <= 0)
				{
					ActiveCommands();
				}
				countdownCom.time--;
				Thread.Sleep(1000);
			}
		}

		public PControl(Main game)
			: base(game)
		{
		}

		public override void Initialize()
		{
			Timer = 0L;
			ServerApi.Hooks.NpcAIUpdate.Register((TerrariaPlugin)(object)this, (HookHandler<NpcAiUpdateEventArgs>)NPCAIUpdate);
			ServerApi.Hooks.NpcStrike.Register((TerrariaPlugin)(object)this, (HookHandler<NpcStrikeEventArgs>)NPCStrike);
			ServerApi.Hooks.GamePostInitialize.Register((TerrariaPlugin)(object)this, (HookHandler<EventArgs>)PostInit);
			ServerApi.Hooks.NpcKilled.Register((TerrariaPlugin)(object)this, (HookHandler<NpcKilledEventArgs>)OnNPCKilled);
			GeneralHooks.ReloadEvent += new GeneralHooks.ReloadEventD(OnReload);
			Commands.ChatCommands.Add(new Command("", new CommandDelegate(PCO), new string[1] { "pco" })
			{
				HelpText = I18n.GetString((FormattableStringAdapter)("输入 /pco help 来获取该插件的帮助"))
			});
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				ServerApi.Hooks.NpcAIUpdate.Deregister((TerrariaPlugin)(object)this, (HookHandler<NpcAiUpdateEventArgs>)NPCAIUpdate);
				ServerApi.Hooks.NpcStrike.Deregister((TerrariaPlugin)(object)this, (HookHandler<NpcStrikeEventArgs>)NPCStrike);
				ServerApi.Hooks.GamePostInitialize.Deregister((TerrariaPlugin)(object)this, (HookHandler<EventArgs>)PostInit);
				ServerApi.Hooks.NpcKilled.Deregister((TerrariaPlugin)(object)this, (HookHandler<NpcKilledEventArgs>)OnNPCKilled);
				GeneralHooks.ReloadEvent -= new GeneralHooks.ReloadEventD(OnReload);
				Commands.ChatCommands.RemoveAll((Command x) => (Delegate?)(object)x.CommandDelegate == (Delegate?)new CommandDelegate(PCO));
			}
			base.Dispose(disposing);
		}

		private void OnReload(ReloadEventArgs e)
		{
			Config config = Config.LoadConfigFile();
			e.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("[计划书]重新加载配置完毕。")));
			if (config.HowLongTimeOfAotuResetServer < 0.0)
			{
				config.HowLongTimeOfAotuResetServer = 0.0;
			}
			if (config.HowLongTimeOfRestartServer < 0.0)
			{
				config.HowLongTimeOfRestartServer = 0.0;
			}
			if (config.HowLongTimeOfAutoCommand < 0.0)
			{
				config.HowLongTimeOfAutoCommand = 0.0;
			}
			if ((config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer) - DateTime.Now).TotalHours <= (double)AvoidTime * 1.0 / 60.0 && config.OpenAutoReset)
			{
				double totalHours = (DateTime.Now.AddMinutes(AvoidTime) - config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer)).TotalHours;
				e.Player.SendInfoMessage(I18n.GetString((FormattableString)$"重置世界倒计时过短，需Time大于 {totalHours:0.00} 来避免立刻重置(最短重置时间5分钟)，修改失败。若要立刻重置，请使用 /pco reset hand 指令"));
				config.HowLongTimeOfAotuResetServer = PControl.config.HowLongTimeOfAotuResetServer;
				config.OpenAutoReset = PControl.config.OpenAutoReset;
			}
			if ((config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer) - DateTime.Now).TotalHours <= (double)AvoidTime * 1.0 / 60.0 && config.AutoRestartServer)
			{
				double totalHours2 = (DateTime.Now.AddMinutes(AvoidTime) - config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer)).TotalHours;
				e.Player.SendInfoMessage(I18n.GetString((FormattableString)$"重启服务器倒计时过短，需Time大于 {totalHours2:0.00} 来避免立刻重启(最短重启时间{AvoidTime}分钟)，修改失败。若要立刻重启，请使用 /pco reload hand 指令"));
				config.HowLongTimeOfRestartServer = PControl.config.HowLongTimeOfRestartServer;
				config.AutoRestartServer = PControl.config.AutoRestartServer;
			}
			if ((config.LasetAutoCommandDate.AddHours(config.HowLongTimeOfAutoCommand) - DateTime.Now).TotalSeconds <= 60.0 && config.OpenAutoCommand)
			{
				e.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("自动执行指令倒计时过短，可能即将开始自动执行指令")));
			}
			HashSet<string> com_temp = new HashSet<string>();
			LinqExt.ForEach<string>((IEnumerable<string>)config.AutoCommandList, (Action<string>)delegate(string x)
			{
				string text = CorrectCommand(x);
				if (text != x && !string.IsNullOrWhiteSpace(text))
				{
					e.Player.SendInfoMessage(I18n.GetString((FormattableString)$"你在配置文件中提供自动执行的指令：[/{x}] 含有多余斜杠和空格，已转化为等价指令：[/{text}]"));
				}
				if (!string.IsNullOrWhiteSpace(text))
				{
					com_temp.Add(text);
				}
				else
				{
					e.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("你在配置文件中提供了一个空白指令，已删除")));
				}
			});
			config.AutoCommandList = com_temp;
			HashSet<string> world_name = new HashSet<string>();
			LinqExt.ForEach<string>((IEnumerable<string>)config.ExpectedUsageWorldFileNameForAotuReset, (Action<string>)delegate(string x)
			{
				string text2 = CorrectFileName(x);
				world_name.Add(text2);
				if (text2 != x)
				{
					e.Player.SendInfoMessage(I18n.GetString((FormattableString)$"你在配置文件中提供用于重置的地图名称：[{x}] 含有一些不规则的字符或不必要的后缀，已过滤：[{text2}]"));
				}
			});
			config.ExpectedUsageWorldFileNameForAotuReset = world_name;
			if (((config.ExpectedUsageWorldFileNameForAotuReset.Count > 0) ? config.ExpectedUsageWorldFileNameForAotuReset.First() : "") == Main.worldName && (config.OpenAutoReset || countdownReset.enable) && !config.DeleteWorldForReset)
			{
				e.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告：你当前在配置文件中提供的第一个用于重置的地图名称和当前地图名称相同，这会导致下次重置直接调用本次地图")));
			}
			NpcAndKillCountTrigger.Clear();
			foreach (KeyValuePair<int, ArrayList> item in config.NpcKillCountForAutoReset)
			{
				NpcAndKillCountTrigger.TryAdd(item.Key, value: true);
			}
			foreach (KeyValuePair<int, ArrayList> item2 in config.NpcKillCountForAutoReset)
			{
				for (int i = 1; i < item2.Value.Count; i++)
				{
					string text3 = CorrectCommand(item2.Value[i].ToString());
					if (text3 != item2.Value[i].ToString() && !string.IsNullOrWhiteSpace(text3))
					{
						e.Player.SendInfoMessage(I18n.GetString((FormattableString)$"你在配置文件中提供的指令：[/{item2.Value[i]}] 含有多余斜杠和空格，已转化为等价指令：[/{text3}]"));
					}
					if (!string.IsNullOrWhiteSpace(text3))
					{
						item2.Value[i] = text3;
					}
					else
					{
						e.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("你在配置文件中提供了一个空白指令，已删除")));
					}
				}
			}
			PControl.config = config;
			PControl.config.SaveConfigFile();
		}

		private void PCO(CommandArgs args)
		{
			if (args.Parameters.Count == 0)
			{
				string text = "";
				if (config.OpenAutoControlProgressLock)
				{
					double totalHours = (DateTime.Now - config.StartServerDate).TotalHours;
					Dictionary<string, double> dictionary = new Dictionary<string, double>();
					Dictionary<string, double> dictionary2 = new Dictionary<string, double>();
					foreach (KeyValuePair<string, double> item in config.ProgressLockTimeForStartServerDate)
					{
						dictionary.Add(item.Key, item.Value);
					}
					while (dictionary.Count > 0)
					{
						double num = double.MaxValue;
						string text2 = "";
						foreach (KeyValuePair<string, double> item2 in dictionary)
						{
							if (item2.Value < num)
							{
								text2 = item2.Key;
								num = item2.Value;
							}
						}
						if (text2 != "")
						{
							dictionary2.Add(text2, num);
							dictionary.Remove(text2);
						}
					}
					string text3 = (args.Player.IsLoggedIn ? I18n.GetString((FormattableStringAdapter)("[i:3868]已解锁Boss：\n")) : I18n.GetString((FormattableStringAdapter)("@已解锁Boss：\n")));
					int num2 = 0;
					foreach (KeyValuePair<string, double> item3 in dictionary2)
					{
						if (item3.Value < totalHours)
						{
							text3 = text3 + item3.Key + "  ";
							num2++;
							if (num2 == 8)
							{
								text3 += "\n";
								num2 = 0;
							}
						}
						else
						{
							text3 += I18n.GetString(FormattableStringFactory.Create("{0}{1} 还剩{2}解锁", (num2 != 0) ? "\n" : "", item3.Key, HoursToM(item3.Value - totalHours, args.Player.IsLoggedIn ? "28FFB8" : "")));
							num2 = 1;
						}
					}
					Dictionary<int, double> dictionary3 = new Dictionary<int, double>();
					Dictionary<int, double> dictionary4 = new Dictionary<int, double>();
					foreach (KeyValuePair<int, double> item4 in config.CustomNPCIDLockTimeForStartServerDate)
					{
						dictionary3.Add(item4.Key, item4.Value);
					}
					while (dictionary3.Count > 0)
					{
						double num3 = double.MaxValue;
						int num4 = -114514;
						foreach (KeyValuePair<int, double> item5 in dictionary3)
						{
							if (item5.Value < num3)
							{
								num4 = item5.Key;
								num3 = item5.Value;
							}
						}
						if (num4 != -114514)
						{
							dictionary4.Add(num4, num3);
							dictionary3.Remove(num4);
						}
					}
					foreach (KeyValuePair<int, double> item6 in dictionary4)
					{
						if (item6.Value >= totalHours)
						{
							text3 += I18n.GetString(FormattableStringFactory.Create("\n[{0}]{1} 还剩{2}解锁", item6.Key, Lang.GetNPCNameValue(item6.Key), HoursToM(item6.Value - totalHours, args.Player.IsLoggedIn ? "28FFB8" : "")));
						}
					}
					args.Player.SendMessage(text3, TextColor());
				}
				else
				{
					text += (args.Player.IsLoggedIn ? ("[i:3868]" + MtoM(I18n.GetString((FormattableStringAdapter)("NPC进度控制未开启")), "28FFB8") + "\n") : I18n.GetString((FormattableStringAdapter)("NPC进度控制未开启\n")));
				}
				if (config.OpenAutoReset && !countdownReset.enable)
				{
					if (args.Player.IsLoggedIn)
					{
						args.Player.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("[i:3099]世界将于{0}后重置", HoursToM((config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer) - DateTime.Now).TotalHours, "EA00FF"))));
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"@世界将于{HoursToM((config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer) - DateTime.Now).TotalHours)}后重置"));
					}
				}
				else if (countdownReset.enable)
				{
					if (args.Player.IsLoggedIn)
					{
						args.Player.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("[i:709]世界将于{0}后重置", HoursToM((double)countdownReset.time * 1.0 / 3600.0, "EA00FF"))));
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"@世界将于{HoursToM((double)countdownReset.time * 1.0 / 3600.0)}后重置"));
					}
				}
				else
				{
					text += (args.Player.IsLoggedIn ? ("[i:3099]" + MtoM(I18n.GetString((FormattableStringAdapter)("世界自动重置未开启")), "EA00FF") + "\n") : I18n.GetString((FormattableStringAdapter)("世界自动重置未开启\n")));
				}
				if (config.AutoRestartServer && !countdownRestart.enable)
				{
					if (args.Player.IsLoggedIn)
					{
						args.Player.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("[i:17]服务器将于{0}后重启", HoursToM((config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer) - DateTime.Now).TotalHours, "FF9000"))));
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"@服务器将于{HoursToM((config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer) - DateTime.Now).TotalHours)}后重启"));
					}
				}
				else if (countdownRestart.enable)
				{
					if (args.Player.IsLoggedIn)
					{
						args.Player.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("[i:17]服务器将于{0}后重启", HoursToM((double)countdownRestart.time * 1.0 / 3600.0, "FF9000"))));
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"@服务器将于{HoursToM((double)countdownRestart.time * 1.0 / 3600.0)}后重启"));
					}
				}
				else
				{
					text += (args.Player.IsLoggedIn ? ("[i:17]" + MtoM(I18n.GetString((FormattableStringAdapter)("服务器自动重启未开启")), "FF9000") + "\n") : I18n.GetString((FormattableStringAdapter)("服务器自动重启未开启\n")));
				}
				if (config.OpenAutoCommand && !countdownCom.enable)
				{
					if (args.Player.IsLoggedIn)
					{
						args.Player.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("[i:903]服务器将于{0}后执行指令", HoursToM((config.LasetAutoCommandDate.AddHours(config.HowLongTimeOfAutoCommand) - DateTime.Now).TotalHours, "00A8FF"))));
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"@服务器将于{HoursToM((config.LasetAutoCommandDate.AddHours(config.HowLongTimeOfAutoCommand) - DateTime.Now).TotalHours)}后执行指令"));
					}
				}
				else if (countdownCom.enable)
				{
					if (args.Player.IsLoggedIn)
					{
						args.Player.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("[i:903]服务器将于{0}后执行指令", HoursToM((double)countdownCom.time * 1.0 / 3600.0, "00A8FF"))));
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"@服务器将于{HoursToM((double)countdownCom.time * 1.0 / 3600.0)}后执行指令"));
					}
				}
				else
				{
					text += (args.Player.IsLoggedIn ? ("[i:903]" + MtoM(I18n.GetString((FormattableStringAdapter)("服务器自动执行指令未开启")), "00A8FF")) : I18n.GetString((FormattableStringAdapter)("服务器自动执行指令未开启")));
				}
				text = text.Trim();
				if (!string.IsNullOrWhiteSpace(text))
				{
					args.Player.SendInfoMessage(text);
				}
			}
			else if (args.Parameters.Count == 1)
			{
				if (args.Parameters[0].Equals("help", StringComparison.OrdinalIgnoreCase))
				{
					args.Player.SendMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco help   来获取该插件的帮助\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco   来查看当前服务器的自动化计划简化信息\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco now   来将开服日期、上次重启日期和上次自动执行指令日期调整到现在\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco delfile   使用指令删除配置文件中选定的文件\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco copy   使用指令复制配置文件中选定的文件到指定目录\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco npc help   来查看NPC封禁计划的帮助指令\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco com help   来查看执行指令计划的帮助指令\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reload help   来查看重启计划的帮助指令\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reset help   来查看重置计划的帮助指令\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco mess   来查看当前服务器的自动化计划详细信息")), TextColor());
				}
				else if (args.Parameters[0].Equals("now", StringComparison.OrdinalIgnoreCase))
				{
					if (!args.Player.HasPermission(p_admin))
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足！[{p_admin}]"));
						return;
					}
					config.StartServerDate = DateTime.Now;
					config.LasetServerRestartDate = DateTime.Now;
					config.LasetAutoCommandDate = DateTime.Now;
					config.SaveConfigFile();
					args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("定位成功，所有已开启的自动计划将从现在开始计时")));
				}
				else if (args.Parameters[0].Equals("delfile", StringComparison.OrdinalIgnoreCase))
				{
					if (args.Player.HasPermission(p_admin))
					{
						try
						{
							if (config.Command_PcoDelFile_DeletePath.Count > 0)
							{
								foreach (string item7 in config.Command_PcoDelFile_DeletePath)
								{
									if (!string.IsNullOrWhiteSpace(item7))
									{
										if (File.Exists(item7))
										{
											File.Delete(item7);
										}
										if (Directory.Exists(item7))
										{
											Directory.Delete(item7, recursive: true);
										}
										string[] array = item7.Split('/');
										string path = item7.Remove(item7.Length - array[^1].Length);
										array[^1] = array[^1].Trim();
										if (array[^1].StartsWith("*.") && Directory.Exists(path))
										{
											FileSystemInfo[] fileSystemInfos = new DirectoryInfo(path).GetFileSystemInfos();
											foreach (FileSystemInfo fileSystemInfo in fileSystemInfos)
											{
												if (fileSystemInfo.Extension.Equals(array[^1].TrimStart('*'), StringComparison.OrdinalIgnoreCase) && File.Exists(fileSystemInfo.FullName))
												{
													File.Delete(fileSystemInfo.FullName);
													args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"{fileSystemInfo.Name} 删除成功"));
													TShock.Log.Info(I18n.GetString((FormattableString)$"{fileSystemInfo.Name} 删除成功"));
												}
											}
										}
									}
								}
								return;
							}
							args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("你没有指出那些文件需要删除，请在配置文件中设置")));
							return;
						}
						catch (Exception ex)
						{
							TSPlayer.All.SendErrorMessage(I18n.GetString((FormattableString)$"使用指令删除哪些文件发生错误：{ex}"));
							TShock.Log.Error(I18n.GetString((FormattableString)$"使用指令删除哪些文件发生错误：{ex}"));
							Console.WriteLine(I18n.GetString((FormattableString)$"使用指令删除哪些文件发生错误：{ex}"));
							return;
						}
					}
					args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足！[{p_admin}]"));
				}
				else if (args.Parameters[0].Equals("copy", StringComparison.OrdinalIgnoreCase))
				{
					if (args.Player.HasPermission(p_admin))
					{
						try
						{
							if (config.Command_PcoCopy_CopyPath.Count > 0)
							{
								string text4 = DateTime.UtcNow.ToString(" yyyy-MM-dd");
								{
									foreach (string item8 in config.Command_PcoCopy_CopyPath)
									{
										if (!string.IsNullOrWhiteSpace(item8))
										{
											string text5 = item8;
											string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item8);
											string text6 = Path.Combine(config.Command_PcoCopy_PastePath, fileNameWithoutExtension + text4);
											if (File.Exists(text5))
											{
												string text7 = Path.ChangeExtension(text6, Path.GetExtension(item8));
												File.Copy(text5, text7, config.Command_PcoCopy_CoverFile);
												args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"文件'{Path.GetFileName(item8)}' 已复制到 '{text7}'"));
											}
											else if (Directory.Exists(item8))
											{
												DirectoryCopy(item8, text6, config.Command_PcoCopy_CoverFile);
												args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"目录'{item8}' 内容已复制到 '{text6}'"));
											}
											else if (item8.EndsWith("*.txt", StringComparison.OrdinalIgnoreCase) && Directory.Exists(Path.GetDirectoryName(item8)))
											{
												string directoryName = Path.GetDirectoryName(item8);
												string text8 = item8;
												int i = item8.LastIndexOf('.') + 1;
												string text9 = text8.Substring(i, text8.Length - i);
												string[] files = Directory.GetFiles(directoryName, "*." + text9, SearchOption.AllDirectories);
												foreach (string text10 in files)
												{
													text8 = text10;
													int num5 = directoryName.Length + 1;
													string path2 = text8.Substring(num5, text8.Length - num5);
													string text11 = Path.Combine(text6, Path.GetDirectoryName(path2));
													string text12 = Path.Combine(text11, Path.GetFileName(text10) + text4 + Path.GetExtension(text10));
													Directory.CreateDirectory(text11);
													File.Copy(text10, text12, config.Command_PcoCopy_CoverFile);
													args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"文件'{Path.GetFileName(text10)}' 已复制到 '{text12}'"));
												}
											}
											else
											{
												args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"路径'{item8}' 既不是有效文件也不是目录，或指定的后缀名复制规则不适用。"));
											}
										}
									}
									return;
								}
							}
							args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("你没有指定要复制的文件或文件夹，请在配置文件中设置。")));
							return;
						}
						catch (Exception ex2)
						{
							TSPlayer.All.SendErrorMessage(I18n.GetString((FormattableString)$"使用指令复制文件时发生错误：{ex2}"));
							TShock.Log.Error(I18n.GetString((FormattableString)$"使用指令复制文件时发生错误：{ex2}"));
							Console.WriteLine(I18n.GetString((FormattableString)$"使用指令复制文件时发生错误：{ex2}"));
							return;
						}
					}
					args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足！[{p_admin}]"));
				}
				else if (args.Parameters[0].Equals("mess", StringComparison.OrdinalIgnoreCase) || args.Parameters[0].Equals("view", StringComparison.OrdinalIgnoreCase))
				{
					if (!args.Player.HasPermission(p_admin) && !args.Player.HasPermission(p_npc) && !args.Player.HasPermission(p_com) && !args.Player.HasPermission(p_reload) && !args.Player.HasPermission(p_reset))
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足！至少拥有四种计划中一个的控制权限或[{p_admin}]"));
						return;
					}
					string text13 = "";
					string text14 = "";
					string text15 = "";
					string text16 = "";
					string text17 = (args.Player.IsLoggedIn ? ("[i:3868]" + MtoM(I18n.GetString((FormattableStringAdapter)("NPC进度控制计划：")), "28FFB8")) : I18n.GetString((FormattableStringAdapter)("@NPC进度控制计划：")));
					if (config.OpenAutoControlProgressLock)
					{
						double totalHours2 = (DateTime.Now - config.StartServerDate).TotalHours;
						Dictionary<string, double> dictionary5 = new Dictionary<string, double>();
						Dictionary<string, double> dictionary6 = new Dictionary<string, double>();
						foreach (KeyValuePair<string, double> item9 in config.ProgressLockTimeForStartServerDate)
						{
							dictionary5.Add(item9.Key, item9.Value);
						}
						while (dictionary5.Count > 0)
						{
							double num6 = double.MaxValue;
							string text18 = "";
							foreach (KeyValuePair<string, double> item10 in dictionary5)
							{
								if (item10.Value < num6)
								{
									text18 = item10.Key;
									num6 = item10.Value;
								}
							}
							if (text18 != "")
							{
								dictionary6.Add(text18, num6);
								dictionary5.Remove(text18);
							}
						}
						int num7 = 0;
						foreach (KeyValuePair<string, double> item11 in dictionary6)
						{
							if (item11.Value >= totalHours2)
							{
								num7++;
								text13 = ((!args.Player.IsLoggedIn) ? (text13 + "[" + item11.Key + HoursToM(item11.Value - totalHours2) + "] ") : (text13 + "[" + item11.Key + HoursToM(item11.Value - totalHours2, "28FFB8") + "] "));
								if (num7 == 4)
								{
									text13 += "\n";
									num7 = 0;
								}
							}
						}
						text13 = text13.Trim('\n');
						text13 += "\n";
						Dictionary<int, double> dictionary7 = new Dictionary<int, double>();
						Dictionary<int, double> dictionary8 = new Dictionary<int, double>();
						foreach (KeyValuePair<int, double> item12 in config.CustomNPCIDLockTimeForStartServerDate)
						{
							dictionary7.Add(item12.Key, item12.Value);
						}
						while (dictionary7.Count > 0)
						{
							double num8 = double.MaxValue;
							int num9 = -114514;
							foreach (KeyValuePair<int, double> item13 in dictionary7)
							{
								if (item13.Value < num8)
								{
									num9 = item13.Key;
									num8 = item13.Value;
								}
							}
							if (num9 != -114514)
							{
								dictionary8.Add(num9, num8);
								dictionary7.Remove(num9);
							}
						}
						num7 = 0;
						foreach (KeyValuePair<int, double> item14 in dictionary8)
						{
							if (item14.Value >= totalHours2)
							{
								num7++;
								text13 = ((!args.Player.IsLoggedIn) ? (text13 + $"[({item14.Key}){Lang.GetNPCNameValue(item14.Key)}{HoursToM(item14.Value - totalHours2)}] ") : (text13 + $"[({item14.Key}){Lang.GetNPCNameValue(item14.Key)}{HoursToM(item14.Value - totalHours2, "28FFB8")}] "));
								if (num7 == 5)
								{
									text13 += "\n";
									num7 = 0;
								}
							}
						}
						if (string.IsNullOrWhiteSpace(text13))
						{
							text17 += I18n.GetString((FormattableStringAdapter)("结束"));
						}
					}
					else
					{
						text17 += I18n.GetString((FormattableStringAdapter)("未开启"));
					}
					text13 = text13.Trim('\n');
					string text19 = (args.Player.IsLoggedIn ? ("[i:3099]" + MtoM(I18n.GetString((FormattableStringAdapter)("重置计划：")), "EA00FF")) : I18n.GetString((FormattableStringAdapter)("@重置计划：")));
					if (!config.OpenAutoReset && !countdownReset.enable)
					{
						text19 = ((!args.Player.IsLoggedIn) ? (text19 + I18n.GetString((FormattableString)$"未开启 Time:{config.HowLongTimeOfAotuResetServer:0.00}")) : (text19 + I18n.GetString((FormattableString)$"未开启 Time:{config.HowLongTimeOfAotuResetServer:0.00}")));
					}
					else
					{
						text14 = ((config.OpenAutoReset && !countdownReset.enable) ? I18n.GetString(FormattableStringFactory.Create("世界将在{0}后开始自动重置\n", HoursToM((config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer) - DateTime.Now).TotalHours, args.Player.IsLoggedIn ? "EA00FF" : ""))) : I18n.GetString(FormattableStringFactory.Create("世界将在{0}后开始手动重置\n", HoursToM((double)countdownReset.time * 1.0 / 3600.0, args.Player.IsLoggedIn ? "EA00FF" : ""))));
					}
					if (config.OpenAutoReset || countdownReset.enable)
					{
						text19 += I18n.GetString((FormattableString)$"已开启 Time:{config.HowLongTimeOfAotuResetServer:0.00}");
					}
					string text20 = config.MapSizeForAfterReset switch
					{
						1 => I18n.GetString((FormattableStringAdapter)("小")), 
						2 => I18n.GetString((FormattableStringAdapter)("中")), 
						3 => I18n.GetString((FormattableStringAdapter)("大")), 
						_ => I18n.GetString((FormattableStringAdapter)("错误，请检查数据填写是否有误")), 
					};
					string text21 = config.MapDifficultyForAfterReset switch
					{
						0 => I18n.GetString((FormattableStringAdapter)("普通")), 
						1 => I18n.GetString((FormattableStringAdapter)("专家")), 
						2 => I18n.GetString((FormattableStringAdapter)("大师")), 
						3 => I18n.GetString((FormattableStringAdapter)("旅途")), 
						_ => I18n.GetString((FormattableStringAdapter)("错误，请检查数据填写是否有误")), 
					};
					if (config.ExpectedUsageWorldFileNameForAotuReset.Count > 0 && ExistWorldNamePlus(config.ExpectedUsageWorldFileNameForAotuReset.First(), out string worldname) && (!(worldname == Main.worldName) || !config.DeleteWorldForReset))
					{
						text14 += I18n.GetString((FormattableString)$"使用提供的地图：{worldname}，最多在线人数：{Main.maxNetPlayers}，端口：{Netplay.ListenPort}，是否重置玩家数据：{config.ResetTSCharacter}，服务器密码：{Netplay.ServerPassword}，自动删图：{config.DeleteWorldForReset}");
					}
					else
					{
						string text22 = ((config.ExpectedUsageWorldFileNameForAotuReset.Count <= 0) ? ((!config.DeleteWorldForReset) ? config.AddNumberFile(CorrectFileName(config.WorldNameForAfterReset)) : config.AddNumberFile(CorrectFileName(config.WorldNameForAfterReset), Main.worldName)) : ((!config.DeleteWorldForReset) ? config.AddNumberFile(CorrectFileName(config.ExpectedUsageWorldFileNameForAotuReset.First())) : config.AddNumberFile(CorrectFileName(config.ExpectedUsageWorldFileNameForAotuReset.First()), Main.worldName)));
						text14 = text14 + I18n.GetString(FormattableStringFactory.Create("生成地图名称：{0}，地图大小：{1}，模式：{2}，种子：{3}", text22, text20, text21, string.IsNullOrWhiteSpace(config.WorldSeedForAfterReset) ? "随机" : config.WorldSeedForAfterReset)) + I18n.GetString(FormattableStringFactory.Create("，端口：{0}，服务器密码：{1}，是否重置玩家数据：{2}，自动删图：{3}", Netplay.ListenPort, string.IsNullOrWhiteSpace(Netplay.ServerPassword) ? "无" : Netplay.ServerPassword, config.ResetTSCharacter, config.DeleteWorldForReset));
					}
					string text23 = (args.Player.IsLoggedIn ? ("[i:17]" + MtoM(I18n.GetString((FormattableStringAdapter)("重启计划：")), "FF9000")) : I18n.GetString((FormattableStringAdapter)("@重启计划：")));
					if (!config.AutoRestartServer && !countdownRestart.enable)
					{
						text23 += I18n.GetString((FormattableString)$"未开启 Time:{config.HowLongTimeOfRestartServer:0.00}");
					}
					else
					{
						text15 = ((config.AutoRestartServer && !countdownRestart.enable) ? I18n.GetString(FormattableStringFactory.Create("服务器将在{0}后开始自动重启\n", HoursToM((config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer) - DateTime.Now).TotalHours, args.Player.IsLoggedIn ? "FF9000" : ""))) : I18n.GetString(FormattableStringFactory.Create("服务器将在{0}后开始手动重启\n", HoursToM((double)countdownRestart.time * 1.0 / 3600.0, args.Player.IsLoggedIn ? "FF9000" : ""))));
					}
					if (config.AutoRestartServer || countdownRestart.enable)
					{
						text23 += I18n.GetString((FormattableString)$"已开启 Time:{config.HowLongTimeOfRestartServer:0.00}");
					}
					text15 += I18n.GetString((FormattableStringAdapter)("地图名称：{0}，最多在线人数：{1}，端口：{2}，服务器密码：{3}"), Main.worldName, Main.maxNetPlayers, Netplay.ListenPort, string.IsNullOrWhiteSpace(Netplay.ServerPassword) ? I18n.GetString((FormattableStringAdapter)("无")) : Netplay.ServerPassword);
					string text24 = (args.Player.IsLoggedIn ? ("[i:903]" + MtoM(I18n.GetString((FormattableStringAdapter)("指令计划：")), "00A8FF")) : I18n.GetString((FormattableStringAdapter)("@指令计划：")));
					if (!config.OpenAutoCommand && !countdownCom.enable)
					{
						text24 += $"未开启 Time:{config.HowLongTimeOfAutoCommand:0.00}";
					}
					else
					{
						text16 = ((config.OpenAutoCommand && !countdownCom.enable) ? I18n.GetString(FormattableStringFactory.Create("服务器将在{0}后开始自动执行指令\n", HoursToM((config.LasetAutoCommandDate.AddHours(config.HowLongTimeOfAutoCommand) - DateTime.Now).TotalHours, args.Player.IsLoggedIn ? "00A8FF" : ""))) : I18n.GetString(FormattableStringFactory.Create("服务器将在{0}后开始手动执行指令\n", HoursToM((double)countdownCom.time * 1.0 / 3600.0, args.Player.IsLoggedIn ? "00A8FF" : ""))));
					}
					if (config.OpenAutoCommand || countdownCom.enable)
					{
						text24 += $"已开启 Time:{config.HowLongTimeOfAutoCommand:0.00}";
					}
					text16 += I18n.GetString((FormattableString)$"执行时广播通告：{config.AutoCommandOfBroadcast}，要执行的指令：");
					string text25 = "";
					int num10 = 1;
					foreach (string autoCommand in config.AutoCommandList)
					{
						if (!string.IsNullOrWhiteSpace(autoCommand))
						{
							string text26 = autoCommand;
							while (text26.EndsWith(' ') || text26.EndsWith('/') || text26.EndsWith('.') || text26.StartsWith(' ') || text26.StartsWith('/') || text26.StartsWith('.') || text26.Contains("  "))
							{
								text26 = text26.Trim(' ', '/', '.');
								text26 = text26.Replace("  ", " ");
							}
							text25 = text25 + "/" + text26 + ", ";
							if (num10 == 10)
							{
								text25 += "\n";
								num10 = 0;
							}
							num10++;
						}
					}
					while (text25.EndsWith('\n') || text25.EndsWith(',') || text25.EndsWith(' '))
					{
						text25 = text25.TrimEnd('\n', ',', ' ');
					}
					text16 = ((!string.IsNullOrWhiteSpace(text25)) ? (text16 + text25) : (text16 + I18n.GetString((FormattableStringAdapter)("无"))));
					args.Player.SendInfoMessage($"{text17}\n{(string.IsNullOrWhiteSpace(text13) ? "" : (text13 + "\n"))}{text19}\n{text14}\n{text23}\n{text15}\n{text24}\n{text16}");
				}
				else if (args.Parameters[0].Equals("npc", StringComparison.OrdinalIgnoreCase))
				{
					args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco npc help   来查看NPC封禁计划的帮助指令")));
				}
				else if (args.Parameters[0].Equals("com", StringComparison.OrdinalIgnoreCase))
				{
					args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco com help   来查看执行指令计划的帮助指令")));
				}
				else if (args.Parameters[0].Equals("reload", StringComparison.OrdinalIgnoreCase))
				{
					args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco reload help   来查看重启计划的帮助指令")));
				}
				else if (args.Parameters[0].Equals("reset", StringComparison.OrdinalIgnoreCase))
				{
					args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco reset help   来查看重置计划的帮助指令")));
				}
				else
				{
					args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco help 来获取该插件的帮助")));
				}
			}
			else if (args.Parameters[0].Equals("npc", StringComparison.OrdinalIgnoreCase))
			{
				if (!args.Player.HasPermission(p_npc) && !args.Player.HasPermission(p_admin))
				{
					args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足！[{p_npc}]或[{p_admin}]"));
				}
				else if (args.Parameters.Count == 2)
				{
					if (args.Parameters[1].Equals("help", StringComparison.OrdinalIgnoreCase))
					{
						args.Player.SendMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco npc act   自动控制NPC进度计划启用，再次使用则关闭\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco npc os <±num/±H:M:S>   来将自动控制NPC的全体(包括Boss)解锁时刻推迟或提前num时或H时M分S秒，num可为小数\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco npc os <id/name> <±num/±H:M:S>   来将自动控制某个NPC(包括Boss)解锁时刻推迟或提前num时或H时M分S秒，num可为小数\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco npc add <id/name> <num/H:M:S>   来添加或更新一个NPC(不包括Boss)的封禁限制，参数格式同上，但不为负\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco npc del <id/name>   来删除一个NPC(不包括Boss)的封禁限制")), TextColor());
					}
					else if (args.Parameters[1].Equals("act", StringComparison.OrdinalIgnoreCase))
					{
						if (config.OpenAutoControlProgressLock)
						{
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("已取消NPC的封禁限制计划")));
						}
						else
						{
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("已开启NPC的封禁限制计划")));
						}
						config.OpenAutoControlProgressLock = !config.OpenAutoControlProgressLock;
						config.SaveConfigFile();
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco npc help   来查看NPC封禁计划的帮助指令")));
					}
				}
				else if (args.Parameters[1].Equals("os", StringComparison.OrdinalIgnoreCase) || args.Parameters[1].Equals("offset", StringComparison.OrdinalIgnoreCase))
				{
					if (args.Parameters.Count == 3)
					{
						string failureReason;
						double num11 = HMSorHoursToHours(args.Parameters[2], out failureReason);
						if (failureReason != "")
						{
							args.Player.SendInfoMessage(failureReason);
							return;
						}
						string[] files = config.ProgressLockTimeForStartServerDate.Keys.ToArray();
						foreach (string key in files)
						{
							config.ProgressLockTimeForStartServerDate[key] += num11;
						}
						int[] array2 = config.CustomNPCIDLockTimeForStartServerDate.Keys.ToArray();
						foreach (int key2 in array2)
						{
							config.CustomNPCIDLockTimeForStartServerDate[key2] += num11;
						}
						config.SaveConfigFile();
						string text27 = ((num11 > 0.0) ? (I18n.GetString((FormattableStringAdapter)("推迟")) + (args.Player.IsLoggedIn ? HoursToM(num11, "28FFB8") : HoursToM(num11))) : ((num11 < 0.0) ? (I18n.GetString((FormattableStringAdapter)("提前")) + (args.Player.IsLoggedIn ? HoursToM(-1.0 * num11, "28FFB8") : HoursToM(-1.0 * num11))) : I18n.GetString((FormattableStringAdapter)("正常"))));
						if (!config.OpenAutoControlProgressLock)
						{
							args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告，未开启自动控制NPC进度计划，你的修改不会有任何效果")));
							args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"定位成功，NPC将{text27}解锁"));
						}
						else
						{
							SendMessageAllAndMe(args.Player, I18n.GetString((FormattableString)$"定位成功，NPC将{text27}解锁"), Color.LimeGreen);
						}
					}
					else if (args.Parameters.Count == 4)
					{
						string failureReason2;
						double num12 = HMSorHoursToHours(args.Parameters[3], out failureReason2);
						if (failureReason2 != "")
						{
							args.Player.SendInfoMessage(failureReason2);
							return;
						}
						Dictionary<int, string> dictionary9 = FindNPCNameAndIDByNetid(args.Parameters[2]);
						if (dictionary9.Count == 0)
						{
							args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("未找到该生物")));
							return;
						}
						if (dictionary9.Count == 1)
						{
							int key3 = dictionary9.First().Key;
							string value = dictionary9.First().Value;
							if (config.CustomNPCIDLockTimeForStartServerDate.ContainsKey(key3))
							{
								config.CustomNPCIDLockTimeForStartServerDate[key3] += num12;
								config.SaveConfigFile();
								string text28 = ((num12 > 0.0) ? (I18n.GetString((FormattableStringAdapter)("推迟")) + (args.Player.IsLoggedIn ? HoursToM(num12, "28FFB8") : HoursToM(num12))) : ((num12 < 0.0) ? (I18n.GetString((FormattableStringAdapter)("提前")) + (args.Player.IsLoggedIn ? HoursToM(-1.0 * num12, "28FFB8") : HoursToM(-1.0 * num12))) : I18n.GetString((FormattableStringAdapter)("正常"))));
								if (!config.OpenAutoControlProgressLock)
								{
									args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告，未开启自动控制NPC进度计划，你的修改不会有任何效果")));
									args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"定位成功，{value}将{text28}解锁"));
								}
								else
								{
									SendMessageAllAndMe(args.Player, I18n.GetString((FormattableString)$"定位成功，{value}将{text28}解锁"), Color.LimeGreen);
								}
								return;
							}
							switch (key3)
							{
							case 50:
								Function(args.Player, "史莱姆王", num12);
								break;
							case 4:
								Function(args.Player, "克苏鲁之眼", num12);
								break;
							case 13:
							case 14:
							case 15:
								Function(args.Player, "世界吞噬者", num12);
								break;
							case 266:
								Function(args.Player, "克苏鲁之脑", num12);
								break;
							case 222:
								Function(args.Player, "蜂后", num12);
								break;
							case 668:
								Function(args.Player, "巨鹿", num12);
								break;
							case 35:
							case 36:
								Function(args.Player, "骷髅王", num12);
								break;
							case 113:
							case 114:
							case 115:
							case 116:
								Function(args.Player, "血肉墙", num12);
								break;
							case 657:
								Function(args.Player, "史莱姆皇后", num12);
								break;
							case 125:
							case 126:
								Function(args.Player, "双子魔眼", num12);
								break;
							case 134:
							case 135:
							case 136:
							case 139:
								Function(args.Player, "毁灭者", num12);
								break;
							case 127:
							case 128:
							case 129:
							case 130:
							case 131:
								Function(args.Player, "机械骷髅王", num12);
								break;
							case 262:
							case 264:
								Function(args.Player, "世纪之花", num12);
								break;
							case 245:
							case 246:
							case 247:
							case 248:
								Function(args.Player, "石巨人", num12);
								break;
							case 370:
								Function(args.Player, "猪龙鱼公爵", num12);
								break;
							case 636:
								Function(args.Player, "光之女皇", num12);
								break;
							case 439:
								Function(args.Player, "拜月教教徒", num12);
								break;
							case 422:
							case 493:
							case 507:
							case 517:
								Function(args.Player, "四柱", num12);
								break;
							case 396:
							case 397:
							case 398:
							case 401:
								Function(args.Player, "月亮领主", num12);
								break;
							default:
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"修改失败，没有{value}的封禁计划"));
								break;
							}
							return;
						}
						int num13 = 0;
						string text29 = I18n.GetString((FormattableStringAdapter)("目标过多，你想查找的是？\n"));
						foreach (KeyValuePair<int, string> item15 in dictionary9)
						{
							num13++;
							if (num13 == 10)
							{
								text29 += $"[{item15.Value}:{item15.Key}], \n";
								num13 = 0;
							}
							else
							{
								text29 += $"[{item15.Value}:{item15.Key}], ";
							}
						}
						while (text29.EndsWith('\n') || text29.EndsWith(' ') || text29.EndsWith(','))
						{
							text29 = text29.TrimEnd('\n', ' ', ',');
						}
						args.Player.SendInfoMessage(text29);
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco npc help   来查看NPC封禁计划的帮助指令")));
					}
				}
				else if (args.Parameters[1].Equals("add", StringComparison.OrdinalIgnoreCase))
				{
					if (args.Parameters.Count != 4)
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("缺少封禁时长的参数")));
						return;
					}
					Dictionary<int, string> dictionary10 = FindNPCNameAndIDByNetid(args.Parameters[2]);
					if (dictionary10.Count > 1)
					{
						int num14 = 0;
						string text30 = I18n.GetString((FormattableStringAdapter)("目标过多，你想查找的是？\n"));
						foreach (KeyValuePair<int, string> item16 in dictionary10)
						{
							num14++;
							if (num14 == 10)
							{
								text30 += $"[{item16.Value}:{item16.Key}], \n";
								num14 = 0;
							}
							else
							{
								text30 += $"[{item16.Value}:{item16.Key}], ";
							}
						}
						while (text30.EndsWith('\n') || text30.EndsWith(' ') || text30.EndsWith(','))
						{
							text30 = text30.TrimEnd('\n', ' ', ',');
						}
						args.Player.SendInfoMessage(text30);
					}
					else if (dictionary10.Count == 1)
					{
						string failureReason3;
						double value2 = HMSorHoursToHours(args.Parameters[3], out failureReason3);
						if (failureReason3 != "")
						{
							args.Player.SendInfoMessage(failureReason3);
							return;
						}
						if (config.CustomNPCIDLockTimeForStartServerDate.TryGetValue(dictionary10.First().Key, out var _))
						{
							config.CustomNPCIDLockTimeForStartServerDate[dictionary10.First().Key] = value2;
							double totalHours3 = (config.StartServerDate.AddHours(value2) - DateTime.Now).TotalHours;
							if (totalHours3 > 0.0)
							{
								args.Player.SendSuccessMessage(I18n.GetString(FormattableStringFactory.Create("NPC:{0} 已更新成功，将在从现在起{1}后解锁", dictionary10.First().Value, HoursToM(totalHours3, args.Player.IsLoggedIn ? "28FFB8" : ""))));
							}
							else
							{
								args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"NPC:{dictionary10.First().Value} 已更新成功，且目前已解锁"));
							}
						}
						else
						{
							config.CustomNPCIDLockTimeForStartServerDate.Add(dictionary10.First().Key, value2);
							double totalHours4 = (config.StartServerDate.AddHours(value2) - DateTime.Now).TotalHours;
							if (totalHours4 > 0.0)
							{
								args.Player.SendSuccessMessage(I18n.GetString(FormattableStringFactory.Create("NPC:{0} 添加成功，将在从现在起{1}后解锁", dictionary10.First().Value, HoursToM(totalHours4, args.Player.IsLoggedIn ? "28FFB8" : ""))));
							}
							else
							{
								args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"NPC:{dictionary10.First().Value} 添加成功，且目前已解锁"));
							}
						}
						config.SaveConfigFile();
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("未找到该生物")));
					}
				}
				else if (args.Parameters[1].Equals("del", StringComparison.OrdinalIgnoreCase))
				{
					Dictionary<int, string> dictionary11 = FindNPCNameAndIDByNetid(args.Parameters[2]);
					if (dictionary11.Count == 1)
					{
						if (config.CustomNPCIDLockTimeForStartServerDate.Remove(dictionary11.First().Key))
						{
							config.SaveConfigFile();
							args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"NPC:{dictionary11.First().Value} 已删除成功"));
						}
						else
						{
							args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"NPC:{dictionary11.First().Value} 未在计划中找到，删除失败"));
						}
					}
					else if (dictionary11.Count > 1)
					{
						int num15 = 0;
						string text31 = I18n.GetString((FormattableStringAdapter)("目标过多，你想查找的是？\n"));
						foreach (KeyValuePair<int, string> item17 in dictionary11)
						{
							num15++;
							if (num15 == 10)
							{
								text31 += $"[{item17.Value}:{item17.Key}], \n";
								num15 = 0;
							}
							else
							{
								text31 += $"[{item17.Value}:{item17.Key}], ";
							}
						}
						while (text31.EndsWith('\n') || text31.EndsWith(' ') || text31.EndsWith(','))
						{
							text31 = text31.TrimEnd('\n', ' ', ',');
						}
						args.Player.SendInfoMessage(text31);
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("未找到该生物")));
					}
				}
				else
				{
					args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco npc help   来查看NPC封禁计划的帮助指令")));
				}
			}
			else if (args.Parameters[0].Equals("com", StringComparison.OrdinalIgnoreCase))
			{
				if (!args.Player.HasPermission(p_com) && !args.Player.HasPermission(p_admin))
				{
					args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足！[{p_com}]或[{p_admin}]"));
				}
				else if (args.Parameters.Count == 2)
				{
					if (args.Parameters[1].Equals("help", StringComparison.OrdinalIgnoreCase))
					{
						args.Player.SendMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco com act   自动执行指令计划启用，再次使用关闭\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco com os <±num/±H:M:S>   将自动执行指令的时间推迟或提前num时或H时M分S秒，num可为小数\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco com hand <±num/±H:M:S>   手动执行指令计划启用，在num时或H时M分S秒后开始执行，若不填则立刻执行，小于0则关闭当前存在的手动计划，其优先级大于自动执行指令\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco com add <string>   在计划里添加一个要执行的指令\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco com del <string>   在计划里删除一个要执行的指令\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco com bc   执行指令时向游戏内发送广播，再次使用关闭\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco com stop   关闭手动执行指令计划")), TextColor());
					}
					else if (args.Parameters[1].Equals("act", StringComparison.OrdinalIgnoreCase))
					{
						if (config.CheckPerm)
						{
							if (!args.Player.HasPermission(p_admin))
							{
								foreach (string autoCommand2 in config.AutoCommandList)
								{
									if (CorrectCommand(autoCommand2).StartsWith("pco npc", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_npc))
									{
										args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_npc}]，不能调整含有NPC计划系列指令的计划"));
										return;
									}
									if (CorrectCommand(autoCommand2).StartsWith("pco reload", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_reload))
									{
										args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_reload}]，不能调整含有重启计划系列指令的计划"));
										return;
									}
									if (CorrectCommand(autoCommand2).StartsWith("pco reset", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_reset))
									{
										args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_reset}]，不能调整含有重置计划系列指令的计划"));
										return;
									}
								}
							}
							foreach (string autoCommand3 in config.AutoCommandList)
							{
								bool flag = true;
								foreach (string item18 in getAllComCannotRun(args.Player))
								{
									if ((autoCommand3 + " ").StartsWith(item18 + " "))
									{
										flag = false;
										break;
									}
								}
								if (!flag)
								{
									args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"你的权限不足以涵盖该指令：/{autoCommand3}，请不要试图越权"));
									return;
								}
							}
						}
						if (config.OpenAutoCommand)
						{
							SendMessageAllAndMe(args.Player, I18n.GetString((FormattableStringAdapter)("已取消自动执行指令的计划")), Color.LimeGreen);
						}
						else
						{
							if (config.HowLongTimeOfAutoCommand < 0.0)
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("自动执行指令倒计时必须大于等于0，请使用指令 /pco com os 调整")));
								return;
							}
							if (config.LasetAutoCommandDate.AddHours(config.HowLongTimeOfAutoCommand) <= DateTime.Now.AddMinutes(1.0))
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("自动执行指令倒计时过短，可能即将开始自动执行指令")));
							}
							if (!args.Player.IsLoggedIn)
							{
								args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"自动执行指令计划已启用，将在从现在起{HoursToM((config.LasetAutoCommandDate.AddHours(config.HowLongTimeOfAutoCommand) - DateTime.Now).TotalHours)}后自动执行指令"));
							}
							TSPlayer.All.SendSuccessMessage(I18n.GetString(FormattableStringFactory.Create("自动执行指令计划已启用，将在从现在起{0}后自动执行指令", HoursToM((config.LasetAutoCommandDate.AddHours(config.HowLongTimeOfAutoCommand) - DateTime.Now).TotalHours, "00A8FF"))));
						}
						config.OpenAutoCommand = !config.OpenAutoCommand;
						config.SaveConfigFile();
					}
					else if (args.Parameters[1].Equals("hand", StringComparison.OrdinalIgnoreCase))
					{
						if (config.CheckPerm)
						{
							if (!args.Player.HasPermission(p_admin))
							{
								foreach (string autoCommand4 in config.AutoCommandList)
								{
									if (CorrectCommand(autoCommand4).StartsWith("pco npc", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_npc))
									{
										args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_npc}]，不能发起含有NPC计划系列指令的计划"));
										return;
									}
									if (CorrectCommand(autoCommand4).StartsWith("pco reload", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_reload))
									{
										args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_reload}]，不能发起含有重启计划系列指令的计划"));
										return;
									}
									if (CorrectCommand(autoCommand4).StartsWith("pco reset", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_reset))
									{
										args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_reset}]，不能发起含有重置计划系列指令的计划"));
										return;
									}
								}
							}
							foreach (string autoCommand5 in config.AutoCommandList)
							{
								bool flag2 = true;
								foreach (string item19 in getAllComCannotRun(args.Player))
								{
									if ((autoCommand5 + " ").StartsWith(item19 + " "))
									{
										flag2 = false;
										break;
									}
								}
								if (!flag2)
								{
									args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"你的权限不足以涵盖该指令：/{autoCommand5}，请不要试图越权"));
									return;
								}
							}
						}
						ActiveCommands();
						if (!args.Player.IsLoggedIn && args.Player.Name != "Server")
						{
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("服务器自动执行指令成功")));
						}
					}
					else if (args.Parameters[1].Equals("bc", StringComparison.OrdinalIgnoreCase))
					{
						if (config.AutoCommandOfBroadcast)
						{
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("执行指令时的通知广播已关闭")));
						}
						else
						{
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("执行指令时的通知广播已开启")));
						}
						config.AutoCommandOfBroadcast = !config.AutoCommandOfBroadcast;
						config.SaveConfigFile();
					}
					else if (args.Parameters[1].Equals("stop", StringComparison.OrdinalIgnoreCase))
					{
						if (!countdownCom.enable)
						{
							Thread thread = thread_com;
							if (thread == null || !thread.IsAlive)
							{
								args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("手动执行指令计划未开启，无需关闭")));
								return;
							}
						}
						countdownCom.enable = false;
						countdownCom.time = 0;
						args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("手动执行指令计划已关闭")));
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco com help   来查看指令计划的帮助指令")));
					}
				}
				else if (args.Parameters[1].Equals("os", StringComparison.OrdinalIgnoreCase) || args.Parameters[1].Equals("offset", StringComparison.OrdinalIgnoreCase))
				{
					if (config.CheckPerm)
					{
						if (!args.Player.HasPermission(p_admin))
						{
							foreach (string autoCommand6 in config.AutoCommandList)
							{
								if (CorrectCommand(autoCommand6).StartsWith("pco npc", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_npc))
								{
									args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_npc}]，不能调整含有NPC计划系列指令的计划"));
									return;
								}
								if (CorrectCommand(autoCommand6).StartsWith("pco reload", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_reload))
								{
									args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_reload}]，不能调整含有重启计划系列指令的计划"));
									return;
								}
								if (CorrectCommand(autoCommand6).StartsWith("pco reset", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_reset))
								{
									args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_reset}]，不能调整含有重置计划系列指令的计划"));
									return;
								}
							}
						}
						foreach (string autoCommand7 in config.AutoCommandList)
						{
							bool flag3 = true;
							foreach (string item20 in getAllComCannotRun(args.Player))
							{
								if ((autoCommand7 + " ").StartsWith(item20 + " "))
								{
									flag3 = false;
									break;
								}
							}
							if (!flag3)
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"你的权限不足以涵盖该指令：/{autoCommand7}，请不要试图越权"));
								return;
							}
						}
					}
					string failureReason4;
					double num16 = HMSorHoursToHours(args.Parameters[2], out failureReason4);
					if (failureReason4 != "")
					{
						args.Player.SendInfoMessage(failureReason4);
						return;
					}
					config.HowLongTimeOfAutoCommand += num16;
					if (config.HowLongTimeOfAutoCommand < 0.0)
					{
						config.HowLongTimeOfAutoCommand = 0.0;
					}
					config.SaveConfigFile();
					string text32 = ((num16 > 0.0) ? (I18n.GetString((FormattableStringAdapter)("推迟")) + (args.Player.IsLoggedIn ? HoursToM(num16, "00A8FF") : HoursToM(num16))) : ((num16 < 0.0) ? (I18n.GetString((FormattableStringAdapter)("提前")) + (args.Player.IsLoggedIn ? HoursToM(-1.0 * num16, "00A8FF") : HoursToM(-1.0 * num16))) : I18n.GetString((FormattableStringAdapter)("时间不变"))));
					double totalHours5 = (config.LasetAutoCommandDate.AddHours(config.HowLongTimeOfAutoCommand) - DateTime.Now).TotalHours;
					if (!config.OpenAutoCommand)
					{
						args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告，未开启自动执行指令的计划，你的修改不会有任何效果")));
					}
					else
					{
						TSPlayer.All.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("自动执行指令计划已修改")));
					}
					if (!args.Player.IsLoggedIn)
					{
						args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"定位成功，下次自动执行指令将{text32}，") + ((totalHours5 > 0.0) ? I18n.GetString((FormattableString)$"即从现在起{HoursToM(totalHours5)}后") : I18n.GetString((FormattableStringAdapter)("你提前的太多了，指令将立刻执行"))));
					}
					else
					{
						args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"定位成功，下次自动执行指令将{text32}，") + ((totalHours5 > 0.0) ? I18n.GetString(FormattableStringFactory.Create("即从现在起{0}后", HoursToM(totalHours5, "00A8FF"))) : I18n.GetString((FormattableStringAdapter)("你提前的太多了，指令将立刻执行"))));
					}
				}
				else if (args.Parameters[1].Equals("hand", StringComparison.OrdinalIgnoreCase))
				{
					if (config.CheckPerm)
					{
						if (!args.Player.HasPermission(p_admin))
						{
							foreach (string autoCommand8 in config.AutoCommandList)
							{
								if (CorrectCommand(autoCommand8).StartsWith("pco npc", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_npc))
								{
									args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_npc}]，不能发起含有NPC计划系列指令的计划"));
									return;
								}
								if (CorrectCommand(autoCommand8).StartsWith("pco reload", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_reload))
								{
									args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_reload}]，不能发起含有重启计划系列指令的计划"));
									return;
								}
								if (CorrectCommand(autoCommand8).StartsWith("pco reset", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_reset))
								{
									args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_reset}]，不能发起含有重置计划系列指令的计划"));
									return;
								}
							}
						}
						foreach (string autoCommand9 in config.AutoCommandList)
						{
							bool flag4 = true;
							foreach (string item21 in getAllComCannotRun(args.Player))
							{
								if ((autoCommand9 + " ").StartsWith(item21 + " "))
								{
									flag4 = false;
									break;
								}
							}
							if (!flag4)
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"你的权限不足以涵盖该指令：/{autoCommand9}，请不要试图越权"));
								return;
							}
						}
					}
					string failureReason5;
					double num17 = HMSorHoursToHours(args.Parameters[2], out failureReason5);
					if (failureReason5 != "")
					{
						args.Player.SendInfoMessage(failureReason5);
						return;
					}
					int num18 = (int)(num17 * 3600.0);
					if (num18 >= 0)
					{
						if (countdownRestart.enable && countdownRestart.time < num18)
						{
							args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告：当前存在手动重启计划，且时间小于你输入的数值，你的手动执行指令计划将不会生效！")));
						}
						if (!countdownRestart.enable && config.AutoRestartServer && config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer) < DateTime.Now.AddHours(num17))
						{
							args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告：当前存在自动重启计划，且时间小于你输入的数值，你的手动执行指令计划将不会生效！")));
						}
						if (countdownReset.enable && countdownReset.time < num18)
						{
							args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告：当前存在手动重置计划，且时间小于你输入的数值，你的手动执行指令计划将不会生效！")));
						}
						if (!countdownReset.enable && config.OpenAutoReset && config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer) < DateTime.Now.AddHours(num17))
						{
							args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告：当前存在自动重置计划，且时间小于你输入的数值，你的手动执行指令计划将不会生效！")));
						}
						if (countdownCom.enable && thread_com != null && thread_com.IsAlive)
						{
							countdownCom.time = num18;
							TSPlayer.All.SendMessage(I18n.GetString(FormattableStringFactory.Create("手动执行指令计划已重新开始，服务器将在{0}后执行指令", HoursToM(num17, "00A8FF"))), Color.Yellow);
							if (!args.Player.IsLoggedIn)
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"手动执行指令计划已重新开始，服务器将在{HoursToM(num17)}后执行指令"));
							}
						}
						else if (thread_com == null || !thread_com.IsAlive)
						{
							TSPlayer.All.SendMessage(I18n.GetString(FormattableStringFactory.Create("手动执行指令计划开启，服务器将在{0}后执行指令", HoursToM(num17, "00A8FF"))), Color.Yellow);
							if (!args.Player.IsLoggedIn)
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"手动执行指令计划开启，服务器将在{HoursToM(num17)}后执行指令"));
							}
							countdownCom.enable = true;
							countdownCom.time = num18;
							thread_com = new Thread(GuardThread("com", thread_comFun))
							{
								IsBackground = true
							};
							thread_com.Start();
						}
						else
						{
							args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("计划时机不恰当，请1秒后重试")));
						}
					}
					else if (countdownCom.enable)
					{
						countdownCom.enable = false;
						countdownCom.time = 0;
						SendMessageAllAndMe(args.Player, I18n.GetString((FormattableStringAdapter)("手动执行指令计划已关闭")), Color.LimeGreen);
					}
					else
					{
						args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("未开启手动执行指令计划")));
					}
				}
				else if (args.Parameters[1].Equals("add", StringComparison.OrdinalIgnoreCase))
				{
					string text33 = "";
					for (int j = 2; j < args.Parameters.Count; j++)
					{
						text33 = text33 + args.Parameters[j] + " ";
					}
					text33 = CorrectCommand(text33);
					if (config.CheckPerm)
					{
						bool flag5 = true;
						foreach (string item22 in getAllComCannotRun(args.Player))
						{
							if ((text33 + " ").StartsWith(item22 + " "))
							{
								flag5 = false;
								break;
							}
						}
						if (!flag5)
						{
							args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"你的权限不足以涵盖该指令：/{text33}，请不要试图越权"));
							return;
						}
						if (!args.Player.HasPermission(p_admin))
						{
							if (text33.StartsWith("pco npc", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_npc))
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_npc}]，不能添加含有NPC计划系列指令的计划"));
								return;
							}
							if (text33.StartsWith("pco reload", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_reload))
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_reload}]，不能添加含有重启计划系列指令的计划"));
								return;
							}
							if (text33.StartsWith("pco reset", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_reset))
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_reset}]，不能添加含有重置计划系列指令的计划"));
								return;
							}
						}
					}
					if (text33.StartsWith("pco com", StringComparison.OrdinalIgnoreCase))
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("禁止套娃")));
					}
					else if (string.IsNullOrWhiteSpace(text33))
					{
						args.Player.SendErrorMessage(I18n.GetString((FormattableStringAdapter)("添加失败，不要添加空指令")));
					}
					else if (config.AutoCommandList.Add(text33))
					{
						args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"已将指令 /{text33} 添加成功！"));
						config.SaveConfigFile();
					}
					else
					{
						args.Player.SendErrorMessage(I18n.GetString((FormattableStringAdapter)("添加失败，请检查是否已添加过")));
					}
				}
				else if (args.Parameters[1].Equals("del", StringComparison.OrdinalIgnoreCase))
				{
					string mess = "";
					for (int k = 2; k < args.Parameters.Count; k++)
					{
						mess = mess + args.Parameters[k] + " ";
					}
					mess = CorrectCommand(mess);
					if (config.CheckPerm)
					{
						bool flag6 = true;
						foreach (string item23 in getAllComCannotRun(args.Player))
						{
							if ((mess + " ").StartsWith(item23 + " "))
							{
								flag6 = false;
								break;
							}
						}
						if (!flag6)
						{
							args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"你的权限不足以涵盖该指令：/{mess}，请不要试图越权"));
							return;
						}
						if (!args.Player.HasPermission(p_admin))
						{
							if (mess.StartsWith("pco npc", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_npc))
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_npc}]，不能删除含有NPC计划系列指令的计划"));
								return;
							}
							if (mess.StartsWith("pco reload", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_reload))
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_reload}]，不能删除含有重启计划系列指令的计划"));
								return;
							}
							if (mess.StartsWith("pco reset", StringComparison.OrdinalIgnoreCase) && !args.Player.HasPermission(p_reset))
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足[{p_reset}]，不能删除含有重置计划系列指令的计划"));
								return;
							}
						}
					}
					if (config.AutoCommandList.Remove(mess))
					{
						config.SaveConfigFile();
						args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"已将指令 /{mess} 删除成功！"));
						return;
					}
					List<string> list = new List<string>();
					LinqExt.ForEach<string>((IEnumerable<string>)config.AutoCommandList, (Action<string>)delegate(string x)
					{
						if (CorrectCommand(x).Equals(mess, StringComparison.OrdinalIgnoreCase))
						{
							list.Add(x);
						}
					});
					bool flag7 = false;
					if (list.Count > 0)
					{
						list.ForEach(delegate(string x)
						{
							if (config.AutoCommandList.Remove(x))
							{
								flag7 = true;
								args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"已将等价指令 /{x} 删除成功！"));
							}
						});
						config.SaveConfigFile();
						if (!flag7)
						{
							args.Player.SendErrorMessage(I18n.GetString((FormattableStringAdapter)("删除失败，请检查是否存在该指令")));
						}
					}
					else
					{
						args.Player.SendErrorMessage(I18n.GetString((FormattableStringAdapter)("删除失败，请检查是否存在该指令")));
					}
				}
				else
				{
					args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco com help   来查看指令计划的帮助指令")));
				}
			}
			else if (args.Parameters[0].Equals("reload", StringComparison.OrdinalIgnoreCase))
			{
				if (!args.Player.HasPermission(p_reload) && !args.Player.HasPermission(p_admin))
				{
					args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足！[{p_reload}]或[{p_admin}]"));
				}
				else if (args.Parameters.Count == 2)
				{
					if (args.Parameters[1].Equals("help", StringComparison.OrdinalIgnoreCase))
					{
						args.Player.SendMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco reload act   自动重启服务器计划启用，再次使用关闭\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reload os <±num/±H:M:S>   将自动重启服务器的时间推迟或提前num时或H时M分S秒，num可为小数\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reload hand <±num/±H:M:S>   手动重启服务器计划启用，在num时或H时M分S秒后开始重启，若不填则立刻重启，小于0则关闭当前存在的手动计划，其优先级大于自动重启\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reload stop   关闭手动重启服务器计划")), TextColor());
					}
					else if (args.Parameters[1].Equals("act", StringComparison.OrdinalIgnoreCase))
					{
						if (config.AutoRestartServer)
						{
							config.AutoRestartServer = !config.AutoRestartServer;
							config.SaveConfigFile();
							SendMessageAllAndMe(args.Player, I18n.GetString((FormattableStringAdapter)("自动重启计划已关闭")), Color.LimeGreen);
							return;
						}
						double totalHours6 = (DateTime.Now.AddMinutes(AvoidTime) - config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer)).TotalHours;
						if (totalHours6 >= 0.0)
						{
							args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"自动重启服务器倒计时过短，需Time大于 {totalHours6:0.00} 来避免立刻重启(即上次重启时间{AvoidTime}后才可自动执行)，避免产生错误，修改失败"));
							return;
						}
						if (!args.Player.IsLoggedIn)
						{
							args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"自动重启计划已启用，将在从现在起{HoursToM((config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer) - DateTime.Now).TotalHours)}后自动重启"));
						}
						TSPlayer.All.SendMessage(I18n.GetString(FormattableStringFactory.Create("自动重启计划已启用，将在从现在起{0}后自动重启", HoursToM((config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer) - DateTime.Now).TotalHours, "FF9000"))), Color.LimeGreen);
						config.AutoRestartServer = !config.AutoRestartServer;
						config.SaveConfigFile();
					}
					else if (args.Parameters[1].Equals("hand", StringComparison.OrdinalIgnoreCase))
					{
						RestartGame();
					}
					else if (args.Parameters[1].Equals("stop", StringComparison.OrdinalIgnoreCase))
					{
						if (!countdownRestart.enable)
						{
							Thread thread = thread_reload;
							if (thread == null || !thread.IsAlive)
							{
								args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("手动重启计划未开启，无需关闭")));
								return;
							}
						}
						countdownRestart.enable = false;
						countdownRestart.time = 0;
						args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("手动重启计划已关闭")));
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco reload help   来查看指令计划的帮助指令")));
					}
				}
				else if (args.Parameters[1].Equals("os", StringComparison.OrdinalIgnoreCase) || args.Parameters[1].Equals("offset", StringComparison.OrdinalIgnoreCase))
				{
					if (!config.AutoRestartServer)
					{
						args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告，并未开启自动重启计划，你的修改不会有任何效果")));
					}
					string failureReason6;
					double num19 = HMSorHoursToHours(args.Parameters[2], out failureReason6);
					if (failureReason6 != "")
					{
						args.Player.SendInfoMessage(failureReason6);
						return;
					}
					if (config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer + num19) < DateTime.Now.AddMinutes(AvoidTime))
					{
						double totalHours7 = (DateTime.Now.AddMinutes(AvoidTime) - config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer)).TotalHours;
						args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"重启服务器倒计时过短，需Time大于 {totalHours7:0.00} 来避免立刻重启(最短重启时间{AvoidTime}分钟)，修改失败。若要立刻重启，请使用 /pco reload hand 指令"));
						return;
					}
					config.HowLongTimeOfRestartServer += num19;
					config.SaveConfigFile();
					if (args.Player.IsLoggedIn)
					{
						args.Player.SendSuccessMessage(I18n.GetString(FormattableStringFactory.Create("时间已修改为 {0:0.00} 即从现在起{1}后开始重启", config.HowLongTimeOfRestartServer, HoursToM((config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer) - DateTime.Now).TotalHours, "FF9000"))));
					}
					else
					{
						args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"时间已修改为 {config.HowLongTimeOfRestartServer:0.00} 即从现在起{HoursToM((config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer) - DateTime.Now).TotalHours)}后开始重启"));
					}
					if (config.AutoRestartServer)
					{
						TSPlayer.All.SendMessage(I18n.GetString((FormattableStringAdapter)("自动重启计划已修改")), Color.Yellow);
					}
				}
				else if (args.Parameters[1].Equals("hand", StringComparison.OrdinalIgnoreCase))
				{
					string failureReason7;
					double num20 = HMSorHoursToHours(args.Parameters[2], out failureReason7);
					if (failureReason7 != "")
					{
						args.Player.SendInfoMessage(failureReason7);
						return;
					}
					int num21 = (int)(num20 * 3600.0);
					if (num21 >= 0)
					{
						if (config.AutoRestartServer && config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer) < DateTime.Now.AddHours(num20))
						{
							args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告：手动重启计划倒计时时间太长，已超过自动重启计划时间，如果突然使用stop指令中断，自动重启可能立刻开始生效，不建议这么做")));
						}
						if (countdownReset.enable && countdownReset.time < num21)
						{
							args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告：当前存在手动重置计划，且时间小于你输入的数值，你的手动重启计划将不会生效！")));
						}
						if (!countdownReset.enable && config.OpenAutoReset && config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer) < DateTime.Now.AddHours(num20))
						{
							args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告：当前存在自动重置计划，且时间小于你输入的数值，你的手动重启计划将不会生效！")));
						}
						if (countdownRestart.enable && thread_reload != null && thread_reload.IsAlive)
						{
							countdownRestart.time = num21;
							TSPlayer.All.SendMessage(I18n.GetString(FormattableStringFactory.Create("手动重启计划已重新开始，服务器将在{0}后重启", HoursToM(num20, "FF9000"))), Color.Yellow);
							if (!args.Player.IsLoggedIn)
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"手动重启计划已重新开始，服务器将在{HoursToM(num20)}后重启"));
							}
						}
						else if (thread_reload == null || !thread_reload.IsAlive)
						{
							TSPlayer.All.SendMessage(I18n.GetString(FormattableStringFactory.Create("手动重启计划开启，服务器将在{0}后重启", HoursToM(num20, "FF9000"))), Color.Yellow);
							if (!args.Player.IsLoggedIn)
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"手动重启计划开启，服务器将在{HoursToM(num20)}后重启"));
							}
							countdownRestart.enable = true;
							countdownRestart.time = num21;
							thread_reload = new Thread(GuardThread("reload", thread_reloadFun))
							{
								IsBackground = true
							};
							thread_reload.Start();
						}
						else
						{
							args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("计划时机不恰当，请1秒后重试")));
						}
					}
					else if (countdownRestart.enable)
					{
						countdownRestart.enable = false;
						countdownRestart.time = 0;
						SendMessageAllAndMe(args.Player, I18n.GetString((FormattableStringAdapter)("手动重启计划已关闭")), Color.LimeGreen);
					}
					else
					{
						SendMessageAllAndMe(args.Player, I18n.GetString((FormattableStringAdapter)("未开启手动重启计划")), Color.LimeGreen);
					}
				}
				else
				{
					args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco reload help   来查看指令计划的帮助指令")));
				}
			}
			else if (args.Parameters[0].Equals("reset", StringComparison.OrdinalIgnoreCase))
			{
				if (!args.Player.HasPermission(p_reset) && !args.Player.HasPermission(p_admin))
				{
					args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"权限不足！[{p_reset}]或[{p_admin}]"));
				}
				else if (args.Parameters.Count == 2)
				{
					if (args.Parameters[1].Equals("help", StringComparison.OrdinalIgnoreCase))
					{
						args.Player.SendMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco reset act   自动重置服务器计划启用，再次使用关闭\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reset os <±num/±H:M:S>   将自动重置世界的时间推迟或提前num时或H时M分S秒，num可为小数\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reset hand <±num/±H:M:S>   手动重置世界计划启用，在num时或H时M分S秒后开始重置，若不填则立刻重置，小于0则关闭当前存在的手动计划，其优先级大于自动重置\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reset name <string>   来设置自动重置地图的地图名字\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reset size <小1/中2/大3(只填数字)>   来设置下次重置时地图的大小\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reset mode <普通0/专家1/大师2/旅途3(只填数字)>   来设置下次重置地图时的模式\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reset seed <string>   来设置下次重置地图时的地图种子，不填时设为随机\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reset resetplayers   来设置下次重置地图时清理玩家数据，再次使用取消\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reset delworld   来设置下次重置地图时删除当前地图，再次使用取消\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reset addname <string>   来添加你提供的用来重置的地图的名称\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reset delname <string>   来删除你提供的用来重置的地图的名称\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reset listname   来列出你提供的所有地图名称\n")) + I18n.GetString((FormattableStringAdapter)("输入 /pco reset stop    关闭手动重置世界计划")), TextColor());
					}
					else if (args.Parameters[1].Equals("act", StringComparison.OrdinalIgnoreCase))
					{
						if (config.OpenAutoReset)
						{
							SendMessageAllAndMe(args.Player, I18n.GetString((FormattableStringAdapter)("自动重置计划已关闭")), Color.LimeGreen);
							config.OpenAutoReset = !config.OpenAutoReset;
							config.SaveConfigFile();
							return;
						}
						double totalHours8 = (DateTime.Now.AddMinutes(AvoidTime) - config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer)).TotalHours;
						if (totalHours8 >= 0.0)
						{
							args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"自动重置世界倒计时过短，需大于 {totalHours8:0.00} 来避免立刻重置(即上次重置时间{AvoidTime}后才可自动执行)，避免产生错误，修改失败"));
							return;
						}
						if (!args.Player.IsLoggedIn)
						{
							args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"自动重置计划已启用，将在从现在起{HoursToM((config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer) - DateTime.Now).TotalHours)}后自动重置"));
						}
						TSPlayer.All.SendSuccessMessage(I18n.GetString(FormattableStringFactory.Create("自动重置计划已启用，将在从现在起{0}后自动重置", HoursToM((config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer) - DateTime.Now).TotalHours, "EA00FF"))));
						config.OpenAutoReset = !config.OpenAutoReset;
						config.SaveConfigFile();
					}
					else if (args.Parameters[1].Equals("hand", StringComparison.OrdinalIgnoreCase))
					{
						ResetGame();
					}
					else if (args.Parameters[1].Equals("seed", StringComparison.OrdinalIgnoreCase))
					{
						config.WorldSeedForAfterReset = "";
						config.SaveConfigFile();
						args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("已将地图种子设为随机")));
					}
					else if (args.Parameters[1].Equals("listname", StringComparison.OrdinalIgnoreCase) || args.Parameters[1].Equals("list", StringComparison.OrdinalIgnoreCase))
					{
						string text34 = "";
						if (config.ExpectedUsageWorldFileNameForAotuReset.Count == 0)
						{
							text34 += I18n.GetString((FormattableString)$"你没有提供任何名字，服务器将按<自动重置后的地图名称>: {config.AddNumberFile(CorrectFileName(config.WorldNameForAfterReset))} 生成地图");
						}
						else
						{
							int num22 = 1;
							foreach (string item24 in config.ExpectedUsageWorldFileNameForAotuReset)
							{
								if (ExistWorldNamePlus(item24, out string worldname2))
								{
									text34 += I18n.GetString((FormattableString)$"{worldname2} 地图存在，第 {num22} 次重置地图将自动调用\n");
								}
								else
								{
									string text35 = config.AddNumberFile(CorrectFileName(item24));
									text34 += I18n.GetString((FormattableString)$"{text35} 地图不存在，第 {num22} 次重置地图将自动生成一个\n");
								}
								num22++;
							}
						}
						text34 = text34.Trim('\n');
						args.Player.SendInfoMessage(text34);
					}
					else if (args.Parameters[1].Equals("resetplayers", StringComparison.OrdinalIgnoreCase))
					{
						if (config.ResetTSCharacter)
						{
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("下次重置地图不会自动重置玩家数据")));
						}
						else
						{
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("下次重置地图会自动重置玩家数据")));
						}
						config.ResetTSCharacter = !config.ResetTSCharacter;
						config.SaveConfigFile();
					}
					else if (args.Parameters[1].Equals("delworld", StringComparison.OrdinalIgnoreCase))
					{
						if (config.DeleteWorldForReset)
						{
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("下次重置地图不会自动删掉当前地图")));
						}
						else
						{
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("下次重置地图会自动删掉当前地图")));
						}
						config.DeleteWorldForReset = !config.DeleteWorldForReset;
						config.SaveConfigFile();
					}
					else if (args.Parameters[1].Equals("stop", StringComparison.OrdinalIgnoreCase))
					{
						if (!countdownReset.enable)
						{
							Thread thread = thread_reset;
							if (thread == null || !thread.IsAlive)
							{
								args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("手动重置计划未开启，无需关闭")));
								return;
							}
						}
						countdownReset.enable = false;
						countdownReset.time = 0;
						args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("手动重置计划已关闭")));
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco reset help   来查看重置计划的帮助指令")));
					}
				}
				else if (args.Parameters[1].Equals("os", StringComparison.OrdinalIgnoreCase) || args.Parameters[1].Equals("offset", StringComparison.OrdinalIgnoreCase))
				{
					if (!config.OpenAutoReset)
					{
						args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告，并未开启自动重置计划，你的修改不会有任何效果")));
					}
					string failureReason8;
					double num23 = HMSorHoursToHours(args.Parameters[2], out failureReason8);
					if (failureReason8 != "")
					{
						args.Player.SendInfoMessage(failureReason8);
						return;
					}
					if (config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer + num23) < DateTime.Now.AddMinutes(AvoidTime))
					{
						double totalHours9 = (DateTime.Now.AddMinutes(AvoidTime) - config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer)).TotalHours;
						args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"重置世界倒计时过短，需Time大于 {totalHours9:0.00} 来避免立刻重置(最短重置时间5分钟)，修改失败。若要立刻重置，请使用 /pco reset hand 指令"));
						return;
					}
					config.HowLongTimeOfAotuResetServer += num23;
					config.SaveConfigFile();
					if (args.Player.IsLoggedIn)
					{
						args.Player.SendSuccessMessage(I18n.GetString(FormattableStringFactory.Create("时间已修改为 {0:0.00} 即从现在起{1}后开始重置", config.HowLongTimeOfAotuResetServer, HoursToM((config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer) - DateTime.Now).TotalHours, "EA00FF"))));
					}
					else
					{
						args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"时间已修改为 {config.HowLongTimeOfAotuResetServer:0.00} 即从现在起{HoursToM((config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer) - DateTime.Now).TotalHours)}后开始重置"));
					}
					if (config.OpenAutoReset)
					{
						TSPlayer.All.SendMessage(I18n.GetString((FormattableStringAdapter)("自动重置计划已修改")), Color.Yellow);
					}
				}
				else if (args.Parameters[1].Equals("hand", StringComparison.OrdinalIgnoreCase))
				{
					string failureReason9;
					double num24 = HMSorHoursToHours(args.Parameters[2], out failureReason9);
					if (failureReason9 != "")
					{
						args.Player.SendInfoMessage(failureReason9);
						return;
					}
					int num25 = (int)(num24 * 3600.0);
					if (num25 >= 0)
					{
						if (config.OpenAutoReset && config.StartServerDate.AddHours(config.HowLongTimeOfAotuResetServer) < DateTime.Now.AddHours(num24))
						{
							args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告：手动重置计划倒计时时间太长，已超过自动重置计划时间，如果突然使用stop指令中断，自动重置可能立刻开始生效，不建议这么做")));
						}
						if (countdownRestart.enable && countdownRestart.time < num25)
						{
							args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告：当前存在手动重启计划，且时间小于你输入的数值，你的手动重置计划将不会生效！")));
						}
						if (!countdownRestart.enable && config.AutoRestartServer && config.LasetServerRestartDate.AddHours(config.HowLongTimeOfRestartServer) < DateTime.Now.AddHours(num24))
						{
							args.Player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告：当前存在自动重启计划，且时间小于你输入的数值，你的手动重置计划将不会生效！")));
						}
						if (countdownReset.enable && thread_reset != null && thread_reset.IsAlive)
						{
							countdownReset.time = num25;
							TSPlayer.All.SendMessage(I18n.GetString(FormattableStringFactory.Create("手动重置计划已重新开始，服务器将在{0}后重置", HoursToM(num24, "EA00FF"))), Color.Yellow);
							if (!args.Player.IsLoggedIn)
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"手动重置计划已重新开始，服务器将在{HoursToM(num24)}后重置"));
							}
						}
						else if (thread_reset == null || !thread_reset.IsAlive)
						{
							TSPlayer.All.SendMessage(I18n.GetString(FormattableStringFactory.Create("手动重置计划开启，服务器将在{0}后重置", HoursToM(num24, "EA00FF"))), Color.Yellow);
							if (!args.Player.IsLoggedIn)
							{
								args.Player.SendInfoMessage(I18n.GetString((FormattableString)$"手动重置计划开启，服务器将在{HoursToM(num24)}后重置"));
							}
							countdownReset.enable = true;
							countdownReset.time = num25;
							thread_reset = new Thread(GuardThread("reset", thread_resetFun))
							{
								IsBackground = true
							};
							thread_reset.Start();
						}
						else
						{
							args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("计划时机不恰当，请1秒后重试")));
						}
					}
					else if (countdownReset.enable)
					{
						countdownReset.enable = false;
						countdownReset.time = 0;
						SendMessageAllAndMe(args.Player, I18n.GetString((FormattableStringAdapter)("手动重置计划已关闭")), Color.LimeGreen);
					}
					else
					{
						SendMessageAllAndMe(args.Player, I18n.GetString((FormattableStringAdapter)("未开启手动重置计划")), Color.LimeGreen);
					}
				}
				else if (args.Parameters[1].Equals("name", StringComparison.OrdinalIgnoreCase))
				{
					string text36 = CorrectFileName(args.Parameters[2]);
					if (args.Parameters[2] != text36)
					{
						args.Player.SendErrorMessage(I18n.GetString((FormattableString)$"你输入的地图名称带有非法字符，已将非法字符过滤，改为：{text36}"));
					}
					config.WorldNameForAfterReset = text36;
					config.SaveConfigFile();
					args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"修改成功，自动重置后的地图名称修改为：{text36}"));
				}
				else if (args.Parameters[1].Equals("size", StringComparison.OrdinalIgnoreCase))
				{
					if (int.TryParse(args.Parameters[2], out var result) && (result == 1 || result == 2 || result == 3))
					{
						switch (result)
						{
						case 1:
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("下次重置地图的大小成功修改为：小")));
							break;
						case 2:
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("下次重置地图的大小成功修改为：中")));
							break;
						default:
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("下次重置地图的大小成功修改为：大")));
							break;
						}
						config.MapSizeForAfterReset = result;
						config.SaveConfigFile();
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("请输入数字1,2或3")));
					}
				}
				else if (args.Parameters[1].Equals("mode", StringComparison.OrdinalIgnoreCase))
				{
					if (int.TryParse(args.Parameters[2], out var result2) && (result2 == 0 || result2 == 1 || result2 == 2 || result2 == 3))
					{
						switch (result2)
						{
						case 0:
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("下次重置地图的模式成功修改为：普通")));
							break;
						case 1:
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("下次重置地图的模式成功修改为：专家")));
							break;
						case 2:
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("下次重置地图的模式成功修改为：大师")));
							break;
						default:
							args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("下次重置地图的模式成功修改为：旅途")));
							break;
						}
						config.MapDifficultyForAfterReset = result2;
						config.SaveConfigFile();
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("请输入数字0,1,2或3")));
					}
				}
				else if (args.Parameters[1].Equals("seed", StringComparison.OrdinalIgnoreCase))
				{
					args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"下次重置地图的种子成功修改为：{args.Parameters[2]}"));
					config.WorldSeedForAfterReset = args.Parameters[2];
					config.SaveConfigFile();
				}
				else if (args.Parameters[1].Equals("addname", StringComparison.OrdinalIgnoreCase) || args.Parameters[1].Equals("add", StringComparison.OrdinalIgnoreCase))
				{
					string text37 = CorrectFileName(args.Parameters[2]);
					if (args.Parameters[2] != text37)
					{
						args.Player.SendErrorMessage(I18n.GetString((FormattableString)$"你输入的地图名称带有非法字符或不必要的后缀，已过滤为：{text37}"));
					}
					if (config.ExpectedUsageWorldFileNameForAotuReset.Add(text37))
					{
						if (ExistWorldNamePlus(text37, out string worldname3))
						{
							args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"{text37} 添加成功，该名称的地图存在：{worldname3}，重置时将直接读取"));
						}
						else
						{
							args.Player.SendSuccessMessage(I18n.GetString((FormattableString)$"{text37} 添加成功，该名称的地图不存在，重置时将生成一个"));
						}
						config.SaveConfigFile();
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("添加失败，该名称已存在")));
					}
				}
				else if (args.Parameters[1].Equals("delname", StringComparison.OrdinalIgnoreCase) || args.Parameters[1].Equals("del", StringComparison.OrdinalIgnoreCase))
				{
					string text38 = CorrectFileName(args.Parameters[2]);
					if (args.Parameters[2] != text38)
					{
						args.Player.SendErrorMessage(I18n.GetString((FormattableString)$"你输入的地图名称带有非法字符或不必要的后缀，已过滤为：{text38}"));
					}
					if (config.ExpectedUsageWorldFileNameForAotuReset.Remove(text38))
					{
						args.Player.SendSuccessMessage(I18n.GetString((FormattableStringAdapter)("删除成功")));
						config.SaveConfigFile();
					}
					else
					{
						args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("删除失败，该名称可能不存在")));
					}
				}
				else
				{
					args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco reset help 来获取该插件的帮助")));
				}
			}
			else
			{
				args.Player.SendInfoMessage(I18n.GetString((FormattableStringAdapter)("输入 /pco help 来获取该插件的帮助")));
			}
		}

		private static void DirectoryCopy(string sourceDirName, string destDirName, bool overwrite)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(sourceDirName);
			if (!directoryInfo.Exists)
			{
				throw new DirectoryNotFoundException(I18n.GetString((FormattableString)$"源目录不存在或找不到: {sourceDirName}"));
			}
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			FileInfo[] files = directoryInfo.GetFiles();
			Directory.CreateDirectory(destDirName);
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				string destFileName = Path.Combine(destDirName, fileInfo.Name);
				fileInfo.CopyTo(destFileName, overwrite);
			}
			DirectoryInfo[] array2 = directories;
			foreach (DirectoryInfo directoryInfo2 in array2)
			{
				string destDirName2 = Path.Combine(destDirName, directoryInfo2.Name);
				DirectoryCopy(directoryInfo2.FullName, destDirName2, overwrite);
			}
		}

		private void NPCAIUpdate(NpcAiUpdateEventArgs args)
		{
			if (config.OpenAutoControlProgressLock && args != null && args.Npc != null && args.Npc.active && Main.time % 2.0 == 0.0)
			{
				switch (args.Npc.netID)
				{
				case 50:
					Function(args.Npc, "史莱姆王");
					break;
				case 4:
					Function(args.Npc, "克苏鲁之眼");
					break;
				case 13:
					Function(args.Npc, "世界吞噬者");
					break;
				case 14:
				case 15:
					Function(args.Npc, "世界吞噬者", enableBC: false);
					break;
				case 266:
					Function(args.Npc, "克苏鲁之脑");
					break;
				case 267:
					Function(args.Npc, "克苏鲁之脑", enableBC: false);
					break;
				case 222:
					Function(args.Npc, "蜂后");
					break;
				case 668:
					Function(args.Npc, "巨鹿");
					break;
				case 35:
					Function(args.Npc, "骷髅王");
					break;
				case 36:
					Function(args.Npc, "骷髅王", enableBC: false);
					break;
				case 113:
					Function(args.Npc, "血肉墙");
					break;
				case 114:
				case 115:
				case 116:
					Function(args.Npc, "血肉墙", enableBC: false);
					break;
				case 657:
					Function(args.Npc, "史莱姆皇后");
					break;
				case 125:
				case 126:
					Function(args.Npc, "双子魔眼");
					break;
				case 134:
					Function(args.Npc, "毁灭者");
					break;
				case 135:
				case 136:
				case 139:
					Function(args.Npc, "毁灭者", enableBC: false);
					break;
				case 127:
					Function(args.Npc, "机械骷髅王");
					break;
				case 128:
				case 129:
				case 130:
				case 131:
					Function(args.Npc, "机械骷髅王", enableBC: false);
					break;
				case 262:
					Function(args.Npc, "世纪之花");
					break;
				case 264:
					Function(args.Npc, "世纪之花", enableBC: false);
					break;
				case 247:
				case 248:
					Function(args.Npc, "石巨人", enableBC: false);
					break;
				case 245:
				case 246:
					Function(args.Npc, "石巨人");
					break;
				case 370:
					Function(args.Npc, "猪龙鱼公爵");
					break;
				case 636:
					Function(args.Npc, "光之女皇");
					break;
				case 439:
					Function(args.Npc, "拜月教教徒");
					break;
				case 422:
				case 493:
				case 507:
				case 517:
					Function(args.Npc, "四柱");
					break;
				case 398:
					Function(args.Npc, "月亮领主");
					break;
				case 396:
				case 397:
				case 401:
					Function(args.Npc, "月亮领主", enableBC: false);
					break;
				}
				if ((int)Main.time % 5 == 0 && config.CustomNPCIDLockTimeForStartServerDate.TryGetValue(args.Npc.netID, out var value) && (config.StartServerDate.AddHours(value) - DateTime.Now).TotalHours >= 0.0)
				{
					args.Npc.active = false;
					args.Npc.type = 0;
					TSPlayer.All.SendData((PacketTypes)23, "", ((Entity)args.Npc).whoAmI, 0f, 0f, 0f, 0);
				}
			}
		}

		private void NPCStrike(NpcStrikeEventArgs args)
		{
			if (config.OpenAutoControlProgressLock && args != null && args.Npc != null && args.Npc.active)
			{
				switch (args.Npc.netID)
				{
				case 50:
					Function(args.Npc, "史莱姆王", enableBC: false);
					break;
				case 4:
					Function(args.Npc, "克苏鲁之眼", enableBC: false);
					break;
				case 13:
				case 14:
				case 15:
					Function(args.Npc, "世界吞噬者", enableBC: false);
					break;
				case 266:
				case 267:
					Function(args.Npc, "克苏鲁之脑", enableBC: false);
					break;
				case 222:
					Function(args.Npc, "蜂后", enableBC: false);
					break;
				case 668:
					Function(args.Npc, "巨鹿", enableBC: false);
					break;
				case 35:
				case 36:
					Function(args.Npc, "骷髅王", enableBC: false);
					break;
				case 113:
				case 114:
				case 115:
				case 116:
					Function(args.Npc, "血肉墙", enableBC: false);
					break;
				case 657:
					Function(args.Npc, "史莱姆皇后", enableBC: false);
					break;
				case 125:
				case 126:
					Function(args.Npc, "双子魔眼", enableBC: false);
					break;
				case 134:
				case 135:
				case 136:
				case 139:
					Function(args.Npc, "毁灭者", enableBC: false);
					break;
				case 127:
				case 128:
				case 129:
				case 130:
				case 131:
					Function(args.Npc, "机械骷髅王", enableBC: false);
					break;
				case 262:
				case 264:
					Function(args.Npc, "世纪之花", enableBC: false);
					break;
				case 245:
				case 246:
				case 247:
				case 248:
					Function(args.Npc, "石巨人", enableBC: false);
					break;
				case 370:
					Function(args.Npc, "猪龙鱼公爵", enableBC: false);
					break;
				case 636:
					Function(args.Npc, "光之女皇", enableBC: false);
					break;
				case 439:
					Function(args.Npc, "拜月教教徒", enableBC: false);
					break;
				case 422:
				case 493:
				case 507:
				case 517:
					Function(args.Npc, "四柱", enableBC: false);
					break;
				case 396:
				case 397:
				case 398:
				case 401:
					Function(args.Npc, "月亮领主", enableBC: false);
					break;
				}
			}
		}

		private void PostInit(EventArgs args)
		{
			config = Config.LoadConfigFile();
			if ((DateTime.Now - config.StartServerDate).TotalHours >= config.HowLongTimeOfAotuResetServer && config.OpenAutoReset)
			{
				((TSPlayer)TSPlayer.Server).SendErrorMessage(I18n.GetString((FormattableStringAdapter)("自动重置已过期，现已关闭自动重置并将开服日期设定为现在，详情看ProgressControl.json配置文件（ProgressControl插件）")));
				config.StartServerDate = DateTime.Now;
				config.OpenAutoReset = false;
				config.HowLongTimeOfAotuResetServer = 0.0;
				config.SaveConfigFile();
			}
			if ((DateTime.Now - config.LasetServerRestartDate).TotalHours >= config.HowLongTimeOfRestartServer && config.AutoRestartServer)
			{
				((TSPlayer)TSPlayer.Server).SendErrorMessage(I18n.GetString((FormattableStringAdapter)("自动重启已过期，现已将上次重启日期设定为现在，如果你不希望开启自动重启可以关闭，详情看ProgressControl.json配置文件（ProgressControl插件）")));
				config.LasetServerRestartDate = DateTime.Now;
				config.SaveConfigFile();
			}
			if ((DateTime.Now - config.LasetAutoCommandDate).TotalHours >= config.HowLongTimeOfAutoCommand && config.OpenAutoCommand)
			{
				((TSPlayer)TSPlayer.Server).SendErrorMessage(I18n.GetString((FormattableStringAdapter)("自动执行指令已过期，现已将上次执行指令的日期设定为现在，如果你不希望开启自动执行指令可以关闭，详情看ProgressControl.json配置文件（ProgressControl插件）")));
				config.LasetAutoCommandDate = DateTime.Now;
				config.SaveConfigFile();
			}
			thread_auto.IsBackground = true;
			thread_auto.Start();
			NpcAndKillCountTrigger.Clear();
			foreach (KeyValuePair<int, ArrayList> item in config.NpcKillCountForAutoReset)
			{
				NpcAndKillCountTrigger.TryAdd(item.Key, value: true);
			}
		}

		private void OnNPCKilled(NpcKilledEventArgs args)
		{
			if (!config.NpcKillCountForAutoReset.TryGetValue(args.npc.netID, out ArrayList value) || value.Count < 1 || value[0] == null)
			{
				return;
			}
			long num = (long)value[0];
			if (Main.BestiaryTracker.Kills.GetKillCount(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[args.npc.netID]) < num)
			{
				NpcAndKillCountTrigger[args.npc.netID] = false;
			}
			else if (!NpcAndKillCountTrigger[args.npc.netID] || Main.BestiaryTracker.Kills.GetKillCount(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[args.npc.netID]) == num)
			{
				for (int i = 1; i < value.Count; i++)
				{
					TSPlayer.All.SendInfoMessage(I18n.GetString((FormattableString)$"NPC:{args.npc.FullName} 已被击杀 {value[0]} 次，开始执行指令"));
					Commands.HandleCommand((TSPlayer)(object)TSPlayer.Server, "/" + value[i]);
				}
				NpcAndKillCountTrigger[args.npc.netID] = true;
			}
		}

		private static void ResetGame()
		{
			LinqExt.ForEach<string>((IEnumerable<string>)config.CommandForBeforeResetting, (Action<string>)delegate(string x)
			{
				Commands.HandleCommand((TSPlayer)(object)TSPlayer.Server, "/" + x.Trim('/', '.'));
			});
			if (!config.ResetTSCharacter)
			{
				LinqExt.ForEach<TSPlayer>((IEnumerable<TSPlayer>)TShock.Players, (Action<TSPlayer>)delegate(TSPlayer x)
				{
					if (x != null)
					{
						if (x.IsLoggedIn)
						{
							x.SaveServerCharacter();
						}
						x.Disconnect(I18n.GetString((FormattableStringAdapter)("服务器正在重置")));
					}
				});
			}
			else
			{
				LinqExt.ForEach<TSPlayer>((IEnumerable<TSPlayer>)TShock.Players, (Action<TSPlayer>)delegate(TSPlayer x)
				{
					if (x != null && x.IsLoggedIn)
					{
						x.Disconnect(I18n.GetString((FormattableStringAdapter)("服务器正在重置")));
					}
				});
				try
				{
					DbExt.Query(TShock.DB, "delete from tsCharacter", Array.Empty<object>());
				}
				catch
				{
				}
			}
			HashSet<string> deleteSQLiteForBeforeResetting = config.DeleteSQLiteForBeforeResetting;
			if (deleteSQLiteForBeforeResetting != null)
			{
				LinqExt.ForEach<string>((IEnumerable<string>)deleteSQLiteForBeforeResetting, (Action<string>)delegate(string x)
				{
					try
					{
						DbExt.Query(TShock.DB, "DROP TABLE " + x, Array.Empty<object>());
					}
					catch
					{
					}
				});
			}
			if (!config.DeleteWorldForReset)
			{
				TShock.Utils.SaveWorld();
			}
			if (config.DeleteWorldForReset && File.Exists(Main.worldPathName))
			{
				File.Delete(Main.worldPathName);
				if (File.Exists(Main.worldPathName + ".bak"))
				{
					File.Delete(Main.worldPathName + ".bak");
				}
				if (File.Exists(Main.worldPathName + ".bak2"))
				{
					File.Delete(Main.worldPathName + ".bak2");
				}
				if (File.Exists(Main.worldPathName + ".crash.bak"))
				{
					File.Delete(Main.worldPathName + ".crash.bak");
				}
				if (File.Exists(Main.worldPathName + ".crash.bak2"))
				{
					File.Delete(Main.worldPathName + ".crash.bak2");
				}
			}
			if (config.DeleteFileForBeforeResetting.Count > 0)
			{
				foreach (string item in config.DeleteFileForBeforeResetting.Where((string v) => !string.IsNullOrWhiteSpace(v)))
				{
					try
					{
						if (File.Exists(item))
						{
							File.Delete(item);
						}
						if (Directory.Exists(item))
						{
							Directory.Delete(item, recursive: true);
						}
						string[] array = item.Split('/');
						string path = item.Remove(item.Length - array[^1].Length);
						array[^1] = array[^1].Trim();
						if (!array[^1].StartsWith("*.") || !Directory.Exists(path))
						{
							continue;
						}
						FileSystemInfo[] fileSystemInfos = new DirectoryInfo(path).GetFileSystemInfos();
						foreach (FileSystemInfo fileSystemInfo in fileSystemInfos)
						{
							if (fileSystemInfo.Extension.Equals(array[^1].TrimStart('*'), StringComparison.OrdinalIgnoreCase) && File.Exists(fileSystemInfo.FullName))
							{
								File.Delete(fileSystemInfo.FullName);
								TShock.Log.ConsoleInfo(I18n.GetString((FormattableString)$"{fileSystemInfo.Name} 删除成功"));
							}
						}
					}
					catch (Exception ex)
					{
						TSPlayer.All.SendErrorMessage(I18n.GetString((FormattableString)$"重置前删除哪些文件错误：{ex}"));
						TShock.Log.Error(I18n.GetString((FormattableString)$"重置前删除哪些文件错误：{ex}"));
						Console.WriteLine(I18n.GetString((FormattableString)$"使用指令删除哪些文件发生错误：{ex}"));
					}
				}
			}
			TShock.Log.Info(I18n.GetString((FormattableStringAdapter)("服务器正在重置——来自插件：计划书ProgressControl")));
			config.StartServerDate = DateTime.Now;
			config.LasetServerRestartDate = DateTime.Now;
			config.LasetAutoCommandDate = DateTime.Now;
			ModFramework.ICollection<ITile> tile = Main.tile;
			string text = ((tile is TileProvider) ? "-heaptile" : ((!(tile is ConstileationProvider)) ? "" : "-constileation"));
			string value = text;
			string value2 = (string.IsNullOrEmpty(Netplay.ServerPassword) ? "" : ("-password " + Netplay.ServerPassword));
			if (config.ExpectedUsageWorldFileNameForAotuReset.Count > 0 && ExistWorldNamePlus(config.ExpectedUsageWorldFileNameForAotuReset.First(), out string worldname))
			{
				config.ExpectedUsageWorldFileNameForAotuReset.Remove(config.ExpectedUsageWorldFileNameForAotuReset.First());
				config.SaveConfigFile();
				Process.Start(Environment.ProcessPath, $"-lang 7 -world \"{config.path()}/{worldname}.wld\" -maxplayers {Main.maxNetPlayers} -port {Netplay.ListenPort} {value} {value2}");
			}
			else
			{
				if (config.ExpectedUsageWorldFileNameForAotuReset.Count > 0)
				{
					worldname = config.AddNumberFile(CorrectFileName(config.ExpectedUsageWorldFileNameForAotuReset.First()));
					config.ExpectedUsageWorldFileNameForAotuReset.Remove(config.ExpectedUsageWorldFileNameForAotuReset.First());
				}
				else
				{
					worldname = config.AddNumberFile(CorrectFileName(config.WorldNameForAfterReset));
				}
				Process.Start(Environment.ProcessPath, $"-lang 7 -autocreate {config.MapSizeForAfterReset} -seed {config.WorldSeedForAfterReset} -world {config.path()}/{worldname} -difficulty {config.MapDifficultyForAfterReset} -maxplayers {Main.maxNetPlayers} -port {Netplay.ListenPort} {value} {value2}");
			}
			Environment.Exit(0);
		}

		private static void RestartGame()
		{
			config.LasetServerRestartDate = DateTime.Now;
			config.SaveConfigFile();
			LinqExt.ForEach<string>((IEnumerable<string>)config.CommandForBeforeRestart, (Action<string>)delegate(string x)
			{
				Commands.HandleCommand((TSPlayer)(object)TSPlayer.Server, "/" + x.Trim('/', '.'));
			});
			LinqExt.ForEach<TSPlayer>((IEnumerable<TSPlayer>)TShock.Players, (Action<TSPlayer>)delegate(TSPlayer x)
			{
				if (x != null)
				{
					if (x.IsLoggedIn)
					{
						x.SaveServerCharacter();
					}
					x.Disconnect(I18n.GetString((FormattableStringAdapter)("服务器正在重启")));
				}
			});
			TShock.Utils.SaveWorld();
			TShock.Log.Info(I18n.GetString((FormattableStringAdapter)("服务器正在重启——来自插件：计划书ProgressControl")));
			try
			{
				PropertyInfo property = ((object)ServerApi.LogWriter).GetType().GetProperty("DefaultLogWriter", BindingFlags.Instance | BindingFlags.NonPublic);
				object obj = (object)((!(property != null)) ? ((ServerLogWriter)null) : ((ServerLogWriter)property.GetValue(ServerApi.LogWriter)));
				if (obj != null)
				{
					((ServerLogWriter)obj).Dispose();
				}
			}
			catch
			{
			}
			try
			{
				((Rest)TShock.RestApi).Dispose();
			}
			catch
			{
			}
			ModFramework.ICollection<ITile> tile = Main.tile;
			string text = ((tile is TileProvider) ? "-heaptile" : ((!(tile is ConstileationProvider)) ? "" : "-constileation"));
			string value = text;
			Process.Start(Environment.ProcessPath, $"-lang 7 -world \"{Main.worldPathName}\" -maxplayers {Main.maxNetPlayers} -port {Netplay.ListenPort} {value}");
			Environment.Exit(0);
		}

		private static void ActiveCommands()
		{
			config.LasetAutoCommandDate = DateTime.Now;
			if (config.HowLongTimeOfAutoCommand < 0.0)
			{
				config.HowLongTimeOfAutoCommand = 0.0;
			}
			config.SaveConfigFile();
			LinqExt.ForEach<string>((IEnumerable<string>)config.AutoCommandList, (Action<string>)delegate(string x)
			{
				if (x.Contains("pco com add", StringComparison.OrdinalIgnoreCase))
				{
					Console.WriteLine(I18n.GetString((FormattableString)$"请不要对自动执行的指令进行套娃！[/{x}]"));
					TShock.Log.Warn(I18n.GetString((FormattableString)$"请不要对自动执行的指令进行套娃！[/{x}]"));
					TSPlayer.All.SendErrorMessage(I18n.GetString((FormattableString)$"请不要对自动执行的指令进行套娃！[/{x}]"));
					return;
				}
				try
				{
					Commands.HandleCommand((TSPlayer)(object)TSPlayer.Server, "/" + x.Trim('/', '.'));
				}
				catch
				{
				}
			});
			try
			{
				if (config.AutoCommandOfBroadcast)
				{
					TShock.Log.Info(I18n.GetString((FormattableStringAdapter)("服务器执行指令成功——来自插件：计划书ProgressControl")));
					Console.WriteLine(I18n.GetString((FormattableStringAdapter)("服务器自动执行指令成功")));
					TSPlayer.All.SendMessage(I18n.GetString((FormattableStringAdapter)("服务器自动执行指令成功")), Color.Yellow);
				}
			}
			catch
			{
			}
		}

		private void Function(NPC npc, string bossname, bool enableBC = true)
		{
			double totalHours = (DateTime.Now - config.StartServerDate).TotalHours;
			if (totalHours < config.ProgressLockTimeForStartServerDate[bossname])
			{
				npc.active = false;
				npc.type = 0;
				TSPlayer.All.SendData((PacketTypes)23, "", ((Entity)npc).whoAmI, 0f, 0f, 0f, 0);
				if (enableBC)
				{
					TSPlayer.All.SendInfoMessage(I18n.GetString(FormattableStringFactory.Create("{0} 未到解锁时间，还剩{1}", npc.FullName, HoursToM(config.ProgressLockTimeForStartServerDate[bossname] - totalHours, "28FFB8"))));
				}
			}
		}

		private void Function(TSPlayer player, string bossname, double addtime)
		{
			config.ProgressLockTimeForStartServerDate[bossname] += addtime;
			config.SaveConfigFile();
			string text = ((addtime > 0.0) ? (I18n.GetString((FormattableStringAdapter)("推迟")) + (player.IsLoggedIn ? HoursToM(addtime, "28FFB8") : HoursToM(addtime))) : ((addtime < 0.0) ? (I18n.GetString((FormattableStringAdapter)("提前")) + (player.IsLoggedIn ? HoursToM(-1.0 * addtime, "28FFB8") : HoursToM(-1.0 * addtime))) : I18n.GetString((FormattableStringAdapter)("正常"))));
			if (!config.OpenAutoControlProgressLock)
			{
				player.SendWarningMessage(I18n.GetString((FormattableStringAdapter)("警告，未开启自动控制NPC进度计划，你的修改不会有任何效果")));
				player.SendSuccessMessage(I18n.GetString((FormattableString)$"定位成功，{bossname}将{text}解锁"));
			}
			else
			{
				SendMessageAllAndMe(player, I18n.GetString((FormattableString)$"定位成功，{bossname}将{text}解锁"), Color.LimeGreen);
			}
		}

		private static Color TextColor()
		{
			int num = Main.rand.Next(0, 360);
			int num2 = Main.rand.Next(80, 246);
			int num3 = Main.rand.Next(180, 256);
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = (double)num % 360.0;
			double num8 = (double)num2 / 255.0;
			double num9 = (double)num3 / 255.0;
			if (num8 == 0.0)
			{
				num4 = num9;
				num5 = num9;
				num6 = num9;
			}
			else
			{
				double num10 = num7 / 60.0;
				int num11 = (int)Math.Floor(num10);
				double num12 = num10 - (double)num11;
				double num13 = num9 * (1.0 - num8);
				double num14 = num9 * (1.0 - num8 * num12);
				double num15 = num9 * (1.0 - num8 * (1.0 - num12));
				switch (num11)
				{
				case 0:
					num4 = num9;
					num5 = num15;
					num6 = num13;
					break;
				case 1:
					num4 = num14;
					num5 = num9;
					num6 = num13;
					break;
				case 2:
					num4 = num13;
					num5 = num9;
					num6 = num15;
					break;
				case 3:
					num4 = num13;
					num5 = num14;
					num6 = num9;
					break;
				case 4:
					num4 = num15;
					num5 = num13;
					num6 = num9;
					break;
				case 5:
					num4 = num9;
					num5 = num13;
					num6 = num14;
					break;
				}
			}
			return new Color((int)(num4 * 255.0), (int)(num5 * 255.0), (int)(num6 * 255.0));
		}

		private static string HoursToM(double hours, string color = "")
		{
			string text = "";
			if (!(hours >= 0.0))
			{
				text = (string.IsNullOrWhiteSpace(color) ? (text + I18n.GetString((FormattableStringAdapter)(" 0 秒"))) : (text + I18n.GetString((FormattableString)$" [c/{color}:0] 秒")));
			}
			else
			{
				int num = (int)hours;
				int num2 = (int)(hours % 1.0 * 60.0);
				double num3 = hours % 1.0 * 60.0 % 1.0 * 60.0;
				int num4 = ((num3 % 1.0 >= 0.5) ? ((int)num3 + 1) : ((int)num3));
				if (num4 >= 60)
				{
					num4 -= 60;
					num2++;
					if (num2 >= 60)
					{
						num2 -= 60;
						num++;
					}
				}
				if (!string.IsNullOrWhiteSpace(color))
				{
					if (num > 0)
					{
						text += I18n.GetString((FormattableString)$" [c/{color}:{num}] 时");
					}
					if (num2 > 0)
					{
						text += I18n.GetString((FormattableString)$" [c/{color}:{num2}] 分");
					}
					if (num4 > 0 || (num == 0 && num2 == 0 && num4 == 0))
					{
						text += I18n.GetString((FormattableString)$" [c/{color}:{num4}] 秒");
					}
				}
				else
				{
					if (num > 0)
					{
						text += I18n.GetString((FormattableString)$" {num} 时");
					}
					if (num2 > 0)
					{
						text += I18n.GetString((FormattableString)$" {num2} 分");
					}
					if (num4 > 0 || (num == 0 && num2 == 0 && num4 == 0))
					{
						text += I18n.GetString((FormattableString)$" {num4} 秒");
					}
				}
			}
			return text;
		}

		private static string MtoM(string m, string color = "")
		{
			if (!(color == ""))
			{
				return $"[c/{color}:{m}]";
			}
			return m;
		}

		private static string CorrectFileName(string? name)
		{
			if (string.IsNullOrWhiteSpace(name))
			{
				return "World";
			}
			for (int i = 0; i < name.Length; i++)
			{
				if (name[i] == '\\' || name[i] == '/' || name[i] == ':' || name[i] == '*' || name[i] == '?' || name[i] == '"' || name[i] == '<' || name[i] == '>' || name[i] == '|')
				{
					name = name.Remove(i, 1);
					i--;
				}
			}
			while (name.StartsWith(' ') || name.EndsWith(' '))
			{
				name = name.Trim();
			}
			if (name.EndsWith(".wld", StringComparison.OrdinalIgnoreCase))
			{
				name = name.Remove(name.Length - 4, 4);
			}
			while (name.StartsWith(' ') || name.EndsWith(' '))
			{
				name = name.Trim();
			}
			return name;
		}

		private static string CorrectCommand(string? c)
		{
			if (string.IsNullOrWhiteSpace(c))
			{
				return "";
			}
			while (c.StartsWith('/') || c.StartsWith('.') || c.StartsWith(' ') || c.EndsWith(' ') || c.Contains("  "))
			{
				c = c.TrimStart('/', '.');
				c = c.Trim();
				c = c.Replace("  ", " ");
			}
			return c;
		}

		private static bool ExistWorldNamePlus(string name, out string worldname)
		{
			name = CorrectFileName(name);
			if (File.Exists(config.path() + "/" + name + ".wld"))
			{
				worldname = name;
				return true;
			}
			if (File.Exists(config.path() + "/" + name.Replace(' ', '_') + ".wld"))
			{
				worldname = name.Replace(' ', '_');
				return true;
			}
			worldname = "";
			return false;
		}

		private static Dictionary<int, string> FindNPCNameAndIDByNetid(string nameOrID)
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			if (string.IsNullOrWhiteSpace(nameOrID))
			{
				return dictionary;
			}
			if (int.TryParse(nameOrID, out var result))
			{
				for (int i = -65; i < NPCID.Count; i++)
				{
					if (i == result)
					{
						dictionary.Add(i, Lang.GetNPCNameValue(i));
					}
				}
				return dictionary;
			}
			for (int j = -65; j < NPCID.Count; j++)
			{
				if (Lang.GetNPCNameValue(j).Contains(nameOrID))
				{
					dictionary.Add(j, Lang.GetNPCNameValue(j));
				}
			}
			return dictionary;
		}

		private static List<string> getAllComCannotRun(TSPlayer player)
		{
			List<string> list = new List<string>();
			Commands.ChatCommands.ForEach(delegate(Command x)
			{
				if (!x.CanRun(player) || (!(x.Name != "setup") && TShock.SetupToken == 0))
				{
					list.AddRange(x.Names);
				}
			});
			return list;
		}

		private static void SendMessageAllAndMe(TSPlayer player, string message, Color color)
		{
			if (!player.IsLoggedIn)
			{
				player.SendMessage(message, color);
			}
			TSPlayer.All.SendMessage(message, color);
		}

		private static double HMSorHoursToHours(string preTime, out string failureReason)
		{
			failureReason = "";
			if (double.TryParse(preTime, out var result))
			{
				return result;
			}
			bool flag = false;
			List<string> list = preTime.Split(new char[2] { ':', '.' }).ToList();
			list.ForEach(delegate(string x)
			{
				while (x.StartsWith(' ') || x.EndsWith(' '))
				{
					x = x.Trim(' ');
				}
			});
			if (list.Count != 3)
			{
				failureReason = I18n.GetString((FormattableStringAdapter)("格式错误。应为[±num]或[±H:M:S]，num必须为整数或小数，H M S必须为整数或不填(不能为空格)，正号可以不加，冒号可用小数点代替但必须都要填"));
				return double.MinValue;
			}
			int result2 = 0;
			int result3 = 0;
			if (int.TryParse(list[0], out var result4) || string.IsNullOrWhiteSpace(list[0]) || list[0] == "-" || list[0] == "+")
			{
				if (int.TryParse(list[1], out result2) || string.IsNullOrWhiteSpace(list[1]))
				{
					if (int.TryParse(list[2], out result3) || string.IsNullOrWhiteSpace(list[2]))
					{
						if (result4 < 0)
						{
							flag = true;
						}
						if (list[0] == "-")
						{
							flag = true;
						}
						else if (list[0] == "+")
						{
							flag = false;
						}
						if (result2 < 0 || result3 < 0)
						{
							failureReason = I18n.GetString((FormattableStringAdapter)("格式错误。M 和 S 不需要加负号，负号只需要填入 H 的前面即可"));
							return double.MinValue;
						}
						if (result2 >= 60 || result3 >= 60)
						{
							failureReason = I18n.GetString((FormattableStringAdapter)("格式错误。M 和 S 不能大于59，请自行进位"));
							return double.MinValue;
						}
						if (!flag)
						{
							return (double)result4 + (double)result2 / 60.0 + (double)result3 / 3600.0;
						}
						return ((double)(-1 * result4) + (double)result2 / 60.0 + (double)result3 / 3600.0) * -1.0;
					}
					failureReason = I18n.GetString((FormattableStringAdapter)("格式错误。S 必须为整数"));
					return double.MinValue;
				}
				failureReason = I18n.GetString((FormattableStringAdapter)("格式错误。M 必须为整数"));
				return double.MinValue;
			}
			failureReason = I18n.GetString((FormattableStringAdapter)("格式错误。H 必须为整数"));
			return double.MinValue;
		}
	}
}
