using System;
using HarmonyLib;
using SeralythReborn.Menu;
using SeralythReborn.Utilities;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200008A RID: 138
	[HarmonyPatch(typeof(VRRig), "InitializeNoobMaterial")]
	public class InitializeNoobMaterial
	{
		// Token: 0x06000287 RID: 647 RVA: 0x000122D4 File Offset: 0x000104D4
		public static bool Prefix(VRRig __instance, float red, float green, float blue, PhotonMessageInfoWrapped info)
		{
			NetPlayer netPlayer = RigUtilities.GetPlayerFromVRRig(__instance) ?? null;
			if (netPlayer != null && Main.ShouldBypassChecks(netPlayer))
			{
				if (info.senderID == NetworkSystem.Instance.GetOwningPlayerID(__instance.rigSerializer.gameObject))
				{
					__instance.InitializeNoobMaterialLocal(red, green, blue);
				}
				return false;
			}
			return true;
		}
	}
}
