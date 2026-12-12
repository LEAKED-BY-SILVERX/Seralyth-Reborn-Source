using System;
using GorillaNetworking;
using HarmonyLib;
using PlayFab;
using PlayFab.CloudScriptModels;
using PlayFab.Json;
using SeralythReborn.Managers;

namespace SeralythReborn.Patches.Safety
{
	// Token: 0x0200003C RID: 60
	public class StealthPatches
	{
		// Token: 0x0200017B RID: 379
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(GorillaComputer), "CheckAutoBanListForName")]
		public class StealthNameCheck
		{
			// Token: 0x06000FAD RID: 4013 RVA: 0x000B8AF4 File Offset: 0x000B6CF4
			private static bool Prefix(ref bool __result)
			{
				if (!StealthManager.Enabled)
				{
					return true;
				}
				__result = true;
				return false;
			}
		}

		// Token: 0x0200017C RID: 380
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(GorillaServer), "CheckForBadName")]
		public class StealthBadNameCheck
		{
			// Token: 0x06000FAF RID: 4015 RVA: 0x000B8B0B File Offset: 0x000B6D0B
			private static bool Prefix(CheckForBadNameRequest request, Action<ExecuteFunctionResult> successCallback, Action<PlayFabError> errorCallback)
			{
				if (!StealthManager.Enabled)
				{
					return true;
				}
				if (successCallback != null)
				{
					successCallback(new ExecuteFunctionResult
					{
						FunctionResult = new JsonObject
						{
							{
								"result",
								0
							}
						}
					});
				}
				return false;
			}
		}
	}
}
