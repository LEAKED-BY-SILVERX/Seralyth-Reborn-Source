using System;
using System.Collections.Generic;
using HarmonyLib;
using SeralythReborn.Mods;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200008B RID: 139
	[HarmonyPatch(typeof(RankedProgressionManager), "SetLocalProgressionData")]
	public class SetRankedPatch
	{
		// Token: 0x06000289 RID: 649 RVA: 0x0001232C File Offset: 0x0001052C
		public static bool Prefix(RankedProgressionManager __instance, GorillaTagCompetitiveServerApi.RankedModePlayerProgressionData data)
		{
			if (SetRankedPatch.enabled)
			{
				Dictionary<int, int[]> dictionary = new Dictionary<int, int[]>();
				dictionary.Add(0, new int[2]);
				dictionary.Add(1, new int[]
				{
					0,
					1
				});
				Dictionary<int, int[]> dictionary2 = dictionary;
				int key = 2;
				int[] array = new int[2];
				array[0] = 1;
				dictionary2.Add(key, array);
				dictionary.Add(3, new int[]
				{
					1,
					1
				});
				dictionary.Add(4, new int[]
				{
					1,
					2
				});
				Dictionary<int, int[]> dictionary3 = dictionary;
				int key2 = 5;
				int[] array2 = new int[2];
				array2[0] = 2;
				dictionary3.Add(key2, array2);
				dictionary.Add(6, new int[]
				{
					2,
					1
				});
				dictionary.Add(7, new int[]
				{
					2,
					2
				});
				Dictionary<int, int[]> dictionary4 = dictionary;
				foreach (GorillaTagCompetitiveServerApi.RankedModeProgressionPlatformData rankedModeProgressionPlatformData in data.platformData)
				{
					rankedModeProgressionPlatformData.elo = (float)Safety.targetElo;
					rankedModeProgressionPlatformData.majorTier = dictionary4[Safety.targetBadge][0];
					rankedModeProgressionPlatformData.minorTier = dictionary4[Safety.targetBadge][1];
				}
				__instance.ProgressionData = data;
				return false;
			}
			return true;
		}

		// Token: 0x0400015F RID: 351
		public static bool enabled;
	}
}
