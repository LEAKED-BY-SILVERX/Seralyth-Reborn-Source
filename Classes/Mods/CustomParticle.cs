using System;
using GorillaLocomotion;
using SeralythReborn.Menu;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Classes.Mods
{
	// Token: 0x02000122 RID: 290
	public class CustomParticle : MonoBehaviour
	{
		// Token: 0x06000E88 RID: 3720 RVA: 0x000B31C4 File Offset: 0x000B13C4
		public void Awake()
		{
			this.spawnTime = Time.time;
			this.startScale = base.transform.localScale.x;
			this.renderer = (base.gameObject.GetComponent<Renderer>() ?? null);
			this.velocity = RandomUtilities.RandomVector3(Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
			this.Update();
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x000B3234 File Offset: 0x000B1434
		public void Update()
		{
			if (this.renderer != null)
			{
				this.renderer.material.color = Main.buttonColors[1].GetCurrentColor(0f);
			}
			if (Time.time > this.spawnTime + 1f)
			{
				Object.Destroy(base.gameObject);
				return;
			}
			base.transform.position += this.velocity * Time.unscaledDeltaTime;
			base.transform.localScale = Vector3.one * Mathf.Lerp(this.startScale, 0f, Time.time - this.spawnTime);
		}

		// Token: 0x040007BF RID: 1983
		public float spawnTime;

		// Token: 0x040007C0 RID: 1984
		public float startScale;

		// Token: 0x040007C1 RID: 1985
		public Renderer renderer;

		// Token: 0x040007C2 RID: 1986
		public Vector3 velocity;
	}
}
