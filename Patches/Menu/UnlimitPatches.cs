using System;
using GorillaTagScripts;
using HarmonyLib;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000098 RID: 152
	public class UnlimitPatches
	{
		// Token: 0x04000176 RID: 374
		public static bool enabled;

		// Token: 0x020001C3 RID: 451
		[HarmonyPatch(typeof(BuilderPiece), "CanPlayerGrabPiece")]
		public class UnlimitPatch1
		{
			// Token: 0x06001054 RID: 4180 RVA: 0x000BA114 File Offset: 0x000B8314
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001C4 RID: 452
		[HarmonyPatch(typeof(BuilderPiece), "CanPlayerAttachPieceToPiece")]
		public class UnlimitPatch2
		{
			// Token: 0x06001056 RID: 4182 RVA: 0x000BA12B File Offset: 0x000B832B
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001C5 RID: 453
		[HarmonyPatch(typeof(BuilderPiecePrivatePlot), "CanPlayerAttachToPlot")]
		public class UnlimitPatch3
		{
			// Token: 0x06001058 RID: 4184 RVA: 0x000BA142 File Offset: 0x000B8342
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001C6 RID: 454
		[HarmonyPatch(typeof(BuilderPiecePrivatePlot), "CanPlayerAttachToPlot")]
		public class UnlimitPatch4
		{
			// Token: 0x0600105A RID: 4186 RVA: 0x000BA159 File Offset: 0x000B8359
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001C7 RID: 455
		[HarmonyPatch(typeof(BuilderPiecePrivatePlot), "CanPlayerGrabFromPlot")]
		public class UnlimitPatch5
		{
			// Token: 0x0600105C RID: 4188 RVA: 0x000BA170 File Offset: 0x000B8370
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001C8 RID: 456
		[HarmonyPatch(typeof(BuilderTable), "ValidateAttachPieceParams")]
		public class UnlimitPatch6
		{
			// Token: 0x0600105E RID: 4190 RVA: 0x000BA187 File Offset: 0x000B8387
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001C9 RID: 457
		[HarmonyPatch(typeof(BuilderTable), "ValidateCreatePieceParams")]
		public class UnlimitPatch7
		{
			// Token: 0x06001060 RID: 4192 RVA: 0x000BA19E File Offset: 0x000B839E
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001CA RID: 458
		[HarmonyPatch(typeof(BuilderTable), "ValidateDropPieceParams")]
		public class UnlimitPatch8
		{
			// Token: 0x06001062 RID: 4194 RVA: 0x000BA1B5 File Offset: 0x000B83B5
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001CB RID: 459
		[HarmonyPatch(typeof(BuilderTable), "ValidateDropPieceState")]
		public class UnlimitPatch9
		{
			// Token: 0x06001064 RID: 4196 RVA: 0x000BA1CC File Offset: 0x000B83CC
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001CC RID: 460
		[HarmonyPatch(typeof(BuilderTable), "ValidateFunctionalPieceState")]
		public class UnlimitPatch10
		{
			// Token: 0x06001066 RID: 4198 RVA: 0x000BA1E3 File Offset: 0x000B83E3
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001CD RID: 461
		[HarmonyPatch(typeof(BuilderTable), "ValidateGrabPieceParams")]
		public class UnlimitPatch11
		{
			// Token: 0x06001068 RID: 4200 RVA: 0x000BA1FA File Offset: 0x000B83FA
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001CE RID: 462
		[HarmonyPatch(typeof(BuilderTable), "ValidateGrabPieceState")]
		public class UnlimitPatch12
		{
			// Token: 0x0600106A RID: 4202 RVA: 0x000BA211 File Offset: 0x000B8411
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001CF RID: 463
		[HarmonyPatch(typeof(BuilderTable), "ValidateGrabPieceState")]
		public class UnlimitPatch13
		{
			// Token: 0x0600106C RID: 4204 RVA: 0x000BA228 File Offset: 0x000B8428
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001D0 RID: 464
		[HarmonyPatch(typeof(BuilderTable), "ValidatePieceWorldTransform")]
		public class UnlimitPatch14
		{
			// Token: 0x0600106E RID: 4206 RVA: 0x000BA23F File Offset: 0x000B843F
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001D1 RID: 465
		[HarmonyPatch(typeof(BuilderTable), "ValidatePieceWorldTransform")]
		public class UnlimitPatch15
		{
			// Token: 0x06001070 RID: 4208 RVA: 0x000BA256 File Offset: 0x000B8456
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001D2 RID: 466
		[HarmonyPatch(typeof(BuilderTable), "ValidatePlacePieceParams")]
		public class UnlimitPatch16
		{
			// Token: 0x06001072 RID: 4210 RVA: 0x000BA26D File Offset: 0x000B846D
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001D3 RID: 467
		[HarmonyPatch(typeof(BuilderTable), "ValidatePlacePieceState")]
		public class UnlimitPatch17
		{
			// Token: 0x06001074 RID: 4212 RVA: 0x000BA284 File Offset: 0x000B8484
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = true;
					return false;
				}
				return true;
			}
		}

		// Token: 0x020001D4 RID: 468
		[HarmonyPatch(typeof(BuilderTable), "ValidateRepelPiece")]
		public class UnlimitPatch18
		{
			// Token: 0x06001076 RID: 4214 RVA: 0x000BA29B File Offset: 0x000B849B
			public static bool Prefix(ref bool __result)
			{
				if (UnlimitPatches.enabled)
				{
					__result = false;
					return false;
				}
				return true;
			}
		}
	}
}
