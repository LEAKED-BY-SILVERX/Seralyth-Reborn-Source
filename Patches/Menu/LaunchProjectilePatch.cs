using System;
using HarmonyLib;
using SeralythReborn.Extensions;
using SeralythReborn.Menu;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000067 RID: 103
	[HarmonyPatch(typeof(ProjectileWeapon), "LaunchProjectile")]
	public class LaunchProjectilePatch
	{
		// Token: 0x06000236 RID: 566 RVA: 0x000117C0 File Offset: 0x0000F9C0
		public static void Prefix(ProjectileWeapon __instance)
		{
			if (LaunchProjectilePatch.enabled)
			{
				GorillaTagger.Instance.rigidbody.linearVelocity = __instance.GetLaunchVelocity();
				if (Main.dynamicSounds)
				{
					AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Fun/AngryBirds/launch.ogg", "Audio/Mods/Fun/AngryBirds/launch.ogg", delegate(AudioClip clip)
					{
						clip.Play((float)Main.buttonClickVolume / 10f);
					});
				}
			}
		}

		// Token: 0x0400012F RID: 303
		public static bool enabled;
	}
}
