using System;
using HarmonyLib;
using SeralythReborn.Menu;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000071 RID: 113
	public class NetworkSystemPatch
	{
		// Token: 0x020001AE RID: 430
		[HarmonyPatch(typeof(NetworkSystemPUN), "ConnectToRoom")]
		public class ConnectToRoom
		{
			// Token: 0x06001021 RID: 4129 RVA: 0x000B99A8 File Offset: 0x000B7BA8
			public static bool Prefix(string roomName, RoomConfig opts, int regionIndex = -1)
			{
				if (Buttons.GetIndex("Unlock Fan Club Subscription").enabled)
				{
					if (opts.MaxPlayers == 20)
					{
						opts.MaxPlayers = 10;
					}
					if ((string)opts.CustomProps["fan_club"] == "true")
					{
						opts.CustomProps["fan_club"] = "false";
					}
				}
				return true;
			}
		}
	}
}
