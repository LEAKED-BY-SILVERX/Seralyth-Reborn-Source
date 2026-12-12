using System;
using System.Collections.Generic;
using SeralythReborn.Menu;
using UnityEngine;

namespace SeralythReborn.Classes.Menu
{
	// Token: 0x0200012D RID: 301
	public class KeyboardKey : MonoBehaviour
	{
		// Token: 0x06000EC3 RID: 3779 RVA: 0x000B471F File Offset: 0x000B291F
		public void Start()
		{
			KeyboardKey.keyLookupDictionary[base.gameObject.name] = this;
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x000B4738 File Offset: 0x000B2938
		public void OnTriggerEnter(Collider collider)
		{
			if ((collider != Main.lKeyCollider && collider != Main.rKeyCollider) || Main.menu == null || Time.time <= KeyboardKey.delay)
			{
				return;
			}
			if (!Buttons.GetIndex("Disable Keyboard Delay").enabled)
			{
				KeyboardKey.delay = Time.time + 0.1f;
			}
			if (Main.doButtonsVibrate)
			{
				GorillaTagger.Instance.StartVibration(collider == Main.lKeyCollider, GorillaTagger.Instance.tagHapticStrength / 2f, GorillaTagger.Instance.tagHapticDuration / 2f);
			}
			VRRig.LocalRig.PlayHandTapLocal(66, collider == Main.lKeyCollider, (float)Main.buttonClickVolume / 10f);
			Main.PressKeyboardKey(this.key);
		}

		// Token: 0x0400080D RID: 2061
		public static readonly Dictionary<string, KeyboardKey> keyLookupDictionary = new Dictionary<string, KeyboardKey>();

		// Token: 0x0400080E RID: 2062
		public string key;

		// Token: 0x0400080F RID: 2063
		public static float delay;
	}
}
