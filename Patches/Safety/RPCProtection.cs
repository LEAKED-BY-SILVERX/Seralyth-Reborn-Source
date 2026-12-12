using System;
using ExitGames.Client.Photon;
using HarmonyLib;
using Photon.Realtime;
using SeralythReborn.Managers;
using UnityEngine;

namespace SeralythReborn.Patches.Safety
{
	// Token: 0x0200003B RID: 59
	public class RPCProtection
	{
		// Token: 0x0200017A RID: 378
		[HarmonyPatch(typeof(LoadBalancingClient), "OpRaiseEvent")]
		public class OpRaiseEventPatch
		{
			// Token: 0x06000FAA RID: 4010 RVA: 0x000B8A58 File Offset: 0x000B6C58
			private static bool Prefix(byte eventCode, object customEventContent, RaiseEventOptions raiseEventOptions, SendOptions sendOptions)
			{
				if (!RPCProtection.OpRaiseEventPatch.enabled)
				{
					return true;
				}
				bool flag = eventCode == 200 || eventCode == 201;
				if (StealthManager.Enabled && flag && !StealthManager.TryConsumeRpc())
				{
					return false;
				}
				if (!flag)
				{
					return true;
				}
				float unscaledTime = Time.unscaledTime;
				if (unscaledTime - RPCProtection.OpRaiseEventPatch.startTime > 1f)
				{
					RPCProtection.OpRaiseEventPatch.startTime = unscaledTime;
					RPCProtection.OpRaiseEventPatch.rpcCount = 0;
				}
				RPCProtection.OpRaiseEventPatch.rpcCount++;
				return RPCProtection.OpRaiseEventPatch.rpcCount <= 500;
			}

			// Token: 0x0400091A RID: 2330
			public static bool enabled = true;

			// Token: 0x0400091B RID: 2331
			private const int MaxRPCs = 500;

			// Token: 0x0400091C RID: 2332
			internal static float startTime = Time.unscaledTime;

			// Token: 0x0400091D RID: 2333
			internal static int rpcCount = 0;
		}
	}
}
