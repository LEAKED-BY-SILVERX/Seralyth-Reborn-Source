using System;
using System.Collections.Generic;
using System.IO;
using Photon.Pun;
using UnityEngine;

namespace SeralythReborn.Managers
{
	// Token: 0x020000C7 RID: 199
	public static class StealthManager
	{
		// Token: 0x06000B9F RID: 2975 RVA: 0x000AAEEC File Offset: 0x000A90EC
		public static void Tick()
		{
			if (!StealthManager.prefsLoaded)
			{
				StealthManager.prefsLoaded = true;
				StealthManager.LoadPreference();
			}
			if (!StealthManager.Enabled)
			{
				return;
			}
			float unscaledTime = Time.unscaledTime;
			if (unscaledTime < StealthManager.nextReassert)
			{
				return;
			}
			StealthManager.nextReassert = unscaledTime + 5f;
			StealthManager.Reassert();
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x000AAF34 File Offset: 0x000A9134
		public static void Reassert()
		{
			if (!StealthManager.Enabled)
			{
				return;
			}
			try
			{
				if (!(NetworkSystem.Instance == null) && NetworkSystem.Instance.InRoom)
				{
					MonkeAgent instance = MonkeAgent.instance;
					if (instance != null)
					{
						instance.rpcErrorMax = int.MaxValue;
						instance.rpcCallLimit = int.MaxValue;
						instance.logErrorMax = int.MaxValue;
						Dictionary<string, Dictionary<string, MonkeAgent.RPCCallTracker>> userRPCCalls = instance.userRPCCalls;
						if (userRPCCalls != null)
						{
							userRPCCalls.Clear();
						}
					}
					PhotonNetwork.MaxResendsBeforeDisconnect = int.MaxValue;
					PhotonNetwork.QuickResends = int.MaxValue;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x000AAFD4 File Offset: 0x000A91D4
		public static bool TryConsumeRpc()
		{
			if (!StealthManager.Enabled)
			{
				return true;
			}
			float unscaledTime = Time.unscaledTime;
			StealthManager.rpcTokens = Mathf.Min(180f, StealthManager.rpcTokens + (unscaledTime - StealthManager.rpcTimestamp) * 110f);
			StealthManager.rpcTimestamp = unscaledTime;
			if (StealthManager.rpcTokens < 1f)
			{
				return false;
			}
			StealthManager.rpcTokens -= 1f;
			return true;
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x000AB037 File Offset: 0x000A9237
		public static void SetEnabled(bool value)
		{
			StealthManager.Enabled = value;
			StealthManager.SavePreference();
			if (!value)
			{
				return;
			}
			StealthManager.Reassert();
			StealthManager.rpcTokens = 180f;
			StealthManager.rpcTimestamp = Time.unscaledTime;
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x000AB061 File Offset: 0x000A9261
		private static string PreferencePath
		{
			get
			{
				return Path.Combine("SeralythReborn", "SeralythReborn_Stealth.txt");
			}
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x000AB074 File Offset: 0x000A9274
		private static void LoadPreference()
		{
			try
			{
				if (File.Exists(StealthManager.PreferencePath))
				{
					StealthManager.Enabled = (File.ReadAllText(StealthManager.PreferencePath).Trim() != "off");
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x000AB0C0 File Offset: 0x000A92C0
		private static void SavePreference()
		{
			try
			{
				Directory.CreateDirectory("SeralythReborn");
				File.WriteAllText(StealthManager.PreferencePath, StealthManager.Enabled ? "on" : "off");
			}
			catch
			{
			}
		}

		// Token: 0x0400069B RID: 1691
		public static bool Enabled = true;

		// Token: 0x0400069C RID: 1692
		private const float RpcRefillPerSecond = 110f;

		// Token: 0x0400069D RID: 1693
		private const float RpcBurst = 180f;

		// Token: 0x0400069E RID: 1694
		private const float ReassertIntervalSeconds = 5f;

		// Token: 0x0400069F RID: 1695
		private static float rpcTokens = 180f;

		// Token: 0x040006A0 RID: 1696
		private static float rpcTimestamp = Time.unscaledTime;

		// Token: 0x040006A1 RID: 1697
		private static float nextReassert;

		// Token: 0x040006A2 RID: 1698
		private static bool prefsLoaded;
	}
}
