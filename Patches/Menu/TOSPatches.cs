using System;
using System.Threading.Tasks;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000097 RID: 151
	public class TOSPatches
	{
		// Token: 0x04000175 RID: 373
		public static bool enabled;

		// Token: 0x020001BE RID: 446
		[HarmonyPatch(typeof(LegalAgreements), "Update")]
		public class Update
		{
			// Token: 0x0600104A RID: 4170 RVA: 0x000BA03F File Offset: 0x000B823F
			private static bool Prefix(LegalAgreements __instance)
			{
				if (TOSPatches.enabled)
				{
					ControllerInputPoller.instance.leftControllerPrimary2DAxis.y = -1f;
					__instance.scrollSpeed = 10f;
					__instance._maxScrollSpeed = 10f;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001BF RID: 447
		[HarmonyPatch(typeof(ModIOTermsOfUse_v1), "PostUpdate")]
		public class PostUpdateModIO
		{
			// Token: 0x0600104C RID: 4172 RVA: 0x000BA07F File Offset: 0x000B827F
			private static bool Prefix(ModIOTermsOfUse_v1 __instance)
			{
				if (TOSPatches.enabled)
				{
					__instance.TurnPage(999);
					ControllerInputPoller.instance.leftControllerPrimary2DAxis.y = -1f;
					__instance.holdTime = 0.1f;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001C0 RID: 448
		[HarmonyPatch(typeof(AgeSlider), "PostUpdate")]
		public class PostUpdateAgeSlider
		{
			// Token: 0x0600104E RID: 4174 RVA: 0x000BA0BF File Offset: 0x000B82BF
			private static bool Prefix(AgeSlider __instance)
			{
				if (TOSPatches.enabled)
				{
					__instance._currentAge = 21;
					__instance.holdTime = 0.1f;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001C1 RID: 449
		[HarmonyPatch(typeof(PrivateUIRoom), "StartOverlay")]
		public class StartOverlay
		{
			// Token: 0x06001050 RID: 4176 RVA: 0x000BA0E6 File Offset: 0x000B82E6
			private static bool Prefix()
			{
				return !TOSPatches.enabled;
			}
		}

		// Token: 0x020001C2 RID: 450
		[HarmonyPatch(typeof(KIDManager), "UseKID")]
		public class UseKID
		{
			// Token: 0x06001052 RID: 4178 RVA: 0x000BA0F8 File Offset: 0x000B82F8
			private static bool Prefix(ref Task<bool> __result)
			{
				if (!TOSPatches.enabled)
				{
					return true;
				}
				__result = Task.FromResult<bool>(false);
				return false;
			}
		}
	}
}
