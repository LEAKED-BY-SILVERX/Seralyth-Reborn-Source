using System;
using System.Collections.Generic;
using GorillaGameModes;
using HarmonyLib;
using SeralythReborn.Extensions;
using SeralythReborn.Menu;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x02000094 RID: 148
	[HarmonyPatch(typeof(GameMode), "ReportTag")]
	public class TagPatch
	{
		// Token: 0x0600029C RID: 668 RVA: 0x0001275C File Offset: 0x0001095C
		private static void PlaySound(string name)
		{
			AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Fun/TagSounds/" + name + ".wav", name + ".wav", delegate(AudioClip clip)
			{
				clip.Play((float)Main.buttonClickVolume / 10f);
			});
		}

		// Token: 0x0600029D RID: 669 RVA: 0x000127A8 File Offset: 0x000109A8
		public static void Postfix(NetPlayer player)
		{
			if (TagPatch.enabled && NetworkSystem.Instance.InRoom)
			{
				if (Time.time > TagPatch.tagDelay)
				{
					TagPatch.taggedPlayers.Clear();
					TagPatch.tagCount = 0;
				}
				if (!TagPatch.taggedPlayers.Contains(player))
				{
					TagPatch.taggedPlayers.Add(player);
					TagPatch.tagCount = Math.Min(TagPatch.tagCount + 1, 7);
					TagPatch.tagDelay = Time.time + 10f;
					switch (TagPatch.tagCount)
					{
					case 1:
						if (GameModeUtilities.InfectedList().Count <= 1)
						{
							TagPatch.PlaySound("firstblood");
							return;
						}
						break;
					case 2:
						TagPatch.PlaySound("doublekill");
						return;
					case 3:
						TagPatch.PlaySound("triplekill");
						return;
					case 4:
						TagPatch.PlaySound("killingspree");
						return;
					case 5:
						TagPatch.PlaySound("wickedsick");
						return;
					case 6:
						TagPatch.PlaySound("monsterkill");
						return;
					case 7:
						TagPatch.PlaySound("rampage");
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x0400016C RID: 364
		public static readonly List<NetPlayer> taggedPlayers = new List<NetPlayer>();

		// Token: 0x0400016D RID: 365
		public static bool enabled;

		// Token: 0x0400016E RID: 366
		public static float tagDelay;

		// Token: 0x0400016F RID: 367
		public static int tagCount;
	}
}
