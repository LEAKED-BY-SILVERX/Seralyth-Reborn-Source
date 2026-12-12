using System;
using System.Collections;
using System.Linq;
using GorillaNetworking;
using HarmonyLib;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000084 RID: 132
	[HarmonyPatch(typeof(VRRig), "RequestCosmetics")]
	public class RequestPatch
	{
		// Token: 0x06000277 RID: 631 RVA: 0x00011FD8 File Offset: 0x000101D8
		public static bool Prefix(VRRig __instance, PhotonMessageInfoWrapped info)
		{
			if (__instance.netView.IsMine && __instance.isLocal && CosmeticsController.hasInstance)
			{
				if (CosmeticsController.instance.isHidingCosmeticsFromRemotePlayers)
				{
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_HideAllCosmetics", info.Sender, Array.Empty<object>());
					return false;
				}
				if (RequestPatch.enabled)
				{
					if (RequestPatch.currentCoroutine == null)
					{
						RequestPatch.currentCoroutine = CoroutineManager.instance.StartCoroutine(RequestPatch.LoadCosmetics());
					}
					return false;
				}
				if (RequestPatch.bypassCosmeticCheck)
				{
					CosmeticsController.CosmeticSet cosmeticSet = new CosmeticsController.CosmeticSet(Enumerable.ToArray<string>(Enumerable.Select<string, string>(CosmeticsController.instance.currentWornSet.ToDisplayNameArray(), delegate(string cosmetic)
					{
						if (!Main.CosmeticsOwned.Contains(cosmetic))
						{
							return "null";
						}
						return cosmetic;
					})), CosmeticsController.instance);
					GorillaTagger.Instance.myVRRig.SendRPC("RPC_UpdateCosmeticsWithTryonPacked", NetworkSystem.Instance.GetPlayer(info.senderID), new object[]
					{
						cosmeticSet.ToPackedIDArray(),
						CosmeticsController.instance.tryOnSet.ToPackedIDArray(),
						false
					});
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00012101 File Offset: 0x00010301
		public static IEnumerator LoadCosmetics()
		{
			return new RequestPatch.<LoadCosmetics>d__5(0);
		}

		// Token: 0x04000155 RID: 341
		public static bool enabled;

		// Token: 0x04000156 RID: 342
		public static bool bypassCosmeticCheck;

		// Token: 0x04000157 RID: 343
		public static Coroutine currentCoroutine;

		// Token: 0x04000158 RID: 344
		private static string[] archiveCosmetics;
	}
}
