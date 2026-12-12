using System;
using UnityEngine;

namespace SeralythReborn.Classes.Mods
{
	// Token: 0x02000120 RID: 288
	public class ClampPosition : MonoBehaviour
	{
		// Token: 0x06000E82 RID: 3714 RVA: 0x000B311D File Offset: 0x000B131D
		public void Start()
		{
			this.Update();
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x000B3128 File Offset: 0x000B1328
		public void Update()
		{
			if (this.targetTransform == null || this.targetTransform.gameObject == null)
			{
				Object.Destroy(this);
			}
			base.transform.position = this.targetTransform.position;
			base.transform.rotation = this.targetTransform.rotation;
		}

		// Token: 0x040007BC RID: 1980
		public Transform targetTransform;
	}
}
