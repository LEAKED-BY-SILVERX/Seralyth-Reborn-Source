using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000076 RID: 118
	[HarmonyPatch(typeof(KIDManager), "HasPermissionToUseFeature")]
	public class PermissionPatch
	{
		// Token: 0x06000254 RID: 596 RVA: 0x00011A22 File Offset: 0x0000FC22
		public static void Postfix(ref bool __result)
		{
			if (PermissionPatch.enabled)
			{
				__result = true;
			}
		}

		// Token: 0x0400013B RID: 315
		public static bool enabled;
	}
}
