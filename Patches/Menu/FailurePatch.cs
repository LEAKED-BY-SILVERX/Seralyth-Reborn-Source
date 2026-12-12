using System;
using GorillaNetworking;
using HarmonyLib;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Managers;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000054 RID: 84
	[HarmonyPatch(typeof(GorillaComputer), "GeneralFailureMessage")]
	public class FailurePatch
	{
		// Token: 0x0600020F RID: 527 RVA: 0x0001112E File Offset: 0x0000F32E
		public static void Prefix(string failMessage)
		{
			if (ServerData.ServerDataEnabled && failMessage.ToLower().Contains("your account"))
			{
				CoroutineManager.instance.StartCoroutine(ServerData.ReportFailureMessage(failMessage));
			}
		}
	}
}
