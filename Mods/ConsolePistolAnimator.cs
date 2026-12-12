using System;
using SeralythReborn.Menu;
using UnityEngine;

namespace SeralythReborn.Mods
{
	// Token: 0x0200009F RID: 159
	internal sealed class ConsolePistolAnimator : MonoBehaviour
	{
		// Token: 0x060003AF RID: 943 RVA: 0x0001B2B0 File Offset: 0x000194B0
		private void Awake()
		{
			this.animator = base.GetComponentInChildren<Animator>(true);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0001B2C0 File Offset: 0x000194C0
		private void Update()
		{
			if (this.animator == null)
			{
				return;
			}
			bool rightTriggerPressed = Main.rightTriggerPressed;
			if (rightTriggerPressed == this.lastPressed)
			{
				return;
			}
			this.lastPressed = rightTriggerPressed;
			try
			{
				this.animator.CrossFadeInFixedTime(rightTriggerPressed ? "Shoot" : "Default", 0.05f);
			}
			catch
			{
			}
		}

		// Token: 0x040001C7 RID: 455
		private Animator animator;

		// Token: 0x040001C8 RID: 456
		private bool lastPressed;
	}
}
