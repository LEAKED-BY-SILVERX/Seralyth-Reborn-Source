using System;
using GorillaNetworking;
using HarmonyLib;
using PlayFab;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000053 RID: 83
	[HarmonyPatch(typeof(PlayFabAuthenticator), "OnPlayFabError")]
	public class PlayFabErrorShared
	{
		// Token: 0x0600020D RID: 525 RVA: 0x0001111E File Offset: 0x0000F31E
		public static bool Prefix(PlayFabError obj)
		{
			return ErrorPatches.ErrorCall(obj);
		}
	}
}
