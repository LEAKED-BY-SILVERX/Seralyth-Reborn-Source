using System;
using HarmonyLib;
using SeralythReborn.Menu;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000059 RID: 89
	[HarmonyPatch(typeof(FXSystem), "PlayFXForRig", new Type[]
	{
		typeof(FXType),
		typeof(IFXContext),
		typeof(PhotonMessageInfoWrapped)
	})]
	public class FXPatch
	{
		// Token: 0x06000218 RID: 536 RVA: 0x00011348 File Offset: 0x0000F548
		public static bool Prefix(FXType fxType, IFXContext context, PhotonMessageInfoWrapped info = default(PhotonMessageInfoWrapped))
		{
			NetPlayer sender = info.Sender;
			if (sender != null && Main.ShouldBypassChecks(sender))
			{
				context.OnPlayFX();
				return false;
			}
			return true;
		}
	}
}
