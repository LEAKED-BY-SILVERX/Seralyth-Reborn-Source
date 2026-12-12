using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200005C RID: 92
	[HarmonyPatch(typeof(TakeMyHand_HandLink), "LocalUpdate")]
	public class GroundedPatch
	{
		// Token: 0x06000220 RID: 544 RVA: 0x0001166E File Offset: 0x0000F86E
		public static void Postfix(TakeMyHand_HandLink __instance, bool isGroundedHand, bool isGroundedButt, bool isGripPressed, bool isReadyForGrabbing)
		{
			if (GroundedPatch.enabled)
			{
				__instance.isGroundedHand = true;
			}
		}

		// Token: 0x04000125 RID: 293
		public static bool enabled;
	}
}
