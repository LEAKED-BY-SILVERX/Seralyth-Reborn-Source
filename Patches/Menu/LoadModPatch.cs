using System;
using GorillaTagScripts.VirtualStumpCustomMaps;
using HarmonyLib;
using Modio.Mods;
using SeralythReborn.Mods.CustomMaps;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000069 RID: 105
	[HarmonyPatch(typeof(CustomMapManager), "LoadMap")]
	public class LoadModPatch
	{
		// Token: 0x0600023A RID: 570 RVA: 0x00011838 File Offset: 0x0000FA38
		public static void Prefix(ModId modId)
		{
			Manager.UpdateCustomMapsTab(new long?(modId));
		}
	}
}
