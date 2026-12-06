using System;
using System.Reflection;
using Terraria;

namespace ProgressControl
{
	/// <summary>
	/// 1.4.5.8（TShock 6.2.1）把 Terraria.Netplay.Disconnect 改成了 volatile 字段，
	/// 字段签名里多出了 modreq(IsVolatile)；用 1.4.5.6 的引用直接 ldsfld 会抛
	/// MissingFieldException（Field not found: 'Terraria.Netplay.Disconnect'）。
	/// 这里用反射取值，1.4.5.6 / 1.4.5.8 都能用。
	/// </summary>
	internal static class NetCompat
	{
		private static readonly FieldInfo DisconnectField = typeof(Netplay).GetField("Disconnect", BindingFlags.Public | BindingFlags.Static);

		public static bool ServerClosing
		{
			get
			{
				try
				{
					return DisconnectField != null && (bool)DisconnectField.GetValue(null);
				}
				catch
				{
					return false;
				}
			}
		}
	}
}
