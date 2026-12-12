using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000090 RID: 144
	[HarmonyPatch(typeof(SIPlayer), "TotalGadgetLimit", MethodType.Getter)]
	public class SIGadgetSlotPatch
	{
		// Token: 0x06000294 RID: 660 RVA: 0x0001261F File Offset: 0x0001081F
		public static void Postfix(ref int __result)
		{
			if (SIGadgetSlotPatch.enabled && __result < 64)
			{
				__result = 64;
			}
		}

		// Token: 0x04000162 RID: 354
		public const int SlotLimit = 64;

		// Token: 0x04000163 RID: 355
		public static bool enabled;
	}
}
