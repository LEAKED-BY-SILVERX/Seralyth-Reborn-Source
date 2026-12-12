using System;
using System.Reflection;
using GorillaNetworking;
using HarmonyLib;
using SeralythReborn.Patches.Menu;
using UnityEngine;

namespace SeralythReborn.Mods
{
	// Token: 0x020000A0 RID: 160
	public static class CosmeticsUnlock
	{
		// Token: 0x060003B2 RID: 946 RVA: 0x0001B330 File Offset: 0x00019530
		public static void UnlockAll()
		{
			if (CosmeticsUnlock.applied || Time.time < CosmeticsUnlock.retryAt)
			{
				return;
			}
			CosmeticsController instance = CosmeticsController.instance;
			if (instance == null)
			{
				return;
			}
			CosmeticsInventoryPatch.enabled = true;
			HideCosmeticsPatch.enabled = true;
			try
			{
				instance.GetCosmeticsPlayFabCatalogData();
			}
			catch
			{
				CosmeticsUnlock.retryAt = Time.time + 1f;
				return;
			}
			CosmeticsUnlock.TrySetHide(true);
			CosmeticsUnlock.PokeWardrobes();
			CosmeticsUnlock.applied = true;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0001B3AC File Offset: 0x000195AC
		public static void DisableUnlockAll()
		{
			CosmeticsUnlock.applied = false;
			CosmeticsUnlock.retryAt = 0f;
			CosmeticsInventoryPatch.enabled = false;
			HideCosmeticsPatch.enabled = false;
			CosmeticsController instance = CosmeticsController.instance;
			if (instance == null)
			{
				return;
			}
			try
			{
				instance.GetCosmeticsPlayFabCatalogData();
			}
			catch
			{
			}
			CosmeticsUnlock.TrySetHide(false);
			CosmeticsUnlock.PokeWardrobes();
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0001B410 File Offset: 0x00019610
		private static void TrySetHide(bool hide)
		{
			CosmeticsController instance = CosmeticsController.instance;
			if (instance == null)
			{
				return;
			}
			try
			{
				instance.SetHideCosmeticsFromRemotePlayers(hide);
			}
			catch
			{
			}
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0001B44C File Offset: 0x0001964C
		private static void PokeWardrobes()
		{
			foreach (CosmeticWardrobe cosmeticWardrobe in Object.FindObjectsByType<CosmeticWardrobe>(FindObjectsSortMode.None))
			{
				MethodInfo methodInfo = AccessTools.Method(cosmeticWardrobe.GetType(), "HandleCosmeticsUpdated", null, null);
				if (methodInfo != null)
				{
					methodInfo.Invoke(cosmeticWardrobe, null);
				}
			}
		}

		// Token: 0x040001C9 RID: 457
		private static bool applied;

		// Token: 0x040001CA RID: 458
		private static float retryAt;
	}
}
