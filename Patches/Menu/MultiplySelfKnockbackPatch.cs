using System;
using HarmonyLib;
using SeralythReborn.Mods;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000070 RID: 112
	[HarmonyPatch(typeof(SlingshotProjectile), "CheckForAOEKnockback")]
	public class MultiplySelfKnockbackPatch
	{
		// Token: 0x06000248 RID: 584 RVA: 0x0001190C File Offset: 0x0000FB0C
		public static void Prefix(SlingshotProjectile __instance)
		{
			if (MultiplySelfKnockbackPatch.enabled && __instance.projectileOwner == NetworkSystem.Instance.LocalPlayer && __instance.aoeKnockbackConfig != null)
			{
				SlingshotProjectile.AOEKnockbackConfig value = __instance.aoeKnockbackConfig.Value;
				value.knockbackVelocity = value.knockbackVelocity * (float)Movement.multiplicationAmount / 10f;
				__instance.aoeKnockbackConfig = new SlingshotProjectile.AOEKnockbackConfig?(value);
			}
		}

		// Token: 0x04000135 RID: 309
		public static bool enabled;
	}
}
