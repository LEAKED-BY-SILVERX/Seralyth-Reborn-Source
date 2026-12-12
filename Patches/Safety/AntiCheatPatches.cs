using System;
using HarmonyLib;
using Photon.Pun;
using SeralythReborn.Managers;
using SeralythReborn.Mods;
using UnityEngine;

namespace SeralythReborn.Patches.Safety
{
	// Token: 0x02000038 RID: 56
	public class AntiCheatPatches
	{
		// Token: 0x02000165 RID: 357
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(MonkeAgent), "SendReport")]
		public class SendReportPatch
		{
			// Token: 0x06000F80 RID: 3968 RVA: 0x000B888C File Offset: 0x000B6A8C
			private static bool Prefix(string susReason, string susId, string susNick)
			{
				if (susReason.ToLower() == "empty rig")
				{
					return false;
				}
				if (AntiCheatPatches.SendReportPatch.AntiCheatSelf || AntiCheatPatches.SendReportPatch.AntiCheatAll)
				{
					if (susId == PhotonNetwork.LocalPlayer.UserId)
					{
						NotificationManager.SendNotification("<color=grey>[</color><color=green>ANTI-CHEAT</color><color=grey>]</color> You have been reported for " + (AntiCheatPatches.SendReportPatch.AntiCheatReasonHide ? "hidden reason" : susReason) + ".", -1, true);
					}
					else if (AntiCheatPatches.SendReportPatch.AntiCheatAll)
					{
						NotificationManager.SendNotification(string.Concat(new string[]
						{
							"<color=grey>[</color><color=green>ANTI-CHEAT</color><color=grey>]</color> ",
							susNick,
							" was reported for ",
							AntiCheatPatches.SendReportPatch.AntiCheatReasonHide ? "hidden reason" : susReason,
							"."
						}), -1, true);
					}
				}
				if (AntiCheatPatches.SendReportPatch.AntiACReport)
				{
					Safety.AntiReportFRT(PhotonNetwork.LocalPlayer);
					NotificationManager.ClearAllNotifications();
					NotificationManager.SendNotification("<color=grey>[</color><color=purple>ANTI-REPORT</color><color=grey>]</color> The anti cheat attempted to report you, you have been disconnected.", -1, true);
				}
				return false;
			}

			// Token: 0x04000916 RID: 2326
			public static bool AntiCheatSelf;

			// Token: 0x04000917 RID: 2327
			public static bool AntiCheatAll;

			// Token: 0x04000918 RID: 2328
			public static bool AntiCheatReasonHide;

			// Token: 0x04000919 RID: 2329
			public static bool AntiACReport;
		}

		// Token: 0x02000166 RID: 358
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(MonkeAgent), "CloseInvalidRoom")]
		public class NoCloseInvalidRoom
		{
			// Token: 0x06000F82 RID: 3970 RVA: 0x000B8969 File Offset: 0x000B6B69
			private static bool Prefix()
			{
				return false;
			}
		}

		// Token: 0x02000167 RID: 359
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(MonkeAgent), "CheckReports")]
		public class NoCheckReports
		{
			// Token: 0x06000F84 RID: 3972 RVA: 0x000B8974 File Offset: 0x000B6B74
			private static bool Prefix()
			{
				return false;
			}
		}

		// Token: 0x02000168 RID: 360
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(MonkeAgent), "DispatchReport")]
		public class NoDispatchReport
		{
			// Token: 0x06000F86 RID: 3974 RVA: 0x000B897F File Offset: 0x000B6B7F
			private static bool Prefix()
			{
				return false;
			}
		}

		// Token: 0x02000169 RID: 361
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(MonkeAgent), "GetRPCCallTracker")]
		internal class NoGetRPCCallTracker
		{
			// Token: 0x06000F88 RID: 3976 RVA: 0x000B898A File Offset: 0x000B6B8A
			private static bool Prefix()
			{
				return false;
			}
		}

		// Token: 0x0200016A RID: 362
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(MonkeAgent), "LogErrorCount")]
		public class NoLogErrorCount
		{
			// Token: 0x06000F8A RID: 3978 RVA: 0x000B8995 File Offset: 0x000B6B95
			private static bool Prefix(string logString, string stackTrace, LogType type)
			{
				return false;
			}
		}

		// Token: 0x0200016B RID: 363
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(MonkeAgent), "QuitDelay", MethodType.Enumerator)]
		public class NoQuitDelay
		{
			// Token: 0x06000F8C RID: 3980 RVA: 0x000B89A0 File Offset: 0x000B6BA0
			private static bool Prefix()
			{
				return false;
			}
		}

		// Token: 0x0200016C RID: 364
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(GorillaGameManager), "ForceStopGame_DisconnectAndDestroy")]
		public class NoQuitOnBan
		{
			// Token: 0x06000F8E RID: 3982 RVA: 0x000B89AB File Offset: 0x000B6BAB
			private static bool Prefix()
			{
				return false;
			}
		}

		// Token: 0x0200016D RID: 365
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(MonkeAgent), "ShouldDisconnectFromRoom")]
		public class NoShouldDisconnectFromRoom
		{
			// Token: 0x06000F90 RID: 3984 RVA: 0x000B89B6 File Offset: 0x000B6BB6
			private static bool Prefix()
			{
				return false;
			}
		}

		// Token: 0x0200016E RID: 366
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(GorillaNetworkPublicTestsJoin), "GracePeriod")]
		public class GracePeriodPatch1
		{
			// Token: 0x06000F92 RID: 3986 RVA: 0x000B89C1 File Offset: 0x000B6BC1
			private static bool Prefix()
			{
				return false;
			}
		}

		// Token: 0x0200016F RID: 367
		[PatchHandler.SecurityPatch]
		[HarmonyPatch(typeof(GorillaNetworkPublicTestJoin2), "GracePeriod")]
		public class GracePeriodPatch2
		{
			// Token: 0x06000F94 RID: 3988 RVA: 0x000B89CC File Offset: 0x000B6BCC
			private static bool Prefix()
			{
				return false;
			}
		}
	}
}
