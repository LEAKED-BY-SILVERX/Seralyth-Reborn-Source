using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200008F RID: 143
	[HarmonyPatch(typeof(SITechTreeNode), "IsAllowed", MethodType.Getter)]
	public class SIGadgetAllowedPatch
	{
		// Token: 0x06000292 RID: 658 RVA: 0x0001260B File Offset: 0x0001080B
		public static void Postfix(ref bool __result)
		{
			if (SIGadgetAllowedPatch.enabled)
			{
				__result = true;
			}
		}

		// Token: 0x04000161 RID: 353
		public static bool enabled;
	}
}
