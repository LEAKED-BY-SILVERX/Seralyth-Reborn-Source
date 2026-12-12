using System;
using GorillaNetworking;
using HarmonyLib;
using PlayFab;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000052 RID: 82
	[HarmonyPatch(typeof(GorillaComputer), "OnErrorShared")]
	public class ComputerErrorShared
	{
		// Token: 0x0600020B RID: 523 RVA: 0x0001110E File Offset: 0x0000F30E
		public static bool Prefix(PlayFabError error)
		{
			return ErrorPatches.ErrorCall(error);
		}
	}
}
