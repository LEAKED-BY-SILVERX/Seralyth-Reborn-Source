using System;
using GorillaTagScripts.VirtualStumpCustomMaps;
using HarmonyLib;
using SeralythReborn.Mods.CustomMaps;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200006A RID: 106
	[HarmonyPatch(typeof(CustomMapManager), "UnloadMap")]
	public class UnloadModPatch
	{
		// Token: 0x0600023C RID: 572 RVA: 0x00011854 File Offset: 0x0000FA54
		public static void Prefix(bool returnToSinglePlayerIfInPublic)
		{
			Manager.UpdateCustomMapsTab(null);
		}
	}
}
