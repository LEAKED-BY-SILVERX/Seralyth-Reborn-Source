using System;
using UnityEngine;
using UnityEngine.UI;

namespace SeralythReborn.Classes.Menu
{
	// Token: 0x02000132 RID: 306
	public class UIColorChanger : MonoBehaviour
	{
		// Token: 0x06000EF3 RID: 3827 RVA: 0x000B586C File Offset: 0x000B3A6C
		public void Start()
		{
			if (this.colors == null)
			{
				Object.Destroy(this);
				return;
			}
			this.targetGraphic = base.gameObject.GetComponent<MaskableGraphic>();
			if (this.colors.IsFlat())
			{
				this.Update();
				Object.Destroy(this);
				return;
			}
			this.Update();
		}

		// Token: 0x06000EF4 RID: 3828 RVA: 0x000B58B9 File Offset: 0x000B3AB9
		public void Update()
		{
			this.targetGraphic.color = this.colors.GetCurrentColor(0f);
		}

		// Token: 0x04000834 RID: 2100
		public MaskableGraphic targetGraphic;

		// Token: 0x04000835 RID: 2101
		public ExtGradient colors;
	}
}
