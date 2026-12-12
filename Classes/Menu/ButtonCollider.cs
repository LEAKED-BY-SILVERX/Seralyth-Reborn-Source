using System;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using UnityEngine;

namespace SeralythReborn.Classes.Menu
{
	// Token: 0x02000127 RID: 295
	public class ButtonCollider : MonoBehaviour
	{
		// Token: 0x06000E9D RID: 3741 RVA: 0x000B39FC File Offset: 0x000B1BFC
		public void OnTriggerEnter(Collider collider)
		{
			if (Time.time <= Main.buttonCooldown || (collider != Main.buttonCollider && collider != Main.lKeyCollider && collider != Main.rKeyCollider) || Main.joystickMenu || Main.menu == null)
			{
				return;
			}
			Main.buttonCooldown = Time.time + 0.2f;
			if (this.relatedText != "Global Return")
			{
				SoundManager.Play(SoundManager.DefaultSounds["Button"], null, null, this.relatedText, false, false, false, true);
			}
			if (Main.annoyingMode && Random.Range(1, 5) == 2)
			{
				NotificationManager.SendNotification("Error", -1, true);
				return;
			}
			if (this.incremental)
			{
				Main.ToggleIncremental(this.relatedText, this.positive, true);
				return;
			}
			Main.Toggle(this.relatedText, true, false);
		}

		// Token: 0x040007DA RID: 2010
		public string relatedText;

		// Token: 0x040007DB RID: 2011
		public bool incremental;

		// Token: 0x040007DC RID: 2012
		public bool positive;
	}
}
