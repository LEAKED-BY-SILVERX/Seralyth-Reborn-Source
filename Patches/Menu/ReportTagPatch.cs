using System;
using System.Collections.Generic;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000083 RID: 131
	[HarmonyPatch(typeof(GorillaTagManager), "ReportTag")]
	public class ReportTagPatch
	{
		// Token: 0x06000274 RID: 628 RVA: 0x00011F99 File Offset: 0x00010199
		public static bool Prefix(NetPlayer taggedPlayer, NetPlayer taggingPlayer)
		{
			return !ReportTagPatch.blacklistedPlayers.Contains(taggingPlayer) && !ReportTagPatch.invinciblePlayers.Contains(taggedPlayer);
		}

		// Token: 0x04000153 RID: 339
		public static readonly List<NetPlayer> blacklistedPlayers = new List<NetPlayer>();

		// Token: 0x04000154 RID: 340
		public static readonly List<NetPlayer> invinciblePlayers = new List<NetPlayer>();
	}
}
