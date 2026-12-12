using System;
using System.Linq;
using HarmonyLib;
using Photon.Pun;
using SeralythReborn.Extensions;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000073 RID: 115
	[HarmonyPatch(typeof(PhotonNetwork), "OnEvent")]
	public class AntiKick
	{
		// Token: 0x0600024D RID: 589 RVA: 0x00011993 File Offset: 0x0000FB93
		public static bool Prefix()
		{
			if (AntiKick.enabled)
			{
				if (Enumerable.All<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => rig != null && rig.GetPing() > 500))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000137 RID: 311
		public static bool enabled;
	}
}
