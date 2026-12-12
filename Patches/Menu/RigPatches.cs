using System;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000085 RID: 133
	public class RigPatches
	{
		// Token: 0x020001B6 RID: 438
		[HarmonyPatch(typeof(VRRig), "OnDisable")]
		public class OnDisable
		{
			// Token: 0x06001039 RID: 4153 RVA: 0x000B9E48 File Offset: 0x000B8048
			public static bool Prefix(VRRig __instance)
			{
				return !__instance.isLocal;
			}
		}

		// Token: 0x020001B7 RID: 439
		[HarmonyPatch(typeof(VRRig), "Awake")]
		public class Awake
		{
			// Token: 0x0600103B RID: 4155 RVA: 0x000B9E5B File Offset: 0x000B805B
			public static bool Prefix(VRRig __instance)
			{
				return __instance.gameObject.name != "Local Gorilla Player(Clone)";
			}
		}

		// Token: 0x020001B8 RID: 440
		[HarmonyPatch(typeof(VRRig), "PostTick")]
		public class PostTick
		{
			// Token: 0x0600103D RID: 4157 RVA: 0x000B9E7A File Offset: 0x000B807A
			public static bool Prefix(VRRig __instance)
			{
				return !__instance.isLocal || __instance.enabled;
			}
		}
	}
}
