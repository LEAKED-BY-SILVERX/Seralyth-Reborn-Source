using System;
using GorillaNetworking;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000064 RID: 100
	[HarmonyPatch(typeof(PhotonNetworkController), "OnJoinedRoom")]
	public class JoinedRoomPatch
	{
		// Token: 0x06000230 RID: 560 RVA: 0x0001177C File Offset: 0x0000F97C
		private static void Prefix()
		{
			if (JoinedRoomPatch.enabled)
			{
				PhotonNetworkController.Instance.currentJoinType = JoinType.FollowingParty;
			}
		}

		// Token: 0x0400012C RID: 300
		public static bool enabled;
	}
}
