using System;
using System.Collections.Generic;
using HarmonyLib;
using Photon.Pun;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000075 RID: 117
	[HarmonyPatch(typeof(RequestableOwnershipGuard), "OwnershipRequested")]
	public class OwnershipPatch
	{
		// Token: 0x06000251 RID: 593 RVA: 0x000119E6 File Offset: 0x0000FBE6
		public static bool Prefix(RequestableOwnershipGuard __instance, string nonce, PhotonMessageInfo info)
		{
			return !OwnershipPatch.enabled || (__instance.photonView.IsMine && !OwnershipPatch.blacklistedGuards.Contains(__instance));
		}

		// Token: 0x04000139 RID: 313
		public static bool enabled;

		// Token: 0x0400013A RID: 314
		public static readonly List<RequestableOwnershipGuard> blacklistedGuards = new List<RequestableOwnershipGuard>();
	}
}
