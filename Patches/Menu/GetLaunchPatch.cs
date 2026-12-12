using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using SeralythReborn.Extensions;
using SeralythReborn.Menu;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200005A RID: 90
	[HarmonyPatch(typeof(Slingshot), "GetLaunchVelocity")]
	public class GetLaunchPatch
	{
		// Token: 0x0600021A RID: 538 RVA: 0x00011378 File Offset: 0x0000F578
		public static void Postfix(Slingshot __instance, ref Vector3 __result)
		{
			if (GetLaunchPatch.enabled)
			{
				if (__instance.InLeftHand() ? (Main.leftTrigger > 0.5f) : (Main.rightTrigger > 0.5f))
				{
					return;
				}
				List<NetPlayer> infected = GameModeUtilities.InfectedList();
				IEnumerable<VRRig> enumerable = Enumerable.ToList<VRRig>(Enumerable.Where<VRRig>(Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal), (VRRig rig) => !infected.Contains(rig.GetPlayer())));
				Transform head = GorillaTagger.Instance.headCollider.transform;
				VRRig vrrig = Enumerable.FirstOrDefault<VRRig>(Enumerable.Select(Enumerable.OrderBy(Enumerable.Select(Enumerable.Where<VRRig>(enumerable, (VRRig rig) => rig != null), (VRRig rig) => new
				{
					Rig = rig,
					ToRig = (rig.transform.position - head.position).normalized,
					Distance = Vector3.Distance(head.position, rig.transform.position)
				}), x => Vector3.Angle(head.forward, x.ToRig) + x.Distance * 0.1f), x => x.Rig));
				if (vrrig == null)
				{
					return;
				}
				__result = GetLaunchPatch.CalcMinSpeed(__instance.center.transform.position, vrrig);
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x000114B0 File Offset: 0x0000F6B0
		private static Vector3 CalcMinSpeed(Vector3 origin, VRRig targetRig)
		{
			Vector3 position = targetRig.headMesh.transform.position;
			Vector3 a = targetRig.LatestVelocity();
			a.y /= 3f;
			Vector3 vector = position - origin;
			Vector3 vector2 = new Vector3(vector.x, 0f, vector.z);
			float num = -Physics.gravity.y;
			float magnitude = vector2.magnitude;
			float num2 = 20f;
			float d = magnitude / num2;
			vector = position + a * d - origin;
			vector2 = new Vector3(vector.x, 0f, vector.z);
			float y = vector.y;
			magnitude = vector2.magnitude;
			float speed = Mathf.Sqrt(num * (y + Mathf.Sqrt(magnitude * magnitude + y * y))) * 2.5f;
			return GetLaunchPatch.CalcVelocity(vector, speed);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00011590 File Offset: 0x0000F790
		private static Vector3 CalcVelocity(Vector3 displacement, float speed)
		{
			Vector3 vector = new Vector3(displacement.x, 0f, displacement.z);
			float magnitude = vector.magnitude;
			float y = displacement.y;
			float num = -Physics.gravity.y;
			float num2 = speed * speed;
			float num3 = num2 * num2 - num * (num * magnitude * magnitude + 2f * y * num2);
			if (num3 <= 0f)
			{
				return displacement.normalized * speed;
			}
			float num4 = Mathf.Sqrt(num3);
			float f = Mathf.Atan((num2 - num4) / (num * magnitude));
			return vector.normalized * Mathf.Cos(f) * speed + Vector3.up * Mathf.Sin(f) * speed;
		}

		// Token: 0x04000123 RID: 291
		public static bool enabled;
	}
}
