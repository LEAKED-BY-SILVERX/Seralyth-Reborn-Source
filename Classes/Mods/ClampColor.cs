using System;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Managers;
using UnityEngine;

namespace SeralythReborn.Classes.Mods
{
	// Token: 0x0200011F RID: 287
	public class ClampColor : MonoBehaviour
	{
		// Token: 0x06000E7F RID: 3711 RVA: 0x000B3008 File Offset: 0x000B1208
		public void Start()
		{
			ColorChanger component = this.targetRenderer.gameObject.GetComponent<ColorChanger>();
			if (component != null)
			{
				component.Start();
			}
			this.gameObjectRenderer = base.GetComponent<Renderer>();
			this.Update();
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x000B3038 File Offset: 0x000B1238
		public void Update()
		{
			if (this.gameObjectRenderer.sharedMaterial.shader != this.targetRenderer.sharedMaterial.shader)
			{
				LogManager.Log("Creating new material");
				this.gameObjectRenderer.material = new Material(this.targetRenderer.sharedMaterial.shader);
			}
			if (this.targetRenderer.sharedMaterial.mainTexture != null && this.gameObjectRenderer.sharedMaterial.mainTexture != this.targetRenderer.sharedMaterial.mainTexture)
			{
				this.gameObjectRenderer.material.mainTexture = this.targetRenderer.sharedMaterial.mainTexture;
			}
			this.gameObjectRenderer.material.color = this.targetRenderer.sharedMaterial.color;
		}

		// Token: 0x040007BA RID: 1978
		public Renderer gameObjectRenderer;

		// Token: 0x040007BB RID: 1979
		public Renderer targetRenderer;
	}
}
