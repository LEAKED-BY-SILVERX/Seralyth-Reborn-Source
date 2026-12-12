using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using GorillaNetworking;
using HarmonyLib;
using PlayFab;
using PlayFab.CloudScriptModels;
using PlayFab.Internal;
using PlayFab.Json;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000041 RID: 65
	public class BanPatches
	{
		// Token: 0x04000105 RID: 261
		public static bool enabled;

		// Token: 0x020001A1 RID: 417
		[HarmonyPatch(typeof(GorillaServer), "CheckForBadName")]
		public class AutoBanPlayfabFunction
		{
			// Token: 0x06000FFA RID: 4090 RVA: 0x000B94D7 File Offset: 0x000B76D7
			public static bool Prefix(CheckForBadNameRequest request, Action<ExecuteFunctionResult> successCallback, Action<PlayFabError> errorCallback)
			{
				if (BanPatches.enabled)
				{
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
				return true;
			}
		}

		// Token: 0x020001A2 RID: 418
		[HarmonyPatch(typeof(GorillaComputer), "CheckAutoBanListForName")]
		public class CheckAutoBanListForName
		{
			// Token: 0x06000FFC RID: 4092 RVA: 0x000B9515 File Offset: 0x000B7715
			public static bool Prefix(string nameToCheck, ref bool __result)
			{
				if (BanPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}

			// Token: 0x06000FFD RID: 4093 RVA: 0x000B9524 File Offset: 0x000B7724
			public static bool CheckBanList(string nameToCheck)
			{
				nameToCheck = nameToCheck.ToLower();
				nameToCheck = new string(Array.FindAll<char>(nameToCheck.ToCharArray(), (char c) => char.IsLetterOrDigit(c)));
				foreach (string value in GorillaComputer.instance.anywhereTwoWeek)
				{
					if (nameToCheck.IndexOf(value) >= 0)
					{
						return false;
					}
				}
				foreach (string value2 in GorillaComputer.instance.anywhereOneWeek)
				{
					if (nameToCheck.IndexOf(value2) >= 0 && !nameToCheck.Contains("fagol"))
					{
						return false;
					}
				}
				string[] exactOneWeek = GorillaComputer.instance.exactOneWeek;
				for (int j = 0; j < exactOneWeek.Length; j++)
				{
					if (exactOneWeek[j] == nameToCheck)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x020001A3 RID: 419
		[HarmonyPatch(typeof(PlayFabUnityHttp), "MakeApiCall")]
		public class AntiBanCrash1
		{
			// Token: 0x06000FFF RID: 4095 RVA: 0x000B9608 File Offset: 0x000B7808
			public static bool Prefix(object reqContainerObj)
			{
				if (!BanPatches.AntiBanCrash1.enabled || reqContainerObj == null)
				{
					return true;
				}
				CallRequestContainer callRequestContainer = (CallRequestContainer)reqContainerObj;
				if (callRequestContainer.ErrorCallback != null)
				{
					BanPatches.AntiBanCrash1.<>c__DisplayClass1_0 CS$<>8__locals1 = new BanPatches.AntiBanCrash1.<>c__DisplayClass1_0();
					CS$<>8__locals1.errorCallback = callRequestContainer.ErrorCallback;
					CS$<>8__locals1.fakeError = null;
					callRequestContainer.ErrorCallback = new Action<PlayFabError>(CS$<>8__locals1.<Prefix>g__overrideError|0);
					if (!NetworkSystem.Instance.InRoom)
					{
						Task.Run(delegate()
						{
							BanPatches.AntiBanCrash1.<>c__DisplayClass1_0.<<Prefix>b__1>d <<Prefix>b__1>d;
							<<Prefix>b__1>d.<>t__builder = AsyncTaskMethodBuilder.Create();
							<<Prefix>b__1>d.<>4__this = CS$<>8__locals1;
							<<Prefix>b__1>d.<>1__state = -1;
							<<Prefix>b__1>d.<>t__builder.Start<BanPatches.AntiBanCrash1.<>c__DisplayClass1_0.<<Prefix>b__1>d>(ref <<Prefix>b__1>d);
							return <<Prefix>b__1>d.<>t__builder.Task;
						});
					}
				}
				return true;
			}

			// Token: 0x04000927 RID: 2343
			public static bool enabled;
		}

		// Token: 0x020001A4 RID: 420
		[HarmonyPatch(typeof(PlayFabWebRequest), "MakeApiCall")]
		public class AntiBanCrash2
		{
			// Token: 0x06001001 RID: 4097 RVA: 0x000B9682 File Offset: 0x000B7882
			public static bool Prefix(object reqContainerObj)
			{
				return BanPatches.AntiBanCrash1.Prefix(reqContainerObj);
			}
		}
	}
}
