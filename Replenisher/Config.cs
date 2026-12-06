using System.Linq;
using System.Collections.Generic;

namespace Replenisher
{
    /// <summary>配置文件（对应 tshock/ReplenisherConfig.json，字段名与旧版保持一致）。</summary>
    public class Config
    {
        /// <summary>是否允许在保护区（领地）内生成资源。</summary>
        public bool GenerateInProtectedAreas { get; set; }

        /// <summary>是否启用定时自动补齐。</summary>
        public bool AutomaticallRefill { get; set; } = true;

        /// <summary>自动补齐间隔（分钟）。</summary>
        public int AutoRefillTimerInMinutes { get; set; } = 30;

        /// <summary>是否自动补齐矿石。</summary>
        public bool ReplenOres { get; set; }

        /// <summary>自动补齐的矿石类型（英文 TileID 名，如 Copper、Iron、Gold）。</summary>
        public List<string> OreToReplen { get; set; } = new List<string> { "Copper", "Iron" };

        /// <summary>每次补齐的矿石数量（同时作为每个矿脉的强度）。</summary>
        public int OreAmount { get; set; } = 10;

        /// <summary>是否自动补齐箱子。</summary>
        public bool ReplenChests { get; set; }

        /// <summary>每次补齐的箱子数量；填 0 表示清理空箱子。</summary>
        public int ChestAmount { get; set; } = 10;

        /// <summary>是否自动补齐罐子。</summary>
        public bool ReplenPots { get; set; }

        /// <summary>每次补齐的罐子数量。</summary>
        public int PotsAmount { get; set; } = 10;

        /// <summary>是否自动补齐生命水晶。</summary>
        public bool ReplenLifeCrystals { get; set; }

        /// <summary>每次补齐的生命水晶数量。</summary>
        public int LifeCrystalAmount { get; set; } = 10;

        /// <summary>是否自动补齐树。</summary>
        public bool ReplenTrees { get; set; }

        /// <summary>每次补齐的树批次（注意：不是树的棵数）。</summary>
        public int TreesAmount { get; set; } = 30;

        /// <summary>读取后做一次容错合并，避免旧配置缺字段导致空列表。</summary>
        public void Normalize()
        {
            if (OreToReplen == null || OreToReplen.Count == 0)
            {
                OreToReplen = new List<string> { "Copper", "Iron" };
            }
            OreToReplen = OreToReplen.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()).ToList();
            if (AutoRefillTimerInMinutes < 1)
            {
                AutoRefillTimerInMinutes = 30;
            }
            if (OreAmount < 0) OreAmount = 0;
            if (ChestAmount < 0) ChestAmount = 0;
            if (PotsAmount < 0) PotsAmount = 0;
            if (LifeCrystalAmount < 0) LifeCrystalAmount = 0;
            if (TreesAmount < 0) TreesAmount = 0;
        }
    }
}
