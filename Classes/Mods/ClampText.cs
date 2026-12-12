using System;
using UnityEngine;
using UnityEngine.UI;

namespace SeralythReborn.Classes.Mods
{
	// Token: 0x02000121 RID: 289
	public class ClampText : MonoBehaviour
	{
		// Token: 0x06000E85 RID: 3717 RVA: 0x000B3190 File Offset: 0x000B1390
		public void Start()
		{
			this.currentText = base.GetComponent<Text>();
			this.LateUpdate();
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x000B31A4 File Offset: 0x000B13A4
		public void LateUpdate()
		{
			this.currentText.text = this.targetText.text;
		}

		// Token: 0x040007BD RID: 1981
		public Text currentText;

		// Token: 0x040007BE RID: 1982
		public Text targetText;
	}
}
