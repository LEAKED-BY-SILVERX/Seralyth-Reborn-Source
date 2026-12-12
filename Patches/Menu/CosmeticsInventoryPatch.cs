using System;
using System.Collections.Generic;
using GorillaNetworking;
using HarmonyLib;
using PlayFab;
using PlayFab.ClientModels;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000049 RID: 73
	[HarmonyPatch(typeof(PlayFabClientAPI), "GetUserInventory")]
	internal class CosmeticsInventoryPatch
	{
		// Token: 0x060001F6 RID: 502 RVA: 0x00010AAC File Offset: 0x0000ECAC
		private static bool Prefix(GetUserInventoryRequest request, Action<GetUserInventoryResult> resultCallback, Action<PlayFabError> errorCallback, object customData, Dictionary<string, string> extraHeaders)
		{
			CosmeticsController controller = CosmeticsController.instance;
			if (!CosmeticsInventoryPatch.enabled || controller == null || string.IsNullOrEmpty(controller.catalog))
			{
				return true;
			}
			PlayFabClientAPI.GetCatalogItems(new GetCatalogItemsRequest
			{
				CatalogVersion = controller.catalog
			}, delegate(GetCatalogItemsResult result)
			{
				if (!CosmeticsInventoryPatch.enabled)
				{
					PlayFabClientAPI.GetUserInventory(request, resultCallback, errorCallback, customData, extraHeaders);
					return;
				}
				List<CatalogItem> list = (result != null) ? result.Catalog : null;
				if (list == null)
				{
					resultCallback(new GetUserInventoryResult
					{
						Inventory = new List<ItemInstance>()
					});
					return;
				}
				List<ItemInstance> list2 = new List<ItemInstance>(list.Count);
				for (int i = 0; i < list.Count; i++)
				{
					CatalogItem catalogItem = list[i];
					if (catalogItem != null && !string.IsNullOrEmpty(catalogItem.ItemId))
					{
						list2.Add(new ItemInstance
						{
							CatalogVersion = catalogItem.CatalogVersion,
							ItemId = catalogItem.ItemId,
							ItemClass = catalogItem.ItemClass,
							DisplayName = catalogItem.DisplayName,
							UnitCurrency = controller.currencyName
						});
					}
				}
				resultCallback(new GetUserInventoryResult
				{
					Inventory = list2
				});
			}, delegate(PlayFabError error)
			{
				PlayFabClientAPI.GetUserInventory(request, resultCallback, errorCallback, customData, extraHeaders);
			}, null, null);
			return false;
		}

		// Token: 0x0400010E RID: 270
		public static bool enabled;
	}
}
