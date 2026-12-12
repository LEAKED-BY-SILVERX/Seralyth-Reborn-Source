using System;
using UnityEngine;

namespace SeralythReborn.Classes.Mods
{
	// Token: 0x02000123 RID: 291
	public class DestroyOnRest : MonoBehaviour
	{
		// Token: 0x06000E8B RID: 3723 RVA: 0x000B32EE File Offset: 0x000B14EE
		public void Start()
		{
			this.rigidbody = base.gameObject.GetComponent<Rigidbody>();
			this.Update();
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x000B3308 File Offset: 0x000B1508
		public void Update()
		{
			if (this.rigidbody.linearVelocity.magnitude < 0.01f)
			{
				Object.Destroy(base.gameObject);
			}
		}

		// Token: 0x040007C3 RID: 1987
		public Rigidbody rigidbody;
	}
}
