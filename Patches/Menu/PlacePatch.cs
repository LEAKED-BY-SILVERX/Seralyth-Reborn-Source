using System;
using GorillaTagScripts;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000077 RID: 119
	[HarmonyPatch(typeof(BuilderTable), "RequestPlacePiece")]
	public class PlacePatch
	{
		// Token: 0x06000256 RID: 598 RVA: 0x00011A36 File Offset: 0x0000FC36
		private static void Postfix(BuilderPiece piece, BuilderPiece attachPiece, sbyte bumpOffsetX, sbyte bumpOffsetZ, byte twist, BuilderPiece parentPiece, int attachIndex, int parentAttachIndex)
		{
			PlacePatch._piece = piece;
			PlacePatch._bumpOffsetX = bumpOffsetX;
			PlacePatch._bumpOffsetZ = bumpOffsetZ;
			PlacePatch._twist = twist;
			PlacePatch._parentPiece = parentPiece;
			PlacePatch._attachIndex = attachIndex;
			PlacePatch._parentAttachIndex = parentAttachIndex;
		}

		// Token: 0x0400013C RID: 316
		public static BuilderPiece _piece;

		// Token: 0x0400013D RID: 317
		public static sbyte _bumpOffsetX;

		// Token: 0x0400013E RID: 318
		public static sbyte _bumpOffsetZ;

		// Token: 0x0400013F RID: 319
		public static byte _twist;

		// Token: 0x04000140 RID: 320
		public static BuilderPiece _parentPiece;

		// Token: 0x04000141 RID: 321
		public static int _attachIndex;

		// Token: 0x04000142 RID: 322
		public static int _parentAttachIndex;
	}
}
