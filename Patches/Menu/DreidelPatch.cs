using System;
using GorillaTag.Cosmetics;
using HarmonyLib;
using Photon.Pun;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200004D RID: 77
	[HarmonyPatch(typeof(DreidelHoldable), "OnActivate")]
	public class DreidelPatch
	{
		// Token: 0x060001FE RID: 510 RVA: 0x00010BD2 File Offset: 0x0000EDD2
		public static void Prefix()
		{
			if (DreidelPatch.enabled)
			{
				DreidelPatch.time = new double?(PhotonNetwork.frametime);
				PhotonNetwork.frametime = double.MaxValue;
			}
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00010BF8 File Offset: 0x0000EDF8
		public static void Postfix()
		{
			if (DreidelPatch.enabled)
			{
				PhotonNetwork.frametime = (DreidelPatch.time ?? ((double)PhotonNetwork.ServerTimestamp / 1000.0));
			}
			DreidelPatch.time = null;
		}

		// Token: 0x04000113 RID: 275
		public static bool enabled;

		// Token: 0x04000114 RID: 276
		public static double? time;
	}
}
