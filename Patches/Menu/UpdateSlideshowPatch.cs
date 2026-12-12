using System;
using HarmonyLib;
using SeralythReborn.Classes.Mods;
using TMPro;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200009A RID: 154
	[HarmonyPatch(typeof(NewMapsDisplay), "UpdateSlideshow")]
	public static class UpdateSlideshowPatch
	{
		// Token: 0x060002AC RID: 684 RVA: 0x00012BCC File Offset: 0x00010DCC
		public static bool Prefix(NewMapsDisplay __instance)
		{
			if (VirtualStumpAd.Instance == null)
			{
				return true;
			}
			__instance.mapImage = VirtualStumpAd.SpriteRenderer;
			__instance.mapInfoTMP = VirtualStumpAd.MapInfoText.GetComponent<TextMeshPro>();
			return __instance.mapImage != null && __instance.mapImage.gameObject != null;
		}
	}
}
