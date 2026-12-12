using System;
using HarmonyLib;
using SeralythReborn.Mods;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200007F RID: 127
	[HarmonyPatch(typeof(GorillaQuitBox), "OnBoxTriggered")]
	public class QuitBoxPatch
	{
		// Token: 0x06000268 RID: 616 RVA: 0x00011D35 File Offset: 0x0000FF35
		public static bool Prefix()
		{
			if (QuitBoxPatch.teleportToStump)
			{
				Movement.TeleportToMap(GTZone.forest);
				return false;
			}
			return QuitBoxPatch.enabled;
		}

		// Token: 0x0400014C RID: 332
		public static bool enabled = true;

		// Token: 0x0400014D RID: 333
		public static bool teleportToStump;
	}
}
