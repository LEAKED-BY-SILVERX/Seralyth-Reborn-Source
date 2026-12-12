using System;
using System.Collections.Generic;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000065 RID: 101
	[HarmonyPatch(typeof(GameEntityManager), "JoinWithItems")]
	public class JoinPatch
	{
		// Token: 0x06000232 RID: 562 RVA: 0x0001179A File Offset: 0x0000F99A
		public static bool Prefix(List<GameEntity> entities)
		{
			return !JoinPatch.enabled;
		}

		// Token: 0x0400012D RID: 301
		public static bool enabled;
	}
}
