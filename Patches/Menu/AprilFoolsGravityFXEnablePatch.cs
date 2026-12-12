using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000040 RID: 64
	[HarmonyPatch(typeof(AprilFoolsGravityFX), "Start")]
	public class AprilFoolsGravityFXEnablePatch
	{
		// Token: 0x060001E2 RID: 482 RVA: 0x00010810 File Offset: 0x0000EA10
		private static bool Prefix()
		{
			return !AprilFoolsGravityFXEnablePatch.enabled;
		}

		// Token: 0x04000104 RID: 260
		public static bool enabled;
	}
}
