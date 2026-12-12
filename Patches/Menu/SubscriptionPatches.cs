using System;
using GorillaTagScripts;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000093 RID: 147
	public class SubscriptionPatches
	{
		// Token: 0x0400016B RID: 363
		public static bool enabled;

		// Token: 0x020001BA RID: 442
		[HarmonyPatch(typeof(SubscriptionManager), "IsLocalSubscribed")]
		public class IsLocalSubscribed
		{
			// Token: 0x06001041 RID: 4161 RVA: 0x000B9F66 File Offset: 0x000B8166
			private static bool Prefix(ref bool __result)
			{
				if (!SubscriptionPatches.enabled)
				{
					return true;
				}
				__result = true;
				return false;
			}
		}

		// Token: 0x020001BB RID: 443
		[HarmonyPatch(typeof(SubscriptionManager), "LocalSubscriptionStatus")]
		public class LocalSubscriptionStatus
		{
			// Token: 0x06001043 RID: 4163 RVA: 0x000B9F7D File Offset: 0x000B817D
			private static bool Prefix(ref SubscriptionManager.SubscriptionStatus __result)
			{
				if (!SubscriptionPatches.enabled)
				{
					return true;
				}
				__result = SubscriptionManager.SubscriptionStatus.Active;
				return false;
			}
		}

		// Token: 0x020001BC RID: 444
		[HarmonyPatch(typeof(SubscriptionManager), "LocalSubscriptionDetails")]
		public class LocalSubscriptionDetails
		{
			// Token: 0x06001045 RID: 4165 RVA: 0x000B9F94 File Offset: 0x000B8194
			private static bool Prefix(ref SubscriptionManager.SubscriptionDetails __result)
			{
				if (!SubscriptionPatches.enabled)
				{
					return true;
				}
				__result = new SubscriptionManager.SubscriptionDetails
				{
					active = true,
					daysAccrued = int.MaxValue,
					subscriptionFeatureSettings = new bool[]
					{
						true,
						true
					},
					tier = int.MaxValue,
					subscriptionActiveUntilDate = DateTime.MaxValue,
					autoRenew = true,
					autoRenewMonths = int.MaxValue
				};
				return false;
			}
		}
	}
}
