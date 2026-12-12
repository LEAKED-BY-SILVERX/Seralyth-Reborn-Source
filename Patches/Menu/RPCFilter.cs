using System;
using System.Collections.Generic;
using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Managers;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000088 RID: 136
	[HarmonyPatch(typeof(PhotonNetwork), "RPC", new Type[]
	{
		typeof(PhotonView),
		typeof(string),
		typeof(RpcTarget),
		typeof(Player),
		typeof(bool),
		typeof(object[])
	})]
	public class RPCFilter
	{
		// Token: 0x06000280 RID: 640 RVA: 0x00012160 File Offset: 0x00010360
		public static bool Prefix(PhotonView view, string methodName, RpcTarget target, Player player, bool encrypt, params object[] parameters)
		{
			if (RPCFilter.FilteredRPCs.Count <= 0)
			{
				return true;
			}
			try
			{
				Func<bool> func;
				if (RPCFilter.FilteredRPCs.TryGetValue(methodName, out func))
				{
					return func == null || func();
				}
			}
			catch (Exception arg)
			{
				LogManager.LogError(string.Format("Error in RPCFilter.FilteredRPCs.{0}: {1}", methodName, arg));
			}
			return true;
		}

		// Token: 0x0400015C RID: 348
		public static Dictionary<string, Func<bool>> FilteredRPCs = new Dictionary<string, Func<bool>>();
	}
}
