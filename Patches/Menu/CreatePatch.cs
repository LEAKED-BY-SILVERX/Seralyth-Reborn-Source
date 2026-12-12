using System;
using GorillaTagScripts;
using HarmonyLib;
using SeralythReborn.Mods;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200004B RID: 75
	[HarmonyPatch(typeof(BuilderTableNetworking), "PieceCreatedByShelfRPC")]
	public class CreatePatch
	{
		// Token: 0x060001FA RID: 506 RVA: 0x00010B6C File Offset: 0x0000ED6C
		private static void Postfix(int pieceType, int pieceId)
		{
			if (CreatePatch.enabled && CreatePatch.pieceTypeSearch == pieceType)
			{
				Fun.pieceId = pieceId;
				CreatePatch.enabled = false;
			}
		}

		// Token: 0x04000110 RID: 272
		public static bool enabled;

		// Token: 0x04000111 RID: 273
		public static int pieceTypeSearch;
	}
}
