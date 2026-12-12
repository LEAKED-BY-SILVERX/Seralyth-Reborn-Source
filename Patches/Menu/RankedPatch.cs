using System;
using GorillaNetworking;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000080 RID: 128
	[HarmonyPatch(typeof(PhotonNetworkController), "AttemptToJoinRankedPublicRoom")]
	public class RankedPatch
	{
		// Token: 0x0600026B RID: 619 RVA: 0x00011D5C File Offset: 0x0000FF5C
		public static bool Prefix(GorillaNetworkJoinTrigger triggeredTrigger, JoinType roomJoinType = JoinType.Solo)
		{
			if (RankedPatch.enabled)
			{
				PhotonNetworkController.Instance.AttemptToJoinRankedPublicRoomAsync(triggeredTrigger, RankedPatch.targetTier ?? RankedProgressionManager.Instance.GetRankedMatchmakingTier().ToString(), RankedPatch.targetPlatform ?? "PC", roomJoinType);
				return false;
			}
			return true;
		}

		// Token: 0x0400014E RID: 334
		public static bool enabled;

		// Token: 0x0400014F RID: 335
		public static string targetPlatform;

		// Token: 0x04000150 RID: 336
		public static string targetTier;
	}
}
