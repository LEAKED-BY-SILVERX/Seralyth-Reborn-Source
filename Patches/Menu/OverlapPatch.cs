using System;
using GorillaTagScripts;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000074 RID: 116
	[HarmonyPatch(typeof(BuilderAttachGridPlane), "IsConnected")]
	public class OverlapPatch
	{
		// Token: 0x0600024F RID: 591 RVA: 0x000119D2 File Offset: 0x0000FBD2
		public static void Postfix(BuilderAttachGridPlane __instance, ref bool __result, SnapBounds bounds)
		{
			if (OverlapPatch.enabled)
			{
				__result = false;
			}
		}

		// Token: 0x04000138 RID: 312
		public static bool enabled;
	}
}
