using System;
using HarmonyLib;
using UnityEngine.XR.Interaction.Toolkit;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000057 RID: 87
	[HarmonyPatch(typeof(VRRig), "PackCompetitiveData")]
	public class FPSPatch
	{
		// Token: 0x06000214 RID: 532 RVA: 0x00011294 File Offset: 0x0000F494
		public static void Postfix(ref short __result)
		{
			if (FPSPatch.enabled)
			{
				GorillaSnapTurn gorillaSnapTurningComp = VRRig.LocalRig.GorillaSnapTurningComp;
				int num = 0;
				if (gorillaSnapTurningComp != null)
				{
					VRRig.LocalRig.turnFactor = gorillaSnapTurningComp.turnFactor;
					VRRig.LocalRig.turnType = gorillaSnapTurningComp.turnType;
					if (!(gorillaSnapTurningComp.turnType == "SNAP"))
					{
						if (gorillaSnapTurningComp.turnType == "SMOOTH")
						{
							num = 2;
						}
					}
					else
					{
						num = 1;
					}
					num *= 10;
					num += gorillaSnapTurningComp.turnFactor;
				}
				__result = (short)(FPSPatch.spoofFPSValue + (num << 8));
			}
		}

		// Token: 0x04000120 RID: 288
		public static bool enabled;

		// Token: 0x04000121 RID: 289
		public static int spoofFPSValue;
	}
}
