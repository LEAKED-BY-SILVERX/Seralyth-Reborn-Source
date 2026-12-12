using System;
using GorillaNetworking;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200007E RID: 126
	[HarmonyPatch(typeof(CosmeticsController), "PurchaseItem")]
	public class PurchasePatch
	{
		// Token: 0x06000266 RID: 614 RVA: 0x00011C48 File Offset: 0x0000FE48
		private static bool Prefix()
		{
			if (PurchasePatch.enabled)
			{
				CosmeticsController.CosmeticItem itemFromDict = CosmeticsController.instance.GetItemFromDict(CosmeticsController.instance.itemToBuy.itemName);
				if (itemFromDict.itemCategory == CosmeticsController.CosmeticCategory.Set)
				{
					CosmeticsController.instance.UnlockItem(CosmeticsController.instance.itemToBuy.itemName, false);
					foreach (string itemIdToUnlock in itemFromDict.bundledItems)
					{
						CosmeticsController.instance.UnlockItem(itemIdToUnlock, false);
					}
				}
				else
				{
					CosmeticsController.instance.UnlockItem(CosmeticsController.instance.itemToBuy.itemName, false);
				}
				CosmeticsController.instance.UpdateMyCosmetics();
				CosmeticsController.instance.currentPurchaseItemStage = CosmeticsController.PurchaseItemStages.Success;
				CosmeticsController.instance.UpdateShoppingCart();
				CosmeticsController.instance.ProcessPurchaseItemState(null, CosmeticsController.instance.isLastHandTouchedLeft);
				return false;
			}
			return true;
		}

		// Token: 0x0400014B RID: 331
		public static bool enabled;
	}
}
