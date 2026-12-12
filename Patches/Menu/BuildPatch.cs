using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000043 RID: 67
	[HarmonyPatch(typeof(BuilderPieceInteractor), "UpdateHandState")]
	public class BuildPatch
	{
		// Token: 0x060001E7 RID: 487 RVA: 0x0001083C File Offset: 0x0000EA3C
		private static void Prefix()
		{
			if (BuildPatch.enabled)
			{
				BuildPatch.previous = VRRig.LocalRig.NativeScale;
				BuildPatch.previous2 = VRRig.LocalRig.ScaleMultiplier;
				VRRig.LocalRig.NativeScale = 1f;
				VRRig.LocalRig.ScaleMultiplier = 1f;
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0001088C File Offset: 0x0000EA8C
		private static void Postfix()
		{
			if (BuildPatch.enabled)
			{
				VRRig.LocalRig.NativeScale = BuildPatch.previous;
				VRRig.LocalRig.ScaleMultiplier = BuildPatch.previous2;
			}
		}

		// Token: 0x04000107 RID: 263
		public static bool enabled;

		// Token: 0x04000108 RID: 264
		public static float previous;

		// Token: 0x04000109 RID: 265
		public static float previous2;
	}
}
