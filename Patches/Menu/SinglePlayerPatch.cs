using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HarmonyLib;
using Photon.Pun;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200008E RID: 142
	[HarmonyPatch(typeof(NetworkSystemPUN), "InternalDisconnect")]
	public class SinglePlayerPatch
	{
		// Token: 0x0600028F RID: 655 RVA: 0x00012587 File Offset: 0x00010787
		private static bool Prefix(NetworkSystemPUN __instance, ref Task __result)
		{
			if (!SinglePlayerPatch.enabled)
			{
				return true;
			}
			__instance.internalState = NetworkSystemPUN.InternalState.Internal_Disconnecting;
			PhotonNetwork.Disconnect();
			Object.Destroy(__instance.VoiceNetworkObject);
			__instance.UpdatePlayers();
			__instance.SinglePlayerStarted();
			__result = SinglePlayerPatch.InternalDisconnect(__instance);
			return false;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x000125C0 File Offset: 0x000107C0
		private static Task InternalDisconnect(NetworkSystemPUN instance)
		{
			SinglePlayerPatch.<InternalDisconnect>d__2 <InternalDisconnect>d__;
			<InternalDisconnect>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<InternalDisconnect>d__.instance = instance;
			<InternalDisconnect>d__.<>1__state = -1;
			<InternalDisconnect>d__.<>t__builder.Start<SinglePlayerPatch.<InternalDisconnect>d__2>(ref <InternalDisconnect>d__);
			return <InternalDisconnect>d__.<>t__builder.Task;
		}

		// Token: 0x04000160 RID: 352
		public static bool enabled;
	}
}
