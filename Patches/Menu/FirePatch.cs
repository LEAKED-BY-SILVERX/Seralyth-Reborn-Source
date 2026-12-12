using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SeralythReborn.Extensions;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000055 RID: 85
	[HarmonyPatch(typeof(SIGadgetChargeBlaster), "FireProjectile")]
	public class FirePatch
	{
		// Token: 0x06000211 RID: 529 RVA: 0x00011164 File Offset: 0x0000F364
		public static void Prefix(SIGadgetChargeBlaster __instance, float firedAtChargeLevel, int fireId, Vector3 position, Quaternion rotation)
		{
			if (FirePatch.enabled && __instance.blaster.LocalEquippedOrActivated)
			{
				List<NetPlayer> infected = GameModeUtilities.InfectedList();
				IEnumerable<VRRig> enumerable = Enumerable.ToList<VRRig>(Enumerable.Where<VRRig>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal), (VRRig rig) => !infected.Contains(rig.GetPlayer())));
				Transform head = GorillaTagger.Instance.headCollider.transform;
				rotation = Quaternion.LookRotation((Enumerable.FirstOrDefault<VRRig>(Enumerable.Select(Enumerable.OrderBy(Enumerable.Select(Enumerable.Where<VRRig>(enumerable, (VRRig rig) => rig != null), (VRRig rig) => new
				{
					Rig = rig,
					ToRig = (rig.transform.position - head.position).normalized,
					Distance = Vector3.Distance(head.position, rig.transform.position)
				}), x => Vector3.Angle(head.forward, x.ToRig) + x.Distance * 0.1f), x => x.Rig)).headMesh.transform.position - position).normalized);
			}
		}

		// Token: 0x0400011E RID: 286
		public static bool enabled;
	}
}
