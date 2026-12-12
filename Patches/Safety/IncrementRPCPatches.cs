using System;
using HarmonyLib;
using Photon.Pun;

namespace SeralythReborn.Patches.Safety
{
	// Token: 0x02000039 RID: 57
	public class IncrementRPCPatches
	{
		// Token: 0x02000170 RID: 368
		[HarmonyPatch(typeof(VRRig), "IncrementRPC", new Type[]
		{
			typeof(PhotonMessageInfoWrapped),
			typeof(string)
		})]
		public class NoIncrementRPC
		{
			// Token: 0x06000F96 RID: 3990 RVA: 0x000B89D7 File Offset: 0x000B6BD7
			private static bool Prefix(PhotonMessageInfoWrapped info, string sourceCall)
			{
				return false;
			}
		}

		// Token: 0x02000171 RID: 369
		[HarmonyPatch(typeof(MonkeAgent), "IncrementRPCCall", new Type[]
		{
			typeof(PhotonMessageInfo),
			typeof(string)
		})]
		public class NoIncrementRPCCall
		{
			// Token: 0x06000F98 RID: 3992 RVA: 0x000B89E2 File Offset: 0x000B6BE2
			private static bool Prefix(PhotonMessageInfo info, string callingMethod = "")
			{
				return false;
			}
		}

		// Token: 0x02000172 RID: 370
		[HarmonyPatch(typeof(MonkeAgent), "IncrementRPCCallLocal")]
		public class NoIncrementRPCCallLocal
		{
			// Token: 0x06000F9A RID: 3994 RVA: 0x000B89ED File Offset: 0x000B6BED
			private static bool Prefix(PhotonMessageInfoWrapped infoWrapped, string rpcFunction)
			{
				return false;
			}
		}
	}
}
