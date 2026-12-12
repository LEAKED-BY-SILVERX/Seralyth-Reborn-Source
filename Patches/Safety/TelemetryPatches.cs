using System;
using System.Collections.Generic;
using HarmonyLib;
using JetBrains.Annotations;
using Liv.Lck.Telemetry;
using PlayFab;
using PlayFab.EventsModels;
using SeralythReborn.Managers;

namespace SeralythReborn.Patches.Safety
{
	// Token: 0x0200003D RID: 61
	public class TelemetryPatches
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x00010204 File Offset: 0x0000E404
		private static bool Blocked
		{
			get
			{
				return TelemetryPatches.enabled || StealthManager.Enabled;
			}
		}

		// Token: 0x040000FE RID: 254
		public static bool enabled = true;

		// Token: 0x0200017D RID: 381
		[PatchHandler.PatchOnAwake]
		[HarmonyPatch(typeof(GorillaTelemetry), "EnqueueTelemetryEvent")]
		public class EnqueueTelemetryEvent
		{
			// Token: 0x06000FB1 RID: 4017 RVA: 0x000B8B49 File Offset: 0x000B6D49
			private static bool Prefix(string eventName, object content, [CanBeNull] string[] customTags = null)
			{
				return !TelemetryPatches.Blocked;
			}
		}

		// Token: 0x0200017E RID: 382
		[PatchHandler.PatchOnAwake]
		[HarmonyPatch(typeof(GorillaTelemetry), "FlushMothershipTelemetry")]
		public class FlushMothershipTelemetry
		{
			// Token: 0x06000FB3 RID: 4019 RVA: 0x000B8B5B File Offset: 0x000B6D5B
			private static bool Prefix()
			{
				return !TelemetryPatches.Blocked;
			}
		}

		// Token: 0x0200017F RID: 383
		[PatchHandler.PatchOnAwake]
		[HarmonyPatch(typeof(LckTelemetryClient), "SendTelemetry")]
		public class SendTelemetry
		{
			// Token: 0x06000FB5 RID: 4021 RVA: 0x000B8B6D File Offset: 0x000B6D6D
			private static bool Prefix(LckTelemetryEvent lckTelemetryEvent)
			{
				return !TelemetryPatches.Blocked;
			}
		}

		// Token: 0x02000180 RID: 384
		[PatchHandler.PatchOnAwake]
		[HarmonyPatch(typeof(PlayFabEventsAPI), "WriteTelemetryEvents")]
		public class WriteTelemetryEvents
		{
			// Token: 0x06000FB7 RID: 4023 RVA: 0x000B8B7F File Offset: 0x000B6D7F
			private static bool Prefix(WriteEventsRequest request, Action<WriteEventsResponse> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null)
			{
				return !TelemetryPatches.Blocked;
			}
		}
	}
}
