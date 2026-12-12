using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Extensions;
using SeralythReborn.Menu;
using SeralythReborn.Utilities;
using UnityEngine;
using Valve.Newtonsoft.Json.Linq;

namespace SeralythReborn.Managers
{
	// Token: 0x020000BB RID: 187
	public static class AchievementManager
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x000A2FA4 File Offset: 0x000A11A4
		// (set) Token: 0x06000B13 RID: 2835 RVA: 0x000A3011 File Offset: 0x000A1211
		public static List<AchievementManager.Achievement> Achievements
		{
			get
			{
				if (AchievementManager._achievements != null)
				{
					return AchievementManager._achievements;
				}
				AchievementManager._achievements = new List<AchievementManager.Achievement>();
				foreach (string text in Directory.GetFiles("SeralythReborn/Achievements"))
				{
					if (text.EndsWith(".json"))
					{
						AchievementManager._achievements.Add(AchievementManager.Achievement.FromJObject(JObject.Parse(File.ReadAllText(text))));
					}
				}
				return AchievementManager._achievements;
			}
			set
			{
				AchievementManager._achievements = value;
			}
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x000A301C File Offset: 0x000A121C
		public static void EnterAchievementTab()
		{
			int count = AchievementManager.Achievements.Count;
			List<ButtonInfo> list = new List<ButtonInfo>();
			ButtonInfo buttonInfo = new ButtonInfo();
			buttonInfo.buttonText = "Exit Achievements";
			buttonInfo.method = delegate()
			{
				Buttons.CurrentCategoryName = "Main";
			};
			buttonInfo.isTogglable = false;
			buttonInfo.toolTip = "Returns you back to the main page.";
			list.Add(buttonInfo);
			List<ButtonInfo> list2 = list;
			if (count <= 0)
			{
				list2.Add(new ButtonInfo
				{
					buttonText = "You have no achievements.",
					label = true,
					legal = true
				});
			}
			else
			{
				for (int i = 0; i < count; i++)
				{
					AchievementManager.Achievement achievement = AchievementManager.Achievements[i];
					list2.Add(new ButtonInfo
					{
						buttonText = string.Format("Achievement{0}", i),
						overlapText = achievement.name,
						method = delegate()
						{
							Main.PromptSingle(achievement.description + "<https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/" + achievement.icon + ">", null, "Done");
						},
						isTogglable = false,
						toolTip = achievement.description,
						legal = true
					});
				}
			}
			Buttons.buttons[Buttons.GetCategory("Achievements")] = list2.ToArray();
			Buttons.CurrentCategoryName = "Achievements";
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x000A3160 File Offset: 0x000A1360
		public static bool HasAchievement(string name)
		{
			return Enumerable.Any<AchievementManager.Achievement>(AchievementManager.Achievements, (AchievementManager.Achievement a) => a.name == name);
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x000A3190 File Offset: 0x000A1390
		public static void UnlockAchievement(AchievementManager.Achievement achievement)
		{
			if (AchievementManager.HasAchievement(achievement.name))
			{
				return;
			}
			AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Menu/achievement.ogg", "Audio/Menu/achievement.ogg", delegate(AudioClip clip)
			{
				Main.Play2DAudio(clip, (float)Main.buttonClickVolume / 10f);
			});
			NotificationManager.SendNotification("<color=grey>[</color><color=purple>ACHIEVEMENT</color><color=grey>]</color> Achievement unlocked! \"" + achievement.name + "\"", -1, true);
			AchievementManager.Achievements.Add(achievement);
			File.WriteAllText("SeralythReborn/Achievements/" + achievement.name.Hash() + ".json", achievement.ToJObject().ToString());
		}

		// Token: 0x04000630 RID: 1584
		private static List<AchievementManager.Achievement> _achievements;

		// Token: 0x020002BF RID: 703
		public struct Achievement
		{
			// Token: 0x06001BBF RID: 7103 RVA: 0x000D3F64 File Offset: 0x000D2164
			public readonly JObject ToJObject()
			{
				JObject jobject = new JObject();
				jobject["name"] = this.name;
				jobject["description"] = this.description;
				jobject["icon"] = this.icon;
				return jobject;
			}

			// Token: 0x06001BC0 RID: 7104 RVA: 0x000D3FB8 File Offset: 0x000D21B8
			public static AchievementManager.Achievement FromJObject(JObject obj)
			{
				return new AchievementManager.Achievement
				{
					name = (string)obj["name"],
					description = (string)obj["description"],
					icon = (string)obj["icon"]
				};
			}

			// Token: 0x04000E7E RID: 3710
			public string name;

			// Token: 0x04000E7F RID: 3711
			public string description;

			// Token: 0x04000E80 RID: 3712
			public string icon;
		}
	}
}
