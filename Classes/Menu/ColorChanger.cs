using System;
using GorillaExtensions;
using SeralythReborn.Menu;
using UnityEngine;

namespace SeralythReborn.Classes.Menu
{
	// Token: 0x0200012A RID: 298
	public class ColorChanger : MonoBehaviour
	{
		// Token: 0x06000EA7 RID: 3751 RVA: 0x000B3E47 File Offset: 0x000B2047
		public void Start()
		{
			if (this.colors == null)
			{
				Object.Destroy(this);
				return;
			}
			this.targetRenderer = base.GetComponent<Renderer>();
			if (this.colors.IsFlat())
			{
				this.Update();
				Object.Destroy(this);
				return;
			}
			this.Update();
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x000B3E84 File Offset: 0x000B2084
		public void Update()
		{
			this.targetRenderer.enabled = (this.overrideTransparency ?? (!this.colors.transparent));
			if (this.colors.transparent)
			{
				return;
			}
			if (!Main.dynamicGradients)
			{
				this.targetRenderer.sharedMaterial.color = this.colors.GetCurrentColor(0f);
			}
			else if (this.colors.IsFlat())
			{
				this.targetRenderer.sharedMaterial.color = this.colors.GetColor(0);
			}
			else if (this.targetRenderer.sharedMaterial.shader.name != "Universal Render Pipeline/Unlit" && this.targetRenderer.sharedMaterial.mainTexture == null)
			{
				this.targetRenderer.material = new Material(Shader.Find("Universal Render Pipeline/Unlit"))
				{
					mainTexture = Main.GetGradientTexture(this.colors.GetColor(0), this.colors.GetColor(1))
				};
				if (Main.scrollingGradients)
				{
					base.gameObject.GetOrAddComponent<ScrollMaterial>();
				}
			}
			if (!Main.transparentMenu)
			{
				return;
			}
			Color color = this.targetRenderer.sharedMaterial.color;
			color.a = 0.5f;
			this.targetRenderer.material.color = color;
		}

		// Token: 0x040007F7 RID: 2039
		public Renderer targetRenderer;

		// Token: 0x040007F8 RID: 2040
		public ExtGradient colors;

		// Token: 0x040007F9 RID: 2041
		public bool? overrideTransparency;
	}
}
