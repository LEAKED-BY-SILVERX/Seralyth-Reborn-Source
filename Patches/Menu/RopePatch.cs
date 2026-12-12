using System;
using GorillaLocomotion.Gameplay;
using HarmonyLib;
using UnityEngine;
using UnityEngine.XR;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000087 RID: 135
	[HarmonyPatch(typeof(GorillaRopeSwing), "AttachLocalPlayer")]
	public class RopePatch
	{
		// Token: 0x0600027D RID: 637 RVA: 0x0001212B File Offset: 0x0001032B
		public static void Prefix(XRNode xrNode, Transform grabbedBone, Vector3 offset, ref Vector3 velocity)
		{
			if (RopePatch.enabled)
			{
				velocity *= RopePatch.amplifier;
			}
		}

		// Token: 0x0400015A RID: 346
		public static bool enabled;

		// Token: 0x0400015B RID: 347
		public static float amplifier = 5f;
	}
}
