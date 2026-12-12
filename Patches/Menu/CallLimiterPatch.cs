using System;
using HarmonyLib;
using SeralythReborn.Extensions;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000044 RID: 68
	[HarmonyPatch(typeof(CallLimiter), "Reset")]
	public class CallLimiterPatch
	{
		// Token: 0x060001EA RID: 490 RVA: 0x000108BB File Offset: 0x0000EABB
		private static void Postfix(CallLimiter __instance)
		{
			__instance.Remove();
		}
	}
}
