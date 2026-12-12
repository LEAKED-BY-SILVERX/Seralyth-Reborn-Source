using System;
using GorillaNetworking;
using GorillaNetworking.Store;
using HarmonyLib;
using SeralythReborn.Menu;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200007B RID: 123
	[HarmonyPatch(typeof(BundleManager), "CheckIfBundlesOwned")]
	public class PostGetData
	{
		// Token: 0x06000261 RID: 609 RVA: 0x00011C05 File Offset: 0x0000FE05
		private static void Postfix()
		{
			PostGetData.CosmeticsInitialized = true;
			Main.CosmeticsOwned = CosmeticsController.instance.concatStringCosmeticsAllowed;
		}

		// Token: 0x04000148 RID: 328
		public static bool CosmeticsInitialized;
	}
}
