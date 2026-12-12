using System;
using System.Collections.Generic;
using HarmonyLib;
using PlayFab;
using PlayFab.ClientModels;
using PlayFab.Internal;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Patches.Safety
{
	// Token: 0x0200003A RID: 58
	public class PlayFabTelemetryPatches
	{
		// Token: 0x02000173 RID: 371
		[PatchHandler.PatchOnAwake]
		[HarmonyPatch(typeof(PlayFabDeviceUtil), "SendDeviceInfoToPlayFab")]
		public class PlayfabUtil01
		{
			// Token: 0x06000F9C RID: 3996 RVA: 0x000B89F8 File Offset: 0x000B6BF8
			private static bool Prefix()
			{
				return false;
			}
		}

		// Token: 0x02000174 RID: 372
		[PatchHandler.PatchOnAwake]
		[HarmonyPatch(typeof(PlayFabClientInstanceAPI), "ReportDeviceInfo")]
		public class PlayfabUtil02
		{
			// Token: 0x06000F9E RID: 3998 RVA: 0x000B8A03 File Offset: 0x000B6C03
			private static bool Prefix()
			{
				return false;
			}
		}

		// Token: 0x02000175 RID: 373
		[PatchHandler.PatchOnAwake]
		[HarmonyPatch(typeof(PlayFabClientAPI), "ReportDeviceInfo")]
		public class PlayfabUtil03
		{
			// Token: 0x06000FA0 RID: 4000 RVA: 0x000B8A0E File Offset: 0x000B6C0E
			private static bool Prefix()
			{
				return false;
			}
		}

		// Token: 0x02000176 RID: 374
		[HarmonyPatch(typeof(PlayFabDeviceUtil), "GetAdvertIdFromUnity")]
		public class PlayfabUtil04
		{
			// Token: 0x06000FA2 RID: 4002 RVA: 0x000B8A19 File Offset: 0x000B6C19
			private static bool Prefix()
			{
				return false;
			}
		}

		// Token: 0x02000177 RID: 375
		[PatchHandler.PatchOnAwake]
		[HarmonyPatch(typeof(PlayFabClientAPI), "AttributeInstall")]
		public class PlayfabUtil05
		{
			// Token: 0x06000FA4 RID: 4004 RVA: 0x000B8A24 File Offset: 0x000B6C24
			private static bool Prefix()
			{
				return false;
			}
		}

		// Token: 0x02000178 RID: 376
		[PatchHandler.PatchOnAwake]
		[HarmonyPatch(typeof(PlayFabHttp), "InitializeScreenTimeTracker")]
		public class PlayfabUtil06
		{
			// Token: 0x06000FA6 RID: 4006 RVA: 0x000B8A2F File Offset: 0x000B6C2F
			private static bool Prefix()
			{
				return false;
			}
		}

		// Token: 0x02000179 RID: 377
		[PatchHandler.PatchOnAwake]
		[HarmonyPatch(typeof(PlayFabClientAPI), "UpdateUserTitleDisplayName")]
		public class DisplayNamePatch
		{
			// Token: 0x06000FA8 RID: 4008 RVA: 0x000B8A3A File Offset: 0x000B6C3A
			public static void Prefix(ref UpdateUserTitleDisplayNameRequest request, Action<UpdateUserTitleDisplayNameResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null)
			{
				request.DisplayName = RandomUtilities.RandomString(Random.Range(3, 12));
			}
		}
	}
}
