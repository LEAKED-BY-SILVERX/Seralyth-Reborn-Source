using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000050 RID: 80
	[HarmonyPatch(typeof(GameEntityManager), "TryGrabLocal")]
	public class EntityGrabPatch
	{
		// Token: 0x06000206 RID: 518 RVA: 0x00010DFC File Offset: 0x0000EFFC
		public static bool Prefix(GameEntityManager __instance, Vector3 handPosition, bool isLeftHand, Vector3 closestPointOnBoundingBox, ref GameEntityId __result)
		{
			if (EntityGrabPatch.enabled)
			{
				List<GameEntity> entities = __instance.entities;
				GameEntityId gameEntityId = GameEntityId.Invalid;
				float num = float.MaxValue;
				for (int i = 0; i < entities.Count; i++)
				{
					GameEntity gameEntity = entities[i];
					if (gameEntity != null && __instance.ValidateGrab(gameEntity, NetworkSystem.Instance.LocalPlayer.ActorNumber, isLeftHand))
					{
						double num2 = 16.0;
						float sqrMagnitude = (handPosition - gameEntity.transform.position).sqrMagnitude;
						if ((double)sqrMagnitude < num2 && sqrMagnitude < num)
						{
							gameEntityId = gameEntity.id;
							num = sqrMagnitude;
						}
					}
				}
				__result = gameEntityId;
				return false;
			}
			return true;
		}

		// Token: 0x0400011C RID: 284
		public static bool enabled;
	}
}
