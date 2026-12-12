using System;
using UnityEngine;

namespace SeralythReborn.Extensions
{
	// Token: 0x0200011A RID: 282
	public static class SlingshotExtensions
	{
		// Token: 0x06000E42 RID: 3650 RVA: 0x000B2574 File Offset: 0x000B0774
		public static Vector3 GetTrueLaunchPosition(this Slingshot slingshot)
		{
			return slingshot.drawingHand.transform.position + (slingshot.centerOrigin.position - slingshot.drawingHand.transform.position).normalized * (EquipmentInteractor.instance.grabRadius - slingshot.dummyProjectileColliderRadius) * (slingshot.dummyProjectileInitialScale * Mathf.Abs(slingshot.transform.lossyScale.x));
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x000B25F8 File Offset: 0x000B07F8
		public static Vector3 GetNetworkedLaunchVelocity(this Slingshot slingshot)
		{
			float d = Mathf.Abs(slingshot.transform.lossyScale.x);
			Vector3 a = slingshot.centerOrigin.position - slingshot.center.position;
			a /= d;
			Vector3 a2 = Mathf.Min(slingshot.springConstant * slingshot.maxDraw, a.magnitude * slingshot.springConstant) * a.normalized * d;
			Vector3 b = slingshot.myRig.LatestVelocity();
			return a2 + b;
		}
	}
}
