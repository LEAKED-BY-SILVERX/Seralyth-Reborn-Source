using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200005D RID: 93
	[HarmonyPatch(typeof(RoomSystem), "SearchForNearby")]
	public class GroupPatch
	{
		// Token: 0x06000222 RID: 546 RVA: 0x00011686 File Offset: 0x0000F886
		public static bool Prefix()
		{
			return !GroupPatch.enabled;
		}

		// Token: 0x04000126 RID: 294
		public static bool enabled;
	}
}
