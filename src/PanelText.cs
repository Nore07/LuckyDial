using System;

namespace LuckyDial
{
    internal static class PanelText
    {
        public static bool UseChinese(string preference, string systemLocale)
        {
            if (string.Equals(preference, "English", StringComparison.OrdinalIgnoreCase)) return false;
            if (string.Equals(preference, "Chinese", StringComparison.OrdinalIgnoreCase)) return true;
            return !string.IsNullOrEmpty(systemLocale) &&
                (systemLocale.Equals("zh", StringComparison.OrdinalIgnoreCase) ||
                 systemLocale.StartsWith("zh-", StringComparison.OrdinalIgnoreCase) ||
                 systemLocale.StartsWith("zh_", StringComparison.OrdinalIgnoreCase));
        }

        public static readonly string[] EnglishNames = {
            "Slots", "Hi-Lo", "Crash", "Money Wheel", "Roulette",
            "Minesweeper", "Dragon Tower", "Crossy Road", "Wheel of Fortune"
        };
        public static readonly string[] ChineseNames = {
            "老虎机", "猜大小", "火箭", "彩色转盘", "轮盘赌",
            "扫雷", "龙塔", "过马路", "幸运大转盘"
        };
        public static readonly string[] EnglishNotes = {
            "Tries to form a winning line if none landed.",
            "Moves a losing roll to the side you picked.",
            "Can delay an early crash to 2.05–3×. Cash out manually.",
            "Tries to land on the color you picked.",
            "Looks for a number that pays more than your total bet.",
            "Moves a mine to an unopened safe tile if available.",
            "Moves the egg to another tile on the same floor.",
            "Each losing step gets a separate chance to succeed.",
            "Keeps profitable spins and free spins."
        };
        public static readonly string[] ChineseNotes = {
            "没连线时，尝试补成一条能盈利的线。",
            "猜错时，将点数移到你押的一侧。",
            "低于 2.05 倍时，尝试延至 2.05～3 倍。仍须手动提现。",
            "没押中时，尝试转到所选颜色。",
            "未盈利时，尝试转到能盈利的号码。",
            "踩雷时，尝试把雷移至未翻开的安全格。",
            "点中龙蛋时，尝试移到同层其他格。",
            "每一步单独判定，尝试避免本步失败。",
            "未盈利时，尝试转到盈利格。保留重转。"
        };
    }
}
