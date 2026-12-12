using System;
using System.Linq;
using GorillaLocomotion;
using SeralythReborn.Managers;
using SeralythReborn.Mods;
using UnityEngine;

namespace SeralythReborn.Classes.Mods
{
	// Token: 0x02000124 RID: 292
	public class PortalTrigger : MonoBehaviour
	{
		// Token: 0x06000E8E RID: 3726 RVA: 0x000B3344 File Offset: 0x000B1544
		private static bool HasAllowedComponent(Collider col)
		{
			return Enumerable.Any<Type>(PortalTrigger.allowedTypes, (Type t) => col.GetComponent(t) != null);
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x000B3374 File Offset: 0x000B1574
		public void OnTriggerEnter(Collider other)
		{
			if (other == GTPlayer.Instance.bodyCollider || other == GTPlayer.Instance.headCollider)
			{
				CoroutineManager.instance.StartCoroutine(Movement.TeleportPortal(this.destination));
				return;
			}
			if (PortalTrigger.HasAllowedComponent(other))
			{
				CoroutineManager.instance.StartCoroutine(Movement.TeleportObject(other.gameObject, this.destination));
			}
		}

		// Token: 0x040007C4 RID: 1988
		private static readonly Type[] allowedTypes = new Type[]
		{
			typeof(ThrowableBug),
			typeof(SlingshotProjectile)
		};

		// Token: 0x040007C5 RID: 1989
		public GameObject destination;
	}
}
