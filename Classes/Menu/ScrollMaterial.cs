using System;
using SeralythReborn.Menu;
using UnityEngine;

namespace SeralythReborn.Classes.Menu
{
	// Token: 0x02000130 RID: 304
	public class ScrollMaterial : MonoBehaviour
	{
		// Token: 0x06000EEB RID: 3819 RVA: 0x000B577E File Offset: 0x000B397E
		private void Awake()
		{
			this.renderer = base.GetComponent<Renderer>();
			this.mat = this.renderer.material;
			this.Update();
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x000B57A4 File Offset: 0x000B39A4
		private void Update()
		{
			float num = Main.slowFadeColors ? (Time.time / 10f) : Time.time;
			Vector4 value = new Vector4(1f, 1f, num, num);
			this.mat.SetVector("_BaseMap_ST", value);
		}

		// Token: 0x0400082A RID: 2090
		private Renderer renderer;

		// Token: 0x0400082B RID: 2091
		private Material mat;
	}
}
