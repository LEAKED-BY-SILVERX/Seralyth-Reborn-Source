using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using GorillaGameModes;
using GorillaLocomotion;
using GorillaNetworking;
using GorillaTagScripts;
using GorillaTagScripts.ObstacleCourse;
using Photon.Pun;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Managers;
using SeralythReborn.Mods;
using SeralythReborn.Patches.Menu;
using SeralythReborn.Patches.Safety;
using SeralythReborn.Utilities;
using TMPro;
using UnityEngine;

namespace SeralythReborn.Menu
{
	// Token: 0x020000B8 RID: 184
	public static class Buttons
	{
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000A67 RID: 2663 RVA: 0x00073708 File Offset: 0x00071908
		// (remove) Token: 0x06000A68 RID: 2664 RVA: 0x0007373C File Offset: 0x0007193C
		public static event Action OnCategoryChanged;

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x0007376F File Offset: 0x0007196F
		// (set) Token: 0x06000A6A RID: 2666 RVA: 0x00073776 File Offset: 0x00071976
		public static int CurrentCategoryIndex
		{
			get
			{
				return Buttons._currentCategoryIndex;
			}
			set
			{
				Buttons._currentCategoryIndex = value;
				Main.pageNumber = 0;
				Main.pageOffset = 0;
				Action onCategoryChanged = Buttons.OnCategoryChanged;
				if (onCategoryChanged == null)
				{
					return;
				}
				onCategoryChanged();
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x00073799 File Offset: 0x00071999
		// (set) Token: 0x06000A6C RID: 2668 RVA: 0x000737A6 File Offset: 0x000719A6
		public static string CurrentCategoryName
		{
			get
			{
				return Buttons.categoryNames[Buttons.CurrentCategoryIndex];
			}
			set
			{
				Buttons.CurrentCategoryIndex = Buttons.GetCategory(value);
			}
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x000737B4 File Offset: 0x000719B4
		public static ButtonInfo GetIndex(string buttonText)
		{
			if (Buttons.buttons == null)
			{
				return null;
			}
			if (buttonText == null)
			{
				return null;
			}
			ValueTuple<int, int> valueTuple;
			if (Buttons.cacheGetIndex.TryGetValue(buttonText, out valueTuple))
			{
				try
				{
					if (Buttons.buttons[valueTuple.Item1][valueTuple.Item2].buttonText == buttonText)
					{
						return Buttons.buttons[valueTuple.Item1][valueTuple.Item2];
					}
				}
				catch
				{
					Buttons.cacheGetIndex.Remove(buttonText);
				}
			}
			int num = 0;
			foreach (ButtonInfo[] array2 in Buttons.buttons)
			{
				int num2 = 0;
				foreach (ButtonInfo buttonInfo in array2)
				{
					if (buttonInfo.buttonText == buttonText)
					{
						try
						{
							Buttons.cacheGetIndex.Add(buttonText, new ValueTuple<int, int>(num, num2));
						}
						catch
						{
							Buttons.cacheGetIndex.Remove(buttonText);
						}
						return buttonInfo;
					}
					num2++;
				}
				num++;
			}
			return null;
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x000738C4 File Offset: 0x00071AC4
		public static int GetCategory(string categoryName)
		{
			return Array.IndexOf<string>(Buttons.categoryNames, categoryName);
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x000738D4 File Offset: 0x00071AD4
		public static int AddCategory(string categoryName)
		{
			List<ButtonInfo[]> list = Enumerable.ToList<ButtonInfo[]>(Buttons.buttons);
			list.Add(new ButtonInfo[0]);
			Buttons.buttons = list.ToArray();
			List<string> list2 = Enumerable.ToList<string>(Buttons.categoryNames);
			list2.Add(categoryName);
			Buttons.categoryNames = list2.ToArray();
			return Buttons.buttons.Length - 1;
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00073927 File Offset: 0x00071B27
		public static void RemoveCategory(string categoryName)
		{
			List<ButtonInfo[]> list = Enumerable.ToList<ButtonInfo[]>(Buttons.buttons);
			list.RemoveAt(Buttons.GetCategory(categoryName));
			Buttons.buttons = list.ToArray();
			List<string> list2 = Enumerable.ToList<string>(Buttons.categoryNames);
			list2.Remove(categoryName);
			Buttons.categoryNames = list2.ToArray();
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00073968 File Offset: 0x00071B68
		public static void AddButton(int category, ButtonInfo button, int index = -1)
		{
			List<ButtonInfo> list = Enumerable.ToList<ButtonInfo>(Buttons.buttons[category]);
			if (index > 0)
			{
				list.Insert(index, button);
			}
			else
			{
				list.Add(button);
			}
			Buttons.buttons[category] = list.ToArray();
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x000739A4 File Offset: 0x00071BA4
		public static void AddButtons(int category, ButtonInfo[] buttons, int index = -1)
		{
			List<ButtonInfo> list = Enumerable.ToList<ButtonInfo>(Buttons.buttons[category]);
			if (index > 0)
			{
				for (int i = 0; i < buttons.Length; i++)
				{
					list.Insert(index + i, buttons[i]);
				}
			}
			else
			{
				list.AddRange(buttons);
			}
			Buttons.buttons[category] = list.ToArray();
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x000739F4 File Offset: 0x00071BF4
		public static void RemoveButton(int category, string name, int index = -1)
		{
			List<ButtonInfo> list = Enumerable.ToList<ButtonInfo>(Buttons.buttons[category]);
			if (index > 0)
			{
				list.RemoveAt(index);
			}
			else
			{
				IEnumerable<ButtonInfo> enumerable = list;
				Func<ButtonInfo, bool> <>9__0;
				Func<ButtonInfo, bool> func;
				if ((func = <>9__0) == null)
				{
					func = (<>9__0 = ((ButtonInfo button) => button.buttonText == name));
				}
				using (IEnumerator<ButtonInfo> enumerator = Enumerable.Where<ButtonInfo>(enumerable, func).GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						ButtonInfo item = enumerator.Current;
						list.Remove(item);
					}
				}
			}
			Buttons.buttons[category] = list.ToArray();
		}

		// Token: 0x040004AD RID: 1197
		public static ButtonInfo[][] buttons = new ButtonInfo[][]
		{
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Join Discord",
					method = new Action(Important.JoinDiscord),
					isTogglable = false,
					toolTip = "Invites you to join the <b>SeralythReborn</b> Discord server.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings tab.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Friends",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Friends";
					},
					isTogglable = false,
					toolTip = "Opens the friends tab.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Players",
					method = new Action(Settings.PlayersTab),
					isTogglable = false,
					toolTip = "Opens the players tab.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Favorite Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Favorite Mods";
					},
					isTogglable = false,
					toolTip = "Opens your favorite mods. Favorite mods with right grip.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Enabled Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Enabled Mods";
					},
					isTogglable = false,
					toolTip = "Shows all mods you have enabled.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Room Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Room Mods";
					},
					isTogglable = false,
					toolTip = "Opens the room mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Important Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Important Mods";
					},
					isTogglable = false,
					toolTip = "Opens the important mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Safety Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Safety Mods";
					},
					isTogglable = false,
					toolTip = "Opens the safety mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Movement Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Movement Mods";
					},
					isTogglable = false,
					toolTip = "Opens the movement mods."
				},
				new ButtonInfo
				{
					buttonText = "Advantage Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Advantage Mods";
					},
					isTogglable = false,
					toolTip = "Opens the advantage mods."
				},
				new ButtonInfo
				{
					buttonText = "Visual Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Visual Mods";
					},
					isTogglable = false,
					toolTip = "Opens the visual mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Fun Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Fun Mods";
					},
					isTogglable = false,
					toolTip = "Opens the fun mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Sound Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Sound Mods";
					},
					isTogglable = false,
					toolTip = "Opens the sound mods."
				},
				new ButtonInfo
				{
					buttonText = "Projectile Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Projectile Mods";
					},
					isTogglable = false,
					toolTip = "Opens the projectile mods."
				},
				new ButtonInfo
				{
					buttonText = "Master Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Master Mods";
					},
					isTogglable = false,
					toolTip = "Opens the master mods."
				},
				new ButtonInfo
				{
					buttonText = "Overpowered Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Overpowered Mods";
					},
					isTogglable = false,
					toolTip = "Opens the overpowered mods."
				},
				new ButtonInfo
				{
					buttonText = "Experimental Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Experimental Mods";
					},
					isTogglable = false,
					toolTip = "Opens the experimental mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Detected Mods",
					overlapText = "<color=red>Detected Mods</color>",
					method = new Action(Detected.EnterDetectedTab),
					isTogglable = false,
					toolTip = "Opens the detected mods."
				},
				new ButtonInfo
				{
					buttonText = "Achievements",
					method = new Action(AchievementManager.EnterAchievementTab),
					isTogglable = false,
					toolTip = "Opens the achievements page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Credits",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Credits";
					},
					isTogglable = false,
					toolTip = "Opens the credits page.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Menu Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Menu Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Category Settings",
					method = new Action(Settings.CategorySettings),
					isTogglable = false,
					toolTip = "Opens the settings for the categories.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Keybind Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Keybind Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for the keybinds.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Rebind Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Rebind Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for rebinds.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Plugin Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Plugin Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for the plugins.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Soundboard Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Soundboard Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for the soundboard."
				},
				new ButtonInfo
				{
					buttonText = "Friend Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Friend Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for the friend system.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Room Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Room Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for the room mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Safety Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Safety Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for the safety mods."
				},
				new ButtonInfo
				{
					buttonText = "Movement Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Movement Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for the movement mods."
				},
				new ButtonInfo
				{
					buttonText = "Advantage Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Advantage Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for the advantage mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Visual Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Visual Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for the visual mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Fun Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Fun Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for the fun mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Overpowered Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Overpowered Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for the overpowered mods."
				},
				new ButtonInfo
				{
					buttonText = "Detected Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Detected Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for the detected mods."
				},
				new ButtonInfo
				{
					buttonText = "Projectile Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Projectile Settings";
					},
					isTogglable = false,
					toolTip = "Opens the settings for the projectiles."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Menu Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Returns you back to the settings menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Right Hand",
					enableMethod = new Action(Settings.RightHand),
					disableMethod = new Action(Settings.LeftHand),
					toolTip = "Puts the menu on your right hand.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Both Hands",
					enableMethod = delegate()
					{
						Main.bothHands = true;
					},
					disableMethod = delegate()
					{
						Main.bothHands = false;
					},
					toolTip = "Puts the menu on your both of your hands.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "One Handed Menu",
					enableMethod = delegate()
					{
						Main.oneHand = true;
					},
					disableMethod = delegate()
					{
						Main.oneHand = false;
					},
					toolTip = "Makes the menu open in front of you, so you can use it with one hand.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Joystick Menu",
					enableMethod = delegate()
					{
						Main.joystickMenu = true;
					},
					disableMethod = new Action(Settings.JoystickMenuOff),
					toolTip = "Makes the menu into something like Colossal, click your joysticks to open, joysticks to move between mods and pages, and click your left joystick to toggle a mod.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Physical Menu",
					enableMethod = new Action(Settings.PhysicalMenuOn),
					disableMethod = new Action(Settings.PhysicalMenuOff),
					toolTip = "Freezes the menu in world space.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Bark Menu",
					enableMethod = delegate()
					{
						Main.barkMenu = true;
					},
					disableMethod = delegate()
					{
						Main.barkMenu = false;
					},
					toolTip = "Allows you to spawn the menu similar to bark by banging on your chest.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Wrist Menu",
					enableMethod = delegate()
					{
						Main.wristMenu = true;
					},
					disableMethod = delegate()
					{
						Main.wristMenu = false;
					},
					toolTip = "Turns the menu into a weird wrist watch, click your hand to open it.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Watch Menu",
					enableMethod = new Action(Settings.WatchMenuOn),
					method = new Action(Settings.CheckWatchMenu),
					disableMethod = new Action(Settings.WatchMenuOff),
					toolTip = "Turns the menu into a watch, click your joystick to toggle, and move your joystick to select a mod."
				},
				new ButtonInfo
				{
					buttonText = "Shiny Menu",
					enableMethod = delegate()
					{
						Main.shinyMenu = true;
					},
					disableMethod = delegate()
					{
						Main.shinyMenu = false;
					},
					toolTip = "Makes the menu's textures use the old shader.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Transparent Menu",
					enableMethod = delegate()
					{
						Main.transparentMenu = true;
					},
					disableMethod = delegate()
					{
						Main.transparentMenu = false;
					},
					toolTip = "Makes the menu transparent.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Crystallize Menu",
					enableMethod = delegate()
					{
						Main.crystallizeMenu = true;
					},
					disableMethod = delegate()
					{
						Main.crystallizeMenu = false;
					},
					toolTip = "Turns the menu into crystals.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Explode Menu",
					enableMethod = delegate()
					{
						Main.explodeMenu = true;
					},
					disableMethod = delegate()
					{
						Main.explodeMenu = false;
					},
					toolTip = "Makes the menu explode when closing it.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Thick Menu",
					enableMethod = delegate()
					{
						Main.thinMenu = false;
					},
					disableMethod = delegate()
					{
						Main.thinMenu = true;
					},
					toolTip = "Makes the menu thin.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Long Menu",
					enableMethod = delegate()
					{
						Main.longmenu = true;
					},
					disableMethod = delegate()
					{
						Main.longmenu = false;
					},
					toolTip = "Makes the menu long.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Flip Menu",
					enableMethod = delegate()
					{
						Main.flipMenu = true;
					},
					disableMethod = delegate()
					{
						Main.flipMenu = false;
					},
					toolTip = "Flips the menu to the back of your hand.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Round Menu",
					enableMethod = delegate()
					{
						Main.shouldRound = true;
					},
					disableMethod = delegate()
					{
						Main.shouldRound = false;
					},
					toolTip = "Makes the menu objects round.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Outline Menu",
					enableMethod = delegate()
					{
						Main.shouldOutline = true;
					},
					disableMethod = delegate()
					{
						Main.shouldOutline = false;
					},
					toolTip = "Gives the menu objects an outline.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Outline Text",
					enableMethod = delegate()
					{
						Main.outlineText = true;
					},
					disableMethod = delegate()
					{
						Main.outlineText = false;
					},
					toolTip = "Gives the text objects an outline.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Strikethrough Text",
					enableMethod = delegate()
					{
						Main.strikethroughText = true;
					},
					disableMethod = delegate()
					{
						Main.strikethroughText = false;
					},
					toolTip = "Strikes out all text on the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Underline Text",
					enableMethod = delegate()
					{
						Main.underlineText = true;
					},
					disableMethod = delegate()
					{
						Main.underlineText = false;
					},
					toolTip = "Underlines all text on the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Small-Caps Text",
					enableMethod = delegate()
					{
						Main.smallCapsText = true;
					},
					disableMethod = delegate()
					{
						Main.smallCapsText = false;
					},
					toolTip = "Turns all text into a small capital version.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Redact Text",
					enableMethod = delegate()
					{
						Main.redactText = true;
					},
					disableMethod = delegate()
					{
						Main.redactText = false;
					},
					toolTip = "Redacts all text on the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Inner Outline Menu",
					enableMethod = delegate()
					{
						Main.innerOutline = true;
					},
					disableMethod = delegate()
					{
						Main.innerOutline = false;
					},
					toolTip = "Gives the menu an outline on the inside.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Smooth Menu Position",
					enableMethod = delegate()
					{
						Main.smoothMenuPosition = true;
					},
					disableMethod = delegate()
					{
						Main.smoothMenuPosition = false;
					},
					toolTip = "Smoothes the menu's position so it trails behind your hand.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Smooth Menu Rotation",
					enableMethod = delegate()
					{
						Main.smoothMenuRotation = true;
					},
					disableMethod = delegate()
					{
						Main.smoothMenuRotation = false;
					},
					toolTip = "Smoothes the menu's rotation so it trails behind your hand.",
					legal = true
				},
				ButtonHelper.CreateNumeric("Change Menu Smoothing", 2, 40, 18, delegate(int v)
				{
					Main.smoothMenuSpeed = (float)v;
				}, (int v) => v.ToString(), "Changes how tightly the menu follows your hand. Lower is floatier, higher is snappier.", true, null, null, null, false),
				new ButtonInfo
				{
					buttonText = "Disable Favorite Keybind",
					enableMethod = delegate()
					{
						Main.disableFavoritingKeybind = true;
					},
					disableMethod = delegate()
					{
						Main.disableFavoritingKeybind = false;
					},
					toolTip = "Makes it so toggling a button while holding left grip does nothing.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Freeze Player in Menu",
					method = new Action(Settings.FreezePlayerInMenu),
					enableMethod = delegate()
					{
						Main.closePosition = GorillaTagger.Instance.rigidbody.transform.position;
					},
					toolTip = "Freezes your character when inside the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Freeze Rig in Menu",
					overlapText = "Ghost Rig in Menu",
					method = new Action(Settings.FreezeRigInMenu),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Freezes your rig when inside the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Zero Gravity Menu",
					enableMethod = delegate()
					{
						Main.zeroGravityMenu = true;
					},
					disableMethod = delegate()
					{
						Main.zeroGravityMenu = false;
					},
					toolTip = "Disables gravity on the menu when dropping it.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Menu Collisions",
					enableMethod = delegate()
					{
						Main.menuCollisions = true;
					},
					disableMethod = delegate()
					{
						Main.menuCollisions = false;
					},
					toolTip = "Gives the menu collisions when dropping it.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Player Scale Menu",
					enableMethod = delegate()
					{
						Main.scaleWithPlayer = true;
					},
					disableMethod = delegate()
					{
						Main.scaleWithPlayer = false;
					},
					toolTip = "Scales the menu with your player scale.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Alphabetize Menu",
					toolTip = "Alphabetizes the entire menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Custom Menu Name",
					enableMethod = new Action(Settings.CustomMenuName),
					disableMethod = delegate()
					{
						Main.doCustomName = false;
					},
					toolTip = "Changes the name of the menu to whatever. You can change the text inside of your Gorilla Tag files (SeralythReborn/SeralythReborn_CustomMenuName.txt).",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Menu Trail",
					enableMethod = delegate()
					{
						Main.menuTrail = true;
					},
					disableMethod = delegate()
					{
						Main.menuTrail = false;
					},
					toolTip = "Gives the menu a trail when you drop.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Dynamic Animations",
					enableMethod = delegate()
					{
						Main.dynamicAnimations = true;
					},
					disableMethod = delegate()
					{
						Main.dynamicAnimations = false;
					},
					toolTip = "Adds more animations to the menu, giving you a better sense of control.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Slow Dynamic Animations",
					enableMethod = delegate()
					{
						Main.slowDynamicAnimations = true;
					},
					disableMethod = delegate()
					{
						Main.slowDynamicAnimations = false;
					},
					toolTip = "Makes Dynamic Animations slower.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Dynamic Gradients",
					enableMethod = delegate()
					{
						Main.dynamicGradients = true;
					},
					disableMethod = delegate()
					{
						Main.dynamicGradients = false;
					},
					toolTip = "Makes gradients dynamic, showing you the full gradient instead of a pulsing color.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Horizontal Gradients",
					enableMethod = delegate()
					{
						Main.horizontalGradients = true;
						Main.cacheGradients.Clear();
					},
					disableMethod = delegate()
					{
						Main.horizontalGradients = false;
						Main.cacheGradients.Clear();
					},
					toolTip = "Rotates the dynamic gradients by 90 degrees.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Scrolling Gradients",
					enableMethod = delegate()
					{
						Main.scrollingGradients = true;
					},
					disableMethod = delegate()
					{
						Main.scrollingGradients = false;
					},
					toolTip = "Scrolls the dynamic gradients over time.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Dynamic Sounds",
					enableMethod = delegate()
					{
						Main.dynamicSounds = true;
					},
					disableMethod = delegate()
					{
						Main.dynamicSounds = false;
					},
					toolTip = "Adds more sounds to the menu, giving you a better sense of control.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Adaptive Buttons",
					enableMethod = delegate()
					{
						Main.adaptiveButtons = false;
					},
					disableMethod = delegate()
					{
						Main.adaptiveButtons = true;
					},
					toolTip = "Disables the rebinding of buttons to make your experience better based on what controllers you're using.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Incremental Boost",
					enableMethod = delegate()
					{
						Main.incrementalBoost = true;
					},
					disableMethod = delegate()
					{
						Main.incrementalBoost = false;
					},
					toolTip = "Allows you to increment faster by holding down your <color=green>grip</color>.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Page Scrolling",
					enableMethod = delegate()
					{
						Main.pageScrolling = true;
					},
					disableMethod = delegate()
					{
						Main.pageScrolling = false;
						Main.pageOffset = 0;
					},
					toolTip = "Allows you to scroll through the mods with your joystick instead of flipping through pages.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Exclusive Page Sounds",
					enableMethod = delegate()
					{
						Main.exclusivePageSounds = true;
					},
					disableMethod = delegate()
					{
						Main.exclusivePageSounds = false;
					},
					toolTip = "Makes the sound that joystick menu makes when switching pages using the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Particle Spawn Effect",
					enableMethod = delegate()
					{
						Main.particleSpawnEffect = true;
					},
					disableMethod = delegate()
					{
						Main.particleSpawnEffect = false;
					},
					toolTip = "Spawns particles when opening the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Gradient Title",
					enableMethod = delegate()
					{
						Main.gradientTitle = true;
					},
					disableMethod = delegate()
					{
						Main.gradientTitle = false;
					},
					toolTip = "Gives a gradient to the title of the menu depending on your theme.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Animated Title",
					enableMethod = delegate()
					{
						Main.animatedTitle = true;
					},
					disableMethod = delegate()
					{
						Main.animatedTitle = false;
					},
					toolTip = "Animates the title of the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Voice Commands",
					enableMethod = new Action(Settings.VoiceRecognitionOn),
					method = new Action(Settings.CheckFocus),
					disableMethod = new Action(Settings.VoiceRecognitionOff),
					toolTip = "Enable and disable mods using your voice. Activate it like how you would any other voice assistant, such as \"Jarvis, Platforms\".",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Chain Voice Commands",
					toolTip = "Makes voice commands chain together, so you don't have to repeatedly ask it to listen to you.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "AI Assistant",
					enableMethod = delegate()
					{
						CoroutineManager.instance.StartCoroutine(Settings.DictationOn());
					},
					method = new Action(Settings.CheckFocus),
					disableMethod = new Action(Settings.DictationOff),
					toolTip = "A voice assistant with artificial intelligence capabilities.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Narrate Assistant",
					toolTip = "Narrates what the voice assistant says locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Global Narrate Assistant",
					toolTip = "Narrates what the voice assistant says globally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Global Dynamic Sounds",
					toolTip = "Plays the dynamic sounds through your microphone.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Debug Dictation",
					enableMethod = delegate()
					{
						Settings.debugDictation = true;
					},
					disableMethod = delegate()
					{
						Settings.debugDictation = false;
					},
					toolTip = "Debug what you say to the AI Assistant in your Unity console.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Custom System Prompt",
					enableMethod = delegate()
					{
						AIManager.customPrompt = true;
					},
					disableMethod = delegate()
					{
						AIManager.customPrompt = false;
					},
					toolTip = "Never resets the system prompt, allowing you to edit the file.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Reset Voice Commands Keywords",
					method = new Action(Settings.ResetVoiceCommandsKeywords),
					isTogglable = false,
					toolTip = "Resets the keywords for all the voice command related mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Reset System Prompt",
					method = new Action(Settings.ResetSystemPrompt),
					isTogglable = false,
					toolTip = "Resets the system prompt for the AI Assistant.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Player Select",
					method = new Action(Settings.PlayerSelect),
					toolTip = "Spawns a line in your hand when moving your hand away from the menu that you can select players with.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Annoying Mode",
					enableMethod = delegate()
					{
						Main.annoyingMode = true;
					},
					disableMethod = new Action(Settings.AnnoyingModeOff),
					toolTip = "Turns on the April Fools 2024 settings.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Lowercase Mode",
					enableMethod = delegate()
					{
						Main.lowercaseMode = true;
					},
					disableMethod = delegate()
					{
						Main.lowercaseMode = false;
					},
					toolTip = "Makes the entire menu's text lowercase.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Uppercase Mode",
					enableMethod = delegate()
					{
						Main.uppercaseMode = true;
					},
					disableMethod = delegate()
					{
						Main.uppercaseMode = false;
					},
					toolTip = "Makes the entire menu's text uppercase.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Overflow Mode",
					enableMethod = delegate()
					{
						Main.NoAutoSizeText = true;
					},
					disableMethod = delegate()
					{
						Main.NoAutoSizeText = false;
					},
					toolTip = "Makes the entire menu's text overflow.",
					legal = true
				},
				ButtonHelper.Create("Change Menu Language", () => Settings.LanguageNames, 0, new Action<int>(Settings.ApplyMenuLanguage), "Changes the language of the menu.", true, null, null),
				ButtonHelper.Create("Change Menu Button", () => Settings.MenuButtonNames, Main.menuButtonIndex, new Action<int>(Settings.ApplyMenuButton), "Changes the button used to open menu.", true, null, null),
				new ButtonInfo
				{
					buttonText = "Menu Toggle Button",
					enableMethod = delegate()
					{
						Main.toggleButton = true;
					},
					disableMethod = delegate()
					{
						Main.toggleButton = false;
					},
					toolTip = "Allows the menu to be toggled on and off with the menu button.",
					legal = true
				},
				ButtonHelper.Create("Change Menu Theme", () => Enumerable.ToArray<string>(Enumerable.Select<Settings.ThemeDefinition, string>(Settings.Themes, (Settings.ThemeDefinition t) => t.Name)), Main.themeType, delegate(int v)
				{
					Settings.ApplyMenuTheme(v);
				}, "Changes the theme of the menu.", true, null, null),
				new ButtonInfo
				{
					buttonText = "Slow Gradient Fade",
					enableMethod = delegate()
					{
						Main.slowFadeColors = true;
					},
					disableMethod = delegate()
					{
						Main.slowFadeColors = false;
					},
					toolTip = "Makes gradient themes fade slower on the background.",
					legal = true
				},
				ButtonHelper.CreateNumeric("Change Menu Scale", 2, 30, 10, new Action<int>(Settings.ApplyMenuScale), (int v) => ((float)v / 10f).ToString(), "Changes the scale of the menu.", true, null, null, null, true),
				ButtonHelper.CreateNumeric("Change Notification Scale", 1, 20, 6, new Action<int>(Settings.ApplyNotificationScale), (int v) => v.ToString(), "Changes the scale of the notifications.", true, null, null, null, true),
				ButtonHelper.CreateNumeric("Change Arraylist Scale", 1, 20, 4, new Action<int>(Settings.ApplyArraylistScale), (int v) => v.ToString(), "Changes the scale of the arraylist.", true, null, null, null, true),
				ButtonHelper.CreateNumeric("Change Overlay Scale", 1, 20, 6, new Action<int>(Settings.ApplyOverlayScale), (int v) => v.ToString(), "Changes the scale of the overlay.", true, null, null, null, true),
				ButtonHelper.CreateNumeric("Change Page Size", 4, 16, Main._pageSize, new Action<int>(Settings.ApplyPageSize), (int v) => v.ToString(), "Changes the amount of buttons per page.", true, null, null, null, true),
				ButtonHelper.CreateNumeric("Change Character Distance", 0, 15, Main.characterDistance, new Action<int>(Settings.ApplyCharacterDistance), (int v) => (v + 1).ToString(), "Changes the distance between characters on the menu.", true, null, null, null, true),
				new ButtonInfo
				{
					buttonText = "Custom Menu Theme",
					enableMethod = new Action(Settings.CustomMenuTheme),
					disableMethod = new Action(Settings.FixTheme),
					toolTip = "Changes the theme of the menu to a custom one.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Change Custom Menu Theme",
					method = new Action(Settings.ChangeCustomMenuTheme),
					isTogglable = false,
					toolTip = "Changes the theme of custom the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Custom Menu Background",
					enableMethod = new Action(Settings.CustomMenuBackground),
					disableMethod = new Action(Settings.FixMenuBackground),
					toolTip = "Changes the background of the menu to a custom image. You can change the photo inside of your Gorilla Tag files (SeralythReborn/CustomBackground.png).",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Custom Watermark",
					enableMethod = new Action(Settings.CustomWatermark),
					disableMethod = delegate()
					{
						Main.customWatermark = null;
					},
					toolTip = "Changes the watermark on the UI and the back of the menu to a custom image. You can change the photo inside of your Gorilla Tag files (SeralythReborn/CustomWatermark.png).",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Watermark",
					enableMethod = delegate()
					{
						Main.disableWatermark = true;
					},
					disableMethod = delegate()
					{
						Main.disableWatermark = false;
					},
					toolTip = "Disables the watermark on the UI and the back of the menu.",
					legal = true
				},
				ButtonHelper.CreateNumeric("Change Page Type", 1, 6, Main.pageButtonType, new Action<int>(Settings.ApplyPageType), null, "Changes the type of page buttons.", true, null, null, null, true),
				ButtonHelper.CreateNumeric("Change Arrow Type", 0, Main.arrowTypes.Length - 1, Main.arrowType, new Action<int>(Settings.ApplyArrowType), null, "Changes the type of arrows on the page buttons.", true, null, null, null, true),
				ButtonHelper.CreateNumeric("Change Font Type", 0, 14, Main.fontCycle, new Action<int>(Settings.ApplyFontType), null, "Changes the type of font.", true, null, null, null, true),
				new ButtonInfo
				{
					buttonText = "Rapid Font Changer",
					method = new Action(Settings.ChangeFontRapid),
					toolTip = "Changes the type of font every menu refresh.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Custom Font Type",
					enableMethod = new Action(Settings.CustomFontType),
					method = new Action(Settings.PersistCustomFont),
					disableMethod = new Action(Settings.DisableCustomFont),
					toolTip = "Changes the font type on the menu to a custom font. You can change the photo inside of your Gorilla Tag files (SeralythReborn/SeralythReborn_CustomWatermark.txt).",
					legal = true
				},
				ButtonHelper.CreateNumeric("Change Font Style Type", 0, 3, Settings.fontStyleType, new Action<int>(Settings.ApplyFontStyleType), null, "Changes the style of the font.", true, null, null, null, true),
				ButtonHelper.Create("Change Input Text Color", () => Settings.InputColorNames, Settings.inputTextColorInt, new Action<int>(Settings.ApplyInputTextColor), "Changes the color of the input indicator next to the buttons.", true, null, null),
				new ButtonInfo
				{
					buttonText = "Vibrant Text Colors",
					enableMethod = delegate()
					{
						Main.vibrantColors = true;
					},
					disableMethod = delegate()
					{
						Main.vibrantColors = false;
					},
					toolTip = "Makes certain green and purple colors more vibrant.",
					legal = true
				},
				ButtonHelper.CreateNumeric("Change PC Menu Background", 0, 5, Main.pcbg, new Action<int>(Settings.ApplyPCUI), null, "Changes the background of the PC ui.", true, null, null, null, true),
				ButtonHelper.CreateNumeric("Change Joystick Menu Position", 0, Main.joystickMenuPositions.Length - 1, Main.joystickMenuPosition, new Action<int>(Settings.ApplyJoystickMenuPosition), null, "Changes the position of the joystick menu.", true, null, null, null, true),
				ButtonHelper.CreateNumeric("Change Notification Time", 0, 5, Main.notificationDecayTime / 1000, new Action<int>(Settings.ApplyNotificationTime), (int v) => v.ToString(), "Changes the time before a notification is removed.", true, null, null, null, true),
				ButtonHelper.Create("Change Notification Sound", () => Enumerable.ToArray<string>(SoundManager.Sounds["Notifications"].Keys), 0, delegate(int v)
				{
					Settings.ApplyNotificationSound(Enumerable.ToArray<string>(SoundManager.Sounds["Notifications"].Keys)[v]);
				}, "Changes the sound that plays when receiving a notification.", true, null, delegate(bool _)
				{
					GameObject audioManager = Main.audioManager;
					AudioSource audioSource = (audioManager != null) ? audioManager.GetComponent<AudioSource>() : null;
					if (audioSource != null)
					{
						audioSource.Stop();
					}
					SoundManager.Play(SoundManager.DefaultSounds["Notification"], null, null, null, false, false, false, true);
				}),
				new ButtonInfo
				{
					buttonText = "Notification Sound on Error",
					enableMethod = delegate()
					{
						NotificationManager.soundOnError = true;
					},
					disableMethod = delegate()
					{
						NotificationManager.soundOnError = false;
					},
					toolTip = "Plays your target notification sound when an error happens.",
					legal = true
				},
				ButtonHelper.Create("Change Narration Voice", () => Settings.NarratorNames, Main.narratorIndex, new Action<int>(Settings.ApplyNarrationVoice), "Changes the voice of the narrator.", true, null, null),
				ButtonHelper.CreateNumeric("Change Pointer Position", 0, Settings.PointerPositions.Length - 1, Main.pointerIndex, new Action<int>(Settings.ApplyPointerPosition), null, "Changes the position of the pointer.", true, null, null, null, true),
				new ButtonInfo
				{
					buttonText = "Swap GUI Colors",
					toolTip = "Swaps the GUI's colors to the enabled color, for darker themes.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Swap Button Colors",
					enableMethod = delegate()
					{
						Main.swapButtonColors = true;
					},
					disableMethod = delegate()
					{
						Main.swapButtonColors = false;
					},
					toolTip = "Swaps the colors of the page buttons, disconnect button, search button, and return button to be the opposite color.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Swap Ghostview Colors",
					toolTip = "Swaps the ghostview's colors to the enabled color, for darker themes.",
					legal = true
				},
				ButtonHelper.Create("Change Gun Line Quality", () => Settings.GunQualityNames, 2, new Action<int>(Settings.ApplyGunLineQuality), "Changes the amount of points on your gun.", true, null, null),
				ButtonHelper.Create("Change Gun Variation", () => Settings.GunVariationNames, Main.gunVariation, new Action<int>(Settings.ApplyGunVariation), "Changes the look of the gun.", true, null, null),
				ButtonHelper.Create("Change Gun Direction", () => Settings.GunDirectionNames, Main.GunDirection, new Action<int>(Settings.ApplyGunDirection), "Changes the direction of the gun.", true, null, null),
				new ButtonInfo
				{
					buttonText = "Gun Sounds",
					enableMethod = delegate()
					{
						Main.GunSounds = true;
					},
					disableMethod = delegate()
					{
						Main.GunSounds = false;
					},
					toolTip = "Plays laser sounds when interacting with the gun.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Gun Vibrations",
					enableMethod = delegate()
					{
						Main.GunVibrations = true;
					},
					disableMethod = delegate()
					{
						Main.GunVibrations = false;
					},
					toolTip = "Vibrates your controller when interacting with the gun.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Gun Particles",
					enableMethod = delegate()
					{
						Main.GunParticles = true;
					},
					disableMethod = delegate()
					{
						Main.GunParticles = false;
					},
					toolTip = "Gives the gun particles when you shoot it.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Swap Gun Hand",
					enableMethod = delegate()
					{
						Main.SwapGunHand = true;
					},
					disableMethod = delegate()
					{
						Main.SwapGunHand = false;
					},
					toolTip = "Swaps the hand gun mods work with.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Gripless Guns",
					enableMethod = delegate()
					{
						Main.GriplessGuns = true;
					},
					disableMethod = delegate()
					{
						Main.GriplessGuns = false;
					},
					toolTip = "Forces your grip to be held for guns.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Triggerless Guns",
					enableMethod = delegate()
					{
						Main.TriggerlessGuns = true;
					},
					disableMethod = delegate()
					{
						Main.TriggerlessGuns = false;
					},
					toolTip = "Forces your trigger to be held for guns.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Hard Gun Lock",
					enableMethod = delegate()
					{
						Main.HardGunLocks = true;
					},
					disableMethod = delegate()
					{
						Main.HardGunLocks = false;
					},
					toolTip = "Locks the guns even when letting go of grip until you press <color=green>B</color>.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Small Gun Pointer",
					enableMethod = delegate()
					{
						Main.smallGunPointer = true;
					},
					disableMethod = delegate()
					{
						Main.smallGunPointer = false;
					},
					toolTip = "Makes the ball at the end of every gun mod smaller.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Smooth Gun Pointer",
					enableMethod = delegate()
					{
						Main.SmoothGunPointer = true;
					},
					disableMethod = delegate()
					{
						Main.SmoothGunPointer = false;
					},
					toolTip = "Makes the ball at the end of every gun mod smoother.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Gun Pointer",
					enableMethod = delegate()
					{
						Main.disableGunPointer = true;
					},
					disableMethod = delegate()
					{
						Main.disableGunPointer = false;
					},
					toolTip = "Disables the ball at the end of every gun mod.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Gun Line",
					enableMethod = delegate()
					{
						Main.disableGunLine = true;
					},
					disableMethod = delegate()
					{
						Main.disableGunLine = false;
					},
					toolTip = "Disables the gun from your hand to the end of every gun mod.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Checkbox Buttons",
					enableMethod = delegate()
					{
						Main.checkMode = true;
					},
					disableMethod = delegate()
					{
						Main.checkMode = false;
					},
					toolTip = "Turns the buttons into checkboxes.",
					legal = true
				},
				ButtonHelper.Create("Change Button Sound", () => Enumerable.ToArray<string>(SoundManager.Sounds["Buttons"].Keys), 0, delegate(int v)
				{
					Settings.ApplyButtonSound(Enumerable.ToArray<string>(SoundManager.Sounds["Buttons"].Keys)[v]);
				}, "Changes the button click sound.", true, null, delegate(bool _)
				{
					if (VRRig.LocalRig == null)
					{
						return;
					}
					AudioSource leftHandPlayer = VRRig.LocalRig.leftHandPlayer;
					if (leftHandPlayer != null)
					{
						leftHandPlayer.Stop();
					}
					AudioSource rightHandPlayer = VRRig.LocalRig.rightHandPlayer;
					if (rightHandPlayer != null)
					{
						rightHandPlayer.Stop();
					}
					SoundManager.Play(SoundManager.DefaultSounds["Button"], null, null, null, false, false, false, true);
				}),
				ButtonHelper.CreateNumeric("Change Button Volume", 0, 10, Main.buttonClickVolume, new Action<int>(Settings.ApplyButtonVolume), (int v) => v.ToString(), "Changes the volume of the buttons.", true, null, new Action<bool>(Settings.PreviewButtonVolume), null, true),
				new ButtonInfo
				{
					buttonText = "Serversided Button Sounds",
					enableMethod = delegate()
					{
						Main.serversidedButtonSounds = true;
					},
					disableMethod = delegate()
					{
						Main.serversidedButtonSounds = false;
					},
					toolTip = "Lets everyone in the the room hear the buttons."
				},
				new ButtonInfo
				{
					buttonText = "Disable Button Vibration",
					enableMethod = delegate()
					{
						Main.doButtonsVibrate = false;
					},
					disableMethod = delegate()
					{
						Main.doButtonsVibrate = true;
					},
					toolTip = "Disables the slight vibration that happens when you click a button."
				},
				new ButtonInfo
				{
					buttonText = "Disable Join/Leave Vibration",
					enableMethod = delegate()
					{
						Main.doJoinLeaveVibration = false;
					},
					disableMethod = delegate()
					{
						Main.doJoinLeaveVibration = true;
					},
					toolTip = "Disables the controller vibration that happens when someone joins or leaves the lobby.",
					legal = true
				},
				ButtonHelper.Create("Change Menu Soundpack", () => Enumerable.ToArray<string>(SoundManager.Soundpacks.Keys), SoundManager.DefaultSoundpack, delegate(int v)
				{
					Settings.ApplyMenuSoundpack(Enumerable.ToArray<string>(SoundManager.Soundpacks.Keys)[v]);
				}, "Changes the sound pack used for the menu.", true, null, delegate(bool _)
				{
					if (VRRig.LocalRig == null)
					{
						return;
					}
					AudioSource leftHandPlayer = VRRig.LocalRig.leftHandPlayer;
					if (leftHandPlayer != null)
					{
						leftHandPlayer.Stop();
					}
					AudioSource rightHandPlayer = VRRig.LocalRig.rightHandPlayer;
					if (rightHandPlayer != null)
					{
						rightHandPlayer.Stop();
					}
					SoundManager.Play("Default", null, null, null, false, false, false, true);
				}),
				new ButtonInfo
				{
					buttonText = "Clear Notifications on Disconnect",
					enableMethod = delegate()
					{
						Main.clearNotificationsOnDisconnect = true;
					},
					disableMethod = delegate()
					{
						Main.clearNotificationsOnDisconnect = false;
					},
					toolTip = "Clears all notifications on disconnect.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Hide Notifications on Camera",
					overlapText = "Streamer Mode Notifications",
					toolTip = "Makes notifications only render in VR.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Stack Notifications",
					enableMethod = delegate()
					{
						Main.stackNotifications = true;
					},
					disableMethod = delegate()
					{
						Main.stackNotifications = false;
					},
					toolTip = "Stacks repeated notifications into one notification.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Narrate Notifications",
					enableMethod = delegate()
					{
						NotificationManager.narrateNotifications = true;
					},
					disableMethod = delegate()
					{
						NotificationManager.narrateNotifications = false;
					},
					toolTip = "Narrates all notifications with text to speech.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "No Prefix Narration",
					enableMethod = delegate()
					{
						NotificationManager.noPrefix = true;
					},
					disableMethod = delegate()
					{
						NotificationManager.noPrefix = false;
					},
					toolTip = "Stops the prefix on notifications from narrating itself.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Hide Notification Brackets",
					enableMethod = delegate()
					{
						Main.hideBrackets = true;
					},
					disableMethod = delegate()
					{
						Main.hideBrackets = false;
					},
					toolTip = "Hides brackets on all notifications.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Conduct Notifications",
					enableMethod = delegate()
					{
						Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/CodeOfConductHeadingText").GetComponent<TextMeshPro>().text = "Seralyth Reborn";
						Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/COCBodyText_TitleData").GetComponent<TextMeshPro>().richText = true;
					},
					method = delegate()
					{
						Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/COCBodyText_TitleData").GetComponent<TextMeshPro>().text = NotificationManager.notificationText.text;
					},
					toolTip = "Shows notifications on the code of conduct instead.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Notification Rich Text",
					enableMethod = delegate()
					{
						NotificationManager.noRichText = true;
					},
					disableMethod = delegate()
					{
						NotificationManager.noRichText = false;
					},
					toolTip = "Removes rich text from notifications.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable RPC Protection",
					enableMethod = delegate()
					{
						RPCProtection.OpRaiseEventPatch.enabled = false;
					},
					disableMethod = delegate()
					{
						RPCProtection.OpRaiseEventPatch.enabled = true;
					},
					toolTip = "Disables the client-side protection limiting you to sending 500 RPCs a second.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Notifications",
					enableMethod = delegate()
					{
						Main.disableNotifications = true;
					},
					disableMethod = delegate()
					{
						Main.disableNotifications = false;
					},
					toolTip = "Disables all notifications.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Master Client Notifications",
					enableMethod = delegate()
					{
						Main.disableMasterClientNotifications = true;
					},
					disableMethod = delegate()
					{
						Main.disableMasterClientNotifications = false;
					},
					toolTip = "Disables all notifications regarding master client.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Room Notifications",
					enableMethod = delegate()
					{
						Main.disableRoomNotifications = true;
					},
					disableMethod = delegate()
					{
						Main.disableRoomNotifications = false;
					},
					toolTip = "Disables all notifications regarding the room.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Player Notifications",
					enableMethod = delegate()
					{
						Main.disablePlayerNotifications = true;
					},
					disableMethod = delegate()
					{
						Main.disablePlayerNotifications = false;
					},
					toolTip = "Disables all notifications regarding players.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Enabled GUI",
					overlapText = "Disable Arraylist GUI",
					enableMethod = delegate()
					{
						Main.showEnabledModsVR = false;
					},
					disableMethod = delegate()
					{
						Main.showEnabledModsVR = true;
					},
					toolTip = "Disables the GUI that shows the enabled mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Incremental Buttons",
					enableMethod = delegate()
					{
						Main.incrementalButtons = false;
					},
					disableMethod = delegate()
					{
						Main.incrementalButtons = true;
					},
					toolTip = "Disables the buttons with the increment and decrement buttons next to it.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Disconnect Button",
					enableMethod = delegate()
					{
						Main.disableDisconnectButton = true;
					},
					disableMethod = delegate()
					{
						Main.disableDisconnectButton = false;
					},
					toolTip = "Disables the disconnect button at the top of the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Menu Title",
					enableMethod = delegate()
					{
						Main.buttonOffset = ((Main.pageButtonType == 2) ? 1 : -1);
						Main.hidetitle = true;
					},
					method = delegate()
					{
						Main.buttonOffset = ((Main.pageButtonType == 2) ? 1 : -1);
						Main.hidetitle = true;
					},
					disableMethod = delegate()
					{
						Main.buttonOffset = ((Main.pageButtonType == 2) ? 2 : 0);
						Main.hidetitle = false;
					},
					toolTip = "Hides the menu title, allowing for more buttons per page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Search Button",
					enableMethod = delegate()
					{
						Main.disableSearchButton = true;
					},
					disableMethod = delegate()
					{
						Main.disableSearchButton = false;
					},
					toolTip = "Disables the search button at the bottom of the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Return Button",
					enableMethod = delegate()
					{
						Main.disableReturnButton = true;
					},
					disableMethod = delegate()
					{
						Main.disableReturnButton = false;
					},
					toolTip = "Disables the return button at the bottom of the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Page Buttons",
					enableMethod = new Action(Settings.DisablePageButtons),
					disableMethod = delegate()
					{
						Main.disablePageButtons = false;
					},
					toolTip = "Disables the page buttons. Recommended with Joystick Menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Page Number",
					enableMethod = delegate()
					{
						Main.noPageNumber = true;
					},
					disableMethod = delegate()
					{
						Main.noPageNumber = false;
					},
					toolTip = "Disables the current page number in the title text.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable FPS Counter",
					enableMethod = delegate()
					{
						Main.disableFpsCounter = true;
					},
					disableMethod = delegate()
					{
						Main.disableFpsCounter = false;
					},
					toolTip = "Disables the FPS counter.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Drop Menu",
					enableMethod = delegate()
					{
						Main.dropOnRemove = false;
					},
					disableMethod = delegate()
					{
						Main.dropOnRemove = true;
					},
					toolTip = "Makes the menu despawn instead of falling.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Custom Text Colors",
					enableMethod = delegate()
					{
						CustomBoardManager.CustomBoardTextEnabled = false;
					},
					disableMethod = delegate()
					{
						CustomBoardManager.CustomBoardTextEnabled = true;
					},
					toolTip = "Disables the text colors on the boards to make them match their original theme.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Custom Board Fonts",
					enableMethod = delegate()
					{
						CustomBoardManager.CustomBoardFonts = true;
					},
					disableMethod = delegate()
					{
						CustomBoardManager.CustomBoardFonts = false;
					},
					toolTip = "Applies the menu's font to the boards.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Keyboard Delay",
					toolTip = "Disables the delay between pressing keys on the keyboard.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable PC Keyboard Sounds",
					enableMethod = delegate()
					{
						Main.pcKeyboardSounds = false;
					},
					disableMethod = delegate()
					{
						Main.pcKeyboardSounds = true;
					},
					toolTip = "Disables the sound for pressing keys on PC.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Info Hide ID",
					enableMethod = delegate()
					{
						Settings.hideId = true;
					},
					disableMethod = delegate()
					{
						Settings.hideId = false;
					},
					toolTip = "Hides your ID in the information page."
				},
				new ButtonInfo
				{
					buttonText = "Conduct Info",
					method = new Action(Visuals.ConductDebug),
					toolTip = "Shows debug information on the code of conduct."
				},
				new ButtonInfo
				{
					buttonText = "Info Button",
					enableMethod = delegate()
					{
						Main.enableDebugButton = true;
					},
					disableMethod = delegate()
					{
						Main.enableDebugButton = false;
					},
					toolTip = "Shows an information button at the bottom of the menu."
				},
				new ButtonInfo
				{
					buttonText = "Hide Text on Camera",
					enableMethod = delegate()
					{
						Main.hideTextOnCamera = true;
					},
					disableMethod = delegate()
					{
						Main.hideTextOnCamera = false;
					},
					overlapText = "Streamer Mode Menu Text",
					toolTip = "Makes the menu's text only render on VR."
				},
				new ButtonInfo
				{
					buttonText = "Hide Pointer",
					enableMethod = delegate()
					{
						Main.hidePointer = true;
					},
					disableMethod = delegate()
					{
						Main.hidePointer = false;
					},
					toolTip = "Hides the pointer above your hand.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Hide Settings",
					enableMethod = delegate()
					{
						Main.hideSettings = true;
					},
					disableMethod = delegate()
					{
						Main.hideSettings = false;
					},
					toolTip = "Hides all settings from the Enabled Mods tab, and all arraylists.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Hide Macros",
					enableMethod = delegate()
					{
						Main.hideMacros = true;
					},
					disableMethod = delegate()
					{
						Main.hideMacros = false;
					},
					toolTip = "Hides all macros from the Enabled Mods tab."
				},
				new ButtonInfo
				{
					buttonText = "Advanced Arraylist",
					enableMethod = delegate()
					{
						Main.advancedArraylist = true;
					},
					disableMethod = delegate()
					{
						Main.advancedArraylist = false;
					},
					toolTip = "Updates the FPS Counter less, making it easier to read.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Flip Arraylist",
					enableMethod = delegate()
					{
						Main.flipArraylist = true;
					},
					disableMethod = delegate()
					{
						Main.flipArraylist = false;
					},
					toolTip = "Flips the arraylist at the top of the screen.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Slow FPS Counter",
					enableMethod = delegate()
					{
						Main.fpsCountTimed = true;
					},
					disableMethod = delegate()
					{
						Main.fpsCountTimed = false;
					},
					toolTip = "Updates the FPS Counter less, making it easier to read.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Average FPS Counter",
					enableMethod = delegate()
					{
						Main.fpsCountAverage = true;
					},
					disableMethod = delegate()
					{
						Main.fpsCountAverage = false;
					},
					toolTip = "Smooths out the FPS Counter, making it easier to read.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Frametime Counter",
					enableMethod = delegate()
					{
						Main.ftCount = true;
					},
					disableMethod = delegate()
					{
						Main.ftCount = false;
					},
					toolTip = "Replace the FPS Counter to show frametime in ms instead.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Ghostview",
					enableMethod = delegate()
					{
						Main.disableGhostview = true;
					},
					disableMethod = delegate()
					{
						Main.disableGhostview = false;
					},
					toolTip = "Disables the transparent rig when you're in ghost."
				},
				new ButtonInfo
				{
					buttonText = "Legacy Ghostview",
					enableMethod = delegate()
					{
						Main.legacyGhostview = true;
					},
					disableMethod = delegate()
					{
						Main.legacyGhostview = false;
					},
					toolTip = "Reverts the transparent rig to the two balls when you're in ghost."
				},
				new ButtonInfo
				{
					buttonText = "No Global Search",
					enableMethod = delegate()
					{
						Main.nonGlobalSearch = true;
					},
					disableMethod = delegate()
					{
						Main.nonGlobalSearch = false;
					},
					toolTip = "Makes the search button only search for mods in the current subcategory, unless on the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Joystick Menu Search",
					enableMethod = delegate()
					{
						Main.joystickMenuSearching = true;
					},
					disableMethod = delegate()
					{
						Main.joystickMenuSearching = false;
					},
					toolTip = "Allows you to move your selected item down to the search button with joystick menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Menu Presets",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Menu Presets";
					},
					isTogglable = false,
					toolTip = "Opens the page of presets."
				},
				new ButtonInfo
				{
					buttonText = "Backup Preferences",
					enableMethod = delegate()
					{
						Main.backupPreferences = true;
					},
					disableMethod = delegate()
					{
						Main.backupPreferences = false;
					},
					toolTip = "Automatically saves a copy of your preferences every minute.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Save Preferences",
					method = new Action(Preferences.Save),
					isTogglable = false,
					toolTip = "Saves your preferences to a file.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Load Preferences",
					method = new Action(Preferences.Load),
					isTogglable = false,
					toolTip = "Loads your preferences from a file.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Autosave",
					method = delegate()
					{
						Main.autoSaveDelay = Time.time + 1f;
					},
					toolTip = "Disables the auto save mechanism.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Panic",
					method = new Action(Settings.Panic),
					isTogglable = false,
					toolTip = "Disables every single active mod.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Room Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Returns you back to the settings menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "20 Player Rooms",
					toolTip = "Changes Create Public and Create Private to support 20 players."
				},
				ButtonHelper.CreateNumeric("Change Reconnect Time", 1, 5, Important.reconnectDelay, new Action<int>(Settings.ApplyReconnectTime), (int v) => v.ToString(), "Changes the amount of time waited before attempting to reconnect again.", true, null, null, null, true)
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Movement Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Returns you back to the settings menu.",
					legal = true
				},
				ButtonHelper.Create("Change Platform Type", () => Movement.PlatformTypeNames, Movement.platformMode, new Action<int>(Movement.ApplyPlatformType), "Changes the type of the platforms.", false, null, null),
				ButtonHelper.Create("Change Platform Shape", () => Movement.PlatformShapeNames, Movement.platformShape, new Action<int>(Movement.ApplyPlatformShape), "Changes the shape of the platforms.", false, null, null),
				new ButtonInfo
				{
					buttonText = "Platform Gravity",
					toolTip = "Makes platforms fall instead of instantly deleting them."
				},
				new ButtonInfo
				{
					buttonText = "Platform Outlines",
					toolTip = "Makes platforms have outlines."
				},
				new ButtonInfo
				{
					buttonText = "Non-Sticky Platforms",
					toolTip = "Makes your platforms no longer sticky."
				},
				new ButtonInfo
				{
					buttonText = "Grip Noclip",
					toolTip = "Activates noclip with your <color=green>grip</color> instead."
				},
				new ButtonInfo
				{
					buttonText = "Constant Noclip",
					toolTip = "Keeps your noclip activated even when not holding any buttons."
				},
				new ButtonInfo
				{
					buttonText = "Left Hand Wall Walk",
					method = delegate()
					{
						Movement.leftWallWalk = true;
					},
					disableMethod = delegate()
					{
						Movement.leftWallWalk = false;
					},
					toolTip = "Swaps the wall walk mod to your left hand."
				},
				new ButtonInfo
				{
					buttonText = "Both Hands Wall Walk",
					method = delegate()
					{
						Movement.bothWallWalk = true;
					},
					disableMethod = delegate()
					{
						Movement.bothWallWalk = false;
					},
					toolTip = "Allows you to use wall walk with both of your hands."
				},
				ButtonHelper.Create("Change Fly Speed", () => Movement.FlySpeedNames, Movement.flySpeedCycle, new Action<int>(Movement.ApplyFlySpeed), "Changes the speed of the fly mods, such as Iron Man.", false, null, null),
				ButtonHelper.Create("Change Playspace Abuse Speed", () => Movement.PlayspaceAbuseNames, Movement.playspaceAbuseIndex, new Action<int>(Movement.ApplyPlayspaceAbuseSpeed), "Changes the speed of the playspace abuse mods.", false, null, null),
				ButtonHelper.Create("Change Arm Length", () => Movement.ArmLengthNames, Movement.longarmCycle, new Action<int>(Movement.ApplyArmLength), "Changes the length of the long arm mods.", false, null, null),
				ButtonHelper.Create("Change Speed Boost Amount", () => Movement.SpeedBoostNames, Movement.speedboostCycle, new Action<int>(Movement.ApplySpeedBoostAmount), "Changes the speed of the speed boost mod.", false, null, null),
				ButtonHelper.Create("Change Wall Walk Strength", () => Movement.WallWalkStrengthNames, Movement.wallWalkStrengthIndex, new Action<int>(Movement.ApplyWallWalkStrength), "Changes the strength of the wall walk mod.", false, null, null),
				ButtonHelper.Create("Change Pull Mod Power", () => Movement.PullModPowerNames, Movement.pullPowerInt, new Action<int>(Movement.ApplyPullModPower), "Changes the power of the pull mod.", false, null, null),
				ButtonHelper.Create("Change Prediction Amount", () => Movement.PredictionAmountNames, Movement.predInt, new Action<int>(Movement.ApplyPredictionAmount), "Changes the power of the predictions.", false, null, null),
				ButtonHelper.CreateNumeric("Change Timer Speed", 1, 50, Movement.timerPowerIndex, new Action<int>(Movement.ApplyTimerSpeed), (int v) => ((float)v / 10f).ToString(), "Changes the speed of the timer mod.", false, null, null, null, true),
				ButtonHelper.Create("cdSpeed", () => Movement.DriveSpeedNames, Movement.driveInt, new Action<int>(Movement.ApplyDriveSpeed), "Changes the speed of the drive mod.", false, "Change Drive Speed", null),
				ButtonHelper.Create("Change Fast Ropes Speed", () => Movement.FastRopesSpeedNames, Movement.fastRopesInt, new Action<int>(Movement.ApplyFastRopesSpeed), "Changes the speed of the Fast Ropes mod.", false, null, null),
				new ButtonInfo
				{
					buttonText = "Factored Speed Boost",
					toolTip = "Factors your current speed into the speed boost, giving you a positive effect even if you're tagged."
				},
				new ButtonInfo
				{
					buttonText = "Disable Max Speed Modification",
					toolTip = "Makes your max speed not change, so you can't be detected of using a speed boost."
				},
				new ButtonInfo
				{
					buttonText = "Disable Size Changer Buttons",
					toolTip = "Disables the size changer's buttons, so hitting grip or trigger or whatever won't do anything."
				},
				new ButtonInfo
				{
					buttonText = "Pass World Scale Checks",
					enableMethod = delegate()
					{
						Movement.passWorldScaleCheck = true;
					},
					disableMethod = delegate()
					{
						Movement.passWorldScaleCheck = false;
					},
					toolTip = "Disables the Steam Long Arms mod when your hands are close to your head."
				},
				new ButtonInfo
				{
					buttonText = "Macro Framestepper",
					enableMethod = delegate()
					{
						Movement.frameStepper = true;
					},
					disableMethod = delegate()
					{
						Movement.frameStepper = false;
					},
					toolTip = "Allows you to progress the macro frame by frame."
				},
				new ButtonInfo
				{
					buttonText = "Midpoint Macros",
					enableMethod = delegate()
					{
						Movement.midpointMacros = true;
					},
					disableMethod = delegate()
					{
						Movement.midpointMacros = false;
					},
					toolTip = "Allows for macros to be played from their middles."
				},
				new ButtonInfo
				{
					buttonText = "Direction Based Macros",
					enableMethod = delegate()
					{
						Movement.directionBased = true;
					},
					disableMethod = delegate()
					{
						Movement.directionBased = false;
					},
					toolTip = "Only plays macros if you match their velocity direction."
				},
				ButtonHelper.Create("Change Macro Playback Range", () => Movement.MacroPlaybackRangeNames, Movement.macroPlaybackRangeIndex, new Action<int>(Movement.ApplyMacroPlaybackRange), "Changes the range where macros can play.", false, null, null),
				new ButtonInfo
				{
					buttonText = "Hand Oriented Strafe",
					toolTip = "Makes the strafe mods move you in the forward direction of your hand."
				},
				new ButtonInfo
				{
					buttonText = "Disable Stationary WASD Fly",
					toolTip = "Disables WASD Fly keeping you in-place when not moving."
				},
				new ButtonInfo
				{
					buttonText = "Networked Grapple Mods",
					method = new Action(Movement.NetworkedGrappleMods),
					toolTip = "Makes the spider man and grappling hook mods networked, showing the line for everyone. This requires a balloon."
				},
				new ButtonInfo
				{
					buttonText = "Non-Togglable Ghost",
					toolTip = "Makes the ghost mod only activate when holding down the button."
				},
				new ButtonInfo
				{
					buttonText = "Non-Togglable Invisible",
					toolTip = "Makes the invisible mod only activate when holding down the button"
				},
				new ButtonInfo
				{
					buttonText = "Splash Intercourse",
					toolTip = "Splashes water when \"impacting\" another player with the intercourse gun."
				},
				new ButtonInfo
				{
					buttonText = "Reverse Intercourse",
					toolTip = "Turns you into the receiver when using the intercourse gun."
				},
				new ButtonInfo
				{
					buttonText = "Elevated Sticky Drive",
					toolTip = "Makes you float higher in the air whenever you use Sticky Drive."
				},
				new ButtonInfo
				{
					buttonText = "High Quality Portals",
					toolTip = "Makes the view through the portals higher quality."
				},
				new ButtonInfo
				{
					buttonText = "Silent Flip",
					aliases = new string[]
					{
						"Silent Backflip"
					},
					toolTip = "Makes you backflip without rotating your camera"
				},
				ButtonHelper.CreateNumeric("Joystick Rotation Speed", 1, 5, 1, null, (int v) => v.ToString(), "Changes the speed of the joystick rotation.", false, null, null, null, true)
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Projectile Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Returns you back to the settings menu.",
					legal = true
				},
				ButtonHelper.Create("Change Projectile", delegate()
				{
					IReadOnlyList<Projectiles.ProjectileEntry> all = Projectiles.GetAll();
					string[] array;
					if (all == null)
					{
						array = null;
					}
					else
					{
						array = Enumerable.ToArray<string>(Enumerable.Select<Projectiles.ProjectileEntry, string>(all, (Projectiles.ProjectileEntry e) => e.Name));
					}
					return array ?? Array.Empty<string>();
				}, Projectiles.ProjectileMode, delegate(int v)
				{
					Projectiles.ProjectileMode = v;
				}, "Changes the projectile of the projectile mods.", false, null, null),
				new ButtonInfo
				{
					buttonText = "Random Projectile",
					toolTip = "Makes the projectiles random."
				},
				new ButtonInfo
				{
					buttonText = "Random Direction",
					toolTip = "Makes the projectiles go everywhere."
				},
				new ButtonInfo
				{
					buttonText = "Random Color",
					toolTip = "Makes the projectiles random colors."
				},
				new ButtonInfo
				{
					buttonText = "Alternate Projectile Hand",
					toolTip = "Constantly swaps the hand that the projectile mods shoot from."
				},
				new ButtonInfo
				{
					buttonText = "Left Handed Projectiles",
					toolTip = "Allows you to shoot projectiles from your left hand as well."
				},
				new ButtonInfo
				{
					buttonText = "Both Handed Projectiles",
					toolTip = "Allows you to shoot projectiles from your both hands."
				},
				ButtonHelper.Create("Change Shoot Speed", () => Projectiles.ShootStrengthNames, Projectiles.shootCycle, new Action<int>(Projectiles.ApplyShootSpeed), "Changes the speed of shooting projectiles.", false, null, null),
				ButtonHelper.Create("Projectile Spam Rate", () => Projectiles.SpamRateNames, Projectiles.spamRateIndex, new Action<int>(Projectiles.ApplySpamRate), "Caps how often the projectile spam mods fire. Max sends one per frame.", false, null, null),
				new ButtonInfo
				{
					buttonText = "Shoot Projectiles",
					toolTip = "Shoots projectiles like a gun."
				},
				new ButtonInfo
				{
					buttonText = "Include Hand Velocity",
					toolTip = "Adds the hand velocity to the projectile velocity."
				},
				new ButtonInfo
				{
					buttonText = "Rainbow Projectiles",
					toolTip = "Makes projectiles be rainbow (real RGB)."
				},
				new ButtonInfo
				{
					buttonText = "Hard Rainbow Projectiles",
					toolTip = "Makes projectiles be rainbow but ye rainbow tis very harsh (real RGB)."
				},
				ButtonHelper.CreateNumeric("RedProj", 0, 10, Projectiles.red, new Action<int>(Projectiles.ApplyRed), (int v) => v.ToString(), "Makes projectiles more red.", false, "Red", null, null, true),
				ButtonHelper.CreateNumeric("GreenProj", 0, 10, Projectiles.green, new Action<int>(Projectiles.ApplyGreen), (int v) => v.ToString(), "Makes projectiles more green.", false, "Green", null, null, true),
				ButtonHelper.CreateNumeric("BlueProj", 0, 10, Projectiles.blue, new Action<int>(Projectiles.ApplyBlue), (int v) => v.ToString(), "Makes projectiles more blue.", false, "Blue", null, null, true),
				new ButtonInfo
				{
					buttonText = "Custom Colored Projectiles",
					toolTip = "Makes the projectile color the custom color (buttons above)."
				},
				new ButtonInfo
				{
					buttonText = "Friend Sided Projectiles",
					enableMethod = delegate()
					{
						Projectiles.friendSided = true;
					},
					disableMethod = delegate()
					{
						Projectiles.friendSided = false;
					},
					toolTip = "Makes projectiles only appear for you and your friends on the menu."
				},
				ButtonHelper.CreateNumeric("Friend Projectile Scale", 1, 5, Projectiles.friendProjectileScale, new Action<int>(Projectiles.ApplyFriendProjectileScale), (int v) => v.ToString(), "Changes the scale of projectiles sent by the Friend system.", false, null, null, null, true),
				new ButtonInfo
				{
					buttonText = "Client Sided Projectiles",
					enableMethod = delegate()
					{
						Projectiles.clientSided = true;
					},
					disableMethod = delegate()
					{
						Projectiles.clientSided = false;
					},
					toolTip = "Makes projectiles only appear for you."
				},
				new ButtonInfo
				{
					buttonText = "Override Projectile Index",
					method = delegate()
					{
						IndexPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						IndexPatch.enabled = false;
					},
					toolTip = "Forces a specific projectile index on random projectiles."
				},
				ButtonHelper.CreateNumeric("Change Projectile Index", 0, 15, Projectiles.targetProjectileIndex, new Action<int>(Projectiles.ApplyProjectileIndex), (int v) => (v + 1).ToString(), "Changes the targetted projectile index on the \"Override Projectile Index\" mod.", false, null, null, null, true),
				ButtonHelper.CreateNumeric("Change Projectile Delay", -1, 20, Projectiles.projDebounceIndex, new Action<int>(Projectiles.ApplyProjectileDelay), new Func<int, string>(Projectiles.DisplayProjectileDelay), "Gives the projectiles a delay before spawning another.", false, null, new Action<bool>(Projectiles.ProjectileDelayWarning), null, true),
				ButtonHelper.CreateNumeric("Change Snowball Size", 0, 5, Projectiles._snowballSize, new Action<int>(Projectiles.ApplySnowballSize), (int v) => (v + 1).ToString(), "Changes the size of the growing snowballs.", false, "Change Growing Snowball Size", null, null, true),
				new ButtonInfo
				{
					buttonText = "Random Growing Snowball Size",
					isTogglable = false,
					toolTip = "Randomizes the size of the growing snowballs."
				},
				ButtonHelper.CreateNumeric("Change Snowball Multiplication Factor", 1, 5, Projectiles.snowballMultiplicationFactor, new Action<int>(Projectiles.ApplySnowballMultiplicationFactor), (int v) => v.ToString(), "Changes the multiplication factor of the snowballs.", false, null, null, null, true),
				new ButtonInfo
				{
					buttonText = "Disable Snowball Impact Effect",
					method = new Action(Projectiles.DisableSnowballImpactEffect),
					toolTip = "Disables the impact effect that people get when hit with snowballs."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Room Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Room Creator",
					method = new Action(Important.RoomCreator),
					isTogglable = false,
					toolTip = "Create your own custom room!"
				},
				new ButtonInfo
				{
					buttonText = "Disconnect",
					method = delegate()
					{
						NetworkSystem.Instance.ReturnToSinglePlayer();
					},
					isTogglable = false,
					toolTip = "Disconnects you from the the room.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Reconnect",
					aliases = new string[]
					{
						"Rejoin"
					},
					method = new Action(Important.Reconnect),
					isTogglable = false,
					toolTip = "Reconnects you from and to the the room.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Cancel Reconnect",
					method = new Action(Important.CancelReconnect),
					isTogglable = false,
					toolTip = "Cancels the reconnection loop.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Join Last Room",
					method = delegate()
					{
						PhotonNetworkController.Instance.AttemptToJoinSpecificRoom(Main.lastRoom, JoinType.Solo);
					},
					isTogglable = false,
					toolTip = "Joins the last room you left.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Join Random",
					method = new Action(Important.JoinRandom),
					isTogglable = false,
					toolTip = "Joins a random public room.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Create Public",
					method = delegate()
					{
						Important.CreateRoom(Important.RandomRoomName(), true, 0, JoinType.Solo);
					},
					isTogglable = false,
					toolTip = "Creates a public room."
				},
				new ButtonInfo
				{
					buttonText = "Create Private",
					method = delegate()
					{
						Important.CreateRoom(Important.RandomRoomName(), false, 0, JoinType.Solo);
					},
					isTogglable = false,
					toolTip = "Creates a private room.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Fast Disconnect",
					method = delegate()
					{
						SinglePlayerPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						SinglePlayerPatch.enabled = false;
					},
					toolTip = "Uses the fastest method of disconnecting possible.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Join Menu Room",
					method = delegate()
					{
						PhotonNetworkController.Instance.AttemptToJoinSpecificRoom("<$SERALYTHREBORN_5.0.1>", JoinType.Solo);
					},
					isTogglable = false,
					toolTip = "Connects you to a room that is exclusive to <b>Seralyth Reborn</b> users.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Bypass Join Room Type",
					enableMethod = delegate()
					{
						JoinedRoomPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						JoinedRoomPatch.enabled = false;
					},
					toolTip = "Bypasses the immediate disconnection when trying to join a room that is in another map."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room",
					method = delegate()
					{
						Main.PromptText("What room would you like to join?", delegate
						{
							Important.QueueRoom(Main.keyboardInput);
						}, null, "Done", "Cancel");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to whatever room you desire every couple of seconds until connected.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"RUN\"",
					method = delegate()
					{
						Important.QueueRoom("RUN");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"RUN\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"HIDE\"",
					method = delegate()
					{
						Important.QueueRoom("HIDE");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"HIDE\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"DAISY\"",
					method = delegate()
					{
						Important.QueueRoom("DAISY");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"DAISY\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"DAISY01\"",
					method = delegate()
					{
						Important.QueueRoom("DAISY01");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"DAISY01\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"DAISY09\"",
					method = delegate()
					{
						Important.QueueRoom("DAISY09");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"DAISY09\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"JV3U\"",
					method = delegate()
					{
						Important.QueueRoom("JV3U");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"JV3U\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"J3VU\"",
					method = delegate()
					{
						Important.QueueRoom("J3VU");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"J3VU\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"PBBV\"",
					method = delegate()
					{
						Important.QueueRoom("PBBV");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"PBBV\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"BOT\"",
					method = delegate()
					{
						Important.QueueRoom("BOT");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"BOT\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"LUCIO\"",
					method = delegate()
					{
						Important.QueueRoom("LUCIO");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"LUCIO\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"VEN1\"",
					method = delegate()
					{
						Important.QueueRoom("VEN1");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"VEN1\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"SREN16\"",
					method = delegate()
					{
						Important.QueueRoom("SREN16");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"SREN16\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"SREN17\"",
					method = delegate()
					{
						Important.QueueRoom("SREN17");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"SREN17\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"SREN18\"",
					method = delegate()
					{
						Important.QueueRoom("SREN18");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"SREN18\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"HELP\"",
					method = delegate()
					{
						Important.QueueRoom("HELP");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"HELP\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"STATUE\"",
					method = delegate()
					{
						Important.QueueRoom("STATUE");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"STATUE\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"ECHO\"",
					method = delegate()
					{
						Important.QueueRoom("ECHO");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"ECHO\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"MOD\"",
					method = delegate()
					{
						Important.QueueRoom("MOD");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"MOD\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"MODS\"",
					method = delegate()
					{
						Important.QueueRoom("MODS");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"MODS\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"HACK\"",
					method = delegate()
					{
						Important.QueueRoom("HACK");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"HACK\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"HACKER\"",
					method = delegate()
					{
						Important.QueueRoom("HACKER");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"HACKER\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"LEMUR\"",
					method = delegate()
					{
						Important.QueueRoom("LEMUR");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"LEMUR\" every couple of seconds until connected. Lemming joins this code very often."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"JMANCURLY\"",
					method = delegate()
					{
						Important.QueueRoom("JMANCURLY");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"JMANCURLY\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"JMAN\"",
					method = delegate()
					{
						Important.QueueRoom("JMAN");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"JMAN\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"ELLIOT\"",
					method = delegate()
					{
						Important.QueueRoom("ELLIOT");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"ELLIOT\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"TYLERVR\"",
					method = delegate()
					{
						Important.QueueRoom("TYLERVR");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"TYLERVR\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"JUANGTAG\"",
					method = delegate()
					{
						Important.QueueRoom("JUANGTAG");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"JUANGTAG\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"GHOST\"",
					method = delegate()
					{
						Important.QueueRoom("GHOST");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"GHOST\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"GULLIBLE\"",
					method = delegate()
					{
						Important.QueueRoom("GULLIBLE");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"GULLIBLE\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"GAY\"",
					method = delegate()
					{
						Important.QueueRoom("GAY");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"GAY\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"FURRY\"",
					method = delegate()
					{
						Important.QueueRoom("FURRY");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"FURRY\" every couple of seconds until connected."
				},
				new ButtonInfo
				{
					buttonText = "Auto Join Room \"FORSAKEN\"",
					method = delegate()
					{
						Important.QueueRoom("FORSAKEN");
					},
					isTogglable = false,
					toolTip = "Automatically attempts to connect to room \"FORSAKEN\" every couple of seconds until connected."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Important Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Exit Gorilla Tag",
					aliases = new string[]
					{
						"Quit Gorilla Tag",
						"Exit Game",
						"Quit Game",
						"Exit App",
						"Quit App"
					},
					method = delegate()
					{
						Main.Prompt("Are you sure you want to exit Gorilla Tag?", delegate
						{
							Preferences.Save();
							Application.Quit();
						}, null, "Yes", "No");
					},
					isTogglable = false,
					toolTip = "Closes Gorilla Tag.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Restart Gorilla Tag",
					aliases = new string[]
					{
						"Restart Game",
						"Restart App"
					},
					method = delegate()
					{
						Main.Prompt("Are you sure you want to restart Gorilla Tag?", new Action(Important.RestartGame), null, "Yes", "No");
					},
					isTogglable = false,
					toolTip = "Restarts Gorilla Tag.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Open Gorilla Tag Folder",
					method = new Action(Important.OpenGorillaTagFolder),
					isTogglable = false,
					toolTip = "Opens the folder in which your game is located.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Discord RPC",
					aliases = new string[]
					{
						"Self Tracker"
					},
					method = new Action(Important.DiscordRPC),
					disableMethod = new Action(Important.DisableDiscordRPC),
					toolTip = "Gives you a indicator on Discord that you are using Seralyth Reborn.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Media Integration",
					aliases = new string[]
					{
						"Spotify"
					},
					enableMethod = new Action(Important.EnsureIntegrationProgram),
					method = new Action(Important.MediaIntegration),
					disableMethod = new Action(Important.DisableMediaIntegration),
					toolTip = "Shows you what media you are watching/listening to in the top left. To switch media, open the menu and use your left joystick.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Anti Hand Tap",
					enableMethod = delegate()
					{
						HandTapPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						HandTapPatch.enabled = false;
					},
					toolTip = "Stops all hand tap sounds from being played."
				},
				new ButtonInfo
				{
					buttonText = "First Person Camera",
					enableMethod = new Action(Important.EnableFPC),
					postMethod = new Action(Important.MoveFPC),
					disableMethod = new Action(Important.DisableFPC),
					toolTip = "Makes your camera output what you see in VR.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Force Enable Hands",
					enableMethod = delegate()
					{
						Important.ForceEnableHands(true);
					},
					disableMethod = delegate()
					{
						Important.ForceEnableHands(false);
					},
					toolTip = "Prevents your hands from disconnecting.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Oculus Report Menu <color=grey>[</color><color=green>X</color><color=grey>]</color>",
					method = new Action(Important.OculusReportMenu),
					toolTip = "Opens the Oculus report menu when holding <color=green>X</color>."
				},
				new ButtonInfo
				{
					buttonText = "Accept TOS",
					enableMethod = delegate()
					{
						TOSPatches.enabled = true;
					},
					method = new Action(Important.AcceptTOS),
					disableMethod = delegate()
					{
						TOSPatches.enabled = false;
					},
					toolTip = "Accepts the Terms of Service for you."
				},
				new ButtonInfo
				{
					buttonText = "Bypass K-ID Restrictions",
					overlapText = "Bypass k-ID Restrictions",
					method = delegate()
					{
						PermissionPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						PermissionPatch.enabled = false;
					},
					toolTip = "Bypasses the permission restrictions held by k-ID for underage users."
				},
				new ButtonInfo
				{
					buttonText = "Copy Player Position",
					method = new Action(Important.CopyPlayerPosition),
					isTogglable = false,
					toolTip = "Copies the current player position to the clipboard.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Clear Notifications",
					method = new Action(NotificationManager.ClearAllNotifications),
					isTogglable = false,
					toolTip = "Clears your notifications.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Anti AFK",
					enableMethod = delegate()
					{
						PhotonNetworkController.Instance.disableAFKKick = true;
					},
					disableMethod = delegate()
					{
						PhotonNetworkController.Instance.disableAFKKick = false;
					},
					toolTip = "Doesn't let you get kicked for being AFK."
				},
				new ButtonInfo
				{
					buttonText = "Disable Network Triggers",
					enableMethod = delegate()
					{
						NetworkTriggerPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						NetworkTriggerPatch.enabled = false;
					},
					toolTip = "Disables the network triggers, so you can change maps without disconnecting."
				},
				new ButtonInfo
				{
					buttonText = "Disable Map Triggers",
					enableMethod = delegate()
					{
						Main.GetObject("Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab").SetActive(false);
					},
					disableMethod = delegate()
					{
						Main.GetObject("Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab").SetActive(true);
					},
					toolTip = "Disables the map triggers, so you can change maps without loading them."
				},
				new ButtonInfo
				{
					buttonText = "Disable Quit Box",
					enableMethod = delegate()
					{
						QuitBoxPatch.enabled = false;
					},
					disableMethod = delegate()
					{
						QuitBoxPatch.enabled = true;
					},
					toolTip = "Disables the box under the map that closes your game."
				},
				new ButtonInfo
				{
					buttonText = "Physical Quit Box",
					enableMethod = new Action(Important.PhysicalQuitbox),
					disableMethod = new Action(Important.DisablePhysicalQuitbox),
					toolTip = "Makes the quitbox physical, letting you see and walk on it."
				},
				new ButtonInfo
				{
					buttonText = "Stump Quit Box",
					enableMethod = delegate()
					{
						QuitBoxPatch.teleportToStump = true;
					},
					disableMethod = delegate()
					{
						QuitBoxPatch.teleportToStump = false;
					},
					toolTip = "Disables the box under the map that closes your game."
				},
				new ButtonInfo
				{
					buttonText = "Block on Mute",
					method = new Action(Important.BlockOnMute),
					toolTip = "Disables any muted players' rig unless you need to see them."
				},
				new ButtonInfo
				{
					buttonText = "Steam Refund Timer",
					method = delegate()
					{
						if (Main.playTime > 6000f)
						{
							NotificationManager.information["REFUND"] = "Refund soon";
							return;
						}
						NotificationManager.information.Remove("REFUND");
					},
					enableMethod = new Action(Important.CheckNewAcc),
					disableMethod = delegate()
					{
						NotificationManager.information.Remove("REFUND");
					},
					toolTip = "Alerts you when you are nearby the steam refund time."
				},
				new ButtonInfo
				{
					buttonText = "Advanced Ban Message",
					enableMethod = delegate()
					{
						ErrorPatches.enabled = true;
					},
					disableMethod = delegate()
					{
						ErrorPatches.enabled = false;
					},
					toolTip = "Shows more information, such as remaining time and unban date, when banned.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "120 FPS",
					method = delegate()
					{
						Important.CapFPS(120);
					},
					toolTip = "Caps your FPS at 120 frames per second."
				},
				new ButtonInfo
				{
					buttonText = "90 FPS",
					method = delegate()
					{
						Important.CapFPS(90);
					},
					toolTip = "Caps your FPS at 90 frames per second."
				},
				new ButtonInfo
				{
					buttonText = "72 FPS",
					method = delegate()
					{
						Important.CapFPS(72);
					},
					toolTip = "Caps your FPS at 72 frames per second."
				},
				new ButtonInfo
				{
					buttonText = "60 FPS",
					method = delegate()
					{
						Important.CapFPS(60);
					},
					toolTip = "Caps your FPS at 60 frames per second."
				},
				new ButtonInfo
				{
					buttonText = "45 FPS",
					method = delegate()
					{
						Important.CapFPS(45);
					},
					toolTip = "Caps your FPS at 45 frames per second."
				},
				new ButtonInfo
				{
					buttonText = "30 FPS",
					method = delegate()
					{
						Important.CapFPS(30);
					},
					toolTip = "Caps your FPS at 30 frames per second."
				},
				new ButtonInfo
				{
					buttonText = "15 FPS",
					method = delegate()
					{
						Important.CapFPS(15);
					},
					toolTip = "Caps your FPS at 15 frames per second."
				},
				new ButtonInfo
				{
					buttonText = "Unlock FPS",
					method = new Action(Important.UncapFPS),
					disableMethod = delegate()
					{
						Application.targetFrameRate = 144;
					},
					toolTip = "Unlocks your FPS."
				},
				new ButtonInfo
				{
					buttonText = "PC Button Click",
					aliases = new string[]
					{
						"PC Click"
					},
					method = new Action(Important.PCButtonClick),
					disableMethod = new Action(Important.DisablePCButtonClick),
					toolTip = "Lets you click in-game buttons with your mouse."
				},
				new ButtonInfo
				{
					buttonText = "PC Controller Emulation",
					method = new Action(Important.PCControllerEmulation),
					toolTip = "Allows you to press buttons on your in-game controllers using your keyboard."
				},
				new ButtonInfo
				{
					buttonText = "Unlock Competitive Queue",
					method = delegate()
					{
						GorillaComputer.instance.CompQueueUnlockButtonPress();
					},
					isTogglable = false,
					toolTip = "Permanently unlocks the competitive queue."
				},
				new ButtonInfo
				{
					buttonText = "Change Queue to Default",
					overlapText = "Change Queue <color=grey>[</color><color=green>Default</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.currentQueue = "DEFAULT";
					},
					isTogglable = false,
					toolTip = "Changes your queue to default."
				},
				new ButtonInfo
				{
					buttonText = "Change Queue to Minigames",
					overlapText = "Change Queue <color=grey>[</color><color=green>Minigames</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.currentQueue = "MINIGAMES";
					},
					isTogglable = false,
					toolTip = "Changes your queue to minigames."
				},
				new ButtonInfo
				{
					buttonText = "Change Queue to Competitive",
					overlapText = "Change Queue <color=grey>[</color><color=green>Competitive</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.currentQueue = "COMPETITIVE";
					},
					isTogglable = false,
					toolTip = "Changes your queue to competitive."
				},
				new ButtonInfo
				{
					buttonText = "Disable April Fools FX",
					enableMethod = new Action(Important.DisableAprilFoolsFX),
					disableMethod = new Action(Important.EnableAprilFoolsFX),
					toolTip = "Disables the April Fools effect in Gorilla Tag 2026."
				},
				new ButtonInfo
				{
					buttonText = "Change Target Gamemode <color=grey>[</color><color=green>Casual</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.SetGameModeWithoutButton("Casual");
					},
					isTogglable = false,
					toolTip = "Changes your target gamemode to casual."
				},
				new ButtonInfo
				{
					buttonText = "Change Target Gamemode <color=grey>[</color><color=green>Infection</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.SetGameModeWithoutButton("Infection");
					},
					isTogglable = false,
					toolTip = "Changes your target gamemode to infection."
				},
				new ButtonInfo
				{
					buttonText = "Change Target Gamemode <color=grey>[</color><color=green>Hunt</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.SetGameModeWithoutButton("HuntDown");
					},
					isTogglable = false,
					toolTip = "Changes your target gamemode to hunt."
				},
				new ButtonInfo
				{
					buttonText = "Change Target Gamemode <color=grey>[</color><color=green>Paintbrawl</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.SetGameModeWithoutButton("Paintbrawl");
					},
					isTogglable = false,
					toolTip = "Changes your target gamemode to paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Change Target Gamemode <color=grey>[</color><color=green>Ambush</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.SetGameModeWithoutButton("Ambush");
					},
					isTogglable = false,
					toolTip = "Changes your target gamemode to ambush."
				},
				new ButtonInfo
				{
					buttonText = "Change Target Gamemode <color=grey>[</color><color=green>Freeze Tag</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.SetGameModeWithoutButton("FreezeTag");
					},
					isTogglable = false,
					toolTip = "Changes your target gamemode to freeze tag."
				},
				new ButtonInfo
				{
					buttonText = "Change Target Gamemode <color=grey>[</color><color=green>Ghost Tag</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.SetGameModeWithoutButton("Ghost");
					},
					isTogglable = false,
					toolTip = "Changes your target gamemode to ghost tag."
				},
				new ButtonInfo
				{
					buttonText = "Change Target Gamemode <color=grey>[</color><color=green>Custom</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.SetGameModeWithoutButton("Custom");
					},
					isTogglable = false,
					toolTip = "Changes your target gamemode to custom."
				},
				new ButtonInfo
				{
					buttonText = "Change Target Gamemode <color=grey>[</color><color=green>Guardian</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.SetGameModeWithoutButton("Guardian");
					},
					isTogglable = false,
					toolTip = "Changes your target gamemode to guardian."
				},
				new ButtonInfo
				{
					buttonText = "Change Target Gamemode <color=grey>[</color><color=green>Prop Hunt</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.SetGameModeWithoutButton("PropHunt");
					},
					isTogglable = false,
					toolTip = "Changes your target gamemode to prop hunt."
				},
				new ButtonInfo
				{
					buttonText = "Change Target Gamemode <color=grey>[</color><color=green>Super Infection</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.SetGameModeWithoutButton("SuperInfect");
					},
					isTogglable = false,
					toolTip = "Changes your target gamemode to super infection."
				},
				new ButtonInfo
				{
					buttonText = "Change Target Gamemode <color=grey>[</color><color=green>Error</color><color=grey>]</color>",
					method = delegate()
					{
						GorillaComputer.instance.SetGameModeWithoutButton("None");
					},
					isTogglable = false,
					toolTip = "Changes your target gamemode to none."
				},
				new ButtonInfo
				{
					buttonText = "Connect to US",
					aliases = new string[]
					{
						"US VPN",
						"Connect to United States",
						"United States VPN"
					},
					method = delegate()
					{
						Important.ConnectToRegion("us");
					},
					toolTip = "Connects you to the United States servers."
				},
				new ButtonInfo
				{
					buttonText = "Connect to US West",
					aliases = new string[]
					{
						"Connect to USW",
						"USW VPN",
						"US West VPN",
						"Connect to United States West",
						"United States West VPN"
					},
					method = delegate()
					{
						Important.ConnectToRegion("usw");
					},
					toolTip = "Connects you to the western United States servers."
				},
				new ButtonInfo
				{
					buttonText = "Connect to EU",
					aliases = new string[]
					{
						"EU VPN",
						"Connect to Europe",
						"Europe VPN"
					},
					method = delegate()
					{
						Important.ConnectToRegion("eu");
					},
					toolTip = "Connects you to the Europe servers."
				},
				new ButtonInfo
				{
					buttonText = "Reauthenticate",
					method = new Action(MothershipAuthenticator.Instance.BeginLoginFlow),
					isTogglable = false,
					toolTip = "Restarts the login flow that happens at the beginning of the game.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Safety Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "No Finger Movement",
					aliases = new string[]
					{
						"Disable Fingers"
					},
					postMethod = new Action(Safety.NoFinger),
					toolTip = "Makes your fingers not move, so you can use wall walk without getting called out."
				},
				new ButtonInfo
				{
					buttonText = "Fake Oculus Menu <color=grey>[</color><color=green>X</color><color=grey>]</color>",
					method = new Action(Safety.FakeOculusMenu),
					toolTip = "Imitates opening your Oculus menu when holding <color=green>X</color>."
				},
				new ButtonInfo
				{
					buttonText = "Fake Report Menu <color=grey>[</color><color=green>Y</color><color=grey>]</color>",
					method = new Action(Safety.FakeReportMenu),
					toolTip = "Imitates opening the report menu when holding <color=green>Y</color>."
				},
				new ButtonInfo
				{
					buttonText = "Fake Broken Controller <color=grey>[</color><color=green>X</color><color=grey>]</color>",
					enableMethod = delegate()
					{
						Main.GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/LeftHandTriggerCollider").GetComponent<Collider>().enabled = false;
					},
					method = new Action(Safety.FakeBrokenController),
					disableMethod = delegate()
					{
						Main.GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/LeftHandTriggerCollider").GetComponent<Collider>().enabled = true;
					},
					toolTip = "Makes you look like your left controller is broken, hold <color=green>X</color> to move your right hand with your left hand."
				},
				new ButtonInfo
				{
					buttonText = "Fake Power Off <color=grey>[</color><color=green>J</color><color=grey>]</color>",
					method = new Action(Safety.FakePowerOff),
					toolTip = "Imitates turning off your headset when holding down your <color=green>joystick</color>."
				},
				new ButtonInfo
				{
					buttonText = "Fake Valve Tracking <color=grey>[</color><color=green>J</color><color=grey>]</color>",
					enableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate += Safety.FakeValveTracking;
					},
					disableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate -= Safety.FakeValveTracking;
					},
					toolTip = "Imitates what happens when your headset disconnects on a Valve Index when holding your <color=green>right joystick</color>."
				},
				new ButtonInfo
				{
					buttonText = "Disable Gamemode Buttons",
					enableMethod = delegate()
					{
						Safety.SetGamemodeButtonActive(false);
					},
					disableMethod = delegate()
					{
						Safety.SetGamemodeButtonActive(true);
					},
					toolTip = "Disables the gamemode buttons."
				},
				new ButtonInfo
				{
					buttonText = "Support Page Spoof",
					method = new Action(Safety.SpoofSupportPage),
					toolTip = "Makes the support page appear as if you are on Oculus."
				},
				new ButtonInfo
				{
					buttonText = "Flush RPCs",
					method = new Action(Main.RPCProtection),
					isTogglable = false,
					toolTip = "Flushes all RPC calls, good after you stop spamming."
				},
				new ButtonInfo
				{
					buttonText = "Anti Crash",
					overlapText = "Exploit Guard",
					aliases = new string[]
					{
						"Anti Crash"
					},
					enableMethod = delegate()
					{
						AntiCrashPatches.enabled = true;
					},
					disableMethod = delegate()
					{
						AntiCrashPatches.enabled = false;
					},
					toolTip = "Prevents crashers from completely annihilating your computer.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Anti Ban Crash",
					enableMethod = delegate()
					{
						BanPatches.AntiBanCrash1.enabled = true;
					},
					disableMethod = delegate()
					{
						BanPatches.AntiBanCrash1.enabled = false;
					},
					toolTip = "Prevents your game from crashing when you are banned."
				},
				new ButtonInfo
				{
					buttonText = "Anti Kick",
					enableMethod = new Action(Experimental.OnlySerializeNecessary),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Only networks the necessities to prevent getting kicked."
				},
				new ButtonInfo
				{
					buttonText = "Anti Name Ban",
					enableMethod = delegate()
					{
						BanPatches.enabled = true;
					},
					method = new Action(Safety.AntiNameBan),
					disableMethod = delegate()
					{
						BanPatches.enabled = false;
					},
					toolTip = "Prevents you from getting banned for setting your name to bad things."
				},
				new ButtonInfo
				{
					buttonText = "Anti Stump Kick",
					enableMethod = delegate()
					{
						GroupPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						GroupPatch.enabled = false;
					},
					toolTip = "Stops people from group kicking you.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Auto Clear Cache",
					method = new Action(Safety.AutoClearCache),
					toolTip = "Automatically clears your game's cache (garbage collector) every minute to prevent memory leaks.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Anti Moderator",
					method = new Action(Safety.AntiModerator),
					toolTip = "When someone with the stick joins, you get disconnected and their player ID and room code gets saved to a file."
				},
				new ButtonInfo
				{
					buttonText = "Anti Content Creator",
					method = new Action(Safety.AntiContentCreator),
					toolTip = "When a content creator joins, you get disconnected and their player ID and room code gets saved to a file."
				},
				new ButtonInfo
				{
					buttonText = "Cosmetic Notifications",
					method = new Action(Safety.CosmeticNotifications),
					toolTip = "Sends you a notification if there is a Finger Painter, Illustrator, Administrator, Stick, Forest Guide, or Another Axiom Creator in your room."
				},
				new ButtonInfo
				{
					buttonText = "Steam Detector",
					method = new Action(Important.SteamDetector),
					toolTip = "Detects when a player in your room is on Steam.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Bypass Automod",
					method = new Action(Safety.BypassAutomod),
					toolTip = "Attempts to bypass automod muting yourself and others."
				},
				new ButtonInfo
				{
					buttonText = "Bypass Mod Checkers",
					enableMethod = delegate()
					{
						PropertiesPatches.enabled = true;
					},
					method = new Action(Safety.BypassModCheckers),
					disableMethod = delegate()
					{
						PropertiesPatches.enabled = false;
					},
					toolTip = "Tells players using mod checkers that you have no mods."
				},
				new ButtonInfo
				{
					buttonText = "Undetected Mode",
					enableMethod = delegate()
					{
						StealthManager.SetEnabled(true);
					},
					disableMethod = delegate()
					{
						StealthManager.SetEnabled(false);
					},
					toolTip = "Keeps every mod's outgoing RPCs under the anti-cheat thresholds, re-arms the counters each tick, and blocks name and report checks."
				},
				new ButtonInfo
				{
					buttonText = "Bypass Cosmetic Check",
					method = delegate()
					{
						RequestPatch.bypassCosmeticCheck = true;
					},
					disableMethod = delegate()
					{
						RequestPatch.bypassCosmeticCheck = false;
					},
					toolTip = "Turns off the networking for any cosmetic mods, stopping people from seeing if you're using one."
				},
				new ButtonInfo
				{
					buttonText = "Spoof Platform",
					aliases = new string[]
					{
						"Platform Spoof"
					},
					enableMethod = delegate()
					{
						Safety.SpoofPlatform(true);
					},
					disableMethod = delegate()
					{
						Safety.SpoofPlatform(false);
					},
					toolTip = "Allows you to be seen as a Quest player to some mod checkers."
				},
				new ButtonInfo
				{
					buttonText = "Anti Predictions",
					enableMethod = new Action(Safety.AntiPredictions),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Prevents people from checking if your predictions are too high."
				},
				new ButtonInfo
				{
					buttonText = "Anti Report <color=grey>[</color><color=green>Disconnect</color><color=grey>]</color>",
					method = new Action(Safety.AntiReportDisconnect),
					toolTip = "Disconnects you from the room when anyone comes near your report button."
				},
				new ButtonInfo
				{
					buttonText = "Anti Report <color=grey>[</color><color=green>Reconnect</color><color=grey>]</color>",
					method = new Action(Safety.AntiReportReconnect),
					toolTip = "Disconnects and reconnects you from the room when anyone comes near your report button."
				},
				new ButtonInfo
				{
					buttonText = "Anti Report <color=grey>[</color><color=green>Join Random</color><color=grey>]</color>",
					method = new Action(Safety.AntiReportJoinRandom),
					toolTip = "Connects you to a random the room when anyone comes near your report button."
				},
				new ButtonInfo
				{
					buttonText = "Anti Report <color=grey>[</color><color=green>Oculus</color><color=grey>]</color>",
					enableMethod = new Action(Safety.EnableAntiOculusReport),
					disableMethod = new Action(Safety.DisableAntiOculusReport),
					toolTip = "Disconnects you from the room when you get reported with the Oculus report menu."
				},
				new ButtonInfo
				{
					buttonText = "Anti Report <color=grey>[</color><color=green>Anti Cheat</color><color=grey>]</color>",
					enableMethod = delegate()
					{
						AntiCheatPatches.SendReportPatch.AntiACReport = true;
					},
					disableMethod = delegate()
					{
						AntiCheatPatches.SendReportPatch.AntiACReport = false;
					},
					toolTip = "Disconnects you from the room when you get reported by the anti cheat."
				},
				new ButtonInfo
				{
					buttonText = "Anti Report <color=grey>[</color><color=green>Notify</color><color=grey>]</color>",
					method = new Action(Safety.AntiReportNotify),
					toolTip = "Tells you when people come near your report button, but doesn't do anything."
				},
				new ButtonInfo
				{
					buttonText = "Anti Report <color=grey>[</color><color=green>Overlay</color><color=grey>]</color>",
					method = new Action(Safety.AntiReportOverlay),
					toolTip = "Shows you an overlay when people come near your report button, but doesn't do anything."
				},
				new ButtonInfo
				{
					buttonText = "Show Anti Cheat Reports <color=grey>[</color><color=green>Self</color><color=grey>]</color>",
					enableMethod = delegate()
					{
						AntiCheatPatches.SendReportPatch.AntiCheatSelf = true;
					},
					disableMethod = delegate()
					{
						AntiCheatPatches.SendReportPatch.AntiCheatSelf = false;
					},
					toolTip = "Gives you a notification every time you have been reported by the anti cheat."
				},
				new ButtonInfo
				{
					buttonText = "Show Anti Cheat Reports <color=grey>[</color><color=green>All</color><color=grey>]</color>",
					enableMethod = delegate()
					{
						AntiCheatPatches.SendReportPatch.AntiCheatAll = true;
					},
					disableMethod = delegate()
					{
						AntiCheatPatches.SendReportPatch.AntiCheatAll = false;
					},
					toolTip = "Gives you a notification every time anyone has been reported by the anti cheat."
				},
				new ButtonInfo
				{
					buttonText = "Change Identity",
					method = new Action(Safety.ChangeIdentity),
					isTogglable = false,
					toolTip = "Changes your name and color to something a new player would have."
				},
				new ButtonInfo
				{
					buttonText = "Change Identity <color=grey>[</color><color=green>Normal</color><color=grey>]</color>",
					method = new Action(Safety.ChangeIdentityRegular),
					isTogglable = false,
					toolTip = "Changes your name and color to something a regular player would have."
				},
				new ButtonInfo
				{
					buttonText = "Change Identity <color=grey>[</color><color=green>Custom</color><color=grey>]</color>",
					method = new Action(Safety.ChangeIdentityCustom),
					isTogglable = false,
					toolTip = "Changes your name and color to whatever you desire."
				},
				new ButtonInfo
				{
					buttonText = "Change Identity on Disconnect",
					method = delegate()
					{
						Safety.ChangeIdentityOnDisconnect(new Action(Safety.ChangeIdentity));
					},
					toolTip = "When you leave, your name and color will be set to something a new player would have."
				},
				new ButtonInfo
				{
					buttonText = "Change Identity on Disconnect <color=grey>[</color><color=green>Normal</color><color=grey>]</color>",
					method = delegate()
					{
						Safety.ChangeIdentityOnDisconnect(new Action(Safety.ChangeIdentityRegular));
					},
					toolTip = "When you leave, your name and color will be set to something a regular player would have."
				},
				new ButtonInfo
				{
					buttonText = "Change Identity on Disconnect <color=grey>[</color><color=green>Child</color><color=grey>]</color>",
					method = delegate()
					{
						Safety.ChangeIdentityOnDisconnect(new Action(Safety.ChangeIdentityCustom));
					},
					toolTip = "When you leave, your name and color will be set to whatever you desire."
				},
				new ButtonInfo
				{
					buttonText = "FPS Spoof",
					method = new Action(Safety.FPSSpoof),
					disableMethod = delegate()
					{
						FPSPatch.enabled = false;
					},
					toolTip = "Makes your FPS appear different for other players and the competitive bot."
				},
				new ButtonInfo
				{
					buttonText = "Ping Spoof",
					enableMethod = new Action(Safety.PingSpoof),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Makes your ping appear different for other players and the competitive bot."
				},
				new ButtonInfo
				{
					buttonText = "Name Spoof",
					method = new Action(Safety.NameSpoof),
					toolTip = "Changes your name on the leaderboard to something random, but not on your rig."
				},
				new ButtonInfo
				{
					buttonText = "Color Spoof",
					method = new Action(Safety.ColorSpoof),
					toolTip = "Makes your color appear different to every player."
				},
				new ButtonInfo
				{
					buttonText = "Unload Menu",
					method = delegate()
					{
						Main.Prompt("Are you sure you want unload the menu?", new Action(Main.UnloadMenu), null, "Yes", "No");
					},
					isTogglable = false,
					toolTip = "Unloads the menu from your game."
				},
				new ButtonInfo
				{
					buttonText = "Disable Anti Telemetry",
					enableMethod = delegate()
					{
						TelemetryPatches.enabled = false;
					},
					disableMethod = delegate()
					{
						TelemetryPatches.enabled = true;
					},
					toolTip = "Allows the game to send log data to Gorilla Tag's servers."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Movement Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Platforms",
					overlapText = "Platforms <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					postMethod = delegate()
					{
						Movement.Platforms(null, null);
					},
					toolTip = "Spawns platforms on your hands when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Trigger Platforms",
					overlapText = "Trigger Platforms <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					postMethod = delegate()
					{
						Movement.Platforms(new bool?(Main.leftTrigger > 0.5f), new bool?(Main.rightTrigger > 0.5f));
					},
					toolTip = "Spawns platforms on your hands when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Frozone",
					overlapText = "Frozone <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.Frozone),
					toolTip = "Spawns slippery blocks under your hands using <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Platform Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.PlatformSpam),
					toolTip = "Spawns legacy platforms rapidly at your hand for those who have networked platforms."
				},
				new ButtonInfo
				{
					buttonText = "Platform Gun",
					method = new Action(Movement.PlatformGun),
					toolTip = "Spawns legacy platforms rapidly wherever your hand desires for those who have networked platforms."
				},
				new ButtonInfo
				{
					buttonText = "Fly <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					aliases = new string[]
					{
						"Super Monke"
					},
					method = new Action(Movement.Fly),
					toolTip = "Sends your character forwards when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Trigger Fly <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Movement.TriggerFly),
					toolTip = "Sends your character forwards when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Noclip Fly <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.NoclipFly),
					toolTip = "Sends your character forwards and makes you go through objects when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Joystick Fly <color=grey>[</color><color=green>J</color><color=grey>]</color>",
					method = new Action(Movement.JoystickFly),
					toolTip = "Sends your character in whatever direction you are pointing your <color=green>joystick</color> in."
				},
				new ButtonInfo
				{
					buttonText = "Bark Fly <color=grey>[</color><color=green>J</color><color=grey>]</color>",
					postMethod = new Action(Movement.BarkFly),
					toolTip = "Acts like the fly that Bark has. Credits to KyleTheScientist."
				},
				new ButtonInfo
				{
					buttonText = "Hand Fly <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.HandFly),
					toolTip = "Sends your character in your hand's direction when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Fly Towards Gun",
					method = new Action(Movement.FlyTowardsGun),
					toolTip = "Sends your character towards whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Slingshot Fly <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.SlingshotFly),
					toolTip = "Sends your character forwards, in a more elastic manner, when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Zero Gravity Slingshot Fly <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.ZeroGravitySlingshotFly),
					toolTip = "Sends your character forwards, in a more elastic manner without gravity, when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Slingshot Bark Fly <color=grey>[</color><color=green>J</color><color=grey>]</color>",
					method = new Action(Movement.VelocityBarkFly),
					toolTip = "Acts like the fly that Bark has, mixed with slingshot fly. Credits to KyleTheScientist."
				},
				new ButtonInfo
				{
					buttonText = "WASD Fly",
					aliases = new string[]
					{
						"PC Fly"
					},
					enableMethod = new Action(Movement.EnableWASDFly),
					method = new Action(Movement.WASDFly),
					disableMethod = delegate()
					{
						GTPlayer.Instance.GetControllerTransform(false).parent.rotation = Quaternion.Euler(0f, 0f, 0f);
					},
					toolTip = "Moves your rig with <color=green>WASD</color>."
				},
				new ButtonInfo
				{
					buttonText = "Advanced WASD Fly",
					enableMethod = new Action(Movement.EnableAdvancedWASDFly),
					method = new Action(Movement.AdvancedWASDFly),
					disableMethod = delegate()
					{
						Cursor.lockState = CursorLockMode.None;
					},
					toolTip = "Moves your rig with <color=green>WASD</color> and <color=green>Space</color>, hold <color=green>Left Shift</color> to boost. Hold <color=green>Right Click</color> to look around, <color=green>Left Click</color> to place your right hand, <color=green>Q</color> and <color=green>E</color> to reach forward."
				},
				new ButtonInfo
				{
					buttonText = "Dash <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.Dash),
					toolTip = "Flings your character forwards when pressing <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Reverse Velocity <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.ReverseVelocity),
					toolTip = "Reverses your current velocity when you press <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Bird Fly",
					method = new Action(Movement.BirdFly),
					toolTip = "Makes you fly like a bird when you flap your wings."
				},
				new ButtonInfo
				{
					buttonText = "Iron Man",
					aliases = new string[]
					{
						"Iron Monke"
					},
					method = new Action(Movement.IronMan),
					toolTip = "Turns you into iron man, rotate your hands around to change direction."
				},
				new ButtonInfo
				{
					buttonText = "Spider Man",
					aliases = new string[]
					{
						"Spider Monke"
					},
					method = new Action(Movement.SpiderMan),
					disableMethod = new Action(Movement.DisableSpiderMan),
					toolTip = "Turns you into spider man, use your <color=green>grips</color> to shoot webs."
				},
				new ButtonInfo
				{
					buttonText = "Grappling Hooks",
					method = new Action(Movement.GrapplingHooks),
					disableMethod = new Action(Movement.DisableSpiderMan),
					toolTip = "Gives you grappling hooks, use your <color=green>grips</color> to shoot them."
				},
				new ButtonInfo
				{
					buttonText = "Portal Gun",
					aliases = new string[]
					{
						"Portals"
					},
					method = new Action(Movement.PortalGun),
					disableMethod = new Action(Movement.DisablePortalGun),
					toolTip = "Gives you a gun to spawn portals that can be seen and walked through."
				},
				new ButtonInfo
				{
					buttonText = "Drive <color=grey>[</color><color=green>J</color><color=grey>]</color>",
					aliases = new string[]
					{
						"Car Monke"
					},
					method = new Action(Movement.Drive),
					toolTip = "Lets you drive around in your invisible car. Use the <color=green>joystick</color> to move."
				},
				new ButtonInfo
				{
					buttonText = "Hard Drive <color=grey>[</color><color=green>J</color><color=grey>]</color>",
					overlapText = "Sticky Drive <color=grey>[</color><color=green>J</color><color=grey>]</color>",
					method = new Action(Movement.HardDrive),
					toolTip = "Similar to drive, but locks you to the ground."
				},
				new ButtonInfo
				{
					buttonText = "Noclip <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Movement.Noclip),
					toolTip = "Makes you go through objects when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Up And Down",
					method = new Action(Movement.UpAndDown),
					toolTip = "Makes you go up when holding your <color=green>trigger</color>, and down when holding your <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Left And Right",
					method = new Action(Movement.LeftAndRight),
					toolTip = "Makes you go left when holding your <color=green>trigger</color>, and right when holding your <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Forwards And Backwards",
					method = new Action(Movement.ForwardsAndBackwards),
					toolTip = "Makes you go forwards when holding your <color=green>trigger</color>, and backwards when holding your <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Size Changer",
					method = new Action(Movement.SizeChanger),
					enableMethod = new Action(Movement.DisableSizeChanger),
					disableMethod = new Action(Movement.DisableSizeChanger),
					toolTip = "Increase your size by holding <color=green>trigger</color>, and decrease your size by holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Auto Walk <color=grey>[</color><color=green>J</color><color=grey>]</color>",
					aliases = new string[]
					{
						"Ghost Walk",
						"Walk Simulator"
					},
					method = new Action(Movement.AutoWalk),
					toolTip = "Makes your character automatically walk when using the <color=green>joystick</color>."
				},
				new ButtonInfo
				{
					buttonText = "Auto Funny Run <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.AutoFunnyRun),
					toolTip = "Makes your character automatically funny run when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Auto Pinch Climb <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.AutoPinchClimb),
					toolTip = "Makes your character automatically pinch climb when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Auto Elevator Climb <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.AutoElevatorClimb),
					toolTip = "Makes your character automatically elevator climb when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Auto Branch <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.AutoBranch),
					toolTip = "Makes your character automatically branch when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Force Tag Freeze",
					method = new Action(Movement.ForceTagFreeze),
					disableMethod = new Action(Movement.NoTagFreeze),
					toolTip = "Forces tag freeze on your character."
				},
				new ButtonInfo
				{
					buttonText = "No Tag Freeze",
					method = new Action(Movement.NoTagFreeze),
					toolTip = "Disables tag freeze on your character."
				},
				new ButtonInfo
				{
					buttonText = "Feather Falling",
					method = new Action(Movement.FeatherFalling),
					toolTip = "Makes you fall like a feather."
				},
				new ButtonInfo
				{
					buttonText = "Low Gravity",
					aliases = new string[]
					{
						"Moon Gravity"
					},
					method = new Action(Movement.LowGravity),
					toolTip = "Makes gravity lower on your character."
				},
				new ButtonInfo
				{
					buttonText = "Zero Gravity",
					aliases = new string[]
					{
						"No Gravity"
					},
					method = new Action(Movement.ZeroGravity),
					toolTip = "Disables gravity on your character."
				},
				new ButtonInfo
				{
					buttonText = "High Gravity",
					aliases = new string[]
					{
						"Mars Gravity"
					},
					method = new Action(Movement.HighGravity),
					toolTip = "Makes gravity higher on your character."
				},
				new ButtonInfo
				{
					buttonText = "Reverse Gravity",
					aliases = new string[]
					{
						"Flip Gravity"
					},
					method = new Action(Movement.ReverseGravity),
					disableMethod = new Action(Movement.UnflipCharacter),
					toolTip = "Reverses gravity on your character."
				},
				new ButtonInfo
				{
					buttonText = "Rewind <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					aliases = new string[]
					{
						"Reverse"
					},
					method = new Action(Movement.Rewind),
					disableMethod = new Action(Movement.ClearRewind),
					toolTip = "Brings you back in time when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Macros",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Macros";
					},
					isTogglable = false,
					toolTip = "Opens a category to manage your macros."
				},
				new ButtonInfo
				{
					buttonText = "Wall Walk <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.WallWalk),
					toolTip = "Makes you get brought towards any wall you touch when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Legitimate Wall Walk <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.LegitimateWallWalk),
					toolTip = "Makes you get brought towards any wall you touch when holding <color=green>grip</color>, but less noticable."
				},
				new ButtonInfo
				{
					buttonText = "Spider Walk",
					aliases = new string[]
					{
						"Spider Monke",
						"Spider Monkey"
					},
					method = new Action(Movement.SpiderWalk),
					disableMethod = new Action(Movement.UnflipCharacter),
					toolTip = "Makes your gravity and character towards any wall you touch. This may cause motion sickness."
				},
				new ButtonInfo
				{
					buttonText = "Teleport to Random",
					method = new Action(Movement.TeleportToRandom),
					isTogglable = false,
					toolTip = "Teleports you to a random player."
				},
				new ButtonInfo
				{
					buttonText = "Teleport to Map",
					method = new Action(Movement.EnterTeleportToMap),
					isTogglable = false,
					toolTip = "Teleports you to a map of your choosing."
				},
				new ButtonInfo
				{
					buttonText = "Teleport Gun",
					method = new Action(Movement.TeleportGun),
					toolTip = "Teleports to wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Airstrike",
					method = new Action(Movement.Airstrike),
					toolTip = "Teleports to wherever your hand desires, except farther up, then launches you back down."
				},
				new ButtonInfo
				{
					buttonText = "Checkpoint <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.Checkpoint),
					disableMethod = new Action(Movement.DisableCheckpoint),
					toolTip = "Place a checkpoint with <color=green>grip</color> and teleport to it with <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Advanced Checkpoints <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.AdvancedCheckpoints),
					disableMethod = new Action(Movement.DisableAdvancedCheckpoints),
					toolTip = "Place checkpoints with <color=green>grip</color>, use your joystick to swap between checkpoints, and teleport to your selected checkpoint with <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ender Pearl <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.EnderPearl),
					disableMethod = new Action(Movement.DestroyEnderPearl),
					toolTip = "Gives you a throwable ender pearl when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "C4 <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					aliases = new string[]
					{
						"Bomb"
					},
					method = new Action(Movement.Bomb),
					disableMethod = new Action(Movement.DisableBomb),
					toolTip = "Place a C4 with <color=green>grip</color> and detonate it with <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Punch Mod",
					method = new Action(Movement.PunchMod),
					toolTip = "Lets people punch you across the map."
				},
				new ButtonInfo
				{
					buttonText = "Telekinesis",
					method = new Action(Movement.Telekinesis),
					toolTip = "Lets people control you with nothing but the power of their finger."
				},
				new ButtonInfo
				{
					buttonText = "Safety Bubble",
					method = new Action(Movement.SafetyBubble),
					toolTip = "Moves you away from players if they get too close to you."
				},
				new ButtonInfo
				{
					buttonText = "Solid Players",
					aliases = new string[]
					{
						"Solid Monke"
					},
					method = new Action(Movement.SolidPlayers),
					disableMethod = new Action(Movement.DisableSolidPlayers),
					toolTip = "Lets you walk on top of other players."
				},
				new ButtonInfo
				{
					buttonText = "Pull Mod <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.PullMod),
					toolTip = "Pulls you more whenever you walk to simulate speed without modifying your velocity."
				},
				new ButtonInfo
				{
					buttonText = "Long Jump <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					overlapText = "Playspace Abuse <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					aliases = new string[]
					{
						"Long Jump"
					},
					method = new Action(Movement.PlayspaceAbuse),
					toolTip = "Makes you look like you're legitimately long jumping when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Velocity Long Arms",
					overlapText = "Predictions",
					aliases = new string[]
					{
						"Velocity Long Arms"
					},
					enableMethod = new Action(Movement.CreateVelocityTrackers),
					method = new Action(Movement.VelocityLongArms),
					disableMethod = new Action(Movement.DestroyVelocityTrackers),
					toolTip = "Moves your arms farther depending on how fast you move them."
				},
				new ButtonInfo
				{
					buttonText = "Timer",
					enableMethod = delegate()
					{
						TimerPatch.enabled = true;
					},
					method = new Action(Movement.Timer),
					disableMethod = delegate()
					{
						TimerPatch.enabled = false;
						Time.timeScale = 1f;
						GTPlayer.Instance.debugMovement = false;
					},
					toolTip = "Speeds up or slows down the time of your game."
				},
				new ButtonInfo
				{
					buttonText = "Speed Boost",
					method = new Action(Movement.SpeedBoost),
					toolTip = "Changes your speed to whatever you set it to."
				},
				new ButtonInfo
				{
					buttonText = "Grip Speed Boost",
					method = delegate()
					{
						if (Main.rightGrab)
						{
							Movement.SpeedBoost();
						}
					},
					toolTip = "Changes your speed to whatever you set it to, if you're holding right grip."
				},
				new ButtonInfo
				{
					buttonText = "Dynamic Speed Boost",
					method = new Action(Movement.DynamicSpeedBoost),
					toolTip = "Dynamically changes your speed to whatever you set it to when tagged players get closer to you."
				},
				new ButtonInfo
				{
					buttonText = "Uncap Max Velocity",
					aliases = new string[]
					{
						"Velmax"
					},
					method = delegate()
					{
						GTPlayer.Instance.maxJumpSpeed = float.MaxValue;
					},
					toolTip = "Removes the velocity limit of walking."
				},
				new ButtonInfo
				{
					buttonText = "Always Max Velocity",
					method = new Action(Movement.AlwaysMaxVelocity),
					toolTip = "Always makes you go as fast as the velocity limit."
				},
				new ButtonInfo
				{
					buttonText = "Disable Velocity Cap",
					enableMethod = new Action(Movement.DisableVelocityCap),
					disableMethod = delegate()
					{
						Movement.playspace.enabled = true;
					},
					toolTip = "Lets you go as fast as you want without hitting the velocity limit."
				},
				new ButtonInfo
				{
					buttonText = "Funny Movement",
					overlapText = "Exponential Movement",
					aliases = new string[]
					{
						"Funny Movement"
					},
					method = new Action(Movement.FunMove),
					toolTip = "Multiplies your velocity every frame, making you exponential."
				},
				new ButtonInfo
				{
					buttonText = "Slip Slap",
					enableMethod = new Action(Movement.SlipSlap),
					disableMethod = new Action(Movement.DisableSlipSlap),
					toolTip = "Allows you to slip slap again."
				},
				new ButtonInfo
				{
					buttonText = "Slippery Hands",
					overlapText = "Slippery Surfaces",
					aliases = new string[]
					{
						"Slippery Hands"
					},
					enableMethod = delegate()
					{
						SlidePatch.everythingSlippery = true;
					},
					disableMethod = delegate()
					{
						SlidePatch.everythingSlippery = false;
					},
					toolTip = "Makes everything ice, as in extremely slippery."
				},
				new ButtonInfo
				{
					buttonText = "Grippy Hands",
					overlapText = "No Slippery Surfaces",
					aliases = new string[]
					{
						"Grippy Hands"
					},
					enableMethod = delegate()
					{
						SlidePatch.everythingGrippy = true;
					},
					disableMethod = delegate()
					{
						SlidePatch.everythingGrippy = false;
					},
					toolTip = "Disables any slipperiness of any surfaces."
				},
				new ButtonInfo
				{
					buttonText = "Slippery Surface Helper",
					aliases = new string[]
					{
						"Slippery Wall Helper"
					},
					enableMethod = delegate()
					{
						SlidePatch.minimalSlip = true;
					},
					disableMethod = delegate()
					{
						SlidePatch.minimalSlip = false;
					},
					toolTip = "Helps you stick to slippery walls more, but doesn't remove the slipperiness."
				},
				new ButtonInfo
				{
					buttonText = "Remove Forest Colliders",
					enableMethod = new Action(Movement.RemoveForestColliders),
					disableMethod = new Action(Movement.RestoreForestColliders),
					toolTip = "Removes the colliders on the roof and the entrance to tutorial inside Forest."
				},
				new ButtonInfo
				{
					buttonText = "Sticky Hands",
					method = new Action(Movement.StickyHands),
					disableMethod = new Action(Movement.DisableStickyHands),
					toolTip = "Makes your hands really sticky."
				},
				new ButtonInfo
				{
					buttonText = "Climby Hands",
					method = new Action(Movement.ClimbyHands),
					disableMethod = new Action(Movement.DisableClimbyHands),
					toolTip = "Lets you climb everything like a rope."
				},
				new ButtonInfo
				{
					buttonText = "Disable Hands",
					method = delegate()
					{
						Movement.SetHandEnabled(false);
					},
					disableMethod = delegate()
					{
						Movement.SetHandEnabled(true);
					},
					toolTip = "Disables your hand colliders."
				},
				new ButtonInfo
				{
					buttonText = "Disable Body Collider",
					method = delegate()
					{
						GorillaTagger.Instance.bodyCollider.enabled = false;
					},
					disableMethod = delegate()
					{
						GorillaTagger.Instance.bodyCollider.enabled = true;
					},
					toolTip = "Disables your body's collider."
				},
				new ButtonInfo
				{
					buttonText = "Disable Head Collider",
					method = delegate()
					{
						GorillaTagger.Instance.headCollider.enabled = false;
					},
					disableMethod = delegate()
					{
						GorillaTagger.Instance.headCollider.enabled = true;
					},
					toolTip = "Disables your head's collider."
				},
				new ButtonInfo
				{
					buttonText = "Slide Control",
					enableMethod = new Action(Movement.EnableSlideControl),
					disableMethod = new Action(Movement.DisableSlideControl),
					toolTip = "Lets you control yourself on ice perfectly."
				},
				new ButtonInfo
				{
					buttonText = "Weak Slide Control",
					enableMethod = new Action(Movement.EnableWeakSlideControl),
					disableMethod = new Action(Movement.DisableSlideControl),
					toolTip = "Lets you control yourself on ice a little more perfect than before."
				},
				new ButtonInfo
				{
					buttonText = "Throw Controllers",
					method = new Action(Movement.ThrowControllers),
					toolTip = "Lets you throw your controllers with <color=green>X</color> or <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Controller Flick",
					aliases = new string[]
					{
						"DC Flick",
						"Disconnect Flick"
					},
					enableMethod = new Action(Movement.EnableControllerFlick),
					method = new Action(Movement.ControllerFlick),
					disableMethod = new Action(Movement.DisableControllerFlick),
					toolTip = "Flicks your controllers in a similar way to disconnecting them with <color=green>X</color> or <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Uncap Arm Length",
					aliases = new string[]
					{
						"Armmax"
					},
					method = delegate()
					{
						GTPlayer.Instance.leftHand.maxArmLength = float.MaxValue;
						GTPlayer.Instance.rightHand.maxArmLength = float.MaxValue;
					},
					disableMethod = delegate()
					{
						GTPlayer.Instance.leftHand.maxArmLength = 1f;
						GTPlayer.Instance.rightHand.maxArmLength = 1f;
					},
					toolTip = "Removes the arm distance limit."
				},
				new ButtonInfo
				{
					buttonText = "Steam Long Arms",
					method = new Action(Movement.EnableSteamLongArms),
					disableMethod = new Action(Movement.DisableSteamLongArms),
					toolTip = "Gives you long arms similar to override world scale."
				},
				new ButtonInfo
				{
					buttonText = "Stick Long Arms",
					method = new Action(Movement.StickLongArms),
					toolTip = "Makes you look like you're using sticks."
				},
				new ButtonInfo
				{
					buttonText = "Multiplied Long Arms",
					method = new Action(Movement.MultipliedLongArms),
					toolTip = "Gives you a weird version of long arms."
				},
				new ButtonInfo
				{
					buttonText = "Vertical Long Arms",
					method = new Action(Movement.VerticalLongArms),
					toolTip = "Gives you a version of long arms to help you vertically."
				},
				new ButtonInfo
				{
					buttonText = "Horizontal Long Arms",
					method = new Action(Movement.HorizontalLongArms),
					toolTip = "Gives you a version of long arms to help you horizontally."
				},
				new ButtonInfo
				{
					buttonText = "Extenders <color=grey>[</color><color=green>J</color><color=grey>]</color>",
					method = new Action(Movement.Extenders),
					enableMethod = delegate()
					{
						Movement.extendingTime = 0f;
					},
					disableMethod = new Action(Movement.DisableSteamLongArms),
					toolTip = "Steam long arms, but it slowly disables when holding the right trigger."
				},
				new ButtonInfo
				{
					buttonText = "Flick Jump <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.FlickJump),
					toolTip = "Makes your hand go down really fast when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Bunny Hop",
					aliases = new string[]
					{
						"Bhop"
					},
					method = new Action(Movement.BunnyHop),
					toolTip = "Makes you automatically jump when on the ground."
				},
				new ButtonInfo
				{
					buttonText = "Strafe",
					method = new Action(Movement.Strafe),
					toolTip = "Makes you strafe when in the air."
				},
				new ButtonInfo
				{
					buttonText = "Dynamic Strafe",
					method = new Action(Movement.DynamicStrafe),
					toolTip = "Makes you dynamically strafe when in the air."
				},
				new ButtonInfo
				{
					buttonText = "Ground Helper <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.GroundHelper),
					toolTip = "Helps you run on ground when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Low FPS Movement",
					enableMethod = new Action(Movement.LowFPSMovement),
					disableMethod = delegate()
					{
						GorillaTagger.Instance._forceFramerateCheck = true;
					},
					toolTip = "Simulates movement at low FPS by changing how your velocity is stored."
				},
				new ButtonInfo
				{
					buttonText = "Bouncy",
					enableMethod = new Action(Movement.PreBouncy),
					method = new Action(Movement.Bouncy),
					disableMethod = new Action(Movement.PostBouncy),
					toolTip = "Makes you really bouncy when on the ground."
				},
				new ButtonInfo
				{
					buttonText = "Solid Water",
					aliases = new string[]
					{
						"Jesus"
					},
					enableMethod = new Action(Movement.SolidWater),
					disableMethod = new Action(Movement.FixWater),
					toolTip = "Makes the water solid in the beach map."
				},
				new ButtonInfo
				{
					buttonText = "Disable Water",
					enableMethod = new Action(Movement.DisableWater),
					disableMethod = new Action(Movement.FixWater),
					toolTip = "Disables the water in the beach map."
				},
				new ButtonInfo
				{
					buttonText = "Air Swim",
					aliases = new string[]
					{
						"Fish"
					},
					method = new Action(Movement.AirSwim),
					disableMethod = new Action(Movement.DisableAirSwim),
					toolTip = "Puts you in a block of water, letting you swim in the air."
				},
				new ButtonInfo
				{
					buttonText = "Fast Swim",
					method = delegate()
					{
						Movement.SetSwimSpeed(10f);
					},
					disableMethod = delegate()
					{
						Movement.SetSwimSpeed(3f);
					},
					toolTip = "Lets you swim faster in water."
				},
				new ButtonInfo
				{
					buttonText = "Liquid Run Helper",
					enableMethod = delegate()
					{
						Movement.LiquidRunHelper(true);
					},
					disableMethod = delegate()
					{
						Movement.LiquidRunHelper(false);
					},
					toolTip = "Adds back the nostalgic water running to the game."
				},
				new ButtonInfo
				{
					buttonText = "Disable Air",
					overlapText = "Disable Wind Barriers",
					aliases = new string[]
					{
						"Disable Air"
					},
					enableMethod = delegate()
					{
						ForcePatches.enabled = true;
						Main.GetObject("Environment Objects/LocalObjects_Prefab/Forest/Environment/Forest_ForceVolumes/").SetActive(false);
						Main.GetObject("Environment Objects/LocalObjects_Prefab/ForestToHoverboard/TurnOnInForestAndHoverboard/ForestDome_CollisionOnly").SetActive(false);
					},
					disableMethod = delegate()
					{
						ForcePatches.enabled = false;
						Main.GetObject("Environment Objects/LocalObjects_Prefab/Forest/Environment/Forest_ForceVolumes/").SetActive(true);
						Main.GetObject("Environment Objects/LocalObjects_Prefab/ForestToHoverboard/TurnOnInForestAndHoverboard/ForestDome_CollisionOnly").SetActive(true);
					},
					toolTip = "Disables the wind barriers in every map."
				},
				new ButtonInfo
				{
					buttonText = "Ghost <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.Ghost),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Keeps your rig still when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Invisible <color=grey>[</color><color=green>B</color><color=grey>]</color>",
					method = new Action(Movement.Invisible),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Makes you go invisible when holding <color=green>B</color>."
				},
				new ButtonInfo
				{
					buttonText = "Rig Gun",
					method = new Action(Movement.RigGun),
					toolTip = "Moves your rig to wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Grab Rig <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.GrabRig),
					toolTip = "Lets you grab your rig when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Spin Head X",
					method = delegate()
					{
						Fun.SpinHead("x");
					},
					disableMethod = new Action(Fun.FixHead),
					toolTip = "Spins your head on the X axis."
				},
				new ButtonInfo
				{
					buttonText = "Spin Head Y",
					method = delegate()
					{
						Fun.SpinHead("y");
					},
					disableMethod = new Action(Fun.FixHead),
					toolTip = "Spins your head on the Y axis."
				},
				new ButtonInfo
				{
					buttonText = "Spin Head Z",
					method = delegate()
					{
						Fun.SpinHead("z");
					},
					disableMethod = new Action(Fun.FixHead),
					toolTip = "Spins your head on the Z axis."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Rig <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					enableMethod = new Action(Movement.EnableSpazRig),
					method = new Action(Movement.SpazRig),
					disableMethod = new Action(Movement.DisableSpazRig),
					toolTip = "Makes every part of your rig spaz out a little bit when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Full Body",
					enableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate += Movement.VRRigLateUpdate_SpazBody;
					},
					method = delegate()
					{
						Main.ghostException = true;
					},
					disableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate -= Movement.VRRigLateUpdate_SpazBody;
						Main.ghostException = false;
					},
					toolTip = "Makes your body spaz in a bunch of different directions."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Rig Hands <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.SpazHands),
					toolTip = "Makes your rig's hands spaz out everywhere when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Hands <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.SpazRealHands),
					toolTip = "Makes your hands spaz out everywhere when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Random Spaz Head Position",
					enableMethod = new Action(Movement.EnableSpazHead),
					method = new Action(Movement.RandomSpazHeadPosition),
					disableMethod = new Action(Movement.FixHeadPosition),
					toolTip = "Makes your head position spaz out for 0 to 1 seconds every 1 to 4 seconds."
				},
				new ButtonInfo
				{
					buttonText = "Random Spaz Head",
					overlapText = "Random Spaz Head Rotation",
					method = new Action(Movement.RandomSpazHead),
					disableMethod = new Action(Fun.FixHead),
					toolTip = "Makes your head rotation spaz out for 0 to 1 seconds every 1 to 4 seconds."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Head Position",
					enableMethod = new Action(Movement.EnableSpazHead),
					method = new Action(Movement.SpazHeadPosition),
					disableMethod = new Action(Movement.FixHeadPosition),
					toolTip = "Makes your head position spaz out."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Head",
					overlapText = "Spaz Head Rotation",
					method = new Action(Movement.SpazHead),
					disableMethod = new Action(Fun.FixHead),
					toolTip = "Makes your head rotation spaz out."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Head X",
					method = delegate()
					{
						Fun.SpazHead("x");
					},
					disableMethod = new Action(Fun.FixHead),
					toolTip = "Spaz your head on the X axis."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Head Y",
					method = delegate()
					{
						Fun.SpazHead("y");
					},
					disableMethod = new Action(Fun.FixHead),
					toolTip = "Spaz your head on the Y axis."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Head Z",
					method = delegate()
					{
						Fun.SpazHead("z");
					},
					disableMethod = new Action(Fun.FixHead),
					toolTip = "Spaz your head on the Z axis."
				},
				new ButtonInfo
				{
					buttonText = "Laggy Rig",
					method = new Action(Movement.LaggyRig),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Makes your rig laggy."
				},
				new ButtonInfo
				{
					buttonText = "Smooth Rig",
					method = delegate()
					{
						PhotonNetwork.SerializationRate = 30;
					},
					disableMethod = delegate()
					{
						PhotonNetwork.SerializationRate = 10;
					},
					toolTip = "Makes your rig really smooth."
				},
				new ButtonInfo
				{
					buttonText = "Update Rig <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.UpdateRig),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Freezes your rig in place. Whenever you click <color=green>A</color>, your rig will update."
				},
				new ButtonInfo
				{
					buttonText = "Freeze Rig Limbs",
					method = new Action(Movement.FreezeRigLimbs),
					disableMethod = delegate()
					{
						VRRig.LocalRig.enabled = true;
					},
					toolTip = "Makes your hands and head freeze on your rig, but not your body."
				},
				new ButtonInfo
				{
					buttonText = "Freeze Rig Body",
					method = new Action(Movement.FreezeRigBody),
					disableMethod = delegate()
					{
						VRRig.LocalRig.enabled = true;
					},
					toolTip = "Makes your body freeze on your rig, but not your hands and head."
				},
				new ButtonInfo
				{
					buttonText = "Freeze Rig",
					method = new Action(Movement.FreezeRig),
					disableMethod = delegate()
					{
						VRRig.LocalRig.enabled = true;
						Movement.startPosition = null;
					},
					toolTip = "Makes your body freeze on your rig, but not your hands and head."
				},
				new ButtonInfo
				{
					buttonText = "Paralyze Rig",
					method = new Action(Movement.ParalyzeRig),
					disableMethod = delegate()
					{
						VRRig.LocalRig.enabled = true;
					},
					toolTip = "Removes your arms from your rig."
				},
				new ButtonInfo
				{
					buttonText = "Chicken Rig",
					method = new Action(Movement.ChickenRig),
					disableMethod = delegate()
					{
						VRRig.LocalRig.enabled = true;
					},
					toolTip = "Makes your rig look like a chicken."
				},
				new ButtonInfo
				{
					buttonText = "Amputate Rig",
					method = new Action(Movement.AmputateRig),
					disableMethod = delegate()
					{
						VRRig.LocalRig.enabled = true;
					},
					toolTip = "Removes all of your limbs from your rig."
				},
				new ButtonInfo
				{
					buttonText = "Decapitate Rig",
					enableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate += Movement.DecapitateRigUpdate;
					},
					disableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate -= Movement.DecapitateRigUpdate;
					},
					toolTip = "Removes the head from your rig."
				},
				new ButtonInfo
				{
					buttonText = "Fake Full Body Tracking",
					enableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate += Movement.VRRigLateUpdate_FakeFBT;
					},
					disableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate -= Movement.VRRigLateUpdate_FakeFBT;
					},
					toolTip = "Fakes full body tracking by making your rig follow your camera orientation."
				},
				new ButtonInfo
				{
					buttonText = "Control Rig Rotation",
					enableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate += Movement.VRRigLateUpdate_Control;
					},
					disableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate -= Movement.VRRigLateUpdate_Control;
					},
					toolTip = "Control your rig rotation with your joysticks or arrow keys. Click either joystick or enter to reset rotation."
				},
				new ButtonInfo
				{
					buttonText = "Control Body Rotation",
					postMethod = new Action(Movement.ControlBodyRotation),
					toolTip = "Control your body rotation with your joysticks or arrow keys. Click either joystick or enter to reset rotation."
				},
				new ButtonInfo
				{
					buttonText = "Flip <color=grey>[</color><color=green>A</color><color=grey>]</color> <color=grey>[</color><color=green>B</color><color=grey>]</color>",
					enableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate += Movement.Flip;
					},
					disableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate -= Movement.Flip;
						Movement.UnflipCharacter();
					},
					toolTip = "Makes you flip back when you click your A button, flip forwards when you click your B button."
				},
				new ButtonInfo
				{
					buttonText = "Spider Crawl",
					postMethod = new Action(Movement.SpiderCrawl),
					toolTip = "Makes you look like a spider."
				},
				new ButtonInfo
				{
					buttonText = "Upwards Body",
					postMethod = new Action(Movement.UpwardsBody),
					toolTip = "Makes your body point upwards."
				},
				new ButtonInfo
				{
					buttonText = "Spin Rig Body",
					method = delegate()
					{
						Movement.SetBodyPatch(true, 0);
					},
					disableMethod = delegate()
					{
						Movement.SetBodyPatch(false, 0);
					},
					toolTip = "Makes your body spin around, but not your head."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Rig Body",
					method = delegate()
					{
						Movement.SetBodyPatch(true, 1);
					},
					disableMethod = delegate()
					{
						Movement.SetBodyPatch(false, 0);
					},
					toolTip = "Gives your body a seizure, randomizing its rotation."
				},
				new ButtonInfo
				{
					buttonText = "Reverse Rig Body",
					method = delegate()
					{
						Movement.SetBodyPatch(true, 2);
					},
					disableMethod = delegate()
					{
						Movement.SetBodyPatch(false, 0);
					},
					toolTip = "Flips your body around backwards, but not your head."
				},
				new ButtonInfo
				{
					buttonText = "Rec Room Body",
					method = new Action(Movement.RecRoomBody),
					disableMethod = delegate()
					{
						Movement.SetBodyPatch(false, 0);
					},
					toolTip = "Makes your rig like how the Rec Room bodies are."
				},
				new ButtonInfo
				{
					buttonText = "Dinnerbone",
					enableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate += Movement.VRRigLateUpdate_Dinnerbone;
					},
					method = delegate()
					{
						Main.ghostException = true;
					},
					disableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate -= Movement.VRRigLateUpdate_Dinnerbone;
						Main.ghostException = false;
					},
					toolTip = "Flips you upside down, inspired by the easter egg in Minecraft."
				},
				new ButtonInfo
				{
					buttonText = "Freeze Body Rotation <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Movement.FreezeBodyRotation),
					disableMethod = delegate()
					{
						Movement.SetBodyPatch(false, 0);
					},
					toolTip = "Freezes your body rotation in place, but not your head, when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Auto Dance <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					aliases = new string[]
					{
						"Emote"
					},
					method = new Action(Movement.AutoDance),
					toolTip = "Makes you dance when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Auto Griddy <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.AutoGriddy),
					toolTip = "Makes you griddy when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Auto T Pose <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					overlapText = "T Pose <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.AutoTPose),
					toolTip = "Makes you t pose when holding <color=green>A</color>. Good for fly trolling."
				},
				new ButtonInfo
				{
					buttonText = "Helicopter <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.Helicopter),
					toolTip = "Turns you into a helicopter when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Beyblade <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.Beyblade),
					toolTip = "Turns you into a beyblade when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Still Beyblade <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.StillBeyblade),
					disableMethod = delegate()
					{
						Movement.stillBeybladeStartPos = Vector3.zero;
					},
					toolTip = "Turns you into a beyblade when holding <color=green>A</color>. Doesn't move you."
				},
				new ButtonInfo
				{
					buttonText = "Spin Bot",
					enableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate += Movement.TorsoPatch_VRRigLateUpdate;
					},
					method = delegate()
					{
						Main.ghostException = true;
					},
					disableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate -= Movement.TorsoPatch_VRRigLateUpdate;
						Main.ghostException = false;
					},
					toolTip = "Makes your body spin around, but not your head."
				},
				new ButtonInfo
				{
					buttonText = "Fan <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Movement.Fan),
					toolTip = "Turns you into a fan when holding <color=green>A</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Animations",
					method = new Action(Movement.GhostAnimations),
					disableMethod = new Action(Movement.DisableGhostAnimations),
					toolTip = "Makes you look like a ghost, making your movement snappy and slow."
				},
				new ButtonInfo
				{
					buttonText = "Minecraft Animations",
					method = new Action(Movement.MinecraftAnimations),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Puts your hands down, and makes you walk when holding <color=green>A</color>. You can also point with <color=green>B</color>."
				},
				new ButtonInfo
				{
					buttonText = "Stare at Nearby",
					overlapText = "Stare At Player Nearby",
					enableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate += Movement.StareAtNearby;
					},
					disableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate -= Movement.StareAtNearby;
					},
					toolTip = "Makes you stare at the nearest player."
				},
				new ButtonInfo
				{
					buttonText = "Stare at Player Gun",
					method = new Action(Movement.StareAtGun),
					disableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate -= Movement.StareAtTarget;
					},
					toolTip = "Makes you stare at whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Stare at All Players",
					aliases = new string[]
					{
						"Owl"
					},
					enableMethod = new Action(Movement.StareAtAll),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Makes you stare at everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Eye Contact",
					enableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate += Movement.EyeContact;
					},
					disableMethod = delegate()
					{
						TorsoPatch.VRRigLateUpdate -= Movement.EyeContact;
					},
					toolTip = "Makes you stare at anyone who is looking at you."
				},
				new ButtonInfo
				{
					buttonText = "Floating Rig",
					enableMethod = new Action(Movement.EnableFloatingRig),
					method = new Action(Movement.FloatingRig),
					disableMethod = new Action(Movement.DisableFloatingRig),
					toolTip = "Makes your rig float."
				},
				new ButtonInfo
				{
					buttonText = "Bees",
					method = new Action(Movement.Bees),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Makes your rig teleport to random players, imitating the bees ghost."
				},
				new ButtonInfo
				{
					buttonText = "Piggyback Gun",
					aliases = new string[]
					{
						"Ride Gun"
					},
					method = new Action(Movement.PiggybackGun),
					toolTip = "Teleports you on top of whoever your hand desires repeatedly."
				},
				new ButtonInfo
				{
					buttonText = "Piggyback All",
					aliases = new string[]
					{
						"Ride All"
					},
					enableMethod = new Action(Movement.PiggybackAll),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Makes you appear on top of everyone in the room"
				},
				new ButtonInfo
				{
					buttonText = "Copy Movement Gun",
					method = new Action(Movement.CopyMovementGun),
					toolTip = "Makes your rig copy the movement of whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Copy Movement All",
					enableMethod = new Action(Movement.CopyMovementAll),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
						Movement.followPositions.Clear();
					},
					toolTip = "Makes your rig copy the movement of every player in the room."
				},
				new ButtonInfo
				{
					buttonText = "Follow Player Gun",
					method = new Action(Movement.FollowPlayerGun),
					toolTip = "Flies your rig towards whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Follow All Players",
					enableMethod = new Action(Movement.FollowAllPlayers),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Flies your rig towards everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Orbit Player Gun",
					method = new Action(Movement.OrbitPlayerGun),
					toolTip = "Orbits your rig around whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Orbit All Players",
					enableMethod = new Action(Movement.OrbitAllPlayers),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Orbits your rig around everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Jumpscare Gun",
					method = new Action(Movement.JumpscareGun),
					toolTip = "Makes you jumpscare whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Jumpscare All",
					enableMethod = new Action(Movement.JumpscareAll),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Makes you jumpscare everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Annoy Player Gun",
					method = new Action(Movement.AnnoyPlayerGun),
					toolTip = "Spazzes your body around whoever your hand desires, with sounds."
				},
				new ButtonInfo
				{
					buttonText = "Annoy All Players",
					enableMethod = new Action(Movement.AnnoyAllPlayers),
					method = delegate()
					{
						Sound.SoundSpam(337, true);
					},
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Spazzes your body around everyone in the room, with sounds."
				},
				new ButtonInfo
				{
					buttonText = "Intercourse Gun",
					aliases = new string[]
					{
						"Sex Gun"
					},
					method = new Action(Movement.IntercourseGun),
					toolTip = "Makes you thrust whoever your hand desires, with sounds."
				},
				new ButtonInfo
				{
					buttonText = "Intercourse All",
					aliases = new string[]
					{
						"Sex All"
					},
					enableMethod = new Action(Movement.IntercourseAll),
					method = new Action(Movement.IntercourseNoises),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Makes you thrust everyone in the room, with sounds."
				},
				new ButtonInfo
				{
					buttonText = "Head Gun",
					aliases = new string[]
					{
						"Blowjob Gun"
					},
					method = new Action(Movement.HeadGun),
					toolTip = "Makes you thrust whoever your hand desires, but lower, with sounds."
				},
				new ButtonInfo
				{
					buttonText = "Head All",
					aliases = new string[]
					{
						"Blowjob All"
					},
					enableMethod = new Action(Movement.HeadAll),
					method = new Action(Movement.IntercourseNoises),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Makes you thrust everyone in the room, but lower, with sounds."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Advantage Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Tag Self",
					method = new Action(Advantages.TagSelf),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Attempts to tags yourself."
				},
				new ButtonInfo
				{
					buttonText = "Tag Gun",
					method = new Action(Advantages.TagGun),
					toolTip = "Tags whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Tag All",
					method = new Action(Advantages.TagAll),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Attempts to tag everyone in the the room."
				},
				new ButtonInfo
				{
					buttonText = "Tag Aura",
					aliases = new string[]
					{
						"Tag Range"
					},
					method = new Action(Advantages.TagAura),
					toolTip = "Moves your hand into nearby players when tagged."
				},
				new ButtonInfo
				{
					buttonText = "Grip Tag Aura <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					aliases = new string[]
					{
						"Grip Tag Range"
					},
					method = new Action(Advantages.GripTagAura),
					toolTip = "Moves your hand into nearby players when tagged and when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Tag Aura Gun",
					method = new Action(Advantages.TagAuraGun),
					toolTip = "Gives a player tag aura."
				},
				new ButtonInfo
				{
					buttonText = "Tag Aura All",
					method = new Action(Advantages.TagAuraAll),
					toolTip = "Gives all players tag aura."
				},
				new ButtonInfo
				{
					buttonText = "Tag Reach",
					method = new Action(Advantages.TagReach),
					disableMethod = delegate()
					{
						GorillaTagger.Instance.maxTagDistance = 1.2f;
					},
					toolTip = "Makes your hand tag hitbox larger."
				},
				new ButtonInfo
				{
					buttonText = "Flick Tag Gun",
					method = new Action(Advantages.FlickTagGun),
					toolTip = "Moves your hand to wherever your hand desires in an attempt to tag whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Tag Bot",
					method = new Action(Advantages.TagBot),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Automatically tags yourself and everyone else on a loop, use <color=green>B</color> to turn it off."
				},
				new ButtonInfo
				{
					buttonText = "No Tag on Join",
					method = new Action(Advantages.NoTagOnJoin),
					disableMethod = new Action(Advantages.TagOnJoin),
					toolTip = "When you join a the room, you won't be tagged when you join."
				},
				new ButtonInfo
				{
					buttonText = "Untag Self",
					method = new Action(Advantages.UntagSelf),
					isTogglable = false,
					toolTip = "Removes you from the list of tagged players."
				},
				new ButtonInfo
				{
					buttonText = "Anti Tag",
					method = new Action(Advantages.AntiTag),
					disableMethod = new Action(Advantages.DisableAntiTag),
					toolTip = "Removes you from the list of tagged players when tagged."
				},
				new ButtonInfo
				{
					buttonText = "Report Anti Tag",
					enableMethod = new Action(Advantages.ReportAntiTag),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Prevents you from getting tagged, and whoever tries to tag you will just get reported."
				},
				new ButtonInfo
				{
					buttonText = "No Tag Limit",
					aliases = new string[]
					{
						"Tagmax"
					},
					method = delegate()
					{
						GorillaTagger.Instance.maxTagDistance = float.MaxValue;
					},
					disableMethod = delegate()
					{
						GorillaTagger.Instance.maxTagDistance = 1.2f;
					},
					toolTip = "Removes the distance check when tagging players."
				},
				new ButtonInfo
				{
					buttonText = "Tag Lag Detector",
					method = new Action(Important.TagLagDetector),
					toolTip = "Detects when the master client is not currently allowing tag requests."
				},
				new ButtonInfo
				{
					buttonText = "Fake Lag",
					method = new Action(Movement.FakeLag),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
						PlayerSerializePatch.delay = null;
					},
					toolTip = "Forces your ping to be high."
				},
				new ButtonInfo
				{
					buttonText = "Lag Range",
					method = new Action(Movement.LagRange),
					toolTip = "Dynamically changes how much your rig updates depending on how close you are to others."
				},
				new ButtonInfo
				{
					buttonText = "Blink",
					method = new Action(Movement.Blink),
					disableMethod = new Action(Movement.DisableBlink),
					toolTip = "Stops your client from sending and receiving player update packets."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl Aimbot",
					overlapText = "Slingshot Aimbot",
					enableMethod = delegate()
					{
						GetLaunchPatch.enabled = true;
					},
					method = new Action(Fun.DebugSlingshotAimbot),
					disableMethod = delegate()
					{
						GetLaunchPatch.enabled = false;
					},
					toolTip = "Redirects your slingshot to the closest nearby players."
				},
				new ButtonInfo
				{
					buttonText = "Slingshot Helper",
					method = new Action(Fun.SlingshotHelper),
					toolTip = "Helps you grab the small paintball on your slingshot."
				},
				new ButtonInfo
				{
					buttonText = "Slingshot Trigger Bot",
					method = new Action(Fun.SlingshotTriggerBot),
					toolTip = "Releases the small paintball on your slingshot when hovering over another player."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl Kill Self",
					method = new Action(Advantages.PaintbrawlKillSelf),
					toolTip = "Kills yourself in paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl Kill Gun",
					method = new Action(Advantages.PaintbrawlKillGun),
					toolTip = "Kills whoever your hand desires in paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl Kill All",
					method = new Action(Advantages.PaintbrawlKillAll),
					toolTip = "Kills everyone in the room in paintbrawl."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Visual Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Morning Time",
					method = delegate()
					{
						BetterDayNightManager.instance.SetTimeOfDay(1, false);
					},
					toolTip = "Sets your time of day to morning."
				},
				new ButtonInfo
				{
					buttonText = "Day Time",
					method = delegate()
					{
						BetterDayNightManager.instance.SetTimeOfDay(3, false);
					},
					toolTip = "Sets your time of day to daytime."
				},
				new ButtonInfo
				{
					buttonText = "Evening Time",
					method = delegate()
					{
						BetterDayNightManager.instance.SetTimeOfDay(7, false);
					},
					toolTip = "Sets your time of day to evening."
				},
				new ButtonInfo
				{
					buttonText = "Night Time",
					method = delegate()
					{
						BetterDayNightManager.instance.SetTimeOfDay(0, false);
					},
					toolTip = "Sets your time of day to night."
				},
				new ButtonInfo
				{
					buttonText = "Fullbright",
					method = delegate()
					{
						Visuals.SetFullbrightStatus(true);
					},
					disableMethod = delegate()
					{
						Visuals.SetFullbrightStatus(false);
					},
					toolTip = "Disables the dynamic lighting in maps that use it."
				},
				new ButtonInfo
				{
					buttonText = "Remove Blindfold",
					method = new Action(Visuals.RemoveBlindfold),
					toolTip = "Disables the blindfold in the prop hunt map."
				},
				new ButtonInfo
				{
					buttonText = "Core ESP",
					method = new Action(Visuals.CoreESP),
					toolTip = "Puts dots on your screen at where all of the cores in the ghost reactor map are."
				},
				new ButtonInfo
				{
					buttonText = "Critter ESP",
					method = new Action(Visuals.CritterESP),
					toolTip = "Puts dots on your screen at where all of the critters in the critter map are."
				},
				new ButtonInfo
				{
					buttonText = "Creature ESP",
					method = new Action(Visuals.CreatureESP),
					toolTip = "Puts dots on your screen at where all of the creatures are in forest and caves."
				},
				new ButtonInfo
				{
					buttonText = "Enemy ESP",
					method = new Action(Visuals.EnemyESP),
					toolTip = "Puts dots on your screen at where all of the cores in the ghost reactor map are."
				},
				new ButtonInfo
				{
					buttonText = "Resource ESP",
					method = new Action(Visuals.ResourceESP),
					toolTip = "Puts dots on your screen at where all of the resources are in the Super Infection gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Enable Snow",
					aliases = new string[]
					{
						"Winter"
					},
					enableMethod = delegate()
					{
						Visuals.ToggleSnow(true);
					},
					disableMethod = delegate()
					{
						Visuals.ToggleSnow(false);
					},
					toolTip = "Forcibly enables the snow."
				},
				new ButtonInfo
				{
					buttonText = "Rainy Weather",
					aliases = new string[]
					{
						"Enable Rain"
					},
					method = delegate()
					{
						Visuals.WeatherChange(true);
					},
					toolTip = "Forces the weather to rain."
				},
				new ButtonInfo
				{
					buttonText = "Clear Weather",
					aliases = new string[]
					{
						"Disable Rain"
					},
					method = delegate()
					{
						Visuals.WeatherChange(false);
					},
					toolTip = "Forces the weather to sunny skies all day."
				},
				new ButtonInfo
				{
					buttonText = "Disable Fog",
					method = new Action(Visuals.DisableFog),
					disableMethod = new Action(Visuals.ResetFog),
					toolTip = "Disables the fog."
				},
				new ButtonInfo
				{
					buttonText = "Enable Fog",
					method = new Action(Visuals.EnableFog),
					disableMethod = new Action(Visuals.ResetFog),
					toolTip = "Enables the fog."
				},
				new ButtonInfo
				{
					buttonText = "Disable Ambience",
					enableMethod = new Action(Visuals.DisableAmbience),
					disableMethod = new Action(Visuals.EnableAmbience),
					toolTip = "Disables all ambient effects.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Custom Skybox Color",
					aliases = new string[]
					{
						"Custom Sky Color"
					},
					enableMethod = new Action(Visuals.DoCustomSkyboxColor),
					method = new Action(Visuals.CustomSkyboxColor),
					disableMethod = new Action(Visuals.UnCustomSkyboxColor),
					toolTip = "Changes the skybox color to match the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Draw Gun",
					method = new Action(Visuals.DrawGun),
					disableMethod = new Action(Visuals.DisableDrawGun),
					toolTip = "Lets you draw on whatever your hand desires.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Gamesense Ring",
					aliases = new string[]
					{
						"Fortnite Ring"
					},
					enableMethod = delegate()
					{
						HandTapPatch.OnHandTap = (Action<VRRig, Vector3>)Delegate.Combine(HandTapPatch.OnHandTap, new Action<VRRig, Vector3>(Visuals.OnHandTapGamesenseRing));
					},
					method = new Action(Visuals.GamesenseRing),
					disableMethod = new Action(Visuals.DisableGamesenseRing),
					toolTip = "Shows the direction of where people walk around you."
				},
				new ButtonInfo
				{
					buttonText = "Velocity Label",
					method = new Action(Visuals.VelocityLabel),
					toolTip = "Puts text on your right hand, showing your velocity.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Nearby Label",
					method = new Action(Visuals.NearbyTaggerLabel),
					toolTip = "Puts text on your left hand, showing you the distance of the nearest tagger."
				},
				new ButtonInfo
				{
					buttonText = "Last Label",
					method = new Action(Visuals.LastLabel),
					toolTip = "Puts text on your left hand, showing you how many untagged people are left.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Time Label",
					method = new Action(Visuals.TimeLabel),
					toolTip = "Puts text on your right hand, showing how long you've been playing for without getting tagged.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "FPS Overlay",
					method = delegate()
					{
						NotificationManager.information["FPS"] = Main.lastDeltaTime.ToString();
					},
					disableMethod = delegate()
					{
						NotificationManager.information.Remove("FPS");
					},
					toolTip = "Displays your FPS on your screen.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Ping Overlay",
					method = new Action(Visuals.PingOverlay),
					disableMethod = delegate()
					{
						NotificationManager.information.Remove("Ping");
					},
					toolTip = "Displays the server's ping on your screen.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Time Overlay",
					method = delegate()
					{
						NotificationManager.information["Time"] = DateTime.Now.ToString("hh:mm tt");
					},
					disableMethod = delegate()
					{
						NotificationManager.information.Remove("Time");
					},
					toolTip = "Displays your current time on your screen.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Playtime Overlay",
					method = delegate()
					{
						NotificationManager.information["Playtime"] = Visuals.OverallPlaytime;
						Visuals.UpdatePlaytime();
					},
					disableMethod = delegate()
					{
						NotificationManager.information.Remove("Playtime");
					},
					toolTip = "Displays your play time from when the mod was enabled on your screen.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Room Information Overlay",
					overlapText = "Important Room Info Overlay",
					method = delegate()
					{
						if (NetworkSystem.Instance.InRoom)
						{
							NotificationManager.information["Room Code"] = PhotonNetwork.CurrentRoom.Name;
							NotificationManager.information["Players"] = PhotonNetwork.PlayerList.Length.ToString();
							return;
						}
						NotificationManager.information.Remove("Room Code");
						NotificationManager.information.Remove("Players");
					},
					disableMethod = delegate()
					{
						NotificationManager.information.Remove("Room Code");
						NotificationManager.information.Remove("Players");
					},
					toolTip = "Displays basic information about the room on your screen.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Extra Room Info Overlay",
					method = delegate()
					{
						Visuals.ExtraRoomInfo(null);
					},
					disableMethod = delegate()
					{
						Visuals.ExtraRoomInfo(new bool?(false));
					},
					toolTip = "Displays extra information about the room on your screen."
				},
				new ButtonInfo
				{
					buttonText = "Networking Overlay",
					method = delegate()
					{
						NotificationManager.information["Ping"] = PhotonNetwork.GetPing().ToString();
						NotificationManager.information["Region"] = NetworkSystem.Instance.regionNames[NetworkSystem.Instance.currentRegionIndex].ToUpper();
					},
					disableMethod = delegate()
					{
						NotificationManager.information.Remove("Ping");
						NotificationManager.information.Remove("Region");
					},
					toolTip = "Displays information about networking on your screen.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Clipboard Overlay",
					method = delegate()
					{
						NotificationManager.information["Clip"] = ((GUIUtility.systemCopyBuffer.Length > 20) ? GUIUtility.systemCopyBuffer.Substring(0, 20) : GUIUtility.systemCopyBuffer);
					},
					disableMethod = delegate()
					{
						NotificationManager.information.Remove("Clip");
					},
					toolTip = "Displays your current clipboard on your screen.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Velocity Overlay",
					method = delegate()
					{
						NotificationManager.information["Velocity"] = string.Format("{0:F1}m/s", GorillaTagger.Instance.rigidbody.linearVelocity.magnitude);
					},
					disableMethod = delegate()
					{
						NotificationManager.information.Remove("Velocity");
					},
					toolTip = "Displays your velocity on your screen.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Nearby Overlay",
					method = new Action(Visuals.NearbyTaggerOverlay),
					disableMethod = delegate()
					{
						NotificationManager.information.Remove("Nearby");
					},
					toolTip = "Displays the distance to the nearest tagger/target on your screen."
				},
				new ButtonInfo
				{
					buttonText = "Info Overlay Gun",
					method = new Action(Visuals.InfoOverlayGun),
					toolTip = "Displays an overlay, showing the information of whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Debug HUD",
					aliases = new string[]
					{
						"Developer HUD",
						"Debug UI",
						"Developer UI"
					},
					enableMethod = new Action(Visuals.EnableDebugHUD),
					disableMethod = new Action(Visuals.DisableDebugHUD),
					toolTip = "Displays the developer debug HUD."
				},
				new ButtonInfo
				{
					buttonText = "Info Watch",
					enableMethod = new Action(Visuals.WatchOn),
					method = new Action(Visuals.WatchStep),
					disableMethod = new Action(Visuals.WatchOff),
					toolTip = "Puts a watch on your hand that tells you the time and your FPS."
				},
				new ButtonInfo
				{
					buttonText = "Leaderboard Info",
					enableMethod = delegate()
					{
						UpdatePatch.enabled = true;
					},
					method = new Action(Visuals.LeaderboardInfo),
					disableMethod = delegate()
					{
						UpdatePatch.enabled = false;
					},
					toolTip = "Shows info next to players' names on the leaderboard."
				},
				new ButtonInfo
				{
					buttonText = "FPS Boost",
					aliases = new string[]
					{
						"Low Quality"
					},
					enableMethod = delegate()
					{
						QualitySettings.globalTextureMipmapLimit = int.MaxValue;
					},
					disableMethod = delegate()
					{
						QualitySettings.globalTextureMipmapLimit = 1;
					},
					toolTip = "Makes everything low quality in an attempt to boost your FPS."
				},
				new ButtonInfo
				{
					buttonText = "Freeze In Background",
					enableMethod = delegate()
					{
						Application.runInBackground = false;
					},
					disableMethod = delegate()
					{
						Application.runInBackground = true;
					},
					toolTip = "Freezes the game when the application is not focused.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Fake Unban Self",
					method = new Action(Visuals.FakeUnbanSelf),
					isTogglable = false,
					toolTip = "Makes it appear as if you're not banned."
				},
				new ButtonInfo
				{
					buttonText = "Jump Predictions",
					overlapText = "Jump Trajectories",
					method = new Action(Visuals.JumpPredictions),
					disableMethod = new Action(Visuals.DisableJumpPredictions),
					toolTip = "Shows a visualizer of where the other players will jump."
				},
				new ButtonInfo
				{
					buttonText = "Hitbox Predictions",
					method = new Action(Visuals.HitboxPredictions),
					disableMethod = new Action(Visuals.DisableHitboxPredictions),
					toolTip = "Shows capsules where other players' hitboxes are."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl Trajectories",
					overlapText = "Projectile Trajectories",
					method = new Action(Visuals.PaintbrawlTrajectories),
					disableMethod = new Action(Visuals.DisablePaintbrawlTrajectories),
					toolTip = "Shows a visualizer of where all projectiles and your slingshot will hit."
				},
				new ButtonInfo
				{
					buttonText = "Audio Visualizer",
					enableMethod = new Action(Visuals.CreateAudioVisualizer),
					method = new Action(Visuals.AudioVisualizer),
					disableMethod = new Action(Visuals.DestroyAudioVisualizer),
					toolTip = "Shows a visualizer of your microphone loudness below your player.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Show Server Position",
					method = new Action(Visuals.ShowServerPosition),
					disableMethod = new Action(Visuals.DisableShowServerPosition),
					toolTip = "Shows your current syncronized position on the server.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Show Scheduled Objects",
					enableMethod = new Action(Visuals.ShowScheduledObjects),
					toolTip = "Shows all scheduled and planned objects before their target date."
				},
				new ButtonInfo
				{
					buttonText = "Visualize Network Triggers",
					method = new Action(Visuals.VisualizeNetworkTriggers),
					toolTip = "Visualizes the network joining and leaving triggers."
				},
				new ButtonInfo
				{
					buttonText = "Visualize Wind Barriers",
					aliases = new string[]
					{
						"Visualize Air"
					},
					method = new Action(Visuals.VisualizeWindBarriers),
					toolTip = "Visualizes the wind barriers."
				},
				new ButtonInfo
				{
					buttonText = "Visualize Map Triggers",
					method = new Action(Visuals.VisualizeMapTriggers),
					toolTip = "Visualizes the map loading and unloading triggers."
				},
				new ButtonInfo
				{
					buttonText = "Name Tags",
					method = new Action(Visuals.NameTags),
					disableMethod = new Action(Visuals.DisableNameTags),
					toolTip = "Gives players name tags above their heads that show their nickname.",
					legal = true,
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Velocity Name Tags",
					method = new Action(Visuals.VelocityTags),
					disableMethod = new Action(Visuals.DisableVelocityTags),
					toolTip = "Gives players name tags above their heads that show their velocity.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "FPS Name Tags",
					method = new Action(Visuals.FPSTags),
					disableMethod = new Action(Visuals.DisableFPSTags),
					toolTip = "Gives players name tags above their heads that show their FPS.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "ID Name Tags",
					method = new Action(Visuals.IDTags),
					disableMethod = new Action(Visuals.DisableIDTags),
					toolTip = "Gives players name tags above their heads that show their ID.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Platform Name Tags",
					method = new Action(Visuals.PlatformTags),
					disableMethod = new Action(Visuals.DisablePlatformTags),
					toolTip = "Gives players name tags above their heads that show what platform they're playing on.",
					legal = true,
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "k-ID Name Tags",
					method = new Action(Visuals.KIDNameTags),
					disableMethod = new Action(Visuals.DisableKIDNameTags),
					toolTip = "Gives players name tags above their heads that show if they have k-ID restrictions.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Subscriber Name Tags",
					method = new Action(Visuals.SubscriberNameTags),
					disableMethod = new Action(Visuals.DisableSubscriberNameTags),
					toolTip = "Gives players name tags above their heads that show if they're subscribed to the fan club.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Badge Name Tags",
					method = new Action(BadgeManager.BadgeNameTags),
					disableMethod = new Action(BadgeManager.DisableBadgeNameTags),
					toolTip = "Shows a badge image above the head of listed players.",
					legal = true,
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Creation Date Name Tags",
					method = new Action(Visuals.CreationDateTags),
					disableMethod = new Action(Visuals.DisableCreationDateTags),
					toolTip = "Gives players name tags above their heads that show their creation date.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Ping Name Tags",
					method = new Action(Visuals.PingTags),
					disableMethod = new Action(Visuals.DisablePingTags),
					toolTip = "Gives players name tags above their heads that show their ping.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Turn Name Tags",
					method = new Action(Visuals.TurnTags),
					disableMethod = new Action(Visuals.DisableTurnTags),
					toolTip = "Gives players name tags above their heads that show their turn settings.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Tagged Name Tags",
					method = new Action(Visuals.TaggedTags),
					disableMethod = new Action(Visuals.DisableTaggedTags),
					toolTip = "Gives players name tags above their heads that show who tagged them.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Mod Name Tags",
					method = new Action(Visuals.ModTags),
					disableMethod = new Action(Visuals.DisableModTags),
					toolTip = "Gives players name tags above their heads that show what mods they have.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Cosmetic Name Tags",
					method = new Action(Visuals.CosmeticTags),
					disableMethod = new Action(Visuals.DisableCosmeticTags),
					toolTip = "Gives players name tags above their heads that show what special cosmetics they have.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Verified Name Tags",
					method = new Action(Visuals.VerifiedTags),
					disableMethod = new Action(Visuals.DisableVerifiedTags),
					toolTip = "Gives players name tags above their heads if they are a verified player.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Lag Name Tags",
					method = new Action(Visuals.CrashedTags),
					disableMethod = new Action(Visuals.DisableCrashedTags),
					toolTip = "Gives players name tags above their heads if they are lagging.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Compact Name Tags",
					overlapText = "VRChat Name Tags",
					aliases = new string[]
					{
						"Compact Name Tags"
					},
					method = new Action(Visuals.CompactTags),
					disableMethod = new Action(Visuals.DisableCompactTags),
					toolTip = "Gives players name tags above their heads that show a lot of information compactly. Credits to snake for the mod idea.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Minecraft Name Tags",
					method = new Action(Visuals.MinecraftTags),
					disableMethod = new Action(Visuals.DisableMinecraftTags),
					toolTip = "Gives players the same nametags that are shown in Minecraft.",
					legal = true,
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Casting Name Tags",
					method = new Action(Visuals.CastingTags),
					disableMethod = new Action(Visuals.DisableCastingTags),
					toolTip = "Gives players a very simplistic nametag, only showing platform and name. Inspired by BingusNameTags++.",
					legal = true,
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Fix Rig Colors",
					method = new Action(Visuals.FixRigColors),
					toolTip = "Fixes a Steam bug where other players' color would be wrong between servers.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Rig Lerping",
					overlapText = "Disable Rig Smoothing",
					method = new Action(Visuals.NoSmoothRigs),
					disableMethod = new Action(Visuals.ReSmoothRigs),
					toolTip = "Disable the smoothing on the other player's rigs."
				},
				new ButtonInfo
				{
					buttonText = "Better Rig Lerping",
					overlapText = "Better Rig Smoothing",
					enableMethod = delegate()
					{
						PlayerSerializePatch.OnPlayerSerialize += Visuals.BetterRigLerping;
					},
					disableMethod = delegate()
					{
						PlayerSerializePatch.OnPlayerSerialize -= Visuals.BetterRigLerping;
					},
					toolTip = "Estimates the inbetween positions using a real velocity emulator on the other player's rigs."
				},
				new ButtonInfo
				{
					buttonText = "Remove Leaves",
					enableMethod = new Action(Visuals.EnableRemoveLeaves),
					disableMethod = new Action(Visuals.DisableRemoveLeaves),
					toolTip = "Removes leaves on trees, good for branching."
				},
				new ButtonInfo
				{
					buttonText = "Streamer Remove Leaves",
					enableMethod = new Action(Visuals.EnableStreamerRemoveLeaves),
					disableMethod = new Action(Visuals.DisableStreamerRemoveLeaves),
					toolTip = "Removes leaves on trees in VR, but not on the camera. Good for streaming."
				},
				new ButtonInfo
				{
					buttonText = "Remove Cosmetics",
					enableMethod = new Action(Visuals.DisableCosmetics),
					disableMethod = new Action(Visuals.EnableCosmetics),
					toolTip = "Locally toggles off your cosmetics, so you can wear sight-blocking cosmetics such as the eyepatch."
				},
				new ButtonInfo
				{
					buttonText = "X-Ray <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					aliases = new string[]
					{
						"See Through"
					},
					method = new Action(Visuals.Xray),
					toolTip = "Lets you see through objects when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Special Cosmetic Indicators",
					aliases = new string[]
					{
						"Cosmetic ESP"
					},
					method = new Action(Visuals.CosmeticIndicators),
					disableMethod = new Action(Visuals.DisableCosmeticIndicators),
					toolTip = "Shows icons above people's heads if they are a Finger Painter, Illustrator, Administrator, Stick, Forest Guide, or Another Axiom Creator."
				},
				new ButtonInfo
				{
					buttonText = "Voice ESP",
					method = new Action(Visuals.VoiceESP),
					disableMethod = new Action(Visuals.DisableVoiceIndicators),
					toolTip = "Puts voice indicators above people's heads when they're talking.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Grabbable Indicators",
					method = new Action(Visuals.GripESP),
					disableMethod = new Action(Visuals.DisableGripESP),
					toolTip = "Puts indicators above people's heads when they can be grabbed."
				},
				new ButtonInfo
				{
					buttonText = "Platform Indicators",
					method = new Action(Visuals.PlatformIndicators),
					disableMethod = new Action(Visuals.DisablePlatformIndicators),
					toolTip = "Puts indicators above people's heads that show what platform they are playing on."
				},
				new ButtonInfo
				{
					buttonText = "Platform ESP",
					method = new Action(Visuals.PlatformESP),
					disableMethod = new Action(Visuals.DisablePlatformIndicators),
					toolTip = "Puts indicators above people's heads that show what platform they are playing on, but now they go through walls."
				},
				new ButtonInfo
				{
					buttonText = "No Limb Mode",
					enableMethod = new Action(Visuals.StartNoLimb),
					method = new Action(Visuals.NoLimbMode),
					disableMethod = new Action(Visuals.EndNoLimb),
					toolTip = "Makes your regular rig invisible, and puts balls on your hands."
				},
				new ButtonInfo
				{
					buttonText = "Casual Tracers",
					method = new Action(Visuals.CasualTracers),
					disableMethod = delegate()
					{
						Visuals.isLineRenderQueued = true;
					},
					toolTip = "Puts tracers on your right hand. Shows everyone."
				},
				new ButtonInfo
				{
					buttonText = "Infection Tracers",
					method = new Action(Visuals.InfectionTracers),
					disableMethod = delegate()
					{
						Visuals.isLineRenderQueued = true;
					},
					toolTip = "Puts tracers on your right hand. Shows untagged when tagged, vice versa."
				},
				new ButtonInfo
				{
					buttonText = "Hunt Tracers",
					method = new Action(Visuals.HuntTracers),
					disableMethod = delegate()
					{
						Visuals.isLineRenderQueued = true;
					},
					toolTip = "Puts tracers on your right hand. Shows your target and who is hunting you."
				},
				new ButtonInfo
				{
					buttonText = "Automatic Tracers",
					method = delegate()
					{
						Visuals.AutomaticESP(new Action(Visuals.InfectionTracers), new Action(Visuals.HuntTracers), new Action(Visuals.CasualTracers));
					},
					disableMethod = delegate()
					{
						Visuals.isLineRenderQueued = true;
					},
					toolTip = "Puts tracers on your right hand. Shows targets for the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Nearest Tracer",
					method = new Action(Visuals.NearestTracer),
					disableMethod = delegate()
					{
						Visuals.isLineRenderQueued = true;
					},
					toolTip = "Puts tracers on your right hand. Shows the nearest player."
				},
				new ButtonInfo
				{
					buttonText = "Casual Box ESP",
					method = new Action(Visuals.CasualBoxESP),
					disableMethod = new Action(Visuals.DisableBoxESP),
					toolTip = "Puts boxes over players. Shows everyone."
				},
				new ButtonInfo
				{
					buttonText = "Infection Box ESP",
					method = new Action(Visuals.InfectionBoxESP),
					disableMethod = new Action(Visuals.DisableBoxESP),
					toolTip = "Puts boxes over players. Shows untagged when tagged, vice versa."
				},
				new ButtonInfo
				{
					buttonText = "Hunt Box ESP",
					method = new Action(Visuals.HuntBoxESP),
					disableMethod = new Action(Visuals.DisableBoxESP),
					toolTip = "Puts boxes over players. Shows your target and who is hunting you."
				},
				new ButtonInfo
				{
					buttonText = "Automatic Box ESP",
					method = delegate()
					{
						Visuals.AutomaticESP(new Action(Visuals.InfectionBoxESP), new Action(Visuals.HuntBoxESP), new Action(Visuals.CasualBoxESP));
					},
					disableMethod = new Action(Visuals.DisableBoxESP),
					toolTip = "Puts boxes over players. Shows targets for the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Casual Hollow Box ESP",
					method = new Action(Visuals.CasualHollowBoxESP),
					disableMethod = new Action(Visuals.DisableHollowBoxESP),
					toolTip = "Puts hollow boxes over players. Shows everyone."
				},
				new ButtonInfo
				{
					buttonText = "Infection Hollow Box ESP",
					method = new Action(Visuals.HollowInfectionBoxESP),
					disableMethod = new Action(Visuals.DisableHollowBoxESP),
					toolTip = "Puts hollow boxes over players. Shows untagged when tagged, vice versa."
				},
				new ButtonInfo
				{
					buttonText = "Hunt Hollow Box ESP",
					method = new Action(Visuals.HollowHuntBoxESP),
					disableMethod = new Action(Visuals.DisableHollowBoxESP),
					toolTip = "Puts hollow boxes over players. Shows your target and who is hunting you."
				},
				new ButtonInfo
				{
					buttonText = "Automatic Hollow Box ESP",
					method = delegate()
					{
						Visuals.AutomaticESP(new Action(Visuals.HollowInfectionBoxESP), new Action(Visuals.HollowHuntBoxESP), new Action(Visuals.CasualHollowBoxESP));
					},
					disableMethod = new Action(Visuals.DisableHollowBoxESP),
					toolTip = "Puts hollow boxes over players. Shows targets for the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Casual Breadcrumbs",
					method = new Action(Visuals.CasualBreadcrumbs),
					disableMethod = new Action(Visuals.DisableBreadcrumbs),
					toolTip = "Puts breadcrumb trails over players. Shows everyone."
				},
				new ButtonInfo
				{
					buttonText = "Infection Breadcrumbs",
					method = new Action(Visuals.InfectionBreadcrumbs),
					disableMethod = new Action(Visuals.DisableBreadcrumbs),
					toolTip = "Puts breadcrumb trails over players. Shows untagged when tagged, vice versa."
				},
				new ButtonInfo
				{
					buttonText = "Hunt Breadcrumbs",
					method = new Action(Visuals.HuntBreadcrumbs),
					disableMethod = new Action(Visuals.DisableBreadcrumbs),
					toolTip = "Puts breadcrumb trails over players. Shows your target and who is hunting you."
				},
				new ButtonInfo
				{
					buttonText = "Automatic Breadcrumbs",
					method = delegate()
					{
						Visuals.AutomaticESP(new Action(Visuals.InfectionBreadcrumbs), new Action(Visuals.HuntBreadcrumbs), new Action(Visuals.CasualBreadcrumbs));
					},
					disableMethod = new Action(Visuals.DisableBreadcrumbs),
					toolTip = "Puts breadcrumb trails over players. Shows targets for the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Casual Bone ESP",
					method = new Action(Visuals.CasualBoneESP),
					disableMethod = new Action(Visuals.DisableBoneESP),
					toolTip = "Puts bones over players. Shows everyone."
				},
				new ButtonInfo
				{
					buttonText = "Infection Bone ESP",
					method = new Action(Visuals.InfectionBoneESP),
					disableMethod = new Action(Visuals.DisableBoneESP),
					toolTip = "Puts bones over players. Shows untagged when tagged, vice versa."
				},
				new ButtonInfo
				{
					buttonText = "Hunt Bone ESP",
					method = new Action(Visuals.HuntBoneESP),
					disableMethod = new Action(Visuals.DisableBoneESP),
					toolTip = "Puts bones over players. Shows your target and who is hunting you."
				},
				new ButtonInfo
				{
					buttonText = "Automatic Bone ESP",
					method = delegate()
					{
						Visuals.AutomaticESP(new Action(Visuals.InfectionBoneESP), new Action(Visuals.HuntBoneESP), new Action(Visuals.CasualBoneESP));
					},
					disableMethod = new Action(Visuals.DisableBoneESP),
					toolTip = "Puts bones over players. Shows targets for the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Casual Skeleton ESP",
					method = new Action(Visuals.CasualSkeletonESP),
					disableMethod = new Action(Visuals.DisableSkeletonESP),
					toolTip = "Lets you see players skeletons through walls. Shows everyone."
				},
				new ButtonInfo
				{
					buttonText = "Infection Skeleton ESP",
					method = new Action(Visuals.InfectionSkeletonESP),
					disableMethod = new Action(Visuals.DisableChams),
					toolTip = "Lets you see players skeletons through walls. Shows untagged when tagged, vice versa."
				},
				new ButtonInfo
				{
					buttonText = "Hunt Skeleton ESP",
					method = new Action(Visuals.HuntSkeletonESP),
					disableMethod = new Action(Visuals.DisableChams),
					toolTip = "Lets you see players skeletons through walls. Shows your target and who is hunting you."
				},
				new ButtonInfo
				{
					buttonText = "Automatic Skeleton ESP",
					method = delegate()
					{
						Visuals.AutomaticESP(new Action(Visuals.InfectionSkeletonESP), new Action(Visuals.HuntSkeletonESP), new Action(Visuals.CasualSkeletonESP));
					},
					disableMethod = new Action(Visuals.DisableSkeletonESP),
					toolTip = "Lets you see players skeletons through walls. Shows targets for the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Casual Wireframe ESP",
					method = new Action(Visuals.CasualWireframeESP),
					disableMethod = new Action(Visuals.DisableWireframeESP),
					toolTip = "Puts wireframes over players. Shows everyone."
				},
				new ButtonInfo
				{
					buttonText = "Infection Wireframe ESP",
					method = new Action(Visuals.InfectionWireframeESP),
					disableMethod = new Action(Visuals.DisableWireframeESP),
					toolTip = "Puts wireframes over players. Shows untagged when tagged, vice versa."
				},
				new ButtonInfo
				{
					buttonText = "Hunt Wireframe ESP",
					method = new Action(Visuals.HuntWireframeESP),
					disableMethod = new Action(Visuals.DisableWireframeESP),
					toolTip = "Puts wireframes over players. Shows your target and who is hunting you."
				},
				new ButtonInfo
				{
					buttonText = "Automatic Wireframe ESP",
					method = delegate()
					{
						Visuals.AutomaticESP(new Action(Visuals.InfectionWireframeESP), new Action(Visuals.HuntWireframeESP), new Action(Visuals.CasualWireframeESP));
					},
					disableMethod = new Action(Visuals.DisableWireframeESP),
					toolTip = "Puts wireframes over players. Shows targets for the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Chams",
					method = new Action(Visuals.Chams),
					disableMethod = new Action(Visuals.DisableShaderChams),
					toolTip = "Lets you see players through walls."
				},
				new ButtonInfo
				{
					buttonText = "Casual Chams",
					method = new Action(Visuals.CasualChams),
					disableMethod = new Action(Visuals.DisableChams),
					toolTip = "Lets you see players fur through walls. Shows everyone."
				},
				new ButtonInfo
				{
					buttonText = "Infection Chams",
					method = new Action(Visuals.InfectionChams),
					disableMethod = new Action(Visuals.DisableChams),
					toolTip = "Lets you see players fur through walls. Shows untagged when tagged, vice versa."
				},
				new ButtonInfo
				{
					buttonText = "Hunt Chams",
					method = new Action(Visuals.HuntChams),
					disableMethod = new Action(Visuals.DisableChams),
					toolTip = "Lets you see players fur through walls. Shows your target and who is hunting you."
				},
				new ButtonInfo
				{
					buttonText = "Automatic Chams",
					method = delegate()
					{
						Visuals.AutomaticESP(new Action(Visuals.InfectionChams), new Action(Visuals.HuntChams), new Action(Visuals.CasualChams));
					},
					disableMethod = new Action(Visuals.DisableChams),
					toolTip = "Lets you see players fur through walls. Shows targets for the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Casual Beacons",
					method = new Action(Visuals.CasualBeacons),
					disableMethod = delegate()
					{
						Visuals.isLineRenderQueued = true;
					},
					toolTip = "Puts a beacon above players. Shows everyone."
				},
				new ButtonInfo
				{
					buttonText = "Infection Beacons",
					method = new Action(Visuals.InfectionBeacons),
					disableMethod = delegate()
					{
						Visuals.isLineRenderQueued = true;
					},
					toolTip = "Puts a beacon above players. Shows untagged when tagged, vice versa."
				},
				new ButtonInfo
				{
					buttonText = "Hunt Beacons",
					method = new Action(Visuals.HuntBeacons),
					disableMethod = delegate()
					{
						Visuals.isLineRenderQueued = true;
					},
					toolTip = "Puts a beacon above players. Shows your target and who is hunting you."
				},
				new ButtonInfo
				{
					buttonText = "Automatic Beacons",
					method = delegate()
					{
						Visuals.AutomaticESP(new Action(Visuals.InfectionBeacons), new Action(Visuals.HuntBeacons), new Action(Visuals.CasualBeacons));
					},
					disableMethod = delegate()
					{
						Visuals.isLineRenderQueued = true;
					},
					toolTip = "Puts a beacon above players. Shows targets for the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Casual Distance ESP",
					method = new Action(Visuals.CasualDistanceESP),
					disableMethod = delegate()
					{
						Visuals.isNameTagQueued = true;
					},
					toolTip = "Shows your distance from players. Shows everyone.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Infection Distance ESP",
					method = new Action(Visuals.InfectionDistanceESP),
					disableMethod = delegate()
					{
						Visuals.isNameTagQueued = true;
					},
					toolTip = "Shows your distance from players. Shows untagged when tagged, vice versa.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Hunt Distance ESP",
					method = new Action(Visuals.HuntDistanceESP),
					disableMethod = delegate()
					{
						Visuals.isNameTagQueued = true;
					},
					toolTip = "Shows your distance from players. Shows your target and who is hunting you.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Automatic Distance ESP",
					method = delegate()
					{
						Visuals.AutomaticESP(new Action(Visuals.InfectionDistanceESP), new Action(Visuals.HuntDistanceESP), new Action(Visuals.CasualDistanceESP));
					},
					disableMethod = delegate()
					{
						Visuals.isNameTagQueued = true;
					},
					toolTip = "Shows your distance from players. Shows targets for the current gamemode.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Show Pointers",
					method = new Action(Visuals.ShowButtonColliders),
					disableMethod = new Action(Visuals.HideButtonColliders),
					toolTip = "Shows dots near your hands, such as when you open the menu."
				},
				new ButtonInfo
				{
					buttonText = "Info Watch Menu Name",
					enableMethod = delegate()
					{
						Visuals.infoWatchMenuName = true;
					},
					disableMethod = delegate()
					{
						Visuals.infoWatchMenuName = false;
					},
					toolTip = "Shows the menu name on the Info Watch mod."
				},
				new ButtonInfo
				{
					buttonText = "Info Watch FPS",
					enableMethod = delegate()
					{
						Visuals.infoWatchFPS = true;
					},
					disableMethod = delegate()
					{
						Visuals.infoWatchFPS = false;
					},
					toolTip = "Shows your framerate on the Info Watch mod."
				},
				new ButtonInfo
				{
					buttonText = "Info Watch Time",
					enableMethod = delegate()
					{
						Visuals.infoWatchTime = true;
					},
					disableMethod = delegate()
					{
						Visuals.infoWatchTime = false;
					},
					toolTip = "Shows the current time on the Info Watch mod."
				},
				new ButtonInfo
				{
					buttonText = "Info Watch Clipboard",
					enableMethod = delegate()
					{
						Visuals.infoWatchClip = true;
					},
					disableMethod = delegate()
					{
						Visuals.infoWatchClip = false;
					},
					toolTip = "Shows your clipboard on the Info Watch mod."
				},
				new ButtonInfo
				{
					buttonText = "Info Watch Code",
					enableMethod = delegate()
					{
						Visuals.infoWatchCode = true;
					},
					disableMethod = delegate()
					{
						Visuals.infoWatchCode = false;
					},
					toolTip = "Shows the lobby code on the Info Watch mod."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Fun Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Custom Map Mods",
					aliases = new string[]
					{
						"Virtual Stump Mods"
					},
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Custom Map Mods";
					},
					isTogglable = false,
					toolTip = "Opens the custom map mods tab."
				},
				new ButtonInfo
				{
					buttonText = "Upside Down Head",
					method = new Action(Fun.UpsideDownHead),
					disableMethod = new Action(Fun.FixHead),
					toolTip = "Flips your head upside down on the Z axis."
				},
				new ButtonInfo
				{
					buttonText = "Backwards Head",
					method = new Action(Fun.BackwardsHead),
					disableMethod = new Action(Fun.FixHead),
					toolTip = "Rotates your head 180 degrees on the Y axis."
				},
				new ButtonInfo
				{
					buttonText = "Sideways Head",
					method = new Action(Fun.SidewaysHead),
					disableMethod = new Action(Fun.FixHead),
					toolTip = "Rotates your head 90 degrees on the Y axis."
				},
				new ButtonInfo
				{
					buttonText = "Broken Neck",
					method = new Action(Fun.BrokenNeck),
					disableMethod = new Action(Fun.FixHead),
					toolTip = "Rotates your head 90 degrees on the Z axis."
				},
				new ButtonInfo
				{
					buttonText = "Head Bang",
					method = new Action(Fun.HeadBang),
					disableMethod = new Action(Fun.FixHead),
					toolTip = "Bangs your head at the BPM of Paint it Black (159)."
				},
				new ButtonInfo
				{
					buttonText = "Flip Hands",
					aliases = new string[]
					{
						"Fish Arms"
					},
					method = new Action(Fun.FlipHands),
					toolTip = "Swaps your hands, left is right and right is left."
				},
				new ButtonInfo
				{
					buttonText = "Loud Hand Taps",
					method = new Action(Fun.LoudHandTaps),
					disableMethod = new Action(Fun.FixHandTaps),
					toolTip = "Makes your hand taps really loud."
				},
				new ButtonInfo
				{
					buttonText = "Silent Hand Taps",
					aliases = new string[]
					{
						"No Hand Taps"
					},
					method = new Action(Fun.SilentHandTaps),
					disableMethod = new Action(Fun.FixHandTaps),
					toolTip = "Makes your hand taps really quiet."
				},
				new ButtonInfo
				{
					buttonText = "Instant Hand Taps",
					method = delegate()
					{
						GorillaTagger.Instance.tapCoolDown = 0f;
					},
					disableMethod = delegate()
					{
						GorillaTagger.Instance.tapCoolDown = 0.33f;
					},
					toolTip = "Removes the hand tap cooldown."
				},
				new ButtonInfo
				{
					buttonText = "Silent Hand Taps on Tag",
					aliases = new string[]
					{
						"No Hand Taps on Tag"
					},
					method = new Action(Fun.SilentHandTapsOnTag),
					disableMethod = new Action(Fun.FixHandTaps),
					toolTip = "Makes your hand taps really quiet when you're tagged, good for ambush."
				},
				new ButtonInfo
				{
					buttonText = "Water Splash Hands <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.WaterSplashHands),
					toolTip = "Splashes water when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Give Water Splash Hands Gun",
					method = new Action(Fun.GiveWaterSplashHandsGun),
					toolTip = "Gives whoever your hand desires the water splash hands mod."
				},
				new ButtonInfo
				{
					buttonText = "Water Splash Walk",
					method = new Action(Fun.WaterSplashWalk),
					toolTip = "Splashes water whenever you take a step."
				},
				new ButtonInfo
				{
					buttonText = "Water Splash Aura",
					method = new Action(Fun.WaterSplashAura),
					toolTip = "Splashes water around you at random positions."
				},
				new ButtonInfo
				{
					buttonText = "Orbit Water Splash",
					method = new Action(Fun.OrbitWaterSplash),
					toolTip = "Splashes water orbitally around you."
				},
				new ButtonInfo
				{
					buttonText = "Water Splash Gun",
					method = new Action(Fun.WaterSplashGun),
					toolTip = "Splashes water wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Water Splash On Touch",
					method = new Action(Fun.WaterSplashOnTouch),
					toolTip = "Splashes water whoever your hand touches."
				},
				new ButtonInfo
				{
					buttonText = "Confuse Player Gun",
					method = new Action(Movement.ConfusePlayerGun),
					toolTip = "Makes whoever your hand desires look like they're going crazy by splashing water on their screen."
				},
				new ButtonInfo
				{
					buttonText = "Confuse All Players",
					enableMethod = new Action(Movement.ConfuseAllPlayers),
					method = new Action(Movement.ConfuseAllPlayersSplash),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Splashes water on everyone's screens, making them look like they're going crazy."
				},
				new ButtonInfo
				{
					buttonText = "Tinnitus Gun",
					aliases = new string[]
					{
						"Ear Rape All",
						"Earrape All"
					},
					method = new Action(Movement.TinnitusGun),
					disableMethod = new Action(Movement.DisableTinnitus),
					toolTip = "Plays high pitched noises for whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Tinnitus All",
					aliases = new string[]
					{
						"Ear Rape All",
						"Earrape All"
					},
					enableMethod = new Action(Movement.TinnitusAll),
					disableMethod = new Action(Movement.DisableTinnitus),
					toolTip = "Plays high pitched noises for everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Overstimulate Gun",
					method = new Action(Movement.OverstimulateGun),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Overstimulates whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Overstimulate All",
					method = new Action(Movement.OverstimulateAll),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Overstimulates everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Shutdown Headset Gun",
					method = new Action(Movement.ShutdownHeadsetGun),
					disableMethod = new Action(Movement.DisableTinnitus),
					toolTip = "Pretends to shut down the headset of whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Shutdown Headset All",
					enableMethod = delegate()
					{
						AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Mods/Fun/shutdown.ogg", "Audio/Mods/Fun/shutdown.ogg", delegate(AudioClip clip)
						{
							Sound.PlayAudio(clip, false);
						});
					},
					method = new Action(Movement.ShutdownHeadsetAll),
					disableMethod = new Action(Movement.DisableTinnitus),
					toolTip = "Pretends to shut down the headset of everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Schizophrenic Gun",
					method = new Action(Movement.SchizophrenicGun),
					toolTip = "Makes you disappear for whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Reverse Schizophrenic Gun",
					method = new Action(Movement.ReverseSchizophrenicGun),
					toolTip = "Makes you only appear for whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Boop",
					method = delegate()
					{
						Fun.Boop(84);
					},
					toolTip = "Makes a pop sound when you touch someone's nose."
				},
				new ButtonInfo
				{
					buttonText = "Gong",
					method = delegate()
					{
						Fun.Boop(248);
					},
					toolTip = "Makes a gong sound when you hit someone's face."
				},
				new ButtonInfo
				{
					buttonText = "Slap",
					method = delegate()
					{
						Fun.Boop(338);
					},
					toolTip = "Makes a slap sound when you hit someone's face."
				},
				new ButtonInfo
				{
					buttonText = "Auto Clicker <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Fun.AutoClicker),
					toolTip = "Automatically presses  trigger for you when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Keyboard Tracker",
					enableMethod = new Action(Fun.EnableKeyboardTracker),
					method = new Action(Fun.KeyboardTracker),
					disableMethod = new Action(Fun.DisableKeyboardTracker),
					toolTip = "Tracks everyone's keyboard inputs in the lobby."
				},
				new ButtonInfo
				{
					buttonText = "Tag Sounds",
					enableMethod = new Action(Fun.PreloadTagSounds),
					method = delegate()
					{
						TagPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						TagPatch.enabled = false;
					},
					toolTip = "Plays a selection of dramatic sound effects when tagging players. Credits to Wyndigo for the idea."
				},
				new ButtonInfo
				{
					buttonText = "Free Camera <color=grey>[</color><color=green>J</color><color=grey>]</color>",
					postMethod = new Action(Fun.Freecam),
					disableMethod = new Action(Fun.DisableFreecam),
					toolTip = "Exit your own body and fly around to your free will.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Third Person Camera",
					postMethod = new Action(Fun.ThirdPersonCamera),
					disableMethod = new Action(Fun.DisableFreecam),
					toolTip = "Moves your camera to behind your head."
				},
				new ButtonInfo
				{
					buttonText = "Flip Camera",
					postMethod = new Action(Fun.FlipCamera),
					disableMethod = new Action(Fun.DisableFreecam),
					toolTip = "Flips your camera 180 degrees."
				},
				new ButtonInfo
				{
					buttonText = "Camera FOV",
					postMethod = new Action(Fun.CameraFOV),
					disableMethod = new Action(Fun.FixCameraFOV),
					toolTip = "Changes the FOV of your PC camera.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Spectate Gun",
					postMethod = new Action(Fun.SpectateGun),
					disableMethod = new Action(Fun.DisableFreecam),
					toolTip = "Lets you see through the eyes of whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Nausea",
					aliases = new string[]
					{
						"Sick",
						"Nautious",
						"Drunk"
					},
					postMethod = new Action(Fun.Nausea),
					disableMethod = new Action(Fun.DisableFreecam),
					toolTip = "Gives you the Nausea effect from Minecraft."
				},
				new ButtonInfo
				{
					buttonText = "LSD",
					aliases = new string[]
					{
						"Drugs",
						"High"
					},
					method = delegate()
					{
						Color color = Color.HSVToRGB((float)Time.frameCount / 180f % 1f, 1f, 1f);
						Fun.HueShift(new Color(color.r, color.g, color.b, 0.1f));
					},
					disableMethod = delegate()
					{
						Fun.HueShift(Color.clear);
					},
					toolTip = "Hue shifts your game to a rainbow color.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Jumpscare on Tag",
					enableMethod = new Action(Fun.PreloadJumpscareData),
					method = new Action(Fun.JumpscareOnTag),
					toolTip = "Gives a 1/2000 chance of a jumpscare happening when getting tagged."
				},
				new ButtonInfo
				{
					buttonText = "Spam Jumpscare",
					method = new Action(Fun.Jumpscare),
					toolTip = "Repeatedly jumpscares you.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Jumpscare",
					method = new Action(Fun.Jumpscare),
					isTogglable = false,
					toolTip = "Jumpscares you.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Prioritize Voice Gun",
					method = new Action(Fun.PrioritizeVoiceGun),
					toolTip = "Prioritizes whoever your hand desires' voice.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Deprioritize Voice Gun",
					method = new Action(Fun.DeprioritizeVoiceGun),
					toolTip = "Deprioritizes whoever your hand desires' voice.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Reset Voice",
					isTogglable = false,
					method = new Action(Fun.ResetVoiceAll),
					toolTip = "Resets everyones voice back to normal.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Mute Gun",
					method = new Action(Fun.MuteGun),
					toolTip = "Mutes or unmutes whoever your hand desires.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Mute All",
					method = new Action(Fun.MuteAll),
					disableMethod = new Action(Fun.UnmuteAll),
					toolTip = "Mutes everyone in the room.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Report Gun",
					method = new Action(Fun.ReportGun),
					toolTip = "Reports whoever your hand desires for cheating."
				},
				new ButtonInfo
				{
					buttonText = "Report All",
					method = new Action(Fun.ReportAll),
					isTogglable = false,
					toolTip = "Reports everyone in the room for cheating."
				},
				new ButtonInfo
				{
					buttonText = "Trigger Anti Report Gun",
					method = new Action(Fun.TriggerAntiReportGun),
					toolTip = "Triggers whoever your hand desires' anti report if enabled."
				},
				new ButtonInfo
				{
					buttonText = "Trigger Anti Report All",
					method = new Action(Fun.TriggerAntiReportAll),
					disableMethod = delegate()
					{
						VRRig.LocalRig.enabled = true;
					},
					toolTip = "Triggers everyone in the room's anti report if enabled."
				},
				new ButtonInfo
				{
					buttonText = "Bypass Anti Report",
					method = new Action(Fun.BypassAntiReport),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Bypasses anti report mods when reporting players."
				},
				new ButtonInfo
				{
					buttonText = "Break Mod Checkers",
					enableMethod = new Action(Fun.BreakModCheckers),
					disableMethod = new Action(Safety.BypassModCheckers),
					toolTip = "Tells players using mod checkers that you have every mod possible."
				},
				new ButtonInfo
				{
					buttonText = "Custom Mod Spoofer",
					method = new Action(Fun.CustomModSpoofer),
					isTogglable = false,
					toolTip = "Make mod checkers see only what you allow."
				},
				new ButtonInfo
				{
					buttonText = "Mute DJ Sets",
					method = new Action(Fun.MuteDJSets),
					disableMethod = new Action(Fun.UnmuteDJSets),
					toolTip = "Mutes every DJ set so you don't have to hear the worst music known to man."
				},
				new ButtonInfo
				{
					buttonText = "Infinite Dreidel",
					method = delegate()
					{
						DreidelPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						DreidelPatch.enabled = false;
					},
					toolTip = "Makes the dreidel cosmetic spin forever."
				},
				new ButtonInfo
				{
					buttonText = "Legacy Microphone",
					enableMethod = delegate()
					{
						RecorderPatch.enabled = false;
						Fun.ReloadMicrophone();
					},
					disableMethod = delegate()
					{
						RecorderPatch.enabled = true;
						Fun.ReloadMicrophone();
					},
					toolTip = "Reverts the microphone system into using the legacy input switcher. This is generally not recommended unless you know what you are doing.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Low Quality Microphone",
					enableMethod = delegate()
					{
						Fun.SetMicrophoneQuality(6000, 4000);
					},
					disableMethod = delegate()
					{
						Fun.SetMicrophoneQuality(20000, 16000);
					},
					toolTip = "Makes your microphone have really bad quality."
				},
				new ButtonInfo
				{
					buttonText = "High Quality Microphone",
					enableMethod = delegate()
					{
						Fun.SetMicrophoneQuality(30000, 24000);
					},
					disableMethod = delegate()
					{
						Fun.SetMicrophoneQuality(20000, 16000);
					},
					toolTip = "Makes your microphone have really high quality."
				},
				new ButtonInfo
				{
					buttonText = "Loud Microphone",
					method = delegate()
					{
						Fun.SetMicrophoneAmplification(RecorderPatch.enabled ? 5f : 16f);
					},
					disableMethod = delegate()
					{
						Fun.SetMicrophoneAmplification(1f);
					},
					toolTip = "Makes your microphone really loud."
				},
				new ButtonInfo
				{
					buttonText = "Mute Microphone",
					method = delegate()
					{
						Fun.MuteMicrophone(true);
					},
					disableMethod = delegate()
					{
						Fun.MuteMicrophone(false);
					},
					toolTip = "Disables your microphone.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Reload Microphone",
					aliases = new string[]
					{
						"Restart Microphone"
					},
					method = new Action(Fun.ReloadMicrophone),
					isTogglable = false,
					toolTip = "Restarts / fixes your microphone.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Voice Changers",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Voice Changers";
					},
					isTogglable = false,
					toolTip = "Brings you into a category with voice changers."
				},
				new ButtonInfo
				{
					buttonText = "Microphone Feedback",
					method = delegate()
					{
						Fun.SetDebugEchoMode(true);
					},
					disableMethod = delegate()
					{
						Fun.SetDebugEchoMode(false);
					},
					toolTip = "Plays sound coming through your microphone back to your speakers.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Copy Voice Gun",
					method = new Action(Fun.CopyVoiceGun),
					disableMethod = new Action(Fun.DisableCopyVoice),
					toolTip = "Copies the voice of whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Narrate Text",
					aliases = new string[]
					{
						"Text to Speech",
						"Speech Text"
					},
					method = delegate()
					{
						Main.PromptText("What would you like to be narrated?", delegate
						{
							Main.SpeakText(Main.keyboardInput);
						}, null, "Done", "Cancel");
					},
					isTogglable = false,
					toolTip = "Narrates the text of your desire."
				},
				new ButtonInfo
				{
					buttonText = "Save Narration",
					method = delegate()
					{
						Main.PromptText("What would you like the narration to say?", delegate
						{
							Fun.SaveNarration(Main.keyboardInput);
						}, null, "Yes", "No");
					},
					isTogglable = false,
					toolTip = "Saves whatever you want to narrate to your soundboard."
				},
				new ButtonInfo
				{
					buttonText = "Mask Voice",
					enableMethod = new Action(Fun.MaskVoice),
					disableMethod = new Action(Fun.DisableMaskVoice),
					toolTip = "Masks your voice with a TTS voice."
				},
				new ButtonInfo
				{
					buttonText = "Disable Pitch Scaling",
					method = new Action(Important.DisablePitchScaling),
					disableMethod = new Action(Important.EnablePitchScaling),
					toolTip = "Disables the pitch effects on players' voices when they are a different scale."
				},
				new ButtonInfo
				{
					buttonText = "Disable Mouth Movement",
					method = new Action(Important.DisableMouthMovement),
					disableMethod = new Action(Important.EnableMouthMovement),
					toolTip = "Disables your mouth from moving."
				},
				new ButtonInfo
				{
					buttonText = "Activate All Doors <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.ActivateAllDoors),
					toolTip = "Activates all doors when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Tap All Crystals <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.TapAllClass<GorillaCaveCrystal>),
					toolTip = "Taps all crystals when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Tap All Bells <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.TapAllClass<TappableBell>),
					toolTip = "Taps all bells when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Trigger Leaf Pile Gun",
					method = new Action(Fun.TriggerLeafPileGun),
					toolTip = "Shows the effects on whatever leaf pile you desire."
				},
				new ButtonInfo
				{
					buttonText = "Get Bracelet <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Fun.GetBracelet(true);
					},
					toolTip = "Gives you a party bracelet without needing to be in a party."
				},
				new ButtonInfo
				{
					buttonText = "Spam Bracelet <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.BraceletSpam),
					toolTip = "Spams the party bracelet on and off."
				},
				new ButtonInfo
				{
					buttonText = "Remove Bracelet",
					method = new Action(Fun.RemoveBracelet),
					isTogglable = false,
					toolTip = "Disables the party bracelet. This does not kick you from the party."
				},
				new ButtonInfo
				{
					buttonText = "Rainbow Bracelet",
					method = new Action(Fun.RainbowBracelet),
					disableMethod = new Action(Fun.RemoveRainbowBracelet),
					toolTip = "Gives you a rainbow party bracelet."
				},
				new ButtonInfo
				{
					buttonText = "Quest Noises <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Fun.QuestNoises),
					toolTip = "Makes noises at the quest machine in city when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Max Quest Score",
					method = new Action(Fun.MaxQuestScore),
					toolTip = "Gives you the maximum quest score in the game (99999)."
				},
				new ButtonInfo
				{
					buttonText = "Custom Quest Score",
					method = new Action(Fun.CustomQuestScore),
					toolTip = "Gives you a custom quest score. You can change this in the settings."
				},
				new ButtonInfo
				{
					buttonText = "Matchmaking Tier Spoof",
					method = delegate()
					{
						Safety.SpoofRank(true, Safety.targetRank);
					},
					disableMethod = delegate()
					{
						Safety.SpoofRank(false, null);
					},
					toolTip = "Spoofs your rank for competitive lobbies, letting you join higher or lower lobbies."
				},
				new ButtonInfo
				{
					buttonText = "Matchmaking Platform Spoof",
					method = delegate()
					{
						Safety.SpoofPlatform(true, "Quest");
					},
					disableMethod = delegate()
					{
						Safety.SpoofPlatform(false);
					},
					toolTip = "Spoofs your platform for competitive lobbies, letting you join quest lobbies."
				},
				new ButtonInfo
				{
					buttonText = "Badge Tier Spoof",
					method = new Action(Safety.SpoofBadge),
					disableMethod = delegate()
					{
						SetRankedPatch.enabled = false;
					},
					toolTip = "Spoofs your competitive badge, showing that you have a higher rank than you really do."
				},
				new ButtonInfo
				{
					buttonText = "Ignore Friend Privacy",
					method = delegate()
					{
						PopulatePatch.enabled = true;
					},
					disableMethod = delegate()
					{
						PopulatePatch.enabled = false;
					},
					toolTip = "Allows you to join friends that have their privacy setting set to private."
				},
				new ButtonInfo
				{
					buttonText = "Arcade Teleporter Effect Spam",
					method = new Action(Fun.ArcadeTeleporterEffectSpam),
					toolTip = "Spams the effects on the virtual stump teleporters in the arcade when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Stump Teleporter Effect Spam",
					method = new Action(Fun.StumpTeleporterEffectSpam),
					toolTip = "Spams the effects on the virtual stump teleporter in forest when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Open Basement Door",
					method = delegate()
					{
						Fun.SetBasementDoorState(true);
					},
					isTogglable = false,
					toolTip = "Opens the basement door."
				},
				new ButtonInfo
				{
					buttonText = "Open Elevator Door",
					method = delegate()
					{
						Fun.SetElevatorDoorState(true);
					},
					isTogglable = false,
					toolTip = "Opens the elevator door."
				},
				new ButtonInfo
				{
					buttonText = "Close Basement Door",
					method = delegate()
					{
						Fun.SetBasementDoorState(false);
					},
					isTogglable = false,
					toolTip = "Closes the basement door."
				},
				new ButtonInfo
				{
					buttonText = "Close Elevator Door",
					method = delegate()
					{
						Fun.SetElevatorDoorState(false);
					},
					isTogglable = false,
					toolTip = "Closes the elevator door."
				},
				new ButtonInfo
				{
					buttonText = "Spam Open Basement Door",
					method = delegate()
					{
						Fun.SetBasementDoorState(true);
					},
					toolTip = "Repeatedly opens the basement door."
				},
				new ButtonInfo
				{
					buttonText = "Spam Open Elevator Door",
					method = delegate()
					{
						Fun.SetElevatorDoorState(true);
					},
					toolTip = "Repeatedly opens the elevator door."
				},
				new ButtonInfo
				{
					buttonText = "Spam Close Basement Door",
					method = delegate()
					{
						Fun.SetBasementDoorState(false);
					},
					toolTip = "Repeatedly closes the basement door."
				},
				new ButtonInfo
				{
					buttonText = "Spam Close Elevator Door",
					method = delegate()
					{
						Fun.SetElevatorDoorState(false);
					},
					toolTip = "Repeatedly closes the elevator door."
				},
				new ButtonInfo
				{
					buttonText = "Basement Door Spam",
					method = new Action(Fun.BasementDoorSpam),
					toolTip = "Repeatedly opens and closes the basement door."
				},
				new ButtonInfo
				{
					buttonText = "Elevator Door Spam",
					method = new Action(Fun.ElevatorDoorSpam),
					toolTip = "Repeatedly opens and closes the elevator door."
				},
				new ButtonInfo
				{
					buttonText = "Custom Virtual Stump Video",
					enableMethod = new Action(Fun.CustomVirtualStumpVideo),
					disableMethod = new Action(Fun.DisableCustomVirtualStumpVideo),
					toolTip = "Plays a video by the virtual stump VR headset in stump."
				},
				new ButtonInfo
				{
					buttonText = "Fake FPS",
					method = new Action(Fun.FakeFPS),
					disableMethod = delegate()
					{
						FPSPatch.enabled = false;
					},
					toolTip = "Makes your FPS appear to be completely random to other players and the competitive bot."
				},
				new ButtonInfo
				{
					buttonText = "Get Builder Watch",
					method = new Action(Fun.GiveBuilderWatch),
					isTogglable = false,
					toolTip = "Gives you the builder watch without needing to be in attic."
				},
				new ButtonInfo
				{
					buttonText = "Remove Builder Watch",
					method = new Action(Fun.RemoveBuilderWatch),
					isTogglable = false,
					toolTip = "Disables the builder watch."
				},
				new ButtonInfo
				{
					buttonText = "Joystick Rope Control <color=grey>[</color><color=green>J</color><color=grey>]</color>",
					method = new Action(Overpowered.JoystickRopeControl),
					toolTip = "Control the ropes in the direction of your joystick."
				},
				new ButtonInfo
				{
					buttonText = "Broken Ropes",
					method = new Action(Overpowered.SpazGrabbedRopes),
					toolTip = "Gives any ropes currently being held onto a seizure."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Rope Gun",
					method = new Action(Overpowered.SpazRopeGun),
					toolTip = "Gives whatever rope your hand desires a seizure."
				},
				new ButtonInfo
				{
					buttonText = "Spaz All Ropes <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Overpowered.SpazAllRopes),
					toolTip = "Gives every rope a seizure when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Fling Rope Gun",
					method = new Action(Overpowered.FlingRopeGun),
					toolTip = "Flings whatever rope your hand desires away from you."
				},
				new ButtonInfo
				{
					buttonText = "Fling All Ropes Gun",
					method = new Action(Overpowered.FlingAllRopesGun),
					toolTip = "Flings every rope in whatever direction your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Fast Gliders",
					enableMethod = delegate()
					{
						Fun.ModifyGliderSpeed(0.5f, 0.5f);
					},
					disableMethod = delegate()
					{
						Fun.ModifyGliderSpeed(0.1f, 0.2f);
					},
					toolTip = "Makes the gliders fast."
				},
				new ButtonInfo
				{
					buttonText = "Slow Gliders",
					enableMethod = delegate()
					{
						Fun.ModifyGliderSpeed(0.05f, 0.05f);
					},
					disableMethod = delegate()
					{
						Fun.ModifyGliderSpeed(0.1f, 0.2f);
					},
					toolTip = "Makes the gliders slow."
				},
				new ButtonInfo
				{
					buttonText = "Glider Blind Gun",
					method = new Action(Overpowered.GliderBlindGun),
					toolTip = "Moves all of the gliders to whoever your hand desires' faces."
				},
				new ButtonInfo
				{
					buttonText = "Glider Blind All",
					method = new Action(Overpowered.GliderBlindAll),
					toolTip = "Moves all of the gliders to everyone's faces."
				},
				new ButtonInfo
				{
					buttonText = "Fast Ropes",
					enableMethod = delegate()
					{
						RopePatch.enabled = true;
					},
					disableMethod = delegate()
					{
						RopePatch.enabled = false;
					},
					toolTip = "Makes ropes go five times faster when jumping on them."
				},
				new ButtonInfo
				{
					buttonText = "Rope Grab Reach",
					method = new Action(Fun.RopeGrabReach),
					disableMethod = delegate()
					{
						ClimbablePatch.enabled = false;
					},
					toolTip = "Allows you to grab ropes from farther away."
				},
				new ButtonInfo
				{
					buttonText = "No Respawn Gliders",
					enableMethod = delegate()
					{
						GliderPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						GliderPatch.enabled = false;
					},
					toolTip = "Doesn't respawn gliders that go too far outside the bounds of clouds."
				},
				new ButtonInfo
				{
					buttonText = "Anti Grab",
					enableMethod = delegate()
					{
						GrabPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						GrabPatch.enabled = false;
					},
					toolTip = "Prevents players from picking you up in guardian."
				},
				new ButtonInfo
				{
					buttonText = "Anti Knockback",
					enableMethod = delegate()
					{
						KnockbackPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						KnockbackPatch.enabled = false;
					},
					toolTip = "Prevents any force from knocking you back."
				},
				new ButtonInfo
				{
					buttonText = "Multiply Knockback",
					enableMethod = delegate()
					{
						MultiplyKnockback.enabled = true;
					},
					disableMethod = delegate()
					{
						MultiplyKnockback.enabled = false;
					},
					toolTip = "Multiplies your knockback by an amount set in settings."
				},
				new ButtonInfo
				{
					buttonText = "Multiply Self Knockback",
					enableMethod = delegate()
					{
						MultiplySelfKnockbackPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						MultiplySelfKnockbackPatch.enabled = false;
					},
					toolTip = "Multiplies your projectile knockback by an amount set in settings."
				},
				new ButtonInfo
				{
					buttonText = "Fast Throw",
					method = delegate()
					{
						VelocityPatches.enabled = true;
						VelocityPatches.multipleFactor = 10f;
					},
					disableMethod = delegate()
					{
						VelocityPatches.enabled = false;
					},
					toolTip = "Multiplies your throw factor by 10."
				},
				new ButtonInfo
				{
					buttonText = "Slow Throw",
					method = delegate()
					{
						VelocityPatches.enabled = true;
						VelocityPatches.multipleFactor = 0.1f;
					},
					disableMethod = delegate()
					{
						VelocityPatches.enabled = false;
					},
					toolTip = "Multiplies your throw factor by 0.1."
				},
				new ButtonInfo
				{
					buttonText = "Slingshot Self",
					enableMethod = delegate()
					{
						Fun.SlingshotSelf(true);
					},
					disableMethod = delegate()
					{
						Fun.SlingshotSelf(false);
					},
					toolTip = "Gives you a client sided slingshot."
				},
				new ButtonInfo
				{
					buttonText = "Angry Birds",
					enableMethod = delegate()
					{
						LaunchProjectilePatch.enabled = true;
					},
					method = new Action(Fun.AngryBirdsSounds),
					disableMethod = delegate()
					{
						LaunchProjectilePatch.enabled = false;
					},
					toolTip = "Flings you in whatever direction your slingshot's projectiles are heading."
				},
				new ButtonInfo
				{
					buttonText = "Large Snowballs",
					enableMethod = delegate()
					{
						EnablePatch.enabled = true;
					},
					disableMethod = delegate()
					{
						EnablePatch.enabled = false;
					},
					toolTip = "Makes snowballs by default the largest size."
				},
				new ButtonInfo
				{
					buttonText = "Fast Snowballs",
					overlapText = "Fast Projectiles",
					method = new Action(Fun.FastSnowballs),
					disableMethod = new Action(Fun.FixSnowballs),
					toolTip = "Makes projectiles go really fast when thrown."
				},
				new ButtonInfo
				{
					buttonText = "Slow Snowballs",
					overlapText = "Slow Projectiles",
					method = new Action(Fun.SlowSnowballs),
					disableMethod = new Action(Fun.FixSnowballs),
					toolTip = "Makes projectiles go really slow when thrown."
				},
				new ButtonInfo
				{
					buttonText = "Projectile Range",
					method = new Action(Fun.ProjectileRange),
					toolTip = "Increases the hitbox scale of your projectiles."
				},
				new ButtonInfo
				{
					buttonText = "Rainbow Held Projectiles",
					enableMethod = new Action(Fun.HookProjectileColors),
					method = delegate()
					{
						Fun.projHookColor = Color.HSVToRGB((float)Time.frameCount / 180f % 1f, 1f, 1f);
					},
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Changes your projectile's color to be rainbow"
				},
				new ButtonInfo
				{
					buttonText = "Flash Held Projectiles",
					enableMethod = new Action(Fun.HookProjectileColors),
					method = delegate()
					{
						Fun.projHookColor = ((Time.time % 0.2f > 0.1f) ? Color.white : Color.black);
					},
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Changes your projectile's color to be rainbow"
				},
				new ButtonInfo
				{
					buttonText = "Strobe Held Projectiles",
					enableMethod = new Action(Fun.HookProjectileColors),
					method = delegate()
					{
						Fun.projHookColor = RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue);
					},
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Changes your projectile's color to be rainbow"
				},
				new ButtonInfo
				{
					buttonText = "Custom Held Projectiles",
					enableMethod = new Action(Fun.HookProjectileColors),
					method = delegate()
					{
						Fun.projHookColor = new Color((float)Projectiles.red / 10f, (float)Projectiles.green / 10f, (float)Projectiles.blue / 10f);
					},
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Changes your projectile's color to be whatever your custom projectile color is set to in the projectile settings."
				},
				new ButtonInfo
				{
					buttonText = "Fast Hoverboard",
					method = new Action(Fun.FastHoverboard),
					disableMethod = new Action(Fun.FixHoverboard),
					toolTip = "Makes your hoverboard go really fast."
				},
				new ButtonInfo
				{
					buttonText = "Slow Hoverboard",
					method = new Action(Fun.SlowHoverboard),
					disableMethod = new Action(Fun.FixHoverboard),
					toolTip = "Makes your hoverboard go really slow."
				},
				new ButtonInfo
				{
					buttonText = "Rainbow Hoverboard",
					method = new Action(Fun.RainbowHoverboard),
					toolTip = "Changes your hoverboard's color to be rainbow."
				},
				new ButtonInfo
				{
					buttonText = "Strobe Hoverboard",
					overlapText = "Flash Hoverboard",
					method = new Action(Fun.StrobeHoverboard),
					toolTip = "Changes your hoverboard's color to flash between black and white."
				},
				new ButtonInfo
				{
					buttonText = "Random Hoverboard",
					overlapText = "Strobe Hoverboard",
					method = new Action(Fun.RandomHoverboard),
					toolTip = "Changes your hoverboard's color to flash random colors."
				},
				new ButtonInfo
				{
					buttonText = "Black Screen Gun",
					method = delegate()
					{
						Fun.HoverboardScreenGun(Color.black);
					},
					toolTip = "Uses the hoverboards to blind whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Black Screen All",
					method = delegate()
					{
						Fun.HoverboardScreenAll(Color.black);
					},
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Uses the hoverboards to blind everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "White Screen Gun",
					method = delegate()
					{
						Fun.HoverboardScreenGun(Color.white);
					},
					toolTip = "Uses the hoverboards to make whoever your hand desires' screen white."
				},
				new ButtonInfo
				{
					buttonText = "White Screen All",
					method = delegate()
					{
						Fun.HoverboardScreenAll(Color.white);
					},
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Uses the hoverboards to flash the screen of everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Flash Screen Gun",
					method = delegate()
					{
						Fun.HoverboardScreenGun((Time.time % 0.2f > 0.1f) ? Color.white : Color.black);
					},
					toolTip = "Uses the hoverboards to flash the screen of whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Flash Screen All",
					method = delegate()
					{
						Fun.HoverboardScreenAll((Time.time % 0.2f > 0.1f) ? Color.white : Color.black);
					},
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Uses the hoverboards to blind everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Strobe Screen Gun",
					method = delegate()
					{
						Fun.HoverboardScreenGun(RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue));
					},
					toolTip = "Uses the hoverboards to flash the screen of whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Strobe Screen All",
					method = delegate()
					{
						Fun.HoverboardScreenAll(RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue));
					},
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Uses the hoverboards to blind everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Rainbow Screen Gun",
					method = delegate()
					{
						Fun.HoverboardScreenGun(Color.HSVToRGB((float)Time.frameCount / 180f % 1f, 1f, 1f));
					},
					toolTip = "Uses the hoverboards to make the screen of whoever your hand desires rainbow."
				},
				new ButtonInfo
				{
					buttonText = "Rainbow Screen All",
					method = delegate()
					{
						Fun.HoverboardScreenAll(Color.HSVToRGB((float)Time.frameCount / 180f % 1f, 1f, 1f));
					},
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Uses the hoverboards to make the screen of everyone in the room rainbow."
				},
				new ButtonInfo
				{
					buttonText = "Hoverboard Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.HoverboardSpam),
					toolTip = "Spams hoverboards from your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Spam Spawn Hoverboards",
					method = new Action(Fun.SpawnHoverboard),
					toolTip = "Spam spawns hoverboards at your player position."
				},
				new ButtonInfo
				{
					buttonText = "Spawn Hoverboard",
					method = new Action(Fun.SpawnHoverboard),
					isTogglable = false,
					toolTip = "Spawns a hoverboard at your player position."
				},
				new ButtonInfo
				{
					buttonText = "Start All Races",
					method = new Action(Fun.StartAllRaces),
					isTogglable = false,
					toolTip = "Starts every race in the hoverboard map."
				},
				new ButtonInfo
				{
					buttonText = "Override Hand Link",
					method = delegate()
					{
						GroundedPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						GroundedPatch.enabled = false;
					},
					toolTip = "Prioritizes you when you or others grab onto you."
				},
				new ButtonInfo
				{
					buttonText = "Disable Hand Link",
					method = delegate()
					{
						VRRig.LocalRig.leftHandLink.BreakLink();
						VRRig.LocalRig.rightHandLink.BreakLink();
					},
					toolTip = "Disables you from grabbing onto other players and them from grabbing onto you."
				},
				new ButtonInfo
				{
					buttonText = "Anti Hand Link",
					method = delegate()
					{
						HandLinkPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						HandLinkPatch.enabled = false;
					},
					toolTip = "Disables you from moving when grabbing onto other players."
				},
				new ButtonInfo
				{
					buttonText = "Fast Throw Players",
					method = delegate()
					{
						ReleasePatch.enabled = true;
					},
					disableMethod = delegate()
					{
						ReleasePatch.enabled = false;
					},
					toolTip = "Makes players go really fast when you throw them."
				},
				new ButtonInfo
				{
					buttonText = "Noclip Building",
					method = new Action(Fun.NoclipBuilding),
					disableMethod = new Action(Fun.DisableNoclipBuilding),
					toolTip = "Disables the colliders of every block in the block map."
				},
				new ButtonInfo
				{
					buttonText = "Overlap Building",
					enableMethod = delegate()
					{
						OverlapPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						OverlapPatch.enabled = false;
					},
					toolTip = "Lets you place pieces inside of each other in the attic."
				},
				new ButtonInfo
				{
					buttonText = "Small Building",
					enableMethod = delegate()
					{
						BuildPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						BuildPatch.enabled = false;
					},
					toolTip = "Lets you build in the block map while small."
				},
				new ButtonInfo
				{
					buttonText = "Multi Grab",
					method = new Action(Fun.MultiGrab),
					toolTip = "Lets you grab multiple objects."
				},
				new ButtonInfo
				{
					buttonText = "Block Size Toggle",
					method = new Action(Fun.AtticSizeToggle),
					toolTip = "Toggles your scale when pressing <color=green>grip</color> or <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Grab All Nearby Blocks <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.GrabAllBlocksNearby),
					toolTip = "Grabs every nearby building block when holding <color=green>G</color>."
				},
				new ButtonInfo
				{
					buttonText = "Grab All Selected Blocks <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.GrabAllSelectedNearby),
					toolTip = "Grabs every nearby building block that matches your selection when holding <color=green>G</color>."
				},
				new ButtonInfo
				{
					buttonText = "Massive Block <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.MassiveBlock),
					toolTip = "Spawns you a massive block when you press <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Select Block Gun",
					method = new Action(Fun.SelectBlockGun),
					toolTip = "Selects whatever building block your hand desires to be used for the building mods."
				},
				new ButtonInfo
				{
					buttonText = "Copy Block Info Gun",
					method = new Action(Fun.CopyBlockInfoGun),
					toolTip = "Copies whatever building block your hand desires to be used for the building mods to your clipboard."
				},
				new ButtonInfo
				{
					buttonText = "Building Block Browser",
					method = new Action(Fun.BlockBrowser),
					isTogglable = false,
					toolTip = "Browse through every block that you can spawn and select it."
				},
				new ButtonInfo
				{
					buttonText = "Grab Building Blocks <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.SpamGrabBlocks),
					toolTip = "Forces the building block into your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Building Block Minigun <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.BuildingBlockMinigun),
					toolTip = "Spams building blocks out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Building Block Gun",
					method = new Action(Fun.BlocksGun),
					toolTip = "Moves the building blocks to wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Orbit Building Blocks",
					method = new Action(Fun.OrbitBlocks),
					toolTip = "Orbits the building blocks around you."
				},
				new ButtonInfo
				{
					buttonText = "Rain Building Blocks",
					method = new Action(Fun.RainBuildingBlocks),
					toolTip = "Makes the building blocks fall around you like rain."
				},
				new ButtonInfo
				{
					buttonText = "Building Block Fountain",
					method = new Action(Fun.BuildingBlockFountain),
					toolTip = "Spurts building blocks out of your head like a fountain."
				},
				new ButtonInfo
				{
					buttonText = "Building Block Aura",
					method = new Action(Fun.BuildingBlockAura),
					toolTip = "Moves the building blocks around you at random positions."
				},
				new ButtonInfo
				{
					buttonText = "Building Block Text Gun",
					enableMethod = delegate()
					{
						Main.PromptText("What text would you like to show?", delegate
						{
							Overpowered.textToRender = Main.keyboardInput.ToUpper();
						}, null, "Done", "Cancel");
					},
					method = new Action(Fun.BuildingBlockTextGun),
					toolTip = "Spawns entities in the shape of the text you desire in the ghost reactor."
				},
				new ButtonInfo
				{
					buttonText = "Place Building Block Gun",
					method = new Action(Fun.PlaceBlockGun),
					toolTip = "Places whatever building block your hand desires on the last grid space you have placed blocks on."
				},
				new ButtonInfo
				{
					buttonText = "Destroy Building Block Gun",
					method = new Action(Fun.DestroyBlockGun),
					toolTip = "Shreds whatever building block your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Destroy Building Blocks",
					overlapText = "Destroy All Building Blocks",
					method = new Action(Fun.DestroyBlocks),
					toolTip = "Shreds every building block."
				},
				new ButtonInfo
				{
					buttonText = "Save Builder Table Data",
					method = new Action(Fun.SaveBuilderTableData),
					isTogglable = false,
					toolTip = "Dumps the data of your current build to a JSON file."
				},
				new ButtonInfo
				{
					buttonText = "Load Builder Table Data",
					method = new Action(Fun.LoadBuilderTableData),
					isTogglable = false,
					toolTip = "Loads the data of the dumped JSON files in your game directory and saves it to your current slot."
				},
				new ButtonInfo
				{
					buttonText = "Disable Critters Dome",
					enableMethod = delegate()
					{
						Main.GetObject("Critters/Critters_Environment/Landscape/Critters_Landscape_Dome").SetActive(false);
					},
					disableMethod = delegate()
					{
						Main.GetObject("Critters/Critters_Environment/Landscape/Critters_Landscape_Dome").SetActive(true);
					},
					toolTip = "Disables the critters dome."
				},
				new ButtonInfo
				{
					buttonText = "Enable Forest Dome",
					enableMethod = delegate()
					{
						Main.GetObject("Environment Objects/LocalObjects_Prefab/Forest/Super Infection Zone - Forest Variant/ForestDome_Prefab").SetActive(true);
					},
					disableMethod = delegate()
					{
						Main.GetObject("Environment Objects/LocalObjects_Prefab/Forest/Super Infection Zone - Forest Variant/ForestDome_Prefab").SetActive(false);
					},
					toolTip = "Enables the dome in forest."
				},
				new ButtonInfo
				{
					buttonText = "Critter Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Overpowered.CritterSpam),
					toolTip = "Spawns critters on your hand when holding <color=green>grip</color>"
				},
				new ButtonInfo
				{
					buttonText = "Critter Minigun <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Overpowered.CritterMinigun),
					toolTip = "Shoots critters out of your hand when holding <color=green>grip</color>"
				},
				new ButtonInfo
				{
					buttonText = "Critter Gun",
					method = new Action(Overpowered.CritterGun),
					toolTip = "Spawns critters at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Critter Sticky Goo Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.ObjectSpam(CrittersActor.CrittersActorType.StickyGoo);
					},
					toolTip = "Spams sticky goo in your hand when holding <color=green>grip</color>"
				},
				new ButtonInfo
				{
					buttonText = "Critter Food Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.ObjectSpam(CrittersActor.CrittersActorType.Food);
					},
					toolTip = "Spams food in your hand when holding <color=green>grip</color>"
				},
				new ButtonInfo
				{
					buttonText = "Critter Noise Maker Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.ObjectSpam(CrittersActor.CrittersActorType.NoiseMaker);
					},
					toolTip = "Spams noise makers in your hand when holding <color=green>grip</color>"
				},
				new ButtonInfo
				{
					buttonText = "Critter Stun Bomb Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.ObjectSpam(CrittersActor.CrittersActorType.StunBomb);
					},
					toolTip = "Spams stun bombs in your hand when holding <color=green>grip</color>"
				},
				new ButtonInfo
				{
					buttonText = "Critter Sticky Trap Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.ObjectSpam(CrittersActor.CrittersActorType.StickyTrap);
					},
					toolTip = "Spams sticky traps in your hand when holding <color=green>grip</color>"
				},
				new ButtonInfo
				{
					buttonText = "Critter Sticky Goo Gun",
					method = delegate()
					{
						Overpowered.ObjectGun(CrittersActor.CrittersActorType.StickyGoo);
					},
					toolTip = "Spams sticky goo at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Critter Food Gun",
					method = delegate()
					{
						Overpowered.ObjectGun(CrittersActor.CrittersActorType.Food);
					},
					toolTip = "Spams food at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Critter Noise Maker Gun",
					method = delegate()
					{
						Overpowered.ObjectGun(CrittersActor.CrittersActorType.NoiseMaker);
					},
					toolTip = "Spams noise makers at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Critter Stun Bomb Gun",
					method = delegate()
					{
						Overpowered.ObjectGun(CrittersActor.CrittersActorType.StunBomb);
					},
					toolTip = "Spams stun bombs at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Critter Sticky Trap Gun",
					method = delegate()
					{
						Overpowered.ObjectGun(CrittersActor.CrittersActorType.StickyTrap);
					},
					toolTip = "Spams sticky traps at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Critter Shockwave Effect Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.EffectSpam(CrittersManager.CritterEvent.StunExplosion);
					},
					toolTip = "Spams the shockwave particles in your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Critter Sticky Effect Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.EffectSpam(CrittersManager.CritterEvent.StickyDeployed);
					},
					toolTip = "Spams the sticky particles in your hand when holding <color=green>grip</color>"
				},
				new ButtonInfo
				{
					buttonText = "Critter Eating Effect Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.EffectSpam(CrittersManager.CritterEvent.StickyTriggered);
					},
					toolTip = "Spams the sticky eating particles in your hand when holding <color=green>grip</color>"
				},
				new ButtonInfo
				{
					buttonText = "Critter Noise Effect Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.EffectSpam(CrittersManager.CritterEvent.NoiseMakerTriggered);
					},
					toolTip = "Spams the noise particles in your hand when holding <color=green>grip</color>"
				},
				new ButtonInfo
				{
					buttonText = "Critter Particle Effect Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.EffectSpam((CrittersManager.CritterEvent)Random.Range(0, 4));
					},
					toolTip = "Spams every particle in your hand when holding <color=green>grip</color>"
				},
				new ButtonInfo
				{
					buttonText = "Critter Shockwave Effect Gun",
					method = delegate()
					{
						Overpowered.EffectGun(CrittersManager.CritterEvent.StunExplosion);
					},
					toolTip = "Spams the shockwave particles at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Critter Sticky Effect Gun",
					method = delegate()
					{
						Overpowered.EffectGun(CrittersManager.CritterEvent.StickyDeployed);
					},
					toolTip = "Spams the sticky particles at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Critter Eating Effect Gun",
					method = delegate()
					{
						Overpowered.EffectGun(CrittersManager.CritterEvent.StickyTriggered);
					},
					toolTip = "Spams the sticky eating particles at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Critter Noise Effect Gun",
					method = delegate()
					{
						Overpowered.EffectGun(CrittersManager.CritterEvent.NoiseMakerTriggered);
					},
					toolTip = "Spams the noise particles at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Critter Particle Effect Gun",
					method = delegate()
					{
						Overpowered.EffectGun((CrittersManager.CritterEvent)Random.Range(0, 4));
					},
					toolTip = "Spams every particle at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Grab ID Card <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.GrabIDCard),
					toolTip = "Puts the ID card in your hand."
				},
				new ButtonInfo
				{
					buttonText = "Entity Reach",
					method = delegate()
					{
						EntityGrabPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						EntityGrabPatch.enabled = false;
					},
					toolTip = "Gives you the ability to grab entities from farther away in the horror map."
				},
				new ButtonInfo
				{
					buttonText = "Infinite Prop Distance",
					method = delegate()
					{
						Fun.SetPropDistanceLimit(float.MaxValue);
					},
					disableMethod = delegate()
					{
						Fun.SetPropDistanceLimit(0.35f);
					},
					toolTip = "Removes the distance limit of props in the prop hunt map."
				},
				new ButtonInfo
				{
					buttonText = "Prop Noclip",
					method = delegate()
					{
						PropPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						PropPatch.enabled = false;
					},
					toolTip = "Allows you to put props in walls in the prop hunt map."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Tool Stations",
					method = new Action(Fun.SpazToolStations),
					toolTip = "Spazzes out the tool purchase stations in the horror map."
				},
				new ButtonInfo
				{
					buttonText = "Purchase All Tool Stations",
					method = new Action(Fun.PurchaseAllToolStations),
					toolTip = "Makes every tool purchase station force purchase in the horror map."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Gate Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamObjectGrip(Overpowered.ObjectByName["GhostReactorEnergyCostGate"]);
					},
					toolTip = "Spawns gates out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Core Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamObjectGrip(Overpowered.ObjectByName["GhostReactorCollectibleCore"]);
					},
					toolTip = "Spawns collectible cores out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Slime Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamObjectGrip(Overpowered.ObjectByName["GhostReactorCollectibleSentientCore"]);
					},
					toolTip = "Spawns sentient collectible cores out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Tool Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Overpowered.ToolSpamGrip),
					toolTip = "Spawns random tools out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Flower Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamObjectGrip(Overpowered.ObjectByName["GhostReactorCollectibleFlower"]);
					},
					toolTip = "Spawns flowers out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Crate Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamObjectGrip(Overpowered.ObjectByName["GhostReactorBreakableCrate"]);
					},
					toolTip = "Spawns barrels out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Bug Enemy Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamObjectGrip(Overpowered.ObjectByName["GhostReactorEnemyPest"]);
					},
					toolTip = "Spawns the annoying bug enemies out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Large Bug Enemy Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamObjectGrip(Overpowered.ObjectByName["GhostReactorEnemyPestBig"]);
					},
					toolTip = "Spawns the large annoying bug enemies out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Ranged Enemy Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamObjectGrip(Overpowered.ObjectByName["GhostReactorEnemyRanged"]);
					},
					toolTip = "Spawns ranged enemies out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Chaser Enemy Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamObjectGrip(Overpowered.ObjectByName["GhostReactorEnemyChaser"]);
					},
					toolTip = "Spawns chasing enemies out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Armored Ranged Enemy Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamObjectGrip(Overpowered.ObjectByName["GhostReactorEnemyRangedArmored"]);
					},
					toolTip = "Spawns armored ranged enemies out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Armored Chaser Enemy Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamObjectGrip(Overpowered.ObjectByName["GhostReactorEnemyChaserArmored"]);
					},
					toolTip = "Spawns armored chasing enemies out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Entity Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Overpowered.SpamEntityGrip),
					toolTip = "Spawns a random entity out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Gate Gun",
					method = delegate()
					{
						Overpowered.SpamObjectGun(Overpowered.ObjectByName["GhostReactorEnergyCostGate"]);
					},
					toolTip = "Spawns gates at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Core Gun",
					method = delegate()
					{
						Overpowered.SpamObjectGun(Overpowered.ObjectByName["GhostReactorCollectibleCore"]);
					},
					toolTip = "Spawns collectible cores at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Slime Gun",
					method = delegate()
					{
						Overpowered.SpamObjectGun(Overpowered.ObjectByName["GhostReactorCollectibleSentientCore"]);
					},
					toolTip = "Spawns sentient collectible cores at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Tool Gun",
					method = new Action(Overpowered.ToolSpamGun),
					toolTip = "Spawns random tools at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Flower Gun",
					method = delegate()
					{
						Overpowered.SpamObjectGun(Overpowered.ObjectByName["GhostReactorCollectibleFlower"]);
					},
					toolTip = "Spawns flowers at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Crate Gun",
					method = delegate()
					{
						Overpowered.SpamObjectGun(Overpowered.ObjectByName["GhostReactorBreakableCrate"]);
					},
					toolTip = "Spawns barrels at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Bug Enemy Gun",
					method = delegate()
					{
						Overpowered.SpamObjectGun(Overpowered.ObjectByName["GhostReactorEnemyPest"]);
					},
					toolTip = "Spawns the annoying bug enemies at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Large Bug Enemy Gun",
					method = delegate()
					{
						Overpowered.SpamObjectGun(Overpowered.ObjectByName["GhostReactorEnemyPestBig"]);
					},
					toolTip = "Spawns the large annoying bug enemies at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Ranged Enemy Gun",
					method = delegate()
					{
						Overpowered.SpamObjectGun(Overpowered.ObjectByName["GhostReactorEnemyRanged"]);
					},
					toolTip = "Spawns ranged enemies at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Chaser Enemy Gun",
					method = delegate()
					{
						Overpowered.SpamObjectGun(Overpowered.ObjectByName["GhostReactorEnemyChaser"]);
					},
					toolTip = "Spawns chasing enemies at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Armored Ranged Enemy Gun",
					method = delegate()
					{
						Overpowered.SpamObjectGun(Overpowered.ObjectByName["GhostReactorEnemyRangedArmored"]);
					},
					toolTip = "Spawns armored ranged enemies at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Armored Chaser Enemy Gun",
					method = delegate()
					{
						Overpowered.SpamObjectGun(Overpowered.ObjectByName["GhostReactorEnemyChaserArmored"]);
					},
					toolTip = "Spawns armored chasing enemies at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Entity Gun",
					method = new Action(Overpowered.SpamEntityGun),
					toolTip = "Spawns a random entity at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Rain Entities",
					method = new Action(Overpowered.RainEntities),
					toolTip = "Makes random entities fall around you like rain."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Entity Aura",
					method = new Action(Overpowered.EntityAura),
					toolTip = "Creates a ball of random entities around you."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Entity Fountain",
					method = new Action(Overpowered.EntityFountain),
					toolTip = "Spurts random entities out of your head like a fountain."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Text Gun",
					enableMethod = delegate()
					{
						Main.PromptText("What text would you like to show?", delegate
						{
							Overpowered.textToRender = Main.keyboardInput.ToUpper();
						}, null, "Done", "Cancel");
					},
					method = new Action(Overpowered.GhostReactorTextGun),
					toolTip = "Spawns entities in the shape of the text you desire in the ghost reactor."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Draw Gun",
					method = new Action(Overpowered.GhostReactorDrawGun),
					toolTip = "Allows you to draw with entities in ghost reactor."
				},
				new ButtonInfo
				{
					buttonText = "Destroy Entity Gun",
					method = new Action(Overpowered.DestroyEntityGun),
					toolTip = "Destroys any entity which your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Infinite Jet Fuel",
					method = delegate()
					{
						FuelPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						FuelPatch.enabled = false;
					},
					toolTip = "Gives the jet gadgets in Super Infection infinite fuel."
				},
				new ButtonInfo
				{
					buttonText = "Infinite Platforms",
					method = delegate()
					{
						PlatformPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						PlatformPatch.enabled = false;
					},
					toolTip = "Gives the platform spawner gadgets in Super Infection infinite platforms."
				},
				new ButtonInfo
				{
					buttonText = "Infinite Resources",
					method = new Action(Overpowered.InfiniteResources),
					toolTip = "Gives you infinite resources in the Super Infection gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Complete All Quests",
					method = new Action(Overpowered.CompleteAllQuests),
					isTogglable = false,
					toolTip = "Completes every quest in the Super Infection gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Claim All Terminals",
					method = new Action(Overpowered.ClaimAllTerminals),
					isTogglable = false,
					toolTip = "Claims every terminal in the Super Infection gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Unlock All Gadgets",
					method = new Action(Overpowered.UnlockAllGadgets),
					toolTip = "Unlocks every gadget in the Super Infection gamemode."
				},
				new ButtonInfo
				{
					buttonText = "No Blaster Cooldown",
					method = delegate()
					{
						CooldownPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						CooldownPatch.enabled = false;
					},
					toolTip = "Removes the cooldown on the blaster."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Aimbot",
					enableMethod = delegate()
					{
						FirePatch.enabled = true;
					},
					method = new Action(Overpowered.DebugBlasterAimbot),
					disableMethod = delegate()
					{
						FirePatch.enabled = false;
					},
					toolTip = "Automatically aims the blaster towards players."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Laser Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Overpowered.BlasterLaserSpam),
					toolTip = "Spams lasers out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Float Gun",
					method = delegate()
					{
						Overpowered.BlasterFlingGun(Vector3.up);
					},
					toolTip = "Uses the blasters to fling whoever your hand desires vertically."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Float All",
					method = delegate()
					{
						Overpowered.BlasterFlingAll(Vector3.up);
					},
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Uses the blasters to fling everyone in the room vertically."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Control Gun",
					method = new Action(Overpowered.BlasterControlGun),
					toolTip = "Uses the blasters to control whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Fling Gun",
					method = delegate()
					{
						Overpowered.BlasterFlingGun(RandomUtilities.RandomVector3(1f));
					},
					toolTip = "Uses the blasters to fling whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Fling All",
					method = delegate()
					{
						Overpowered.BlasterFlingAll(RandomUtilities.RandomVector3(1f));
					},
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Uses the blasters to fling everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Fling Towards Gun",
					overlapText = "Blaster Bring Gun",
					aliases = new string[]
					{
						"Blaster Fling Towards Gun"
					},
					method = new Action(Overpowered.BlasterFlingTowardsGun),
					toolTip = "Uses the blasters to fling whoever your hand desires towards you."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Fling Towards All",
					overlapText = "Blaster Bring All",
					aliases = new string[]
					{
						"Blaster Fling Towards All"
					},
					method = new Action(Overpowered.BlasterFlingTowardsAll),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Uses the blasters to fling everyone in the room towards you."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Fling Away Gun",
					overlapText = "Blaster Push Gun",
					aliases = new string[]
					{
						"Blaster Fling Towards Gun"
					},
					method = new Action(Overpowered.BlasterFlingAwayGun),
					toolTip = "Uses the blasters to fling whoever your hand desires away from you."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Fling Away All",
					overlapText = "Blaster Push All",
					aliases = new string[]
					{
						"Blaster Fling Towards All"
					},
					method = new Action(Overpowered.BlasterFlingAwayAll),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Uses the blasters to fling everyone in the room away from you."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Kick Gun",
					method = new Action(Overpowered.BlasterKickGun),
					toolTip = "Kicks whoever your hand desires using the blasters."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Kick All <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Overpowered.BlasterKickAll),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Kicks everyone in the room when holding <color=green>trigger</color> using the blasters."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Crash Gun",
					method = new Action(Overpowered.BlasterCrashGun),
					toolTip = "Crashes whoever your hand desires using the blasters."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Crash All <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Overpowered.BlasterCrashAll),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Crashes everyone in the room when holding <color=green>trigger</color> using the blasters."
				},
				new ButtonInfo
				{
					buttonText = "Stilt Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamGadgetGrip(Overpowered.GadgetByName["StiltGadget FixedScaledLong"]);
					},
					toolTip = "Spawns stilts out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Turkey Stilt Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamGadgetGrip(Overpowered.GadgetByName["StiltGadget Turkey"]);
					},
					toolTip = "Spawns stilts out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Motorized Stilt Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamGadgetGrip(Overpowered.GadgetByName["StiltGadget Motorized3"]);
					},
					toolTip = "Spawns motorized stilts out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Thruster Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamGadgetGrip(Overpowered.GadgetByName["WristJetGadgetPropellor"]);
					},
					toolTip = "Spawns thrusters out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Yoyo Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamGadgetGrip(Overpowered.GadgetByName["SIGadgetDashYoyo"]);
					},
					toolTip = "Spawns yoyos out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamGadgetGrip(Overpowered.GadgetByName["MegaChargeBlasterGadget"]);
					},
					toolTip = "Spawns blasters out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Lobber Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamGadgetGrip(Overpowered.GadgetByName["BlastLobberGadget"]);
					},
					toolTip = "Spawns lobbers out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Strider Tentacle Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamGadgetGrip(Overpowered.GadgetByName["TentacleArmGadget_Strider"]);
					},
					toolTip = "Spawns tentacles out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Crawler Tentacle Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamGadgetGrip(Overpowered.GadgetByName["TentacleArmGadget_Crawler"]);
					},
					toolTip = "Spawns tentacles out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Platform Deployer Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Overpowered.SpamGadgetGrip(Overpowered.GadgetByName["PlatformDeployerGadget"]);
					},
					toolTip = "Spawns platform deployers out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Gadget Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Overpowered.GadgetSpamGrip),
					toolTip = "Spawns random gadgets out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Resource Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Overpowered.ResourceSpamGrip),
					toolTip = "Spawns random resources out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Stilt Gun",
					method = delegate()
					{
						Overpowered.SpamGadgetGun(Overpowered.GadgetByName["StiltGadget FixedScaledLong"]);
					},
					toolTip = "Spawns stilts at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Turkey Stilt Gun",
					method = delegate()
					{
						Overpowered.SpamGadgetGun(Overpowered.GadgetByName["StiltGadget Turkey"]);
					},
					toolTip = "Spawns stilts at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Motorized Stilt Gun",
					method = delegate()
					{
						Overpowered.SpamGadgetGun(Overpowered.GadgetByName["StiltGadget Motorized3"]);
					},
					toolTip = "Spawns motorized stilts at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Thruster Gun",
					method = delegate()
					{
						Overpowered.SpamGadgetGun(Overpowered.GadgetByName["WristJetGadgetPropellor"]);
					},
					toolTip = "Spawns thrusters at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Yoyo Gun",
					method = delegate()
					{
						Overpowered.SpamGadgetGun(Overpowered.GadgetByName["SIGadgetDashYoyo"]);
					},
					toolTip = "Spawns yoyos at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Blaster Gun",
					method = delegate()
					{
						Overpowered.SpamGadgetGun(Overpowered.GadgetByName["MegaChargeBlasterGadget"]);
					},
					toolTip = "Spawns blasters at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Lobber Gun",
					method = delegate()
					{
						Overpowered.SpamGadgetGun(Overpowered.GadgetByName["BlastLobberGadget"]);
					},
					toolTip = "Spawns lobbers at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Strider Tentacle Gun",
					method = delegate()
					{
						Overpowered.SpamGadgetGun(Overpowered.GadgetByName["TentacleArmGadget_Strider"]);
					},
					toolTip = "Spawns tentacles at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Crawler Tentacle Gun",
					method = delegate()
					{
						Overpowered.SpamGadgetGun(Overpowered.GadgetByName["TentacleArmGadget_Crawler"]);
					},
					toolTip = "Spawns tentacles at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Platform Deployer Gun",
					method = delegate()
					{
						Overpowered.SpamGadgetGun(Overpowered.GadgetByName["PlatformDeployerGadget"]);
					},
					toolTip = "Spawns platform deployers at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Gadget Gun",
					method = new Action(Overpowered.GadgetSpamGun),
					toolTip = "Spawns random gadgets at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Resource Gun",
					method = new Action(Overpowered.ResourceSpamGun),
					toolTip = "Spawns random resources at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Rain Gadgets",
					method = new Action(Overpowered.RainGadgets),
					toolTip = "Makes random gadgets fall around you like rain."
				},
				new ButtonInfo
				{
					buttonText = "Gadget Aura",
					method = new Action(Overpowered.GadgetAura),
					toolTip = "Creates a ball of random gadgets around you."
				},
				new ButtonInfo
				{
					buttonText = "Gadget Fountain",
					method = new Action(Overpowered.GadgetFountain),
					toolTip = "Spurts random gadgets out of your head like a fountain."
				},
				new ButtonInfo
				{
					buttonText = "Super Infection Text Gun",
					enableMethod = delegate()
					{
						Main.PromptText("What text would you like to show?", delegate
						{
							Overpowered.textToRender = Main.keyboardInput.ToUpper();
						}, null, "Done", "Cancel");
					},
					method = new Action(Overpowered.SuperInfectionTextGun),
					toolTip = "Spawns entities in the shape of the text you desire in the Super Infection gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Super Infection Draw Gun",
					method = new Action(Overpowered.SuperInfectionDrawGun),
					toolTip = "Allows you to draw with entities in Super Infection."
				},
				new ButtonInfo
				{
					buttonText = "Destroy Gadget Gun",
					method = new Action(Overpowered.DestroyGadgetGun),
					toolTip = "Destroys any gadget which your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Fire Sound Spam <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					enableMethod = delegate()
					{
						Fun.CheckOwnedCosmetic("LBALH.");
					},
					method = new Action(Fun.FireSoundSpam),
					toolTip = "Spams fire sounds when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Bubble Gun",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(33);
					},
					method = delegate()
					{
						Fun.BubblerGun(33, Quaternion.identity, 0.1f);
					},
					toolTip = "Uses the bubbler to spawn bubbles at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Fire Gun",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(175);
					},
					method = delegate()
					{
						Fun.BubblerGun(175, Quaternion.Euler(180f, 0f, 0f), 0.5f);
					},
					toolTip = "Uses the bubbler to spawn bubbles at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "White Color Gun",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(629);
					},
					method = new Action(Fun.WhiteColorGun),
					toolTip = "Sprays whoever your hand desires with the sunblock spray cosmetic."
				},
				new ButtonInfo
				{
					buttonText = "White Color All",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(629);
					},
					method = delegate()
					{
						Fun.WhiteColorTarget(RigUtilities.GetTargetPlayer(1f));
					},
					disableMethod = delegate()
					{
						VRRig.LocalRig.enabled = false;
					},
					toolTip = "Sprays everyone in the room with the sunblock spray cosmetic."
				},
				new ButtonInfo
				{
					buttonText = "Black Color Gun",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(600);
					},
					method = new Action(Fun.BlackColorGun),
					toolTip = "Uses the smoke bomb to make whoever your hand desires black."
				},
				new ButtonInfo
				{
					buttonText = "Black Color All",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(600);
					},
					method = delegate()
					{
						Fun.BlackColorTarget(RigUtilities.GetTargetPlayer(1f));
					},
					disableMethod = delegate()
					{
						VRRig.LocalRig.enabled = false;
					},
					toolTip = "Uses the smoke bomb to make everyone in the room black."
				},
				new ButtonInfo
				{
					buttonText = "Chicken Gun",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(651);
					},
					method = new Action(Fun.ChickenGun),
					toolTip = "Uses the smoke bomb to make whoever your hand desires black."
				},
				new ButtonInfo
				{
					buttonText = "Chicken All",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(651);
					},
					method = delegate()
					{
						Fun.ChickenTarget(RigUtilities.GetTargetPlayer(1f));
					},
					disableMethod = delegate()
					{
						VRRig.LocalRig.enabled = false;
					},
					toolTip = "Uses the smoke bomb to make everyone in the room black."
				},
				new ButtonInfo
				{
					buttonText = "Whoopee Cushion Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(626);
					},
					method = delegate()
					{
						Fun.ThrowableProjectileSpam(626);
					},
					toolTip = "Spawns whoopee cushions on your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Whoopee Cushion Minigun <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(626);
					},
					method = delegate()
					{
						Fun.ThrowableProjectileMinigun(626);
					},
					toolTip = "Shoots whoopee cushions out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Whoopee Cushion Gun",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(626);
					},
					method = delegate()
					{
						Fun.ThrowableProjectileGun(626);
					},
					toolTip = "Spawns whoopee cushions at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Smoke Bomb Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(600);
					},
					method = delegate()
					{
						Fun.ThrowableProjectileSpam(600);
					},
					toolTip = "Spawns smoke bombs on your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Smoke Bomb Minigun <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(600);
					},
					method = delegate()
					{
						Fun.ThrowableProjectileMinigun(600);
					},
					toolTip = "Shoots smoke bombs out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Smoke Bomb Gun",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(600);
					},
					method = delegate()
					{
						Fun.ThrowableProjectileGun(600);
					},
					toolTip = "Spawns smoke bombs at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Firecracker Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(587);
					},
					method = delegate()
					{
						Fun.ThrowableProjectileSpam(587);
					},
					toolTip = "Spawns firecrackers on your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Firecracker Minigun <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(587);
					},
					method = delegate()
					{
						Fun.ThrowableProjectileMinigun(587);
					},
					toolTip = "Shoots firecrackers out of your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Firecracker Gun",
					enableMethod = delegate()
					{
						Fun.CheckOwnedThrowable(587);
					},
					method = delegate()
					{
						Fun.ThrowableProjectileGun(587);
					},
					toolTip = "Spawns firecrackers at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Spaz All Moles",
					method = new Action(Fun.SpazMoleMachines),
					toolTip = "Gives the moles a seizure."
				},
				new ButtonInfo
				{
					buttonText = "Auto Start Moles",
					method = new Action(Fun.AutoStartMoles),
					toolTip = "Automatically starts the mole games."
				},
				new ButtonInfo
				{
					buttonText = "Auto Hit Moles",
					method = delegate()
					{
						Fun.AutoHitMoleType(false);
					},
					toolTip = "Hits all of the moles automatically."
				},
				new ButtonInfo
				{
					buttonText = "Auto Hit Hazards",
					method = delegate()
					{
						Fun.AutoHitMoleType(true);
					},
					toolTip = "Hits all of the hazards automatically."
				},
				new ButtonInfo
				{
					buttonText = "No Respawn Bug",
					enableMethod = delegate()
					{
						Fun.SetRespawnDistance("Floating Bug Holdable", float.MaxValue);
					},
					disableMethod = delegate()
					{
						Fun.SetRespawnDistance("Floating Bug Holdable", 50f);
					},
					toolTip = "Doesn't respawn the bug if it goes too far outside the bounds of forest."
				},
				new ButtonInfo
				{
					buttonText = "No Respawn Bat",
					enableMethod = delegate()
					{
						Fun.SetRespawnDistance("Cave Bat Holdable", float.MaxValue);
					},
					disableMethod = delegate()
					{
						Fun.SetRespawnDistance("Cave Bat Holdable", 50f);
					},
					toolTip = "Doesn't respawn the bat if it goes too far outside the bounds of caves."
				},
				new ButtonInfo
				{
					buttonText = "No Respawn Firefly",
					enableMethod = delegate()
					{
						Fun.SetRespawnDistance("Firefly", float.MaxValue);
					},
					disableMethod = delegate()
					{
						Fun.SetRespawnDistance("Firefly", 50f);
					},
					toolTip = "Doesn't respawn the firefly if it goes too far outside the bounds of forest."
				},
				new ButtonInfo
				{
					buttonText = "Permanent Bug",
					method = delegate()
					{
						Fun.PermanentOwnership("Floating Bug Holdable");
					},
					disableMethod = delegate()
					{
						OwnershipPatch.blacklistedGuards.Clear();
					},
					toolTip = "Disables other players from grabbing the bug."
				},
				new ButtonInfo
				{
					buttonText = "Permanent Bat",
					method = delegate()
					{
						Fun.PermanentOwnership("Cave Bat Holdable");
					},
					disableMethod = delegate()
					{
						OwnershipPatch.blacklistedGuards.Clear();
					},
					toolTip = "Disables other players from grabbing the bat."
				},
				new ButtonInfo
				{
					buttonText = "Permanent Firefly",
					method = delegate()
					{
						Fun.PermanentOwnership("Firefly");
					},
					disableMethod = delegate()
					{
						OwnershipPatch.blacklistedGuards.Clear();
					},
					toolTip = "Disables other players from grabbing the firefly."
				},
				new ButtonInfo
				{
					buttonText = "Bug Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.BugSpam),
					disableMethod = new Action(Fun.DisableBugSpam),
					toolTip = "Shoots the bug and firefly out of your hand repeatedly."
				},
				new ButtonInfo
				{
					buttonText = "Camera Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.CameraSpam),
					disableMethod = new Action(Fun.DisableCameraSpam),
					toolTip = "Shoots the camera out of your hand repeatedly."
				},
				new ButtonInfo
				{
					buttonText = "Everything Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.EverythingSpam),
					disableMethod = new Action(Fun.DisableEverythingSpam),
					toolTip = "Shoots everything out of your hand repeatedly."
				},
				new ButtonInfo
				{
					buttonText = "Bug Phallus",
					method = new Action(Fun.BugPhallus),
					toolTip = "Gives you a phallus in the form of the bugs."
				},
				new ButtonInfo
				{
					buttonText = "Bug Phallus Gun",
					method = new Action(Fun.BugPhallusGun),
					toolTip = "Gives whoever your hand desires a phallus in the form of the bugs."
				},
				new ButtonInfo
				{
					buttonText = "Bug Vibrate Gun",
					method = new Action(Fun.BugVibrateGun),
					toolTip = "Vibrates the controllers of whoever your hand desires using the bugs."
				},
				new ButtonInfo
				{
					buttonText = "Bug Vibrate All",
					enableMethod = new Action(Fun.EnableBugVibrateAll),
					method = new Action(Fun.BugVibrateAll),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Vibrates the controllers of everyone in the room using the bugs."
				},
				new ButtonInfo
				{
					buttonText = "Holster Bug",
					method = delegate()
					{
						Fun.HolsterObject("Floating Bug Holdable", TransferrableObject.PositionState.OnLeftArm);
					},
					toolTip = "Holsters the bug on your left arm."
				},
				new ButtonInfo
				{
					buttonText = "Holster Bat",
					method = delegate()
					{
						Fun.HolsterObject("Cave Bat Holdable", TransferrableObject.PositionState.OnChest);
					},
					toolTip = "Holsters the bat on your chest."
				},
				new ButtonInfo
				{
					buttonText = "Holster Firefly",
					method = delegate()
					{
						Fun.HolsterObject("Firefly", TransferrableObject.PositionState.OnRightArm);
					},
					toolTip = "Holsters the firefly on your right arm."
				},
				new ButtonInfo
				{
					buttonText = "Freeze Bug",
					method = delegate()
					{
						Fun.FreezeObject("Floating Bug Holdable");
					},
					toolTip = "Freezes the bug in place."
				},
				new ButtonInfo
				{
					buttonText = "Freeze Bat",
					method = delegate()
					{
						Fun.FreezeObject("Cave Bat Holdable");
					},
					toolTip = "Freezes the bat in place."
				},
				new ButtonInfo
				{
					buttonText = "Freeze Firefly",
					method = delegate()
					{
						Fun.FreezeObject("Firefly");
					},
					toolTip = "Freezes the firefly in place."
				},
				new ButtonInfo
				{
					buttonText = "Fast Bug",
					method = delegate()
					{
						Fun.SetObjectSpeed("Floating Bug Holdable", 5f);
					},
					disableMethod = delegate()
					{
						Fun.SetObjectSpeed("Floating Bug Holdable", 1f);
					},
					toolTip = "Speeds up the bug."
				},
				new ButtonInfo
				{
					buttonText = "Fast Bat",
					method = delegate()
					{
						Fun.SetObjectSpeed("Cave Bat Holdable", 5f);
					},
					disableMethod = delegate()
					{
						Fun.SetObjectSpeed("Cave Bat Holdable", 1f);
					},
					toolTip = "Speeds up the bat."
				},
				new ButtonInfo
				{
					buttonText = "Fast Firefly",
					method = delegate()
					{
						Fun.SetObjectSpeed("Firefly", 5f);
					},
					disableMethod = delegate()
					{
						Fun.SetObjectSpeed("Firefly", 1f);
					},
					toolTip = "Speeds up the firefly."
				},
				new ButtonInfo
				{
					buttonText = "Slow Bug",
					method = delegate()
					{
						Fun.SetObjectSpeed("Floating Bug Holdable", 0.1f);
					},
					disableMethod = delegate()
					{
						Fun.SetObjectSpeed("Floating Bug Holdable", 1f);
					},
					toolTip = "Slows down the bug."
				},
				new ButtonInfo
				{
					buttonText = "Slow Bat",
					method = delegate()
					{
						Fun.SetObjectSpeed("Cave Bat Holdable", 0.1f);
					},
					disableMethod = delegate()
					{
						Fun.SetObjectSpeed("Cave Bat Holdable", 1f);
					},
					toolTip = "Slows down the bat."
				},
				new ButtonInfo
				{
					buttonText = "Slow Firefly",
					method = delegate()
					{
						Fun.SetObjectSpeed("Firefly", 0.1f);
					},
					disableMethod = delegate()
					{
						Fun.SetObjectSpeed("Firefly", 1f);
					},
					toolTip = "Slows down the firefly."
				},
				new ButtonInfo
				{
					buttonText = "Physical Bug",
					method = delegate()
					{
						Fun.PhysicalObject("Floating Bug Holdable");
					},
					toolTip = "Gives the bug physics, letting you grab onto it and throw it."
				},
				new ButtonInfo
				{
					buttonText = "Physical Bat",
					method = delegate()
					{
						Fun.PhysicalObject("Cave Bat Holdable");
					},
					toolTip = "Gives the bat physics, letting you grab onto it and throw it."
				},
				new ButtonInfo
				{
					buttonText = "Physical Firefly",
					method = delegate()
					{
						Fun.PhysicalObject("Firefly");
					},
					toolTip = "Gives the firefly physics, letting you grab onto it and throw it."
				},
				new ButtonInfo
				{
					buttonText = "Physical Camera",
					method = new Action(Fun.PhysicalCamera),
					toolTip = "Gives the camera physics, letting you grab onto it and throw it."
				},
				new ButtonInfo
				{
					buttonText = "Grab Bug <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Fun.ObjectToHand("Floating Bug Holdable");
					},
					toolTip = "Forces the bug into your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Grab Bat <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Fun.ObjectToHand("Cave Bat Holdable");
					},
					toolTip = "Forces the bat into your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Grab Firefly <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Fun.ObjectToHand("Firefly");
					},
					toolTip = "Forces the firefly into your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Grab Camera <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.GrabCamera),
					toolTip = "Forces the camera into your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Grab Tablet <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.GrabTablet),
					toolTip = "Forces the tablet into your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Grab Balloons <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.GrabBalloons),
					toolTip = "Forces every single balloon cosmetic into your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Grab Gliders <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.GrabGliders),
					toolTip = "Forces the bug into your hand when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Bug Gun",
					method = delegate()
					{
						Fun.ObjectToPointGun("Floating Bug Holdable");
					},
					toolTip = "Moves the bug to wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Bat Gun",
					method = delegate()
					{
						Fun.ObjectToPointGun("Cave Bat Holdable");
					},
					toolTip = "Moves the bat to wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Firefly Gun",
					method = delegate()
					{
						Fun.ObjectToPointGun("Firefly");
					},
					toolTip = "Moves the firefly to wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Camera Gun",
					method = new Action(Fun.CameraGun),
					toolTip = "Moves the camera to wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Tablet Gun",
					method = new Action(Fun.TabletGun),
					toolTip = "Moves the tablet to wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Balloon Gun",
					method = new Action(Fun.BalloonGun),
					toolTip = "Moves every single balloon cosmetic to wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Glider Gun",
					method = new Action(Fun.GliderGun),
					toolTip = "Moves the gliders to wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Hoverboard Gun",
					method = new Action(Fun.HoverboardGun),
					toolTip = "Spawns hoverboards at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Bug",
					method = delegate()
					{
						Fun.SpazObject("Floating Bug Holdable");
					},
					toolTip = "Gives the bug a seizure."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Bat",
					method = delegate()
					{
						Fun.SpazObject("Cave Bat Holdable");
					},
					toolTip = "Gives the bat a seizure."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Firefly",
					method = delegate()
					{
						Fun.SpazObject("Firefly");
					},
					toolTip = "Gives the firefly a seizure."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Camera",
					method = new Action(Fun.SpazCamera),
					toolTip = "Gives the camera a seizure."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Tablet",
					method = new Action(Fun.SpazTablet),
					toolTip = "Gives the tablet a seizure."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Balloons",
					method = new Action(Fun.SpazBalloons),
					toolTip = "Gives the balloons a seizure."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Gliders",
					method = new Action(Fun.SpazGliders),
					toolTip = "Gives the gliders a seizure."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Hoverboard",
					method = new Action(Fun.SpazHoverboard),
					toolTip = "Gives your hoverboard a seizure while holding it."
				},
				new ButtonInfo
				{
					buttonText = "Orbit Bug",
					method = delegate()
					{
						Fun.OrbitObject("Floating Bug Holdable", 0f);
					},
					toolTip = "Orbits the bug around you."
				},
				new ButtonInfo
				{
					buttonText = "Orbit Bat",
					method = delegate()
					{
						Fun.OrbitObject("Cave Bat Holdable", 240f);
					},
					toolTip = "Orbits the bat around you."
				},
				new ButtonInfo
				{
					buttonText = "Orbit Firefly",
					method = delegate()
					{
						Fun.OrbitObject("Firefly", 120f);
					},
					toolTip = "Orbits the firefly around you."
				},
				new ButtonInfo
				{
					buttonText = "Orbit Camera",
					method = new Action(Fun.OrbitCamera),
					toolTip = "Orbits the camera around you."
				},
				new ButtonInfo
				{
					buttonText = "Orbit Tablet",
					method = new Action(Fun.OrbitTablet),
					toolTip = "Orbits the tablet around you."
				},
				new ButtonInfo
				{
					buttonText = "Orbit Balloons",
					method = new Action(Fun.OrbitBalloons),
					toolTip = "Orbits the balloons around you."
				},
				new ButtonInfo
				{
					buttonText = "Orbit Gliders",
					method = new Action(Fun.OrbitGliders),
					toolTip = "Orbits the gliders around you."
				},
				new ButtonInfo
				{
					buttonText = "Orbit Hoverboards",
					method = new Action(Fun.OrbitHoverboards),
					toolTip = "Orbits the hoverboards around you."
				},
				new ButtonInfo
				{
					buttonText = "Bug Aura",
					method = delegate()
					{
						Fun.ObjectAura("Floating Bug Holdable");
					},
					toolTip = "Teleports the bug around you in random positions."
				},
				new ButtonInfo
				{
					buttonText = "Bat Aura",
					method = delegate()
					{
						Fun.ObjectAura("Cave Bat Holdable");
					},
					toolTip = "Teleports the bat around you in random positions."
				},
				new ButtonInfo
				{
					buttonText = "Firefly Aura",
					method = delegate()
					{
						Fun.ObjectAura("Firefly");
					},
					toolTip = "Teleports the firefly around you in random positions."
				},
				new ButtonInfo
				{
					buttonText = "Camera Aura",
					method = new Action(Fun.CameraAura),
					toolTip = "Teleports the camera around you in random positions."
				},
				new ButtonInfo
				{
					buttonText = "Tablet Aura",
					method = new Action(Fun.TabletAura),
					toolTip = "Teleports the tablet around you in random positions."
				},
				new ButtonInfo
				{
					buttonText = "Balloon Aura",
					method = new Action(Fun.BalloonAura),
					toolTip = "Teleports the balloons around you in random positions."
				},
				new ButtonInfo
				{
					buttonText = "Glider Aura",
					method = new Action(Fun.GliderAura),
					toolTip = "Teleports the camera around you in random positions."
				},
				new ButtonInfo
				{
					buttonText = "Hoverboard Aura",
					method = new Action(Fun.HoverboardAura),
					toolTip = "Teleports the hoverboards around you in random positions."
				},
				new ButtonInfo
				{
					buttonText = "Ride Bug",
					method = delegate()
					{
						Fun.RideObject("Floating Bug Holdable");
					},
					toolTip = "Repeatedly teleports you on top of the bug."
				},
				new ButtonInfo
				{
					buttonText = "Ride Bat",
					method = delegate()
					{
						Fun.RideObject("Cave Bat Holdable");
					},
					toolTip = "Repeatedly teleports you on top of the bat."
				},
				new ButtonInfo
				{
					buttonText = "Ride Firefly",
					method = delegate()
					{
						Fun.RideObject("Firefly");
					},
					toolTip = "Repeatedly teleports you on top of the firefly."
				},
				new ButtonInfo
				{
					buttonText = "Become Bug",
					method = delegate()
					{
						Fun.BecomeObject("Floating Bug Holdable");
					},
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Turns you into the bug."
				},
				new ButtonInfo
				{
					buttonText = "Become Bat",
					method = delegate()
					{
						Fun.BecomeObject("Cave Bat Holdable");
					},
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Turns you into the bat."
				},
				new ButtonInfo
				{
					buttonText = "Become Firefly",
					method = delegate()
					{
						Fun.BecomeObject("Firefly");
					},
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Turns you into the firefly."
				},
				new ButtonInfo
				{
					buttonText = "Become Camera",
					method = new Action(Fun.BecomeCamera),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Turns you into the camera."
				},
				new ButtonInfo
				{
					buttonText = "Become Tablet",
					method = new Action(Fun.BecomeTablet),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Turns you into the tablet."
				},
				new ButtonInfo
				{
					buttonText = "Become Balloon",
					method = new Action(Fun.BecomeBalloon),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Turns you into a balloon when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Become Hoverboard",
					method = new Action(Fun.BecomeHoverboard),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Turns you into a hoverboard when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Destroy Bug",
					method = delegate()
					{
						Fun.DestroyObject("Floating Bug Holdable");
					},
					toolTip = "Sends the bug to hell."
				},
				new ButtonInfo
				{
					buttonText = "Destroy Firefly",
					method = delegate()
					{
						Fun.DestroyObject("Firefly");
					},
					toolTip = "Sends the bug to hell."
				},
				new ButtonInfo
				{
					buttonText = "Destroy Bat",
					method = delegate()
					{
						Fun.DestroyObject("Cave Bat Holdable");
					},
					toolTip = "Sends the bat to hell."
				},
				new ButtonInfo
				{
					buttonText = "Destroy Camera",
					method = new Action(Fun.DestroyCamera),
					toolTip = "Sends the camera to hell."
				},
				new ButtonInfo
				{
					buttonText = "Destroy Tablet",
					method = new Action(Fun.DestroyTablet),
					toolTip = "Sends the tablet to hell."
				},
				new ButtonInfo
				{
					buttonText = "Destroy Balloons",
					method = new Action(Fun.DestroyBalloons),
					isTogglable = false,
					toolTip = "Sends every single balloon cosmetic to hell."
				},
				new ButtonInfo
				{
					buttonText = "Destroy Gliders",
					method = new Action(Fun.DestroyGliders),
					isTogglable = false,
					toolTip = "Sends every single glider to hell."
				},
				new ButtonInfo
				{
					buttonText = "Respawn Gliders",
					method = new Action(Fun.RespawnGliders),
					isTogglable = false,
					toolTip = "Respawns all the gliders."
				},
				new ButtonInfo
				{
					buttonText = "Pop All Balloons",
					method = new Action(Fun.PopAllBalloons),
					isTogglable = false,
					toolTip = "Pops every single balloon cosmetic."
				},
				new ButtonInfo
				{
					buttonText = "Golden Name Tag",
					method = delegate()
					{
						Fun.GoldenNameTag(true);
					},
					disableMethod = delegate()
					{
						Fun.GoldenNameTag(false);
					},
					toolTip = "Changes your name tag to a golden color. This mod only works if you are subscribed to the fan club."
				},
				new ButtonInfo
				{
					buttonText = "Flash Name Tag",
					method = new Action(Fun.FlashNameTag),
					toolTip = "Flashes your name tag to between golden and white. This mod only works if you are subscribed to the fan club."
				},
				new ButtonInfo
				{
					buttonText = "Set Name to \"STATUE\"",
					method = delegate()
					{
						Main.ChangeName("STATUE", false);
					},
					isTogglable = false,
					toolTip = "Sets your name to \"STATUE\"."
				},
				new ButtonInfo
				{
					buttonText = "Set Name to \"HIDE\"",
					method = delegate()
					{
						Main.ChangeName("HIDE", false);
					},
					isTogglable = false,
					toolTip = "Sets your name to \"HIDE\"."
				},
				new ButtonInfo
				{
					buttonText = "Set Name to \"RUN\"",
					method = delegate()
					{
						Main.ChangeName("RUN", false);
					},
					isTogglable = false,
					toolTip = "Sets your name to \"RUN\"."
				},
				new ButtonInfo
				{
					buttonText = "Set Name to \"BEHINDYOU\"",
					method = delegate()
					{
						Main.ChangeName("BEHINDYOU", false);
					},
					isTogglable = false,
					toolTip = "Sets your name to \"BEHINDYOU\"."
				},
				new ButtonInfo
				{
					buttonText = "Set Name to \"iiOnTop\"",
					method = delegate()
					{
						Main.ChangeName("iiOnTop", false);
					},
					isTogglable = false,
					toolTip = "Sets your name to \"iiOnTop\"."
				},
				new ButtonInfo
				{
					buttonText = "PBBV Name Cycle",
					method = delegate()
					{
						Fun.NameCycle(new string[]
						{
							"PBBV",
							"IS",
							"HERE"
						});
					},
					toolTip = "Sets your name on a loop to \"PBBV\", \"IS\", and \"HERE\"."
				},
				new ButtonInfo
				{
					buttonText = "J3VU Name Cycle",
					method = delegate()
					{
						Fun.NameCycle(new string[]
						{
							"J3VU",
							"HAS",
							"BECOME",
							"HOSTILE"
						});
					},
					toolTip = "Sets your name on a loop to \"J3VU\", \"HAS\", \"BECOME\", and \"HOSTILE\""
				},
				new ButtonInfo
				{
					buttonText = "H1D3 Name Cycle",
					method = delegate()
					{
						Fun.NameCycle(new string[]
						{
							"H1D3",
							"HE",
							"HAS",
							"AWOKEN"
						});
					},
					toolTip = "Sets your name on a loop to \"H1D3\", \"HE\", \"HAS\", and \"AWOKEN\""
				},
				new ButtonInfo
				{
					buttonText = "No Escape Name Cycle",
					method = delegate()
					{
						Fun.NameCycle(new string[]
						{
							"THERE",
							"IS",
							"NO",
							"ESCAPE"
						});
					},
					toolTip = "Sets your name on a loop to \"THERE\", \"IS\", \"NO\", and \"ESCAPE\""
				},
				new ButtonInfo
				{
					buttonText = "Run Rabbit Name Cycle",
					method = delegate()
					{
						Fun.NameCycle(new string[]
						{
							"RUN",
							"RABBIT"
						});
					},
					toolTip = "Sets your name on a loop to \"RUN\" and \"RABBIT\"."
				},
				new ButtonInfo
				{
					buttonText = "Random Name Cycle",
					method = new Action(Fun.RandomNameCycle),
					toolTip = "Sets your name on a loop to a bunch of random characters."
				},
				new ButtonInfo
				{
					buttonText = "Custom Name Cycle",
					enableMethod = new Action(Fun.EnableCustomNameCycle),
					method = delegate()
					{
						Fun.NameCycle(Fun.names);
					},
					toolTip = "Sets your name on a loop to whatever's in the file."
				},
				new ButtonInfo
				{
					buttonText = "Animated Name",
					method = new Action(Fun.AnimatedName),
					disableMethod = delegate()
					{
						Main.ChangeName(Fun.name, false);
						Fun.name = null;
					},
					toolTip = "Animates your current username."
				},
				new ButtonInfo
				{
					buttonText = "Flash Color",
					method = new Action(Fun.FlashColor),
					toolTip = "Makes your character flash."
				},
				new ButtonInfo
				{
					buttonText = "Strobe Color",
					method = new Action(Fun.StrobeColor),
					toolTip = "Makes your character random colors."
				},
				new ButtonInfo
				{
					buttonText = "Rainbow Color",
					method = new Action(Fun.RainbowColor),
					toolTip = "Makes your character rainbow."
				},
				new ButtonInfo
				{
					buttonText = "Hard Rainbow Color",
					method = new Action(Fun.HardRainbowColor),
					toolTip = "Makes your character flash from red, green, blue, and magenta."
				},
				new ButtonInfo
				{
					buttonText = "Become \"NOESCAPE\"",
					method = delegate()
					{
						Fun.BecomePlayer("NOESCAPE", Color.black);
					},
					isTogglable = false,
					toolTip = "Sets your name to \"NOESCAPE\" and color to black."
				},
				new ButtonInfo
				{
					buttonText = "Become \"H1D3\"",
					method = delegate()
					{
						Fun.BecomePlayer("H1D3", Color.black);
					},
					isTogglable = false,
					toolTip = "Sets your name to \"H1D3\" and color to black."
				},
				new ButtonInfo
				{
					buttonText = "Become \"PBBV\"",
					method = delegate()
					{
						Fun.BecomePlayer("PBBV", new Color32(230, 127, 102, byte.MaxValue));
					},
					isTogglable = false,
					toolTip = "Sets your name to \"PBBV\" and color to salmon."
				},
				new ButtonInfo
				{
					buttonText = "Become \"J3VU\"",
					method = delegate()
					{
						Fun.BecomePlayer("J3VU", Color.green);
					},
					isTogglable = false,
					toolTip = "Sets your name to \"J3VU\" and color to green."
				},
				new ButtonInfo
				{
					buttonText = "Become \"ECHO\"",
					method = delegate()
					{
						Fun.BecomePlayer("ECHO", new Color32(0, 150, byte.MaxValue, byte.MaxValue));
					},
					isTogglable = false,
					toolTip = "Sets your name to \"ECHO\" and color to sky blue."
				},
				new ButtonInfo
				{
					buttonText = "Become \"DAISY09\"",
					method = delegate()
					{
						Fun.BecomePlayer("DAISY09", new Color32(byte.MaxValue, 81, 231, byte.MaxValue));
					},
					isTogglable = false,
					toolTip = "Sets your name to \"DAISY09\" and color to a light pink."
				},
				new ButtonInfo
				{
					buttonText = "Become \"STATUE\"",
					method = delegate()
					{
						Fun.BecomePlayer("STATUE", Color.black);
					},
					isTogglable = false,
					toolTip = "Sets your name to \"STATUE\" and color to black."
				},
				new ButtonInfo
				{
					buttonText = "Become Child",
					method = new Action(Fun.BecomeMinigamesKid),
					isTogglable = false,
					toolTip = "Sets your name and color to something a child would pick."
				},
				new ButtonInfo
				{
					buttonText = "Become Hidden on Leaderboard",
					method = delegate()
					{
						Fun.BecomePlayer("I", new Color32(0, 53, 2, byte.MaxValue));
					},
					isTogglable = false,
					toolTip = "Sets your name to \"I\" and your color to a dark green, matching the leaderboard."
				},
				new ButtonInfo
				{
					buttonText = "Copy Identity Gun",
					method = new Action(Fun.CopyIdentityGun),
					toolTip = "Steals the identity of whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Copy Cosmetics Gun",
					method = new Action(Fun.CopyCosmeticsGun),
					toolTip = "Steals the cosmetics of whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Change Accessories",
					overlapText = "Change Cosmetics",
					method = new Action(Fun.ChangeAccessories),
					toolTip = "Use your grips to change what hat you're wearing."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Accessories",
					overlapText = "Spaz Cosmetics <color=grey>[</color><color=green>All</color><color=grey>]</color>",
					method = new Action(Fun.SpazAccessories),
					toolTip = "Spazzes your hats out for everyone when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Cosmetics <color=grey>[</color><color=green>Others</color><color=grey>]</color>",
					method = new Action(Fun.SpazAccessoriesOthers),
					toolTip = "Spazzes your hats out for everyone except you when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Balloon Cosmetics <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Fun.SpazAccessoriesBalloon),
					toolTip = "Spazzes your balloons out for everyone when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Cosmetic Spoof",
					enableMethod = new Action(Fun.TryOnAnywhere),
					disableMethod = new Action(Fun.TryOffAnywhere),
					toolTip = "Lets you try on cosmetics from anywhere. Enable this mod after wearing the cosmetics."
				},
				new ButtonInfo
				{
					buttonText = "Cosmetic Browser",
					method = new Action(Fun.CosmeticBrowser),
					isTogglable = false,
					toolTip = "Browse through every cosmetic that you can try on and add it to your cart."
				},
				new ButtonInfo
				{
					buttonText = "Auto Spoof Cosmetics",
					enableMethod = new Action(Fun.AutoLoadCosmetics),
					disableMethod = new Action(Fun.NoAutoLoadCosmetics),
					toolTip = "Automatically spoofs your cosmetics, making you appear with anything you're able to try-on."
				},
				new ButtonInfo
				{
					buttonText = "Auto Purchase Cosmetics",
					overlapText = "Auto Purchase Free Cosmetics",
					method = new Action(Fun.AutoPurchaseCosmetics),
					toolTip = "Automatically purchases any free cosmetics."
				},
				new ButtonInfo
				{
					buttonText = "Auto Purchase Current Cosmetics",
					method = new Action(Fun.AutoPurchasePaidCosmetics),
					toolTip = "Automatically purchases all cosmetics on your outfit until you own everything. This does use shiny rocks."
				},
				new ButtonInfo
				{
					buttonText = "Disable Cosmetics on Tag",
					method = new Action(Fun.DisableCosmeticsOnTag),
					toolTip = "Disables your cosmetics when you get tagged, good for ambush."
				},
				new ButtonInfo
				{
					buttonText = "Unlock Fan Club Subscription",
					aliases = new string[]
					{
						"Unlock VIM",
						"Unlock Very Cool Monke",
						"Free VIM"
					},
					enableMethod = delegate()
					{
						SubscriptionPatches.enabled = true;
					},
					disableMethod = delegate()
					{
						SubscriptionPatches.enabled = false;
					},
					toolTip = "Unlocks the Gorilla Tag fan club subscription."
				},
				new ButtonInfo
				{
					buttonText = "Unlock All Cosmetics",
					method = new Action(Fun.UnlockAllCosmetics),
					toolTip = "Unlocks every cosmetic in the game. This mod is client-sided."
				},
				new ButtonInfo
				{
					buttonText = "Unlimited Shiny Rocks",
					enableMethod = delegate()
					{
						PurchasePatch.enabled = true;
					},
					method = delegate()
					{
						CosmeticsController.instance.currencyBalance = int.MaxValue;
					},
					disableMethod = delegate()
					{
						PurchasePatch.enabled = false;
					},
					toolTip = "Gives you 2 billion shiny rocks. This mod is client sided."
				},
				new ButtonInfo
				{
					buttonText = "Sticky Holdables",
					method = new Action(Fun.StickyHoldables),
					toolTip = "Makes your holdables sticky.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Spaz Holdables",
					method = new Action(Fun.SpazHoldables),
					toolTip = "Spazzes out the positions of your holdables."
				},
				new ButtonInfo
				{
					buttonText = "Get ID Self",
					method = new Action(Fun.CopySelfID),
					isTogglable = false,
					toolTip = "Gets your player ID and copies it to the clipboard.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Get ID Gun",
					method = new Action(Fun.CopyIDGun),
					toolTip = "Gets the player ID of whoever your hand desires and copies it to the clipboard."
				},
				new ButtonInfo
				{
					buttonText = "Get ID All",
					method = new Action(Fun.CopyIDAll),
					isTogglable = false,
					toolTip = "Gets the player IDs of everyone and copies them to the clipboard."
				},
				new ButtonInfo
				{
					buttonText = "Get ID Aura",
					method = new Action(Fun.CopyIDAura),
					toolTip = "Gets the player ID of players nearby you and copies it to the clipboard."
				},
				new ButtonInfo
				{
					buttonText = "Get ID On Touch",
					method = new Action(Fun.CopyIDOnTouch),
					toolTip = "Gets the player ID of players you touch and copies it to the clipboard."
				},
				new ButtonInfo
				{
					buttonText = "Narrate ID Self",
					method = new Action(Fun.NarrateSelfID),
					isTogglable = false,
					toolTip = "Gets your player ID and speaks it through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Narrate ID Gun",
					method = new Action(Fun.NarrateIDGun),
					toolTip = "Gets the player ID of whoever your hand desires and speaks it through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Narrate ID All",
					method = new Action(Fun.NarrateIDAll),
					isTogglable = false,
					toolTip = "Gets the player IDs of everyone and speaks them through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Narrate ID Aura",
					method = new Action(Fun.NarrateIDAura),
					toolTip = "Gets the player ID of players nearby you and speaks it through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Narrate ID On Touch",
					method = new Action(Fun.NarrateIDOnTouch),
					toolTip = "Gets the player ID of players you touch and speaks it through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Narrate Fake IP Self",
					method = new Action(Fun.NarrateFakeDoxxSelf),
					isTogglable = false,
					toolTip = "Gets random numbers that look like an IP address and speaks it through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Narrate Fake IP Gun",
					method = new Action(Fun.NarrateFakeDoxxGun),
					toolTip = "Gets random numbers that look like an IP address and speaks it through your microphone towards whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Narrate Fake IP All",
					method = new Action(Fun.NarrateFakeDoxxAll),
					isTogglable = false,
					toolTip = "Gets random numbers that look like an IP address for everyone and speaks it through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Narrate Fake IP Aura",
					method = new Action(Fun.NarrateFakeDoxxAura),
					toolTip = "Gets random numbers that look like an IP address and speaks it through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Narrate Fake IP On Touch",
					method = new Action(Fun.NarrateFakeDoxxOnTouch),
					toolTip = "Gets random numbers that look like an IP address and speaks it through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Get Creation Date Self",
					method = new Action(Fun.CopyCreationDateSelf),
					isTogglable = false,
					toolTip = "Gets the creation date of your account and copies it to the clipboard."
				},
				new ButtonInfo
				{
					buttonText = "Get Creation Date Gun",
					method = new Action(Fun.CopyCreationDateGun),
					toolTip = "Gets the creation date of whoever your hand desires' account and copies it to the clipboard."
				},
				new ButtonInfo
				{
					buttonText = "Get Creation Date All",
					method = new Action(Fun.CopyCreationDateAll),
					isTogglable = false,
					toolTip = "Gets the creation date of everyones account and copies it to the clipboard."
				},
				new ButtonInfo
				{
					buttonText = "Get Creation Date Aura",
					method = new Action(Fun.CopyCreationDateAura),
					toolTip = "Gets the creation date of nearby players accounts and copies it to the clipboard."
				},
				new ButtonInfo
				{
					buttonText = "Get Creation Date On Touch",
					method = new Action(Fun.CopyCreationDateOnTouch),
					toolTip = "Gets the creation date of players you touch accounts and copies it to the clipboard."
				},
				new ButtonInfo
				{
					buttonText = "Narrate Creation Date Self",
					method = new Action(Fun.NarrateCreationDateSelf),
					isTogglable = false,
					toolTip = "Gets the creation date of your account and speaks it through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Narrate Creation Date Gun",
					method = new Action(Fun.NarrateCreationDateGun),
					toolTip = "Gets the creation date of whoever your hand desires' account and speaks it through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Narrate Creation Date All",
					method = new Action(Fun.NarrateCreationDateAll),
					isTogglable = false,
					toolTip = "Gets the creation date of everyones account and speaks it through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Narrate Creation Date Aura",
					method = new Action(Fun.NarrateCreationDateAura),
					toolTip = "Gets the creation date of nearby players accounts and speaks it through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Narrate Creation Date On Touch",
					method = new Action(Fun.NarrateCreationDateOnTouch),
					toolTip = "Gets the creation date of players you touch accounts and speaks it through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Grab Player Info",
					method = new Action(Fun.GrabPlayerInfo),
					isTogglable = false,
					toolTip = "Saves every player's name, color, and player ID as a text file and opens it."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Rebind Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Returns you back to the settings menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Rebind A",
					enableMethod = delegate()
					{
						Settings.StartRebind("A");
					},
					disableMethod = delegate()
					{
						Main.IsRebinding = false;
					},
					toolTip = "Enables rebinding mode, letting you change a mod's button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Rebind B",
					enableMethod = delegate()
					{
						Settings.StartRebind("B");
					},
					disableMethod = delegate()
					{
						Main.IsRebinding = false;
					},
					toolTip = "Enables rebinding mode, letting you change a mod's button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Rebind X",
					enableMethod = delegate()
					{
						Settings.StartRebind("X");
					},
					disableMethod = delegate()
					{
						Main.IsRebinding = false;
					},
					toolTip = "Enables rebinding mode, letting you change a mod's button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Rebind Y",
					enableMethod = delegate()
					{
						Settings.StartRebind("Y");
					},
					disableMethod = delegate()
					{
						Main.IsRebinding = false;
					},
					toolTip = "Enables rebinding mode, letting you change a mod's button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Rebind Left Grip",
					enableMethod = delegate()
					{
						Settings.StartRebind("LG");
					},
					disableMethod = delegate()
					{
						Main.IsRebinding = false;
					},
					toolTip = "Enables rebinding mode, letting you change a mod's button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Rebind Right Grip",
					enableMethod = delegate()
					{
						Settings.StartRebind("RG");
					},
					disableMethod = delegate()
					{
						Main.IsRebinding = false;
					},
					toolTip = "Enables rebinding mode, letting you change a mod's button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Rebind Left Trigger",
					enableMethod = delegate()
					{
						Settings.StartRebind("LT");
					},
					disableMethod = delegate()
					{
						Main.IsRebinding = false;
					},
					toolTip = "Enables rebinding mode, letting you change a mod's button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Rebind Right Trigger",
					enableMethod = delegate()
					{
						Settings.StartRebind("RT");
					},
					disableMethod = delegate()
					{
						Main.IsRebinding = false;
					},
					toolTip = "Enables rebinding mode, letting you change a mod's button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Rebind Left Joystick",
					enableMethod = delegate()
					{
						Settings.StartRebind("LJ");
					},
					disableMethod = delegate()
					{
						Main.IsRebinding = false;
					},
					toolTip = "Enables rebinding mode, letting you change a mod's button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Rebind Right Joystick",
					enableMethod = delegate()
					{
						Settings.StartRebind("RJ");
					},
					disableMethod = delegate()
					{
						Main.IsRebinding = false;
					},
					toolTip = "Enables rebinding mode, letting you change a mod's button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Clear Rebinds",
					method = new Action(Settings.RemoveRebinds),
					isTogglable = false,
					toolTip = "Removes all rebinds.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Sound Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Soundboard",
					method = delegate()
					{
						Sound.LoadSoundboard(true);
					},
					isTogglable = false,
					toolTip = "A working, customizable soundboard that lets you play audios through your microphone."
				},
				new ButtonInfo
				{
					buttonText = "Bass Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(68, false);
					},
					toolTip = "Plays the loud drum sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Metal Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(18, false);
					},
					toolTip = "Plays the metal sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Wolf Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(195, false);
					},
					toolTip = "Plays the wolf howl when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Cat Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(236, false);
					},
					toolTip = "Plays the cat meow when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Turkey Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(83, false);
					},
					toolTip = "Plays the turkey sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Frog Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(91, false);
					},
					toolTip = "Plays the frog creak when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Bee Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(191, false);
					},
					toolTip = "Plays the bee buzz when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Squeak Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(215, false);
					},
					toolTip = "Plays the squeak sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Okay Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(336, false);
					},
					toolTip = "Plays the sound of jmancurly saying \"okay\" with autotune when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Scream Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(337, false);
					},
					toolTip = "Plays the sound of jmancurly screaming when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Slap Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(338, false);
					},
					toolTip = "Plays the slap sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Jmancurly Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Sound.JmancurlySoundSpam),
					toolTip = "Plays the sounds from the jmancurly statue when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Random Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Sound.RandomSoundSpam),
					toolTip = "Plays random sounds when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Earrape Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(215, false);
					},
					toolTip = "Plays a high-pitched sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Ding Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(244, false);
					},
					toolTip = "Plays a ding sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Crystal Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Sound.CrystalSoundSpam),
					toolTip = "Plays some crystal noises when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Piano Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(Random.Range(295, 307), false);
					},
					toolTip = "Plays some terrible piano when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Big Crystal Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(213, false);
					},
					toolTip = "Plays a long crystal sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Pan Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(248, false);
					},
					toolTip = "Plays a pan sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "AK-47 Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(203, false);
					},
					toolTip = "Plays a sound that sounds like an AK-47 when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Siren Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Sound.SirenSoundSpam),
					toolTip = "Plays a siren sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Tick Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.SoundSpam(148, false);
					},
					toolTip = "Plays a tick sound when holding <color=green>grip</color>."
				},
				ButtonHelper.Create("Custom Sound ID", delegate()
				{
					int num = 0;
					GTPlayer instance = GTPlayer.Instance;
					int? num2;
					if (instance == null)
					{
						num2 = null;
					}
					else
					{
						List<GTPlayer.MaterialData> materialData = instance.materialData;
						num2 = ((materialData != null) ? new int?(materialData.Count) : null);
					}
					int? num3 = num2;
					return Enumerable.ToArray<string>(Enumerable.Select<int, string>(Enumerable.Range(num, num3.GetValueOrDefault()), (int i) => i.ToString()));
				}, Sound.soundId, delegate(int v)
				{
					Sound.soundId = v;
				}, "Changes the Sound ID of the Custom Sound Spam.", false, null, null),
				new ButtonInfo
				{
					buttonText = "Custom Sound Spam",
					overlapText = "Custom Sound Spam <color=grey>[</color><color=green>0</color><color=grey>]</color>",
					method = new Action(Sound.CustomSoundSpam),
					toolTip = "Plays the selected sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Override Tap Sound",
					method = delegate()
					{
						EffectDataPatch.enabled = true;
						EffectDataPatch.material = Sound.soundId;
					},
					disableMethod = delegate()
					{
						EffectDataPatch.enabled = false;
						EffectDataPatch.material = -1;
					},
					toolTip = "Plays the selected sound when holding <color=green>grip</color>."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Projectile Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Grab Projectile <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Projectiles.GrabProjectile),
					disableMethod = delegate()
					{
						Projectiles.previousGripHeld.Clear();
					},
					toolTip = "Grabs your selected projectile holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Projectile Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Projectiles.ProjectileSpam),
					toolTip = "Spams your selected projectile when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Projectile Gun",
					method = new Action(Projectiles.ProjectileGun),
					toolTip = "Spams your selected projectile at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Laser Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Projectiles.LazerSpam),
					toolTip = "Spams your selected projectile out of your eyes like lasers when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Give Projectile Spam Gun",
					method = new Action(Projectiles.GiveProjectileSpamGun),
					toolTip = "Acts like the projectile spam, but you can give it to whoever your hand desires when they hold <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Impact Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Projectiles.ImpactSpam),
					toolTip = "Orbits impact effects around you"
				},
				new ButtonInfo
				{
					buttonText = "Impact Orbit <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Projectiles.ImpactOrbit),
					toolTip = "Orbits impact effects around your head when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Laser Eyes <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Projectiles.LazerEyes),
					toolTip = "Makes you shoot lasers out of your eyes when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Urine <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					aliases = new string[]
					{
						"Pee",
						"Piss"
					},
					method = new Action(Projectiles.Urine),
					toolTip = "Makes you pee when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Feces <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					aliases = new string[]
					{
						"Poop",
						"Shit"
					},
					method = new Action(Projectiles.Feces),
					toolTip = "Makes you poo when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Period <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Projectiles.Period),
					toolTip = "Makes you have your period when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Semen <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					aliases = new string[]
					{
						"Cum",
						"Ejaculate"
					},
					method = new Action(Projectiles.Semen),
					toolTip = "Makes you ejaculate when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Vomit <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Projectiles.Vomit),
					toolTip = "Makes you throw up when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Spit <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Projectiles.Spit),
					toolTip = "Makes you spit when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Laser Eyes Gun",
					method = new Action(Projectiles.LazerEyesGun),
					toolTip = "Makes whoever your hand desires shoot lasers out of their eyes."
				},
				new ButtonInfo
				{
					buttonText = "Urine Gun",
					aliases = new string[]
					{
						"Pee Gun",
						"Piss Gun"
					},
					method = new Action(Projectiles.UrineGun),
					toolTip = "Makes whoever your hand desires pee."
				},
				new ButtonInfo
				{
					buttonText = "Feces Gun",
					aliases = new string[]
					{
						"Poop Gun",
						"Shit Gun"
					},
					method = new Action(Projectiles.FecesGun),
					toolTip = "Makes whoever your hand desires poo."
				},
				new ButtonInfo
				{
					buttonText = "Period Gun",
					method = new Action(Projectiles.PeriodGun),
					toolTip = "Makes whoever your hand desires have their period."
				},
				new ButtonInfo
				{
					buttonText = "Semen Gun",
					aliases = new string[]
					{
						"Cum Gun",
						"Ejaculate Gun"
					},
					method = new Action(Projectiles.SemenGun),
					toolTip = "Makes whoever your hand desires ejaculate."
				},
				new ButtonInfo
				{
					buttonText = "Vomit Gun",
					method = new Action(Projectiles.VomitGun),
					toolTip = "Makes whoever your hand desires throw up."
				},
				new ButtonInfo
				{
					buttonText = "Spit Gun",
					method = new Action(Projectiles.SpitGun),
					toolTip = "Makes whoever your hand desires spit."
				},
				new ButtonInfo
				{
					buttonText = "Projectile Blind Gun",
					method = new Action(Projectiles.ProjectileBlindGun),
					toolTip = "Blinds whoever your hand desires using the egg projectiles."
				},
				new ButtonInfo
				{
					buttonText = "Projectile Blind All",
					enableMethod = new Action(Projectiles.ProjectileBlindAll),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Blinds everybody in the room using the egg projectiles."
				},
				new ButtonInfo
				{
					buttonText = "Projectile Nuke Gun",
					method = new Action(Projectiles.ProjectileNukeGun),
					toolTip = "Spawns a lot of projectiles airstriking from the sky at wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Projectile Rain <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Projectiles.ProjectileRain),
					toolTip = "Rains projectiles around you when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Projectile Hail <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Projectiles.ProjectileHail),
					toolTip = "Hails projectiles around you when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Projectile Fountain <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Projectiles.ProjectileFountain),
					toolTip = "Fountains projectiles above you when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Projectile Positional Fountain <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Projectiles.ProjectilePositionalFountain),
					disableMethod = new Action(Projectiles.DisableProjectilePositionalFountain),
					toolTip = "Place a fountain <color=green>grip</color> and use it with <color=green>trigger</color>. It will fountain projectiles at wherever the fountain is."
				},
				new ButtonInfo
				{
					buttonText = "Projectile Orbit <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Projectiles.ProjectileOrbit),
					toolTip = "Orbits projectiles around you when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Projectile Aura <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Projectiles.ProjectileAura),
					toolTip = "Randomly spawns projectiles around you when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Punch Mod",
					method = new Action(Projectiles.SnowballPunchMod),
					toolTip = "Flings people when you punch them."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Boxing",
					method = new Action(Projectiles.SnowballBoxing),
					toolTip = "Gives everyone the punch mod by using snowballs."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Dash <color=grey>[</color><color=green>A</color><color=grey>]</color>",
					method = new Action(Projectiles.SnowballDash),
					toolTip = "Allows other players to dash themself into the air with the snowballs."
				},
				new ButtonInfo
				{
					buttonText = "Snowball High Jump",
					method = new Action(Projectiles.SnowballHighJump),
					toolTip = "Allow everyone to jump higher using snowballs."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Particle Gun",
					method = new Action(Projectiles.SnowballParticleGun),
					toolTip = "Spawns snowball particles wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Impact Effect Gun",
					method = new Action(Projectiles.SnowballImpactEffectGun),
					toolTip = "Spawns snowball impact events on whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Fling Zone <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Projectiles.SnowballFlingZone),
					disableMethod = new Action(Projectiles.DisableSnowballFlingZone),
					toolTip = "Spawn and move fling zones with your <color=green>right grip</color>. Press <color=green>trigger</color> to remove fling zones."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Fling Gun",
					method = new Action(Projectiles.SnowballFlingGun),
					toolTip = "Flings whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Fling All <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Projectiles.SnowballFlingAll),
					toolTip = "Flings everybody when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Safety Bubble",
					aliases = new string[]
					{
						"Snowball Fling Aura"
					},
					method = new Action(Projectiles.SnowballSafetyBubble),
					toolTip = "Anyone who gets too close to you will be launched away."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Protect Gun",
					method = new Action(Projectiles.SnowballProtectGun),
					toolTip = "Protects whoever your hand desires by flinging anyone who gets too close. "
				},
				new ButtonInfo
				{
					buttonText = "Snowball Protect All",
					method = new Action(Projectiles.SnowballProtectAll),
					toolTip = "Protects everyone by flinging anyone who gets too close. "
				},
				new ButtonInfo
				{
					buttonText = "Snowball Fling Vertical Gun",
					method = new Action(Projectiles.SnowballFlingVerticalGun),
					toolTip = "Flings whoever your hand desires vertically."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Fling Vertical All <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Projectiles.SnowballFlingVerticalAll),
					toolTip = "Flings everybody vertically when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Bring Gun",
					method = new Action(Projectiles.SnowballBringGun),
					toolTip = "Flings everybody towards wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Push Gun",
					method = new Action(Projectiles.SnowballPushGun),
					aliases = new string[]
					{
						"Snowball Fling Away Gun"
					},
					toolTip = "Flings everybody away from wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Bring Player Gun",
					method = new Action(Projectiles.SnowballBringPlayerGun),
					toolTip = "Flings whoever your hand desires towards you."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Bring All Players",
					method = new Action(Projectiles.SnowballBringAllPlayers),
					toolTip = "Flings everyone towards you."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Push Player Gun",
					method = new Action(Projectiles.SnowballPushPlayerGun),
					toolTip = "Flings whoever your hand desires away from you."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Push All Players",
					method = new Action(Projectiles.SnowballPushAllPlayers),
					toolTip = "Flings everyone away from you."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Buttocks",
					method = new Action(Projectiles.SnowballButtocks),
					disableMethod = new Action(Projectiles.DisableSnowballGenitals),
					toolTip = "Gives you fake buttocks using the snowballs."
				},
				new ButtonInfo
				{
					buttonText = "Snowball Breasts",
					method = new Action(Projectiles.SnowballBreasts),
					disableMethod = new Action(Projectiles.DisableSnowballGenitals),
					toolTip = "Gives you fake breasts using the snowballs."
				},
				new ButtonInfo
				{
					buttonText = "Anti Report <color=grey>[</color><color=green>Snowball Fling</color><color=grey>]</color>",
					method = new Action(Projectiles.AntiReportSnowballFling),
					toolTip = "Flings whoever tries to report you with the snowballs."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Master Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "MasterLabel",
					overlapText = "You are not master client.",
					label = true
				},
				new ButtonInfo
				{
					buttonText = "VIM Kick Gun",
					method = new Action(Overpowered.VIMKickGun),
					toolTip = "Kicks whoever your hand desires if you created the room as a fan club subscriber."
				},
				new ButtonInfo
				{
					buttonText = "VIM Kick All",
					method = new Action(Overpowered.VIMKickAll),
					isTogglable = false,
					toolTip = "Kicks everyone if you created the room as a fan club subscriber."
				},
				new ButtonInfo
				{
					buttonText = "VIM Block Gun",
					method = new Action(Overpowered.VIMBlockGun),
					toolTip = "Blocks whoever your hand desires if you created the room as a fan club subscriber."
				},
				new ButtonInfo
				{
					buttonText = "VIM Block All",
					method = new Action(Overpowered.VIMBlockAll),
					isTogglable = false,
					toolTip = "Blocks everyone if you created the room as a fan club subscriber."
				},
				new ButtonInfo
				{
					buttonText = "VIM Mute Gun",
					method = new Action(Overpowered.VIMMuteGun),
					toolTip = "Mutes whoever your hand desires if you created the room as a fan club subscriber."
				},
				new ButtonInfo
				{
					buttonText = "VIM Mute All",
					enableMethod = new Action(Overpowered.VIMMuteAll),
					disableMethod = new Action(Overpowered.VIMUnmuteAll),
					toolTip = "Mutes everyone if you created the room as a fan club subscriber."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Self",
					method = new Action(Overpowered.GuardianSelf),
					isTogglable = false,
					toolTip = "Makes you red."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Gun",
					method = new Action(Overpowered.GuardianGun),
					toolTip = "Makes whoever your hand desires the guardian."
				},
				new ButtonInfo
				{
					buttonText = "Guardian All",
					method = new Action(Overpowered.GuardianAll),
					isTogglable = false,
					toolTip = "Makes everyone in the room the guardian."
				},
				new ButtonInfo
				{
					buttonText = "Unguardian Self",
					method = new Action(Overpowered.UnguardianSelf),
					isTogglable = false,
					toolTip = "Removes you from the guardian position."
				},
				new ButtonInfo
				{
					buttonText = "Unguardian Gun",
					method = new Action(Overpowered.UnguardianGun),
					toolTip = "Removes whoever your hand desires from the guardian position."
				},
				new ButtonInfo
				{
					buttonText = "Unguardian All",
					method = new Action(Overpowered.UnguardianAll),
					isTogglable = false,
					toolTip = "Removes everyone in the room from the guardian position."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Spaz",
					method = new Action(Overpowered.GuardianSpaz),
					toolTip = "Spams the guardian position for everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Material Self",
					method = delegate()
					{
						if (Time.time <= Overpowered.materialDelay)
						{
							return;
						}
						Overpowered.MaterialTarget(VRRig.LocalRig);
						Overpowered.materialDelay = Time.time + 0.1f;
					},
					toolTip = "Flashes the materials of yourself."
				},
				new ButtonInfo
				{
					buttonText = "Material Gun",
					method = new Action(Overpowered.MaterialGun),
					toolTip = "Flashes the materials of whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Material All",
					method = new Action(Overpowered.MaterialAll),
					toolTip = "Flashes the materials of everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Grey Screen Gun",
					method = delegate()
					{
						Overpowered.ActivateGreyZoneGun(true);
					},
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Makes whoever your hand desires' screen grey."
				},
				new ButtonInfo
				{
					buttonText = "Fix Screen Gun",
					aliases = new string[]
					{
						"Ungrey Screen Gun"
					},
					method = delegate()
					{
						Overpowered.ActivateGreyZoneGun(false);
					},
					toolTip = "Makes whoever your hand desires' screen normal again."
				},
				new ButtonInfo
				{
					buttonText = "Grey Screen All",
					enableMethod = delegate()
					{
						Overpowered.ActivateGreyZone(true);
					},
					disableMethod = delegate()
					{
						Overpowered.ActivateGreyZone(false);
					},
					toolTip = "Makes everyone's screen grey."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Grey Screen Gun",
					method = new Action(Overpowered.SpazGreyZoneGun),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					toolTip = "Makes whoever your hand desires' screen flash grey."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Grey Screen All",
					method = new Action(Overpowered.SpazGreyZone),
					disableMethod = delegate()
					{
						Overpowered.ActivateGreyZone(false);
					},
					toolTip = "Makes everyone's screen flash grey."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Prop Hunt",
					method = new Action(Overpowered.SpazPropHunt),
					toolTip = "Repeatedly starts and ends the prop hunt gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Prop Hunt Objects",
					method = new Action(Overpowered.SpazPropHuntObjects),
					toolTip = "Repeatedly randomizes everyone's selected object in the prop hunt gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Max Currency Self",
					method = delegate()
					{
						Fun.SetCurrencySelf(int.MaxValue);
					},
					isTogglable = false,
					toolTip = "Gives you the maximum amount of currency in the ghost reactor (2 billion)."
				},
				new ButtonInfo
				{
					buttonText = "Max Currency Gun",
					method = delegate()
					{
						Fun.SetCurrencyGun(int.MaxValue);
					},
					toolTip = "Gives whoever your hand desires the maximum amount of currency in the ghost reactor (2 billion)."
				},
				new ButtonInfo
				{
					buttonText = "Max Currency All",
					method = delegate()
					{
						Fun.SetCurrencyAll(int.MaxValue);
					},
					isTogglable = false,
					toolTip = "Gives everyone in the room the maximum amount of currency in the ghost reactor (2 billion)."
				},
				new ButtonInfo
				{
					buttonText = "Add Currency Self",
					method = delegate()
					{
						Fun.AddCurrencySelf(100);
					},
					isTogglable = false,
					toolTip = "Gives you 100 more currency in the ghost reactor."
				},
				new ButtonInfo
				{
					buttonText = "Add Currency Gun",
					method = delegate()
					{
						Fun.AddCurrencyGun(100);
					},
					toolTip = "Gives whoever your hand desires 100 more currency in the ghost reactor."
				},
				new ButtonInfo
				{
					buttonText = "Add Currency All",
					method = delegate()
					{
						Fun.AddCurrencyAll(100);
					},
					isTogglable = false,
					toolTip = "Gives everyone in the room 100 more currency in the ghost reactor."
				},
				new ButtonInfo
				{
					buttonText = "Remove Currency Self",
					method = delegate()
					{
						Fun.SetCurrencySelf(0);
					},
					isTogglable = false,
					toolTip = "Removes all currency in the ghost reactor from yourself."
				},
				new ButtonInfo
				{
					buttonText = "Remove Currency Gun",
					method = delegate()
					{
						Fun.SetCurrencyGun(0);
					},
					toolTip = "Removes all currency in the ghost reactor from whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Remove Currency All",
					method = delegate()
					{
						Fun.SetCurrencyAll(0);
					},
					isTogglable = false,
					toolTip = "Removes all currency in the ghost reactor from everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Invincibility",
					method = new Action(Fun.Invincibility),
					toolTip = "Makes you unable to die in the ghost reactor."
				},
				new ButtonInfo
				{
					buttonText = "Start Shift",
					method = new Action(Fun.StartShift),
					isTogglable = false,
					toolTip = "Starts a new ghost reactor shift."
				},
				new ButtonInfo
				{
					buttonText = "End Shift",
					method = new Action(Fun.EndShift),
					isTogglable = false,
					toolTip = "Ends the current ghost reactor shift."
				},
				new ButtonInfo
				{
					buttonText = "Set Quota",
					method = new Action(Fun.SetQuota),
					toolTip = "Meets the quota for you."
				},
				new ButtonInfo
				{
					buttonText = "Virtual Stump Kick Gun",
					method = new Action(Overpowered.VirtualStumpKickGun),
					toolTip = "Kicks whoever your hand desires in the virtual stump."
				},
				new ButtonInfo
				{
					buttonText = "Virtual Stump Kick All",
					method = new Action(Overpowered.VirtualStumpKickAll),
					toolTip = "Kicks everyone in the virtual stump."
				},
				new ButtonInfo
				{
					buttonText = "Virtual Stump Crash Gun",
					method = new Action(Overpowered.VirtualStumpCrashGun),
					toolTip = "Crashes whoever your hand desires in the virtual stump."
				},
				new ButtonInfo
				{
					buttonText = "Virtual Stump Crash All",
					method = new Action(Overpowered.VirtualStumpCrashAll),
					toolTip = "Crashes everyone in the virtual stump."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Freeze Gun",
					method = new Action(Fun.GhostReactorFreezeGun),
					toolTip = "Freezes whoever your hand desires in the ghost reactor."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Freeze All",
					method = new Action(Fun.GhostReactorFreezeAll),
					toolTip = "Freezes everyone in the ghost reactor."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Crash Gun",
					method = new Action(Overpowered.GhostReactorCrashGun),
					toolTip = "Crashes whoever your hand desires in the ghost reactor."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Reactor Crash All",
					method = new Action(Overpowered.GhostReactorCrashAll),
					toolTip = "Crashes everyone in the ghost reactor."
				},
				new ButtonInfo
				{
					buttonText = "Super Infection Crash Gun",
					method = new Action(Overpowered.SuperInfectionCrashGun),
					toolTip = "Crashes whoever your hand desires in the Super Infection gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Super Infection Crash All",
					method = new Action(Overpowered.SuperInfectionCrashAll),
					toolTip = "Crashes everyone in the Super Infection gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Super Infection Break Audio Gun",
					method = new Action(Overpowered.SuperInfectionBreakAudioGun),
					toolTip = "Breaks the audio of whoever your hand desires in the Super Infection gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Super Infection Break Audio All",
					method = new Action(Overpowered.SuperInfectionBreakAudioAll),
					toolTip = "Breaks the audio of everyone in the Super Infection gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Rise Lava",
					method = delegate()
					{
						Overpowered.ChangeLavaState(InfectionLavaController.RisingLavaState.Rising);
					},
					isTogglable = false,
					toolTip = "Raises the lava in the forest lava map."
				},
				new ButtonInfo
				{
					buttonText = "Flood Lava",
					method = delegate()
					{
						Overpowered.ChangeLavaState(InfectionLavaController.RisingLavaState.Full);
					},
					isTogglable = false,
					toolTip = "Makes the lava in the forest lava map at the top."
				},
				new ButtonInfo
				{
					buttonText = "Drain Lava",
					method = delegate()
					{
						Overpowered.ChangeLavaState(InfectionLavaController.RisingLavaState.Draining);
					},
					isTogglable = false,
					toolTip = "Drains the lava in the forest lava map."
				},
				new ButtonInfo
				{
					buttonText = "Empty Lava",
					method = delegate()
					{
						Overpowered.ChangeLavaState(InfectionLavaController.RisingLavaState.Drained);
					},
					isTogglable = false,
					toolTip = "Makes the lava in the forest lava map drained."
				},
				new ButtonInfo
				{
					buttonText = "Erupt Lava",
					method = delegate()
					{
						Overpowered.ChangeLavaState(InfectionLavaController.RisingLavaState.Erupting);
					},
					isTogglable = false,
					toolTip = "Erupts the lava in the forest lava map."
				},
				new ButtonInfo
				{
					buttonText = "Kill Self",
					method = delegate()
					{
						Fun.SetStateSelf(1);
					},
					isTogglable = false,
					toolTip = "Turns you into a ghost."
				},
				new ButtonInfo
				{
					buttonText = "Kill Gun",
					method = delegate()
					{
						Fun.SetStateGun(1);
					},
					toolTip = "Turns whoever your hand desires into a ghost."
				},
				new ButtonInfo
				{
					buttonText = "Kill All",
					method = delegate()
					{
						Fun.SetStateAll(1);
					},
					isTogglable = false,
					toolTip = "Turns everyone in the room into a ghost."
				},
				new ButtonInfo
				{
					buttonText = "Revive Self",
					method = delegate()
					{
						Fun.SetStateSelf(0);
					},
					isTogglable = false,
					toolTip = "Revives you from death."
				},
				new ButtonInfo
				{
					buttonText = "Revive Gun",
					method = delegate()
					{
						Fun.SetStateGun(0);
					},
					toolTip = "Revives whoever your hand desires from death."
				},
				new ButtonInfo
				{
					buttonText = "Revive All",
					method = delegate()
					{
						Fun.SetStateAll(0);
					},
					isTogglable = false,
					toolTip = "Revives everyone in the room from death."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Kill Self",
					method = new Action(Fun.SpazKillSelf),
					toolTip = "Repeatedly kills and revives you."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Kill Gun",
					method = new Action(Fun.SpazKillGun),
					toolTip = "Repeatedly kills and revives whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Kill All",
					method = new Action(Fun.SpazKillAll),
					toolTip = "Repeatedly kills and revives everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Unlimited Building",
					enableMethod = new Action(Fun.UnlimitedBuilding),
					disableMethod = new Action(Fun.DisableUnlimitedBuilding),
					toolTip = "Unlimits building, disabling drop zones and letting you place on people's plots."
				},
				new ButtonInfo
				{
					buttonText = "Shotgun <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.Shotgun),
					toolTip = "Spawns you a shotgun when you press <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Building Block Crash Gun",
					method = new Action(Overpowered.BlockCrashGun),
					toolTip = "Crashes whoever your hand desires if they are inside of the block map."
				},
				new ButtonInfo
				{
					buttonText = "Building Block Crash All <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Overpowered.BlockCrashAll),
					toolTip = "Crashes everybody inside of the block map."
				},
				new ButtonInfo
				{
					buttonText = "Block Anti Report",
					enableMethod = new Action(Fun.EnableAtticAntiReport),
					method = new Action(Fun.AtticAntiReport),
					toolTip = "Automatically builds blocks around your report button."
				},
				new ButtonInfo
				{
					buttonText = "Block Draw Gun",
					overlapText = "Building Block Draw Gun",
					method = new Action(Fun.AtticDrawGun),
					toolTip = "Draw wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Block Build Gun",
					overlapText = "Building Block Build Gun",
					method = new Action(Fun.AtticBuildGun),
					toolTip = "Draw wherever your hand desires with no delay."
				},
				new ButtonInfo
				{
					buttonText = "Block Tower Gun",
					overlapText = "Building Block Tower Gun",
					method = new Action(Fun.AtticTowerGun),
					toolTip = "Builds a tower wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Block Freeze Gun",
					overlapText = "Building Block Freeze Gun",
					method = new Action(Fun.AtticFreezeGun),
					toolTip = "Freeze whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Block Freeze All <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					overlapText = "Building Block Freeze All <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Fun.AtticFreezeAll),
					toolTip = "Freezes everyone in the lobby when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Block Float Gun",
					overlapText = "Building Block Float Gun",
					method = new Action(Fun.AtticFloatGun),
					toolTip = "Makes whoever your hand desires float using the building blocks."
				},
				new ButtonInfo
				{
					buttonText = "Building Block Fling Gun",
					method = new Action(Fun.AtticFlingGun),
					toolTip = "Flings whoever your hand desires using the building blocks."
				},
				new ButtonInfo
				{
					buttonText = "Building Block Bring Gun",
					method = new Action(Fun.AtticBringGun),
					toolTip = "Brings whoever your hand desires using the building blocks."
				},
				new ButtonInfo
				{
					buttonText = "Building Block Push Gun",
					method = new Action(Fun.AtticPushGun),
					toolTip = "Pushes whoever your hand desires using the building blocks."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Targets",
					method = new Action(Overpowered.TargetSpam),
					toolTip = "Gives the targets a seizure."
				},
				new ButtonInfo
				{
					buttonText = "Slow Monsters",
					enableMethod = new Action(Fun.SlowMonsters),
					disableMethod = new Action(Fun.FixMonsters),
					toolTip = "Slows down the basement monsters."
				},
				new ButtonInfo
				{
					buttonText = "Fast Monsters",
					enableMethod = new Action(Fun.FastMonsters),
					disableMethod = new Action(Fun.FixMonsters),
					toolTip = "Speeds up the basement monsters."
				},
				new ButtonInfo
				{
					buttonText = "Grab Monsters <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Fun.GrabMonsters),
					toolTip = "Puts the basement monsters in your hand."
				},
				new ButtonInfo
				{
					buttonText = "Monster Gun",
					method = new Action(Fun.MonsterGun),
					toolTip = "Moves the basement monsters to wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Monsters",
					method = new Action(Fun.SpazMonsters),
					toolTip = "Gives the basement monsters a seizure."
				},
				new ButtonInfo
				{
					buttonText = "Orbit Monsters",
					method = new Action(Fun.OrbitMonsters),
					toolTip = "Orbits the basement monsters around you."
				},
				new ButtonInfo
				{
					buttonText = "Destroy Monsters",
					method = new Action(Fun.DestroyMonsters),
					isTogglable = false,
					toolTip = "Sends the basement monsters to hell."
				},
				new ButtonInfo
				{
					buttonText = "Infection to Tag",
					method = new Action(Overpowered.InfectionToTag),
					disableMethod = new Action(Overpowered.FixThreshold),
					toolTip = "Turns the game into tag instead of infection."
				},
				new ButtonInfo
				{
					buttonText = "Tag to Infection",
					method = new Action(Overpowered.TagToInfection),
					disableMethod = new Action(Overpowered.FixThreshold),
					toolTip = "Turns the game into infection instead of tag."
				},
				new ButtonInfo
				{
					buttonText = "Untag Gun",
					method = new Action(Advantages.UntagGun),
					toolTip = "Untags whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Untag All",
					method = new Action(Advantages.UntagAll),
					isTogglable = false,
					toolTip = "Removes everyone from the list of tagged players."
				},
				new ButtonInfo
				{
					buttonText = "Break Tag",
					method = new Action(Advantages.UntagAll),
					toolTip = "Constantly removes everyone from the list of tagged players."
				},
				new ButtonInfo
				{
					buttonText = "Spam Tag Self",
					method = new Action(Advantages.SpamTagSelf),
					toolTip = "Adds and removes you from the list of tagged players."
				},
				new ButtonInfo
				{
					buttonText = "Spam Tag Gun",
					method = new Action(Advantages.SpamTagGun),
					toolTip = "Adds and removes you from the list of tagged players."
				},
				new ButtonInfo
				{
					buttonText = "Spam Tag All",
					method = new Action(Advantages.SpamTagAll),
					toolTip = "Adds and removes everyone from the list of tagged players."
				},
				new ButtonInfo
				{
					buttonText = "Rock Self",
					method = new Action(Overpowered.RockSelf),
					isTogglable = false,
					toolTip = "Sets yourself to rock."
				},
				new ButtonInfo
				{
					buttonText = "Rock Gun",
					method = new Action(Overpowered.RockGun),
					toolTip = "Sets whoever your hand desires to rock."
				},
				new ButtonInfo
				{
					buttonText = "Rock All",
					method = new Action(Overpowered.RockAll),
					toolTip = "Sets everyone in the room to rock."
				},
				new ButtonInfo
				{
					buttonText = "Rock Aura",
					method = new Action(Overpowered.RockAura),
					toolTip = "Sets players nearby you to rock."
				},
				new ButtonInfo
				{
					buttonText = "Rock On Touch",
					method = new Action(Overpowered.RockOnTouch),
					toolTip = "Sets whoever you touch to rock."
				},
				new ButtonInfo
				{
					buttonText = "Give Tag Lag Gun",
					method = new Action(Advantages.TagLagGun),
					toolTip = "Forces tag lag on whoever your hand desires, making them untaggable."
				},
				new ButtonInfo
				{
					buttonText = "Tag Lag Gun",
					method = new Action(Advantages.TagLagGun),
					toolTip = "Forces tag lag on whoever your hand desires, letting them not be able to tag anyone."
				},
				new ButtonInfo
				{
					buttonText = "Tag Lag",
					overlapText = "Tag Lag All",
					method = delegate()
					{
						Advantages.SetTagCooldown(float.MaxValue);
					},
					disableMethod = delegate()
					{
						Advantages.SetTagCooldown(5f);
					},
					toolTip = "Forces tag lag in the everyone in the room, letting no one get tagged."
				},
				new ButtonInfo
				{
					buttonText = "Unlock Driver",
					method = delegate()
					{
						Overpowered.DriverStatus(false);
					},
					isTogglable = false,
					toolTip = "Unlocks the driver in the virtual stump."
				},
				new ButtonInfo
				{
					buttonText = "Become Driver",
					method = delegate()
					{
						Overpowered.DriverStatus(true);
					},
					isTogglable = false,
					toolTip = "Makes you the driver in the virtual stump."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Driver",
					method = new Action(Overpowered.SpazDriver),
					isTogglable = true,
					toolTip = "Spaz makes and unmakes you the driver in the virtual stump."
				},
				new ButtonInfo
				{
					buttonText = "Become Driver Gun",
					method = delegate()
					{
						Overpowered.DriverStatusGun(true);
					},
					isTogglable = true,
					toolTip = "Makes whoever your hand desires the driver in the virtual stump."
				},
				new ButtonInfo
				{
					buttonText = "Unlock Driver Gun",
					method = delegate()
					{
						Overpowered.DriverStatusGun(false);
					},
					isTogglable = true,
					toolTip = "Unlocks the driver for whoever your hand desires in the virtual stump."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Driver Gun",
					method = new Action(Overpowered.SpazDriverStatusGun),
					isTogglable = true,
					toolTip = "Spaz makes and unmakes whoever your hand desires the driver in the virtual stump."
				},
				new ButtonInfo
				{
					buttonText = "Bonk Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.BetaSoundSpam(4);
					},
					toolTip = "Plays the bonk sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Count Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.BetaSoundSpam(1);
					},
					toolTip = "Plays the count sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Brawl Count Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.BetaSoundSpam(6);
					},
					toolTip = "Plays the brawl count sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Brawl Start Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.BetaSoundSpam(7);
					},
					toolTip = "Plays the brawl start sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Tag Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.BetaSoundSpam(0);
					},
					toolTip = "Plays the tag sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Round End Sound Spam <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = delegate()
					{
						Sound.BetaSoundSpam(2);
					},
					toolTip = "Plays the round end sound when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl Start Game",
					method = new Action(Advantages.PaintbrawlStartGame),
					isTogglable = false,
					toolTip = "Starts a game of paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl End Game",
					method = new Action(Advantages.PaintbrawlEndGame),
					isTogglable = false,
					toolTip = "Ends the current game of paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl Restart Game",
					method = new Action(Advantages.PaintbrawlRestartGame),
					isTogglable = false,
					toolTip = "Restarts the current game of paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl Restart Spam",
					method = new Action(Advantages.PaintbrawlRestartGame),
					toolTip = "Spam starts and ends games of paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl Balloon Spam Self",
					method = new Action(Advantages.PaintbrawlBalloonSpamSelf),
					toolTip = "Spam pops and unpops your balloons in paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl Balloon Spam Gun",
					method = new Action(Advantages.PaintbrawlBalloonSpamGun),
					toolTip = "Spam pops and unpops whoever your hand desires' balloons in paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl Balloon Spam All",
					method = new Action(Advantages.PaintbrawlBalloonSpam),
					toolTip = "Spam pops and unpops everyone's balloons in paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl Revive Self",
					method = new Action(Advantages.PaintbrawlReviveSelf),
					isTogglable = false,
					toolTip = "Revives yourself in paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl Revive Gun",
					method = new Action(Advantages.PaintbrawlReviveGun),
					toolTip = "Revives whoever your hand desires in paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl Revive All",
					method = new Action(Advantages.PaintbrawlReviveAll),
					isTogglable = false,
					toolTip = "Revives everyone in paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl No Delay",
					method = new Action(Advantages.PaintbrawlNoDelay),
					disableMethod = new Action(Advantages.DisablePaintbrawlNoDelay),
					toolTip = "Revives everyone in paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Paintbrawl God Mode",
					method = new Action(Advantages.PaintbrawlGodMode),
					toolTip = "Gives you god mode in paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Slow Self",
					method = new Action(Overpowered.SlowSelf),
					isTogglable = false,
					toolTip = "Forces tag freeze on yourself."
				},
				new ButtonInfo
				{
					buttonText = "Slow Gun",
					method = new Action(Overpowered.SlowGun),
					toolTip = "Forces tag freeze on whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Slow All",
					method = new Action(Overpowered.SlowAll),
					toolTip = "Forces tag freeze on everyone in the the room."
				},
				new ButtonInfo
				{
					buttonText = "Slow Aura",
					method = new Action(Overpowered.SlowAura),
					toolTip = "Forces tag freeze on players nearby you."
				},
				new ButtonInfo
				{
					buttonText = "Slow On Touch",
					method = new Action(Overpowered.SlowOnTouch),
					toolTip = "Forces tag freeze on whoever you touch."
				},
				new ButtonInfo
				{
					buttonText = "Vibrate Self",
					method = new Action(Overpowered.VibrateSelf),
					isTogglable = false,
					toolTip = "Makes your controllers vibrate."
				},
				new ButtonInfo
				{
					buttonText = "Vibrate Gun",
					method = new Action(Overpowered.VibrateGun),
					toolTip = "Makes whoever your hand desires' controllers vibrate."
				},
				new ButtonInfo
				{
					buttonText = "Vibrate All",
					method = new Action(Overpowered.VibrateAll),
					toolTip = "Makes everyone in the the room's controllers vibrate."
				},
				new ButtonInfo
				{
					buttonText = "Vibrate Aura",
					method = new Action(Overpowered.VibrateAura),
					toolTip = "Makes players nearby you controllers vibrate."
				},
				new ButtonInfo
				{
					buttonText = "Vibrate On Touch",
					method = new Action(Overpowered.VibrateOnTouch),
					toolTip = "Makes whoever you touch controllers vibrate."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Overpowered Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Rainbow Monkey",
					method = new Action(Overpowered.RainbowMonkey),
					disableMethod = new Action(Overpowered.DisableRainbowMonkey),
					toolTip = "Makes your character cycle through rainbow colors. Only works while you are in the stump."
				},
				new ButtonInfo
				{
					buttonText = "Unlock All Gadgets",
					method = new Action(Overpowered.UnlockAllGadgets),
					disableMethod = new Action(Overpowered.DisableUnlockAllGadgets),
					toolTip = "Unlocks every gadget and tech tree node in the super game modes, and removes the mode and loadout restrictions."
				},
				new ButtonInfo
				{
					buttonText = "Unlock All Cosmetics",
					method = new Action(CosmeticsUnlock.UnlockAll),
					disableMethod = new Action(CosmeticsUnlock.DisableUnlockAll),
					toolTip = "Unlocks every cosmetic, including the unobtainable ones. Client side only, other players cannot see them."
				},
				new ButtonInfo
				{
					buttonText = "Always Guardian",
					method = new Action(Overpowered.AlwaysGuardian),
					disableMethod = new Action(Movement.EnableRig),
					toolTip = "Makes you always the guardian."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Protector",
					method = new Action(Overpowered.GuardianProtector),
					toolTip = "Pushes people away from the guardian moon if they try to approach it."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Grab Gun",
					method = new Action(Overpowered.GuardianGrabGun),
					toolTip = "Grabs whoever your hand desires if you're the guardian."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Grab All <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Overpowered.GuardianGrabAll),
					toolTip = "Grabs everyone in the room if you're the guardian."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Release Gun",
					method = new Action(Overpowered.GuardianReleaseGun),
					toolTip = "Releases whoever your hand desires if you're the guardian."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Release All <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Overpowered.GuardianReleaseAll),
					toolTip = "Releases everyone in the room if you're the guardian."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Fling Gun",
					method = new Action(Overpowered.GuardianFlingGun),
					toolTip = "Flings whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Fling All <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Overpowered.GuardianFlingAll),
					toolTip = "Flings everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Bring Gun",
					method = new Action(Overpowered.GuardianBringGun),
					toolTip = "Brings whoever your hand desires towards you."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Bring All <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Overpowered.GuardianBringAll),
					toolTip = "Brings everyone in the room towards you."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Bring All Gun",
					method = new Action(Overpowered.GuardianBringAllGun),
					toolTip = "Brings everyone in the room towards wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Bring Away Gun",
					method = new Action(Overpowered.GuardianBringAwayGun),
					toolTip = "Brings whoever your hand desires towards you."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Bring Away All <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Overpowered.GuardianBringAwayAll),
					toolTip = "Brings everyone in the room towards you."
				},
				new ButtonInfo
				{
					buttonText = "Bring Away All Gun",
					method = new Action(Overpowered.GuardianBringAwayAllGun),
					toolTip = "Brings everyone in the room towards wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Anti Stump",
					method = new Action(Overpowered.GuardianAntiStump),
					toolTip = "Anyone who gets too close to the stump entrance will be launched away."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Orbit All <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Overpowered.GuardianOrbitAll),
					toolTip = "Orbits everyone in the room around you."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Punch Mod",
					method = new Action(Overpowered.GuardianPunchMod),
					toolTip = "Flings people when you punch them."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Boxing",
					method = new Action(Overpowered.GuardianBoxing),
					toolTip = "Lets everyone in the room punch eachother."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Give Fly Gun",
					method = new Action(Overpowered.GuardianGiveFlyGun),
					toolTip = "Gives whoever you want fly when they hold their right thumb down."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Give Fly All",
					method = new Action(Overpowered.GuardianGiveFlyAll),
					toolTip = "Gives everyone in the room fly when they hold their right thumb down."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Spaz Player Gun",
					method = new Action(Overpowered.GuardianSpazPlayerGun),
					toolTip = "Spazzes out whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Spaz All Players <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Overpowered.GuardianSpazAllPlayers),
					toolTip = "Spazzes out everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Effect Spam Hands <color=grey>[</color><color=green>G</color><color=grey>]</color>",
					method = new Action(Overpowered.GuardianEffectSpamHands),
					toolTip = "Spawns effects when holding <color=green>grip</color>."
				},
				new ButtonInfo
				{
					buttonText = "Effect Spam Gun",
					method = new Action(Overpowered.GuardianEffectSpamGun),
					overlapText = "Guardian Effect Spam Gun",
					toolTip = "Spawns effects wherever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Freeze Gun",
					method = new Action(Overpowered.GuardianPhysicalFreezeGun),
					toolTip = "Freezes whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Guardian Freeze All <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Overpowered.GuardianPhysicalFreezeAll),
					toolTip = "Freezes everyone in the room when holding <color=green>trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Force Grab",
					method = delegate()
					{
						Overpowered.ForceGrab(VRRig.LocalRig.transform.position);
					},
					toolTip = "Attempts to grab the hand of anyone who presses their grips."
				},
				new ButtonInfo
				{
					buttonText = "Force Grab Gun",
					postMethod = new Action(Overpowered.ForceGrabGun),
					disableMethod = delegate()
					{
						VRRig.LocalRig.enabled = true;
					},
					toolTip = "Forcibly grab whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Fling on Grab",
					method = new Action(Overpowered.FlingOnGrab),
					toolTip = "Grab a player's hand and they get flung across the map off your body."
				},
				new ButtonInfo
				{
					buttonText = "Give Fly on Grab",
					method = new Action(Overpowered.GiveFlyOnGrab),
					toolTip = "When someone is holding you, they can fly by pressing their trigger."
				},
				new ButtonInfo
				{
					buttonText = "Anti Report <color=grey>[</color><color=green>Fling</color><color=grey>]</color>",
					method = new Action(Overpowered.AntiReportFling),
					toolTip = "Flings whoever tries to report you."
				},
				new ButtonInfo
				{
					buttonText = "Grab Fling Gun",
					enableMethod = delegate()
					{
						Overpowered.GrabStatus = true;
					},
					postMethod = new Action(Overpowered.GrabFlingGun),
					disableMethod = delegate()
					{
						Overpowered.GrabStatus = false;
						Overpowered.ReleaseGrabFling();
					},
					toolTip = "Shoot whoever you want with the gun, then hold <color=green>grip</color>. Grabs their hand, holds it for a second, then launches them."
				},
				new ButtonInfo
				{
					buttonText = "Grab Fling All",
					enableMethod = delegate()
					{
						Overpowered.GrabStatus = true;
					},
					postMethod = new Action(Overpowered.GrabFlingAll),
					disableMethod = delegate()
					{
						Overpowered.GrabStatus = false;
						Overpowered.ReleaseGrabFling();
					},
					toolTip = "Hold <color=green>grip</color> to grab every hand in the room, hold for a second, then launch everyone."
				},
				new ButtonInfo
				{
					buttonText = "Grab Bring Player Gun",
					enableMethod = delegate()
					{
						Overpowered.GrabStatus = true;
					},
					postMethod = new Action(Overpowered.BringPlayerGun),
					disableMethod = delegate()
					{
						Overpowered.GrabStatus = false;
					},
					toolTip = "Tries to bring whoever your hand desires to you."
				},
				new ButtonInfo
				{
					buttonText = "Grab Bring All Players",
					enableMethod = delegate()
					{
						Overpowered.GrabStatus = true;
					},
					postMethod = new Action(Overpowered.BringAllPlayers),
					disableMethod = delegate()
					{
						Overpowered.GrabStatus = false;
					},
					toolTip = "Tries to bring everyone in the room to you."
				},
				new ButtonInfo
				{
					buttonText = "Grab Push Player Gun",
					enableMethod = delegate()
					{
						Overpowered.GrabStatus = true;
					},
					postMethod = new Action(Overpowered.PushPlayerGun),
					disableMethod = delegate()
					{
						Overpowered.GrabStatus = false;
					},
					toolTip = "Tries to push whoever your hand desires away from you."
				},
				new ButtonInfo
				{
					buttonText = "Lag Gun",
					method = new Action(Overpowered.LagGun),
					toolTip = "Lags whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Lag All",
					method = new Action(Overpowered.LagAll),
					toolTip = "Lags everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Lag Aura",
					method = new Action(Overpowered.LagAura),
					toolTip = "Lags players nearby."
				},
				new ButtonInfo
				{
					buttonText = "Lag On Touch",
					method = new Action(Overpowered.LagOnTouch),
					toolTip = "Lags whoever you touch."
				},
				new ButtonInfo
				{
					buttonText = "Server Mute All",
					method = new Action(Overpowered.ServerMuteAll),
					toolTip = "Mutes everyone in the server."
				},
				new ButtonInfo
				{
					buttonText = "Deafen Gun",
					method = new Action(Overpowered.DeafenGun),
					toolTip = "Makes whoever your hand deseries not be able to hear anyone else."
				},
				new ButtonInfo
				{
					buttonText = "Deafen All",
					method = new Action(Overpowered.DeafenAll),
					toolTip = "Makes everyone not be able to hear anyone except you."
				},
				new ButtonInfo
				{
					buttonText = "Anti Report <color=grey>[</color><color=green>Lag</color><color=grey>]</color>",
					method = new Action(Overpowered.AntiReportLag),
					toolTip = "Lags whoever tries to report you."
				},
				new ButtonInfo
				{
					buttonText = "Lock Room",
					method = delegate()
					{
						Overpowered.SetRoomStatus(false);
					},
					isTogglable = false,
					toolTip = "Locks the room so no one else can join."
				},
				new ButtonInfo
				{
					buttonText = "Unlock Room",
					method = delegate()
					{
						Overpowered.SetRoomStatus(true);
					},
					isTogglable = false,
					toolTip = "Unlocks the room so anyone can join."
				},
				new ButtonInfo
				{
					buttonText = "Spy Room",
					enableMethod = delegate()
					{
						Overpowered.CreatePeerBase();
					},
					disableMethod = delegate()
					{
						Overpowered.UnloadPeerBase();
					},
					toolTip = "Allows you to hear people whilst being disconnected from the room."
				},
				new ButtonInfo
				{
					buttonText = "Transparent Rig",
					enableMethod = new Action(Overpowered.TransparentRig),
					disableMethod = delegate()
					{
						Overpowered.SetTransparent(false, null);
					},
					toolTip = "Makes your rig's material completely see through."
				},
				new ButtonInfo
				{
					buttonText = "Instant Party",
					method = new Action(Fun.InstantParty),
					toolTip = "Makes parties form instantly, instead of having to wait a couple of seconds."
				},
				new ButtonInfo
				{
					buttonText = "Leave Party",
					method = delegate()
					{
						FriendshipGroupDetection.Instance.LeaveParty();
					},
					isTogglable = false,
					toolTip = "Leaves the party, incase you can't pull off the string."
				},
				new ButtonInfo
				{
					buttonText = "Party Break Network Triggers",
					method = new Action(Overpowered.PartyBreakNetworkTriggers),
					toolTip = "Breaks the network triggers for anyone in your party."
				},
				new ButtonInfo
				{
					buttonText = "Break Audio Gun",
					method = new Action(Overpowered.BreakAudioGun),
					toolTip = "Attempts to break the audio of whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Break Audio All <color=grey>[</color><color=green>T</color><color=grey>]</color>",
					method = new Action(Overpowered.BreakAudioAll),
					toolTip = "Attempts to break everyone's audio when holding trigger."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Soundboard",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Fun Mods";
					},
					isTogglable = false,
					toolTip = "Returns you back to the fun mods.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Favorite Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Menu Presets",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Menu Settings";
					},
					isTogglable = false,
					toolTip = "Returns to the settings for the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Legitimate Preset",
					method = new Action(Presets.LegitimatePreset),
					isTogglable = false,
					toolTip = "Enables a bunch of mods that make it impossible to mod check you."
				},
				new ButtonInfo
				{
					buttonText = "Performance Preset",
					method = new Action(Presets.PerformancePreset),
					isTogglable = false,
					toolTip = "Enables some mods that attempt to maximize your FPS as much as possible."
				},
				new ButtonInfo
				{
					buttonText = "Safety Preset",
					method = new Action(Presets.SafetyPreset),
					isTogglable = false,
					toolTip = "Enables some mods that attempt to keep you as safe as possible."
				},
				new ButtonInfo
				{
					buttonText = "Ghost Preset",
					method = new Action(Presets.GhostPreset),
					isTogglable = false,
					toolTip = "Enables a bunch of mods that are commonly used for ghost trolling."
				},
				new ButtonInfo
				{
					buttonText = "Save Custom Preset 1",
					method = delegate()
					{
						Presets.SaveCustomPreset(1);
					},
					isTogglable = false,
					toolTip = "Saves a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Load Custom Preset 1",
					method = delegate()
					{
						Presets.LoadCustomPreset(1);
					},
					isTogglable = false,
					toolTip = "Loads a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Save Custom Preset 2",
					method = delegate()
					{
						Presets.SaveCustomPreset(2);
					},
					isTogglable = false,
					toolTip = "Saves a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Load Custom Preset 2",
					method = delegate()
					{
						Presets.LoadCustomPreset(2);
					},
					isTogglable = false,
					toolTip = "Loads a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Save Custom Preset 3",
					method = delegate()
					{
						Presets.SaveCustomPreset(3);
					},
					isTogglable = false,
					toolTip = "Saves a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Load Custom Preset 3",
					method = delegate()
					{
						Presets.LoadCustomPreset(3);
					},
					isTogglable = false,
					toolTip = "Loads a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Save Custom Preset 4",
					method = delegate()
					{
						Presets.SaveCustomPreset(4);
					},
					isTogglable = false,
					toolTip = "Saves a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Load Custom Preset 4",
					method = delegate()
					{
						Presets.LoadCustomPreset(4);
					},
					isTogglable = false,
					toolTip = "Loads a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Save Custom Preset 5",
					method = delegate()
					{
						Presets.SaveCustomPreset(5);
					},
					isTogglable = false,
					toolTip = "Saves a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Load Custom Preset 5",
					method = delegate()
					{
						Presets.LoadCustomPreset(5);
					},
					isTogglable = false,
					toolTip = "Loads a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Save Custom Preset 6",
					method = delegate()
					{
						Presets.SaveCustomPreset(6);
					},
					isTogglable = false,
					toolTip = "Saves a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Load Custom Preset 6",
					method = delegate()
					{
						Presets.LoadCustomPreset(6);
					},
					isTogglable = false,
					toolTip = "Loads a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Save Custom Preset 7",
					method = delegate()
					{
						Presets.SaveCustomPreset(7);
					},
					isTogglable = false,
					toolTip = "Saves a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Load Custom Preset 7",
					method = delegate()
					{
						Presets.LoadCustomPreset(7);
					},
					isTogglable = false,
					toolTip = "Loads a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Save Custom Preset 8",
					method = delegate()
					{
						Presets.SaveCustomPreset(8);
					},
					isTogglable = false,
					toolTip = "Saves a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Load Custom Preset 8",
					method = delegate()
					{
						Presets.LoadCustomPreset(8);
					},
					isTogglable = false,
					toolTip = "Loads a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Save Custom Preset 9",
					method = delegate()
					{
						Presets.SaveCustomPreset(9);
					},
					isTogglable = false,
					toolTip = "Saves a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Load Custom Preset 9",
					method = delegate()
					{
						Presets.LoadCustomPreset(9);
					},
					isTogglable = false,
					toolTip = "Loads a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Save Custom Preset 10",
					method = delegate()
					{
						Presets.SaveCustomPreset(10);
					},
					isTogglable = false,
					toolTip = "Saves a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Load Custom Preset 10",
					method = delegate()
					{
						Presets.LoadCustomPreset(10);
					},
					isTogglable = false,
					toolTip = "Loads a custom preset."
				},
				new ButtonInfo
				{
					buttonText = "Quick Start Mods",
					method = new Action(Presets.SimplePreset),
					isTogglable = false,
					toolTip = "Enables some mods that attempt to improve your experience using the menu."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Advantage Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Returns you back to the settings menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Instant Tag",
					enableMethod = delegate()
					{
						Advantages.instantTag = false;
					},
					disableMethod = delegate()
					{
						Advantages.instantTag = true;
					},
					toolTip = "Makes the tag mods visibly teleport to the player instead of instantly tagging them."
				},
				new ButtonInfo
				{
					buttonText = "Obnoxious Tag",
					toolTip = "Makes the tag mods more obnoxious. Instead of hiding in the ground, you teleport around the player like crazy."
				},
				new ButtonInfo
				{
					buttonText = "Prettier Visualize",
					toolTip = "Makes the visualizers look prettier."
				},
				new ButtonInfo
				{
					buttonText = "Visualize Tag Aura",
					toolTip = "Visualizes the distance threshold for the tag aura."
				},
				new ButtonInfo
				{
					buttonText = "Visualize Tag Reach",
					toolTip = "Visualizes the distance threshold for the tag reach."
				},
				ButtonHelper.Create("ctaRange", () => Advantages.TagAuraRangeNames, Advantages.tagAuraIndex, new Action<int>(Advantages.ApplyTagAuraRange), "Changes the range of the tag aura mods.", false, "Change Tag Aura Range", null),
				ButtonHelper.Create("ctrRange", () => Advantages.TagReachDistanceNames, Advantages.tagRangeIndex, new Action<int>(Advantages.ApplyTagReachDistance), "Changes the range of the tag reach mods.", false, "Change Tag Reach Distance", null),
				new ButtonInfo
				{
					buttonText = "Fake Lag Others",
					toolTip = "Makes fake lag affect other players' rigs."
				},
				new ButtonInfo
				{
					buttonText = "Disable Fake Lag Self",
					toolTip = "Excludes yourself from fake lag."
				},
				ButtonHelper.CreateNumeric("Change Fake Lag Strength", 0, 20, Movement.fakeLagDelayIndex, new Action<int>(Movement.ApplyFakeLagStrength), (int v) => v.ToString(), "Changes the ping of the \"Fake Lag\" mod.", false, null, null, null, true)
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Visual Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Returns you back to the settings menu.",
					legal = true
				},
				ButtonHelper.CreateNumeric("Change Performance Visuals Step", 0, 10, Visuals.PerformanceModeStepIndex, new Action<int>(Visuals.ApplyPerformanceModeVisualStep), (int v) => ((float)v / 10f).ToString(), "Changes the time between rendering visual mods.", true, null, null, null, true),
				new ButtonInfo
				{
					buttonText = "Performance Visuals",
					enableMethod = delegate()
					{
						Visuals.PerformanceVisuals = true;
					},
					disableMethod = delegate()
					{
						Visuals.PerformanceVisuals = false;
					},
					toolTip = "Makes visual mods render less often, to increase performange and decrease memory usage.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Short Breadcrumbs",
					toolTip = "Shortens the length of the breadcrumbs.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Follow Menu Theme",
					toolTip = "Makes visual mods match the theme of the menu, rather than the color of the player.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Follow Player Colors",
					toolTip = "Makes the infection tracers appear their normal color instead of orange for tagged players.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Transparent Theme",
					overlapText = "Transparent Visuals",
					toolTip = "Makes visual mods transparent.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Nametag Chams",
					enableMethod = delegate()
					{
						Visuals.nameTagChams = true;
					},
					disableMethod = delegate()
					{
						Visuals.nameTagChams = false;
					},
					toolTip = "Make name tags show through objects.",
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Anchor Name Tags",
					enableMethod = delegate()
					{
						Visuals.anchorNameTag = true;
					},
					disableMethod = delegate()
					{
						Visuals.anchorNameTag = false;
					},
					toolTip = "Anchors nametags to the player's rig instead of the head.",
					legal = true,
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Show Self Nametag",
					enableMethod = delegate()
					{
						Visuals.selfNameTag = true;
					},
					disableMethod = delegate()
					{
						Visuals.selfNameTag = false;
					},
					toolTip = "Makes all the name tag mods render for you as well.",
					legal = true,
					undetected = true
				},
				new ButtonInfo
				{
					buttonText = "Hidden on Camera",
					overlapText = "Streamer Mode Visuals",
					toolTip = "Makes visual mods only render on VR."
				},
				new ButtonInfo
				{
					buttonText = "Hidden Labels",
					overlapText = "Streamer Mode Labels",
					toolTip = "Makes label mods only render on VR."
				},
				new ButtonInfo
				{
					buttonText = "Thin Tracers",
					toolTip = "Makes the tracers thinner.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Smooth Lines",
					enableMethod = delegate()
					{
						Main.smoothLines = true;
					},
					disableMethod = delegate()
					{
						Main.smoothLines = false;
					},
					toolTip = "Makes every line generated by the menu have smooth ends.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Show Cosmetics",
					overlapText = "Show Cosmetics on Chams",
					toolTip = "If enabled, the cosmetics will also show through walls."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Admin Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Console Assets",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Admin Console Assets";
					},
					isTogglable = false,
					toolTip = "Opens the admin console cosmetic props.",
					legal = true,
					adminOnly = true
				},
				new ButtonInfo
				{
					buttonText = "Admin Kick Gun (Lightning)",
					method = new Action(Experimental.AdminKickGun),
					toolTip = "Kicks whoever your hand desires with lightning if they are using the console menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Admin Kick All",
					method = new Action(Experimental.AdminKickAll),
					isTogglable = false,
					toolTip = "Kicks everyone using the console menu with lightning.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "NotifLabel",
					overlapText = "No Notification Set",
					label = true,
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Set Notification",
					isTogglable = false,
					method = new Action(Experimental.GetTargetNotification),
					toolTip = "Sets the text used by the console notify gun.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Admin Notify Gun",
					method = new Action(Experimental.NotifyGun),
					toolTip = "Shows a Sotion console notification on whoever your hand desires.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Admin Notify All",
					method = new Action(Experimental.NotifyAll),
					isTogglable = false,
					toolTip = "Shows a Sotion console notification on everyone using the console menu.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Enabled Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Search",
					method = new Action(Settings.Search),
					isTogglable = false,
					toolTip = "Lets you search for specific mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Global Return",
					method = new Action(Settings.GlobalReturn),
					isTogglable = false,
					toolTip = "Returns you to the previous category.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Info Screen",
					method = new Action(Settings.Debug),
					enableMethod = new Action(Settings.ShowDebug),
					disableMethod = new Action(Settings.HideDebug),
					toolTip = "Shows game and modding related information.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Donate Button",
					method = delegate()
					{
						NotificationManager.ClearAllNotifications();
						Main.acceptedDonations = true;
						File.WriteAllText("SeralythReborn/SeralythReborn_HideDonationButton.txt", "true");
						Main.Prompt("If you like this menu and would like to support, you should join our Patreon! ", delegate
						{
							Process.Start("https://patreon.com/Seralyth");
						}, null, "Yes", "No");
					},
					isTogglable = false,
					toolTip = "An advertisement for SeralythReborn's Patreon.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Update Button",
					method = delegate()
					{
						Main.UpdatePrompt(null);
					},
					isTogglable = false,
					toolTip = "Prompts you to update the menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Accept Prompt",
					method = delegate()
					{
						NotificationManager.ClearAllNotifications();
						if (Main.inTextInput)
						{
							Settings.DestroyKeyboard();
						}
						Action acceptAction = Main.CurrentPrompt.AcceptAction;
						if (acceptAction != null)
						{
							acceptAction();
						}
						Settings.StopCurrentPrompt();
					},
					isTogglable = false,
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Decline Prompt",
					method = delegate()
					{
						NotificationManager.ClearAllNotifications();
						if (Main.inTextInput)
						{
							Settings.DestroyKeyboard();
						}
						Action declineAction = Main.CurrentPrompt.DeclineAction;
						if (declineAction != null)
						{
							declineAction();
						}
						Settings.StopCurrentPrompt();
					},
					isTogglable = false,
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Sound Library",
					method = delegate()
					{
						Sound.LoadSoundboard(true);
					},
					isTogglable = false,
					toolTip = "Returns you back to the soundboard.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Experimental Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Safe Restart Game",
					enableMethod = delegate()
					{
						Experimental.restartDelay = Time.time;
						Experimental.restartIndex = 0;
					},
					method = new Action(Experimental.SafeRestartGame),
					toolTip = "Restarts Gorilla Tag, saving room and position data.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Fix Broken Buttons",
					method = new Action(Experimental.FixDuplicateButtons),
					isTogglable = false,
					toolTip = "Fixes any duplicate or broken buttons.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Get Sound Data",
					method = new Action(Experimental.DumpSoundData),
					isTogglable = false,
					toolTip = "Dumps the hand tap sounds to a file.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Get Cosmetic Data",
					method = new Action(Experimental.DumpCosmeticData),
					isTogglable = false,
					toolTip = "Dumps the cosmetics and their data to a file.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Get Decryptable Cosmetic Data",
					method = new Action(Experimental.DecryptableCosmeticData),
					isTogglable = false,
					toolTip = "Dumps the cosmetics and their data to a easily decryptable file for databases.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Get RPC Data",
					method = new Action(Experimental.DumpRPCData),
					isTogglable = false,
					toolTip = "Dumps the data of every RPC to a file.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Copy Custom Gamemode Script",
					method = new Action(Experimental.CopyCustomGamemodeScript),
					isTogglable = false,
					toolTip = "Copies the Lua script source code of the current custom map being played."
				},
				new ButtonInfo
				{
					buttonText = "Copy Custom Map ID",
					method = new Action(Experimental.CopyCustomMapID),
					isTogglable = false,
					toolTip = "Copies the map ID of the current custom map being played."
				},
				new ButtonInfo
				{
					buttonText = "Better FPS Boost",
					enableMethod = new Action(Experimental.BetterFPSBoost),
					disableMethod = new Action(Experimental.DisableBetterFPSBoost),
					toolTip = "Makes everything one color, boosting your FPS."
				},
				new ButtonInfo
				{
					buttonText = "Disorganize Menu",
					method = new Action(Settings.DisorganizeMenu),
					isTogglable = false,
					toolTip = "Disorganizes the entire menu. This cannot be undone."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Safety Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Returns you back to the settings menu.",
					legal = true
				},
				ButtonHelper.Create("Change Anti Report Distance", () => Safety.AntiReportRangeNames, Safety.antiReportRangeIndex, new Action<int>(Safety.ApplyAntiReportRange), "Changes the distance threshold for the anti report mods.", false, null, null),
				ButtonHelper.CreateNumeric("Change FPS Spoof Value", 1, 28, Safety.fpsSpoofValue / 5, new Action<int>(Safety.ApplyFPSSpoofValue), (int v) => (v * 5).ToString(), "Changes the target FPS for the FPS Spoof mod.", false, null, null, null, true),
				ButtonHelper.CreateNumeric("Change Ping Spoof Value", 1, 100, Safety.pingSpoofValue / 100, new Action<int>(Safety.ApplyPingSpoofValue), (int v) => (v * 100).ToString(), "Changes the target ping for the Ping Spoof mod.", false, null, null, null, true),
				new ButtonInfo
				{
					buttonText = "Hide Anti Cheat Report Reasons",
					enableMethod = delegate()
					{
						AntiCheatPatches.SendReportPatch.AntiCheatReasonHide = true;
					},
					disableMethod = delegate()
					{
						AntiCheatPatches.SendReportPatch.AntiCheatReasonHide = false;
					},
					toolTip = "Hides the reason for Show Anti Cheat Reports."
				},
				new ButtonInfo
				{
					buttonText = "Visualize Anti Report",
					method = new Action(Safety.VisualizeAntiReport),
					toolTip = "Visualizes the distance threshold for the anti report mods."
				},
				new ButtonInfo
				{
					buttonText = "Smart Anti Report",
					enableMethod = new Action(Safety.EnableSmartAntiReport),
					disableMethod = new Action(Safety.DisableSmartAntiReport),
					toolTip = "Makes the anti report mods only activate in non-modded public lobbies."
				},
				new ButtonInfo
				{
					buttonText = "Anti Mute",
					enableMethod = delegate()
					{
						Safety.antiMute = true;
					},
					disableMethod = delegate()
					{
						Safety.antiMute = false;
					},
					toolTip = "Includes the mute button with the anti report mods."
				}
			},
			new ButtonInfo[0],
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Soundboard Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Returns you back to the settings menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Legacy Soundboard",
					enableMethod = delegate()
					{
						Sound.LegacySoundboard = true;
						Sound.CachedButtons.Clear();
					},
					disableMethod = delegate()
					{
						Sound.LegacySoundboard = false;
						Sound.CachedButtons.Clear();
					},
					toolTip = "Enables the legacy soundboard system."
				},
				new ButtonInfo
				{
					buttonText = "Loop Sounds",
					enableMethod = delegate()
					{
						Sound.LoopAudio = true;
					},
					disableMethod = delegate()
					{
						Sound.LoopAudio = false;
					},
					toolTip = "Makes sounds loop forever until stopped."
				},
				new ButtonInfo
				{
					buttonText = "Overlap Sounds",
					enableMethod = delegate()
					{
						Sound.OverlapAudio = true;
					},
					disableMethod = delegate()
					{
						Sound.OverlapAudio = false;
					},
					toolTip = "Makes it so you can play sounds over and over again, making them overlap eachother."
				},
				ButtonHelper.Create("Sound Bindings", () => Sound.BindModeNames, Sound.BindMode, new Action<int>(Sound.ApplySoundBindings), "Changes the button used to play sounds on the soundboard.", false, null, null),
				ButtonHelper.CreateNumeric("Change Soundboard Volume", 0, 100, Mathf.RoundToInt(Fun.soundboardVolumeIndex / 0.05f), new Action<int>(Fun.ApplySoundboardVolume), (int v) => ((float)v * 0.05f).ToString(), "Changes the volume of your sounds.", false, "Change Default Soundboard Volume", null, null, true),
				ButtonHelper.CreateNumeric("Change Soundboard Speed", 0, 100, Mathf.RoundToInt(Fun.soundboardSpeedIndex / 0.05f), new Action<int>(Fun.ApplySoundboardSpeed), (int v) => ((float)v * 0.05f).ToString(), "Changes the speed of your sounds.", false, "Change Default Soundboard Speed", null, null, true),
				new ButtonInfo
				{
					buttonText = "Disable Local Soundboard",
					enableMethod = delegate()
					{
						Sound.disableLocalSoundboard = true;
					},
					disableMethod = delegate()
					{
						Sound.disableLocalSoundboard = false;
					},
					toolTip = "Decides if you should hear your own soundboards or not."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Overpowered Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Returns you back to the settings menu."
				},
				new ButtonInfo
				{
					buttonText = "Graphic Punch Mod",
					toolTip = "Spawns blood projectiles when hitting other players with the allowed punch mods."
				},
				ButtonHelper.Create("Change Lag Power", () => Overpowered.LagPowerNames, Overpowered.lagIndex, new Action<int>(Overpowered.ApplyLagPower), "Changes the power of the lag mods.", false, null, null),
				ButtonHelper.Create("Change Lag Type", () => Overpowered.LagTypeNames, Overpowered.lagTypeIndex, new Action<int>(Overpowered.ApplyLagType), "Changes the method used to lag players.", false, null, null),
				ButtonHelper.Create("Master Visualization Type", () => Overpowered.VisualizationTypeNames, Overpowered.masterVisualizationType, new Action<int>(Overpowered.ApplyMasterVisualizationType), "Changes the indicator placed on the master client for mods that show one.", false, null, null),
				new ButtonInfo
				{
					buttonText = "Unlock on Crash",
					toolTip = "Unlocks the room when crashing someone. This makes the mod more powerful."
				},
				new ButtonInfo
				{
					buttonText = "Kick to Public",
					enableMethod = delegate()
					{
						Overpowered.kickToPublic = true;
					},
					disableMethod = delegate()
					{
						Overpowered.kickToPublic = false;
					},
					toolTip = "Makes the kick mods send the user to a public lobby. This allows for chaining of commands."
				},
				new ButtonInfo
				{
					buttonText = "Kick to Specific Room",
					enableMethod = new Action(Settings.KickToSpecificRoom),
					disableMethod = delegate()
					{
						Overpowered.specificRoom = null;
					},
					toolTip = "Makes the kick mods send the user to the specific room of your choice."
				},
				new ButtonInfo
				{
					buttonText = "Rejoin on Kick",
					enableMethod = delegate()
					{
						Overpowered.rejoinOnKick = true;
					},
					disableMethod = delegate()
					{
						Overpowered.rejoinOnKick = false;
					},
					toolTip = "Makes room based kick mods join the room you kicked the target in once they have been kicked."
				},
				new ButtonInfo
				{
					buttonText = "Fast Kick",
					enableMethod = delegate()
					{
						Important.instantCreate = true;
					},
					disableMethod = delegate()
					{
						Important.instantCreate = false;
					},
					toolTip = "Instantly creates a room instead of checking if one already exists."
				},
				new ButtonInfo
				{
					buttonText = "Kick Fix",
					enableMethod = delegate()
					{
						JoinPatch.enabled = true;
					},
					disableMethod = delegate()
					{
						JoinPatch.enabled = false;
					},
					toolTip = "Stops the super infection, virtual stump, and other kick mods from breaking."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Keybind Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Returns you back to the settings menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Non-Toggle Keybinds",
					enableMethod = delegate()
					{
						Main.ToggleBindings = false;
					},
					disableMethod = delegate()
					{
						Main.ToggleBindings = true;
					},
					toolTip = "Enables mods while holding down the button, instead of toggling them.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Overwrite Keybinds",
					enableMethod = delegate()
					{
						Main.OverwriteKeybinds = true;
					},
					disableMethod = delegate()
					{
						Main.OverwriteKeybinds = false;
					},
					toolTip = "Forces every button to be held down with keybinded mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Clear All Keybinds",
					method = new Action(Settings.ClearAllKeybinds),
					isTogglable = false,
					toolTip = "Enables mods while holding down the button, instead of toggling them.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Keybind A",
					enableMethod = delegate()
					{
						Settings.StartBind("A");
					},
					disableMethod = delegate()
					{
						Main.IsBinding = false;
					},
					toolTip = "Enables binding mode, letting you bind a mod to a button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Keybind B",
					enableMethod = delegate()
					{
						Settings.StartBind("B");
					},
					disableMethod = delegate()
					{
						Main.IsBinding = false;
					},
					toolTip = "Enables binding mode, letting you bind a mod to a button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Keybind X",
					enableMethod = delegate()
					{
						Settings.StartBind("X");
					},
					disableMethod = delegate()
					{
						Main.IsBinding = false;
					},
					toolTip = "Enables binding mode, letting you bind a mod to a button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Keybind Y",
					enableMethod = delegate()
					{
						Settings.StartBind("Y");
					},
					disableMethod = delegate()
					{
						Main.IsBinding = false;
					},
					toolTip = "Enables binding mode, letting you bind a mod to a button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Keybind Left Grip",
					enableMethod = delegate()
					{
						Settings.StartBind("LG");
					},
					disableMethod = delegate()
					{
						Main.IsBinding = false;
					},
					toolTip = "Enables binding mode, letting you bind a mod to a button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Keybind Right Grip",
					enableMethod = delegate()
					{
						Settings.StartBind("RG");
					},
					disableMethod = delegate()
					{
						Main.IsBinding = false;
					},
					toolTip = "Enables binding mode, letting you bind a mod to a button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Keybind Left Trigger",
					enableMethod = delegate()
					{
						Settings.StartBind("LT");
					},
					disableMethod = delegate()
					{
						Main.IsBinding = false;
					},
					toolTip = "Enables binding mode, letting you bind a mod to a button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Keybind Right Trigger",
					enableMethod = delegate()
					{
						Settings.StartBind("RT");
					},
					disableMethod = delegate()
					{
						Main.IsBinding = false;
					},
					toolTip = "Enables binding mode, letting you bind a mod to a button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Keybind Left Joystick",
					enableMethod = delegate()
					{
						Settings.StartBind("LJ");
					},
					disableMethod = delegate()
					{
						Main.IsBinding = false;
					},
					toolTip = "Enables binding mode, letting you bind a mod to a button.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Keybind Right Joystick",
					enableMethod = delegate()
					{
						Settings.StartBind("RJ");
					},
					disableMethod = delegate()
					{
						Main.IsBinding = false;
					},
					toolTip = "Enables binding mode, letting you bind a mod to a button.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Plugin Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Returns you back to the settings menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Reload Plugins",
					method = new Action(PluginManager.ReloadPlugins),
					isTogglable = false,
					toolTip = "Reloads all of your plugins.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Friends",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Loading...",
					label = true,
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Friend Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Returns you back to the settings menu.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Rig Networking",
					enableMethod = delegate()
					{
						FriendManager.RigNetworking = false;
					},
					disableMethod = delegate()
					{
						FriendManager.RigNetworking = true;
					},
					toolTip = "Disables the networking between friends when your rig is disabled.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Platform Networking",
					enableMethod = delegate()
					{
						FriendManager.PlatformNetworking = false;
					},
					disableMethod = delegate()
					{
						FriendManager.PlatformNetworking = true;
					},
					toolTip = "Disables the platform networking between friends.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Pinging",
					enableMethod = delegate()
					{
						FriendManager.Pinging = false;
					},
					disableMethod = delegate()
					{
						FriendManager.Pinging = true;
					},
					toolTip = "Disables the pinging feature between friends.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Messaging",
					enableMethod = delegate()
					{
						FriendManager.Messaging = false;
					},
					disableMethod = delegate()
					{
						FriendManager.Messaging = true;
					},
					toolTip = "Disables the message feature between friends.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Friend Sounds",
					enableMethod = delegate()
					{
						FriendManager.SoundEffects = false;
					},
					disableMethod = delegate()
					{
						FriendManager.SoundEffects = true;
					},
					toolTip = "Disables the sound effects in the friend system.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Invite Notifications",
					enableMethod = delegate()
					{
						FriendManager.InviteNotifications = false;
					},
					disableMethod = delegate()
					{
						FriendManager.InviteNotifications = true;
					},
					toolTip = "Disables the prompt and notification when getting an invite from a friend.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Preference Sharing",
					enableMethod = delegate()
					{
						FriendManager.PreferenceSharing = false;
					},
					disableMethod = delegate()
					{
						FriendManager.PreferenceSharing = true;
					},
					toolTip = "Disables the prompt and notification when a friend shares their preferences with you.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Physical Platforms",
					enableMethod = delegate()
					{
						FriendManager.PhysicalPlatforms = true;
					},
					disableMethod = delegate()
					{
						FriendManager.PhysicalPlatforms = false;
					},
					toolTip = "Allows networked platforms to be collided with between friends.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Fun Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Settings";
					},
					isTogglable = false,
					toolTip = "Returns you back to the settings menu.",
					legal = true
				},
				ButtonHelper.Create("Change Head Spin Speed", () => Fun.HeadSpinSpeedNames, Fun.headSpinIndex, new Action<int>(Fun.ApplyHeadSpinSpeed), "Changes the speed of the head spin mods.", false, null, null),
				ButtonHelper.CreateNumeric("Change Tinnitus Hertz", 0, 7, (Movement.targetHz - 4000) / 500, new Action<int>(Movement.ApplyTinnitusHz), (int v) => (4000 + v * 500).ToString(), "Changes the target hertz for the tinnitus mods.", false, null, null, null, true),
				new ButtonInfo
				{
					buttonText = "Zero Gravity Bugs",
					toolTip = "Removes the gravity from the bugs on the Bug Spam mod."
				},
				new ButtonInfo
				{
					buttonText = "Bug Colliders",
					toolTip = "Gives the bug colliders on the Bug Spam mod."
				},
				new ButtonInfo
				{
					buttonText = "Bouncy Bug",
					toolTip = "Makes the bug bounce off of surfaces if using the bug colliders setting on the Bug Spam mod."
				},
				ButtonHelper.CreateNumeric("Change Custom Quest Score", 0, 99999, Fun.targetQuestScore, new Action<int>(Fun.ApplyCustomQuestScore), (int v) => v.ToString(), "Changes the value of the \"Custom Quest Score\" mod.", false, null, null, null, true),
				ButtonHelper.CreateNumeric("Change Ranked Tier", 0, 2, Safety.rankIndex, new Action<int>(Safety.ApplyRankedTier), delegate(int v)
				{
					RankedProgressionManager.ERankedMatchmakingTier erankedMatchmakingTier = (RankedProgressionManager.ERankedMatchmakingTier)v;
					return erankedMatchmakingTier.ToString();
				}, "Changes the target tier for the matchmaking spoof mod.", false, "Change Matchmaking Tier", null, null, true),
				ButtonHelper.CreateNumeric("Change ELO Value", 0, 4000, 4000, delegate(int elo)
				{
					Safety.targetElo = elo;
				}, (int v) => v.ToString(), "Changes the target ELO for the badge spoof mod.", false, null, null, null, true),
				ButtonHelper.Create("Change Badge Tier", () => Safety.BadgeNames, Safety.targetBadge, new Action<int>(Safety.ApplyBadgeTier), "Changes the target tier for the badge spoof mod.", false, null, null),
				ButtonHelper.CreateNumeric("Change Target FOV", 0, 36, Fun.targetFOV / 5, new Action<int>(Fun.ApplyTargetFOV), (int v) => (v * 5).ToString(), "Changes the target field of view for the \"Camera FOV\" mod.", true, null, null, null, true),
				ButtonHelper.CreateNumeric("Knockback Multiplication Amount", 0, 1280, Movement.multiplicationAmount, new Action<int>(Movement.ApplyMultiplicationAmount), (int v) => ((float)v / 10f).ToString(), "Adjusts how much your knockback is multiplied.", false, null, null, null, true),
				new ButtonInfo
				{
					buttonText = "Zero Gravity Blocks",
					toolTip = "Removes the gravity from the blocks."
				},
				new ButtonInfo
				{
					buttonText = "Random Block Type",
					toolTip = "Selects a random block when using block mods."
				},
				new ButtonInfo
				{
					buttonText = "No Random Position Grab",
					toolTip = "Disables the position randomization in the \"Grab All ### Blocks\" mods."
				},
				new ButtonInfo
				{
					buttonText = "No Random Rotation Grab",
					toolTip = "Disables the rotation randomization in the \"Grab All ### Blocks\" mods."
				},
				ButtonHelper.CreateNumeric("Change Block Delay", 1, 20, Fun.blockDebounceIndex, new Action<int>(Fun.ApplyBlockDelay), (int v) => ((float)v / 20f).ToString(), "Gives the blocks a delay before spawning.", false, null, null, null, true),
				ButtonHelper.CreateNumeric("Change Cycle Delay", 1, 4, Fun.cycleSpeedIndex, new Action<int>(Fun.ApplyCycleDelay), (int v) => ((float)v / 2f).ToString(), "Changes the delay on name cycle mods.", false, "Change Name Cycle Delay", null, null, true),
				new ButtonInfo
				{
					buttonText = "Entity Gravity",
					toolTip = "Gives gravity to any spawned entities in the ghost reactor or Super Infection gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Tinnitus Self",
					enableMethod = delegate()
					{
						Movement.tinnitusSelf = true;
					},
					disableMethod = delegate()
					{
						Movement.tinnitusSelf = false;
					},
					toolTip = "Be able to hear the loud beep the menu creates with this mod on. God save your ears."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Players",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Credits",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Kingofnetflix",
					method = delegate()
					{
						Process.Start("https://github.com/kingofnetflix");
					},
					isTogglable = false,
					toolTip = "Kingofnetflix is the creator of <b>SeralythReborn (Menu)</b>, and was a developer for ii's <b>Stupid</b> Menu."
				},
				new ButtonInfo
				{
					buttonText = "iiDk",
					method = delegate()
					{
						Process.Start("https://github.com/iiDk-the-actual");
					},
					isTogglable = false,
					toolTip = "iiDk is the creator of ii's <b>Stupid</b> Menu (which this menu is forked from), and was working on it since 2023. He was also the owner of ii's Stupid Mods. Both have shut down ever since 2/24/2026.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Twigcore",
					method = delegate()
					{
						Process.Start("https://github.com/Twigcore");
					},
					isTogglable = false,
					toolTip = "Twigcore is one of the main owners of Console, the admin system in the menu. He helps with asset ideas, moderate users, contributed to the menu, and much more."
				},
				new ButtonInfo
				{
					buttonText = "Cha554",
					method = delegate()
					{
						Process.Start("https://github.com/Cha554");
					},
					isTogglable = false,
					toolTip = "Cha554 helped me with the mod <b>Transparent Rig</b>."
				},
				new ButtonInfo
				{
					buttonText = "Joseph",
					method = delegate()
					{
						Process.Start("https://github.com/josephabyt");
					},
					isTogglable = false,
					toolTip = "Joseph has contributed to ii's <b>Stupid</b> Menu. He is the creator of many mods, like the debug screen, extenders, disable menu title, steam refund timer, and many more."
				},
				new ButtonInfo
				{
					buttonText = "DrPerky",
					method = delegate()
					{
						Process.Start("https://github.com/DrPerkyLegit");
					},
					isTogglable = false,
					toolTip = "DrPerky has contributed to ii's <b>Stupid</b> Menu. He helped me rewrite all of the visual mods."
				},
				new ButtonInfo
				{
					buttonText = "ShibaGT",
					method = delegate()
					{
						Process.Start("https://github.com/ShibaGT");
					},
					isTogglable = false,
					toolTip = "ShibaGT has contributed to ii's <b>Stupid</b> Menu. He gave me a coroutine manager, and created minor things for the menu."
				},
				new ButtonInfo
				{
					buttonText = "TestofficialXD",
					method = delegate()
					{
						Process.Start("https://github.com/TestofficialXD");
					},
					isTogglable = false,
					toolTip = "TestofficialXD has contributed to ii's <b>Stupid</b> Menu. He wrote the initial critter mods, and gave me the idea for Tag Sounds."
				},
				new ButtonInfo
				{
					buttonText = "Leetus",
					method = delegate()
					{
						Process.Start("https://github.com/leetus");
					},
					isTogglable = false,
					toolTip = "Leetus has contributed to ii's <b>Stupid</b> Menu. He made minor optimizations to mods in the menu."
				},
				new ButtonInfo
				{
					buttonText = "Graze",
					method = delegate()
					{
						Process.Start("https://github.com/The-Graze");
					},
					isTogglable = false,
					toolTip = "Graze gave me permission to use their color detection system and Media Control buttons."
				},
				new ButtonInfo
				{
					buttonText = "Zvbex",
					method = delegate()
					{
						Process.Start("https://guns.lol/zvbexisking");
					},
					isTogglable = false,
					toolTip = "Zvbex gave me permission to use their initial platform detection system."
				},
				new ButtonInfo
				{
					buttonText = "Shiny",
					method = delegate()
					{
						Process.Start("https://github.com/Shiny003");
					},
					isTogglable = false,
					toolTip = "Shiny gave me permission to use their PlayFab display name spoof patch."
				},
				new ButtonInfo
				{
					buttonText = "Will",
					method = delegate()
					{
						Process.Start("https://github.com/64will64");
					},
					isTogglable = false,
					toolTip = "64Will64 gave me the idea to make body rotation mods and the Low FPS Movement mod."
				},
				new ButtonInfo
				{
					buttonText = "KyleTheScientist",
					method = delegate()
					{
						Process.Start("https://github.com/KyleTheScientist");
					},
					isTogglable = false,
					toolTip = "KyleTheScientist gave me the idea to add \"Bark Fly\" to the menu and helped me create and use asset bundles.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Gorilla Dev",
					method = delegate()
					{
						Process.Start("https://github.com/GorillerDev");
					},
					isTogglable = false,
					toolTip = "Gorilla Dev gave me the idea to add \"Anti Report <color=grey>[</color><color=green>Oculus</color><color=grey>]</color>\" to the menu."
				},
				new ButtonInfo
				{
					buttonText = "EyeCantSee",
					method = delegate()
					{
						Process.Start("https://github.com/charlottebutson-pixel");
					},
					isTogglable = false,
					toolTip = "EyeCantSee has pushed minor optimizations and features to the menu."
				},
				new ButtonInfo
				{
					buttonText = "GPL v3",
					method = delegate()
					{
						Process.Start("https://www.gnu.org/licenses/gpl-3.0.html");
					},
					isTogglable = false,
					toolTip = "The GNU General Public License Version 3 is the license that my menu uses. It proveides a \"free, copyleft license for software and other kinds of works.\"",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Custom Map Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Fun Mods";
					},
					isTogglable = false,
					toolTip = "Returns you back to the fun mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "You have not loaded a map.",
					label = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Admin Mod Givers",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Admin Mods";
					},
					isTogglable = false,
					toolTip = "Returns you back to the Admin mods.",
					legal = true
				}
			},
			new ButtonInfo[0],
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Macros",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Movement Mods";
					},
					isTogglable = false,
					toolTip = "Returns you back to the movement mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Record <color=grey>[</color><color=green>LT</color><color=grey>]</color>",
					method = new Action(Movement.RecordMacro),
					toolTip = "Record your macros with your <color=green>left trigger</color>."
				},
				new ButtonInfo
				{
					buttonText = "Reload Macros",
					method = new Action(Movement.LoadMacros),
					isTogglable = false,
					toolTip = "Reloads your macros."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Detected Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Detected Lag Gun",
					overlapText = "Lag Gun",
					method = new Action(Detected.LagGun),
					detected = true,
					toolTip = "Lags whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Detected Lag All",
					overlapText = "Lag All",
					method = new Action(Detected.LagAll),
					detected = true,
					toolTip = "Lags everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Detected Lag Aura",
					overlapText = "Lag Aura",
					method = new Action(Detected.LagAura),
					detected = true,
					toolTip = "Lags players nearby you."
				},
				new ButtonInfo
				{
					buttonText = "Detected Lag On Touch",
					overlapText = "Lag On Touch",
					method = new Action(Detected.LagOnTouch),
					detected = true,
					toolTip = "Lags players that you touch."
				},
				new ButtonInfo
				{
					buttonText = "Detected Obliterate Gun",
					overlapText = "Obliterate Gun",
					method = new Action(Detected.ObliterateGun),
					detected = true,
					toolTip = "Mess up whoever your hand desires' game."
				},
				new ButtonInfo
				{
					buttonText = "Detected Obliterate All",
					overlapText = "Obliterate All",
					method = new Action(Detected.ObliterateAll),
					detected = true,
					toolTip = "Mess up everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Detected Mute Gun",
					overlapText = "Mute Gun",
					method = new Action(Detected.MuteGun),
					detected = true,
					toolTip = "Mutes whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Detected Mute All",
					overlapText = "Mute All",
					method = new Action(Detected.MuteAll),
					detected = true,
					toolTip = "Mutes everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Detected Mute Aura",
					overlapText = "Mute Aura",
					method = new Action(Detected.MuteAura),
					detected = true,
					toolTip = "Mutes players nearby you."
				},
				new ButtonInfo
				{
					buttonText = "Detected Mute On Touch",
					overlapText = "Mute On Touch",
					method = new Action(Detected.MuteOnTouch),
					detected = true,
					toolTip = "Mutes players that you touch."
				},
				new ButtonInfo
				{
					buttonText = "Detected Ghost Gun",
					overlapText = "Ghost Gun",
					method = new Action(Detected.GhostGun),
					detected = true,
					toolTip = "Freezes whoever your hand desires, making them a ghost."
				},
				new ButtonInfo
				{
					buttonText = "Detected Ghost All",
					overlapText = "Ghost All",
					method = new Action(Detected.GhostAll),
					isTogglable = false,
					detected = true,
					toolTip = "Freezes everyone, making them a ghost."
				},
				new ButtonInfo
				{
					buttonText = "Detected Ghost Aura",
					overlapText = "Ghost Aura",
					method = new Action(Detected.GhostAura),
					isTogglable = true,
					detected = true,
					toolTip = "Freezes nearby players, making them a ghost."
				},
				new ButtonInfo
				{
					buttonText = "Detected Ghost On Touch",
					overlapText = "Ghost On Touch",
					method = new Action(Detected.GhostOnTouch),
					detected = true,
					toolTip = "Freezes players you touch, making them a ghost."
				},
				new ButtonInfo
				{
					buttonText = "Detected Unghost Gun",
					overlapText = "Unghost Gun",
					method = new Action(Detected.UnghostGun),
					detected = true,
					toolTip = "Unfreezes whoever your hand desires, making them no longer a ghost."
				},
				new ButtonInfo
				{
					buttonText = "Detected Unghost All",
					overlapText = "Unghost All",
					method = new Action(Detected.UnghostAll),
					isTogglable = false,
					detected = true,
					toolTip = "Unfreezes everyone, making them no longer a ghost."
				},
				new ButtonInfo
				{
					buttonText = "Detected Unghost Aura",
					overlapText = "Unghost Aura",
					method = new Action(Detected.UnghostAura),
					isTogglable = true,
					detected = true,
					toolTip = "Unfreezes players nearby you, making them no longer a ghost."
				},
				new ButtonInfo
				{
					buttonText = "Detected Unghost On Touch",
					overlapText = "Unghost On Touch",
					method = new Action(Detected.UnghostOnTouch),
					detected = true,
					toolTip = "Unfreeze players that you touch, making them no longer a ghost."
				},
				new ButtonInfo
				{
					buttonText = "Detected Spam Ghost Gun",
					overlapText = "Spam Ghost Gun",
					method = delegate()
					{
						Detected.GhostGun();
						Detected.UnghostGun();
					},
					detected = true,
					toolTip = "Spam makes whoever your hand desires freeze and unfreeze again. Ghost and Unghost."
				},
				new ButtonInfo
				{
					buttonText = "Detected Spam Ghost All",
					overlapText = "Spam Ghost All",
					method = delegate()
					{
						Detected.GhostAll();
						Detected.UnghostAll();
					},
					isTogglable = false,
					detected = true,
					toolTip = "Spam makes everyone freeze and unfreeze again. Ghost and Unghost."
				},
				new ButtonInfo
				{
					buttonText = "Detected Spam Ghost Aura",
					overlapText = "Spam Ghost Aura",
					method = delegate()
					{
						Detected.GhostAura();
						Detected.UnghostAura();
					},
					isTogglable = true,
					detected = true,
					toolTip = "Spam makes players nearby freeze and unfreeze again. Ghost and Unghost."
				},
				new ButtonInfo
				{
					buttonText = "Detected Spam Ghost On Touch",
					overlapText = "Spam Ghost On Touch",
					method = delegate()
					{
						Detected.GhostOnTouch();
						Detected.UnghostOnTouch();
					},
					detected = true,
					toolTip = "Spam makes players you touch freeze and unfreeze again. Ghost and Unghost."
				},
				new ButtonInfo
				{
					buttonText = "Leaderboard Ghost",
					method = new Action(Detected.LeaderboardGhost),
					disableMethod = new Action(Detected.DisableLeaderboardGhost),
					detected = true,
					toolTip = "Ghosts players when you report them on the leaderboard."
				},
				new ButtonInfo
				{
					buttonText = "Leaderboard Mute",
					method = new Action(Detected.LeaderboardMute),
					detected = true,
					toolTip = "Mutes players when you mute them on the leaderboard."
				},
				new ButtonInfo
				{
					buttonText = "Detected Isolate Gun",
					overlapText = "Isolate Gun",
					method = new Action(Detected.IsolateGun),
					detected = true,
					toolTip = "Makes whoever your hand desires only be able to see you."
				},
				new ButtonInfo
				{
					buttonText = "Detected Isolate All",
					overlapText = "Isolate All",
					method = new Action(Detected.IsolateAll),
					isTogglable = false,
					detected = true,
					toolTip = "Makes everyone only be able to see you."
				},
				new ButtonInfo
				{
					buttonText = "Detected Isolate Aura",
					overlapText = "Isolate Aura",
					method = new Action(Detected.IsolateAura),
					detected = true,
					toolTip = "Makes players nearby only be able to see you."
				},
				new ButtonInfo
				{
					buttonText = "Detected Isolate On Touch",
					overlapText = "Isolate On Touch",
					method = new Action(Detected.IsolateOnTouch),
					detected = true,
					toolTip = "Players that you touch will only be able to see you."
				},
				new ButtonInfo
				{
					buttonText = "Detected Change Name Gun",
					overlapText = "Change Name Gun",
					enableMethod = new Action(Detected.PromptNameChange),
					method = new Action(Detected.ChangeNameGun),
					detected = true,
					toolTip = "Changes the name of whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Detected Change Name All",
					overlapText = "Change Name All",
					enableMethod = new Action(Detected.PromptNameChange),
					method = new Action(Detected.ChangeNameAll),
					detected = true,
					toolTip = "Changes the name of everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Detected Change Name Aura",
					overlapText = "Change Name Aura",
					enableMethod = new Action(Detected.PromptNameChange),
					method = new Action(Detected.ChangeNameAura),
					detected = true,
					toolTip = "Changes the name of whoever is near you."
				},
				new ButtonInfo
				{
					buttonText = "Detected Change Name On Touch",
					overlapText = "Change Name On Touch",
					enableMethod = new Action(Detected.PromptNameChange),
					method = new Action(Detected.ChangeNameOnTouch),
					detected = true,
					toolTip = "Changes the name of players that you touch."
				},
				new ButtonInfo
				{
					buttonText = "Detected Ban Gun",
					overlapText = "Ban Gun",
					method = new Action(Detected.BanGun),
					detected = true,
					toolTip = "Changes the name of whoever your hand desires to a banned name."
				},
				new ButtonInfo
				{
					buttonText = "Detected Ban All",
					overlapText = "Ban All",
					method = new Action(Detected.BanGun),
					detected = true,
					toolTip = "Changes the name of everyone in the room to a banned name."
				},
				new ButtonInfo
				{
					buttonText = "Detected Ban Aura",
					overlapText = "Ban Aura",
					method = new Action(Detected.BanAura),
					detected = true,
					toolTip = "Changes the name of whoever is near you to a banned name."
				},
				new ButtonInfo
				{
					buttonText = "Detected Ban On Touch",
					overlapText = "Ban On Touch",
					method = new Action(Detected.BanOnTouch),
					detected = true,
					toolTip = "Changes the name of players that you touch to a banned name."
				},
				new ButtonInfo
				{
					buttonText = "Bypass Mod Checkers Gun",
					method = new Action(Detected.BypassModCheckersGun),
					detected = true,
					toolTip = "Tells players using mod checkers that whoever your hand desires has no mods."
				},
				new ButtonInfo
				{
					buttonText = "Bypass Mod Checkers All",
					method = new Action(Detected.BypassModCheckersAll),
					isTogglable = false,
					detected = true,
					toolTip = "Tells players using mod checkers that no one has no mods."
				},
				new ButtonInfo
				{
					buttonText = "Bypass Mod Checkers Aura",
					method = new Action(Detected.BypassModCheckersAura),
					detected = true,
					toolTip = "Tells players using mod checkers that players nearby you have no mods."
				},
				new ButtonInfo
				{
					buttonText = "Bypass Mod Checkers On Touch",
					method = new Action(Detected.BypassModCheckersOnTouch),
					detected = true,
					toolTip = "Tells players using mod checkers that players you touch have no mods."
				},
				new ButtonInfo
				{
					buttonText = "Break Mod Checkers Gun",
					method = new Action(Detected.BreakModCheckersGun),
					detected = true,
					toolTip = "Tells players using mod checkers that whoever your hand desires has every mod."
				},
				new ButtonInfo
				{
					buttonText = "Break Mod Checkers All",
					method = new Action(Detected.BreakModCheckersAll),
					isTogglable = false,
					detected = true,
					toolTip = "Tells players using mod checkers that everyone has every mod."
				},
				new ButtonInfo
				{
					buttonText = "Break Mod Checkers Aura",
					method = new Action(Detected.BreakModCheckersAura),
					detected = true,
					toolTip = "Tells players using mod checkers that players nearby you have every mod."
				},
				new ButtonInfo
				{
					buttonText = "Break Mod Checkers On Touch",
					method = new Action(Detected.BreakModCheckersOnTouch),
					detected = true,
					toolTip = "Tells players using mod checkers that players you touch have every mod."
				},
				new ButtonInfo
				{
					buttonText = "Gamemode Include Gun",
					method = new Action(Detected.GamemodeIncludeGun),
					detected = true,
					toolTip = "Includes whoever your hand desires from the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Gamemode Include All",
					method = new Action(Detected.GamemodeIncludeAll),
					isTogglable = false,
					detected = true,
					toolTip = "Includes everyone from the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Gamemode Include Aura",
					method = new Action(Detected.GamemodeIncludeAura),
					detected = true,
					toolTip = "Includes players nearby you from the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Gamemode Include On Touch",
					method = new Action(Detected.GamemodeIncludeOnTouch),
					detected = true,
					toolTip = "Includes players you touch from the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Gamemode Exclude Gun",
					method = new Action(Detected.GamemodeExcludeGun),
					detected = true,
					toolTip = "Excludes whoever your hand desires from the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Gamemode Exclude All",
					method = new Action(Detected.GamemodeExcludeAll),
					isTogglable = false,
					detected = true,
					toolTip = "Excludes everyone from the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Gamemode Exclude Aura",
					method = new Action(Detected.GamemodeExcludeAura),
					detected = true,
					toolTip = "Excludes players nearby you from the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Gamemode Exclude On Touch",
					method = new Action(Detected.GamemodeExcludeOnTouch),
					detected = true,
					toolTip = "Excludes players you touch from the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Break Network Triggers",
					method = new Action(Detected.BreakNetworkTriggers),
					isTogglable = false,
					detected = true,
					toolTip = "Breaks the network triggers."
				},
				new ButtonInfo
				{
					buttonText = "Kick Network Triggers",
					method = new Action(Detected.KickNetworkTriggers),
					isTogglable = false,
					detected = true,
					toolTip = "Makes all network triggers kick you."
				},
				new ButtonInfo
				{
					buttonText = "Spaz Gamemode",
					method = new Action(Detected.SpazGamemode),
					detected = true,
					toolTip = "Rapidly changes the gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Break Gamemode",
					enableMethod = delegate()
					{
						Detected.BreakGamemode(true);
					},
					disableMethod = delegate()
					{
						Detected.BreakGamemode(false);
					},
					detected = true,
					toolTip = "Breaks the current gamemode."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to None",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.None);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to error/none."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to Count",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.Count);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to count."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to Casual",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.Casual);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to casual."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to Infection",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.Infection);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to infection."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to Competitive Infection",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.InfectionCompetitive);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to competitive infection."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to Super Infection",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.SuperInfect);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to super infection."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to Super Casual",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.SuperCasual);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to super casual."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to Hunt",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.HuntDown);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to hunt."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to Paintbrawl",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.Paintbrawl);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to paintbrawl."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to Ambush",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.Ambush);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to ambush."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to Ghost Tag",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.Ghost);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to ghost tag."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to Guardian",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.Guardian);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to guardian."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to Freeze Tag",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.FreezeTag);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to freeze tag."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to Prop Hunt",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.PropHunt);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to prop hunt."
				},
				new ButtonInfo
				{
					buttonText = "Change Gamemode to Custom",
					method = delegate()
					{
						Detected.ChangeGamemode(GameModeType.Custom);
					},
					isTogglable = false,
					detected = true,
					toolTip = "Changes the gamemode to custom."
				},
				new ButtonInfo
				{
					buttonText = "Detected Close Room",
					overlapText = "Close Room",
					enableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = (() => false);
					},
					method = new Action(Overpowered.CloseRoom),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					detected = true,
					toolTip = "Kicks everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Detected Kick All in Party",
					overlapText = "Party Send All",
					method = new Action(Overpowered.KickAllInParty),
					isTogglable = false,
					detected = true,
					toolTip = "Sends everyone in your party to a random room."
				},
				new ButtonInfo
				{
					buttonText = "Detected Ban All in Party",
					overlapText = "Party Ban All",
					method = new Action(Overpowered.BanAllInParty),
					isTogglable = false,
					detected = true,
					toolTip = "Sends everyone in your party to a bannable code."
				},
				new ButtonInfo
				{
					buttonText = "Detected Auto Party Kick",
					overlapText = "Auto Party Kick",
					method = new Action(Overpowered.AutoPartyKick),
					detected = true,
					toolTip = "When you party, you will automatically send everyone in your party to a random room."
				},
				new ButtonInfo
				{
					buttonText = "Detected Auto Party Ban",
					overlapText = "Auto Party Ban",
					method = new Action(Overpowered.AutoPartyBan),
					detected = true,
					toolTip = "When you party, you will automatically send everyone in your party to a bannable code."
				},
				new ButtonInfo
				{
					buttonText = "Detected Party Kick Gun",
					overlapText = "Party Kick Gun",
					method = new Action(Overpowered.PartyKickGun),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					detected = true,
					toolTip = "Kicks whoever your hand desires if they're in your party from the room."
				},
				new ButtonInfo
				{
					buttonText = "Detected Party Kick All",
					overlapText = "Party Kick All",
					method = new Action(Overpowered.PartyKickAll),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					detected = true,
					toolTip = "Kicks everyone in your party from the room."
				},
				new ButtonInfo
				{
					buttonText = "Detected Party Kick Aura",
					overlapText = "Party Kick Aura",
					method = new Action(Overpowered.PartyKickAura),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					detected = true,
					toolTip = "Kicks nearby party members from the room."
				},
				new ButtonInfo
				{
					buttonText = "Detected Party Kick On Touch",
					overlapText = "Party Kick On Touch",
					method = new Action(Overpowered.PartyKickOnTouch),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					detected = true,
					toolTip = "Kicks party members you touch from the room."
				},
				new ButtonInfo
				{
					buttonText = "Detected Delay Ban Gun",
					overlapText = "Delay Ban Gun",
					method = new Action(Overpowered.DelayBanGun),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					detected = true,
					toolTip = "Delay bans whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Detected Delay Ban All",
					overlapText = "Delay Ban All",
					enableMethod = new Action(Overpowered.DelayBanAll),
					disableMethod = delegate()
					{
						SerializePatch.OverrideSerialization = null;
					},
					detected = true,
					toolTip = "Delay bans everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Detected Stump Kick Gun",
					overlapText = "Stump Kick Gun",
					method = new Action(Overpowered.StumpKickGun),
					detected = true,
					toolTip = "Kicks whoever your hand desires if they are in stump."
				},
				new ButtonInfo
				{
					buttonText = "Detected Stump Kick All",
					overlapText = "Stump Kick All",
					method = new Action(Overpowered.StumpKickAll),
					isTogglable = false,
					detected = true,
					toolTip = "Kicks everyone in stump."
				},
				new ButtonInfo
				{
					buttonText = "Detected Elevator Kick Gun",
					overlapText = "Elevator Kick Gun",
					method = new Action(Overpowered.ElevatorKickGun),
					detected = true,
					toolTip = "Kicks whoever your hand desires if they are in the elevator."
				},
				new ButtonInfo
				{
					buttonText = "Detected Elevator Kick All",
					overlapText = "Elevator Kick All",
					method = new Action(Overpowered.ElevatorKickAll),
					isTogglable = false,
					detected = true,
					toolTip = "Kicks everyone in the elevator."
				},
				new ButtonInfo
				{
					buttonText = "Detected Elevator Kick Aura",
					overlapText = "Elevator Kick Aura",
					method = new Action(Overpowered.ElevatorKickAura),
					detected = true,
					toolTip = "Kicks players nearby you if they are in the elevator."
				},
				new ButtonInfo
				{
					buttonText = "Detected Elevator Kick On Touch",
					overlapText = "Elevator Kick On Touch",
					method = new Action(Overpowered.ElevatorKickOnTouch),
					detected = true,
					toolTip = "Kicks players you touch if they are in the elevator."
				},
				new ButtonInfo
				{
					buttonText = "Detected Grab Crash Gun",
					overlapText = "Grab Crash Gun",
					enableMethod = delegate()
					{
						Overpowered.GrabStatus = true;
					},
					postMethod = new Action(Overpowered.GrabCrashGun),
					disableMethod = delegate()
					{
						Overpowered.GrabStatus = false;
					},
					detected = true,
					toolTip = "Tries to crash whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Detected Grab Crash All",
					overlapText = "Grab Crash All",
					enableMethod = delegate()
					{
						Overpowered.GrabStatus = true;
					},
					postMethod = new Action(Overpowered.GrabCrashAll),
					disableMethod = delegate()
					{
						Overpowered.GrabStatus = false;
					},
					detected = true,
					toolTip = "Tries to crash everyone in the room."
				},
				new ButtonInfo
				{
					buttonText = "Detected Destroy Gun",
					overlapText = "Destroy Gun",
					method = new Action(Overpowered.DestroyGun),
					detected = true,
					toolTip = "Block new players from seeing whoever your hand desires."
				},
				new ButtonInfo
				{
					buttonText = "Detected Destroy All",
					overlapText = "Destroy All",
					method = new Action(Overpowered.DestroyAll),
					isTogglable = false,
					detected = true,
					toolTip = "Block new players from seeing everyone."
				},
				new ButtonInfo
				{
					buttonText = "Detected Destroy Aura",
					overlapText = "Destroy Aura",
					method = new Action(Overpowered.DestroyAura),
					detected = true,
					toolTip = "Block new players from seeing players nearby you."
				},
				new ButtonInfo
				{
					buttonText = "Detected Destroy On Touch",
					overlapText = "Destroy On Touch",
					method = new Action(Overpowered.DestroyOnTouch),
					detected = true,
					toolTip = "Block new players from seeing players you touch."
				},
				new ButtonInfo
				{
					buttonText = "Ban Self",
					method = new Action(Detected.BanSelf),
					detected = true,
					toolTip = "Bans yourself from the game for an hour."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Detected Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Switch to Modded Gamemode",
					enableMethod = delegate()
					{
						Detected.moddedGamemode = true;
					},
					disableMethod = delegate()
					{
						Detected.moddedGamemode = false;
					},
					toolTip = "Automatically sets the gamemode as modded when changed."
				},
				new ButtonInfo
				{
					buttonText = "Isolate Others",
					toolTip = "Allows you to still be seen when isolating players."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Achievements",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Mod List",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Patreon Mods",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "No Patreon Indicator",
					enableMethod = delegate()
					{
						PatreonManager.ShowIndicator(true);
					},
					method = new Action(PatreonManager.ConstantHideIndicator),
					disableMethod = delegate()
					{
						PatreonManager.ShowIndicator(false);
					},
					toolTip = "Disables the membership that appears above your head to others with the menu."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Patreon Settings",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Main";
					},
					isTogglable = false,
					toolTip = "Returns you back to the main page.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Disable Patreon Indicators",
					enableMethod = delegate()
					{
						PatreonManager.IndicatorsEnabled = false;
					},
					disableMethod = delegate()
					{
						PatreonManager.IndicatorsEnabled = true;
					},
					toolTip = "Disables the memberships that appear above people's head with the menu."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Voice Changers",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Fun Mods";
					},
					isTogglable = false,
					toolTip = "Returns you back to the fun mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Echo Microphone",
					enableMethod = delegate()
					{
						Fun.EchoMicrophone(true);
					},
					disableMethod = delegate()
					{
						Fun.EchoMicrophone(false);
					},
					toolTip = "Makes your microphone echo."
				},
				new ButtonInfo
				{
					buttonText = "Glitchy Microphone",
					enableMethod = delegate()
					{
						Fun.GlitchyMicrophone(true);
					},
					disableMethod = delegate()
					{
						Fun.GlitchyMicrophone(false);
					},
					toolTip = "Makes your microphone glitchy."
				},
				new ButtonInfo
				{
					buttonText = "Laggy Microphone",
					enableMethod = delegate()
					{
						Fun.LaggyMicrophone(true);
					},
					disableMethod = delegate()
					{
						Fun.LaggyMicrophone(false);
					},
					toolTip = "Makes your microphone laggy."
				},
				new ButtonInfo
				{
					buttonText = "Very High Pitch Microphone",
					enableMethod = delegate()
					{
						Fun.SetMicrophonePitch(2f);
					},
					disableMethod = delegate()
					{
						Fun.SetMicrophonePitch(1f);
					},
					toolTip = "Makes your microphone very very high pitched."
				},
				new ButtonInfo
				{
					buttonText = "High Pitch Microphone",
					enableMethod = delegate()
					{
						Fun.SetMicrophonePitch(1.5f);
					},
					disableMethod = delegate()
					{
						Fun.SetMicrophonePitch(1f);
					},
					toolTip = "Makes your microphone high pitched."
				},
				new ButtonInfo
				{
					buttonText = "Low Pitch Microphone",
					enableMethod = delegate()
					{
						Fun.SetMicrophonePitch(0.8f);
					},
					disableMethod = delegate()
					{
						Fun.SetMicrophonePitch(1f);
					},
					toolTip = "Makes your microphone low pitched."
				},
				new ButtonInfo
				{
					buttonText = "Very Low Pitch Microphone",
					enableMethod = delegate()
					{
						Fun.SetMicrophonePitch(0.5f);
					},
					disableMethod = delegate()
					{
						Fun.SetMicrophonePitch(1f);
					},
					toolTip = "Makes your microphone very very low pitched."
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Sound's Properties",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Soundboard";
					},
					isTogglable = false,
					toolTip = "Returns you back to the Soundboard page.",
					legal = true
				}
			},
			new ButtonInfo[]
			{
				new ButtonInfo
				{
					buttonText = "Exit Console Assets",
					method = delegate()
					{
						Buttons.CurrentCategoryName = "Admin Mods";
					},
					isTogglable = false,
					toolTip = "Returns you back to the admin mods.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Big Console Assets",
					enableMethod = new Action(Experimental.BigAssets),
					disableMethod = new Action(Experimental.NoBigAssets),
					adminOnly = true,
					toolTip = "Makes newly spawned console assets bigger.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Travis Scott Event Forest",
					enableMethod = new Action(Experimental.TSEF),
					disableMethod = new Action(Experimental.UTSEF),
					adminOnly = true,
					toolTip = "Spawns the Travis Scott event prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Mini Travis Scott",
					enableMethod = new Action(Experimental.MiniTravis),
					disableMethod = new Action(Experimental.UMiniTravis),
					adminOnly = true,
					toolTip = "Spawns the Mini Travis cosmetic prop on your left hand. Local visual only.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Rainbow Sword",
					enableMethod = new Action(Experimental.RSword),
					disableMethod = new Action(Experimental.URSword),
					adminOnly = true,
					toolTip = "Spawns the rainbow sword locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Twerking Carti",
					enableMethod = new Action(Experimental.TwerkingCarti),
					disableMethod = new Action(Experimental.NoCarti),
					adminOnly = true,
					toolTip = "Spawns Twerking Carti locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Coin Flip",
					enableMethod = new Action(Experimental.CoinFlip),
					disableMethod = new Action(Experimental.UCoinFlip),
					adminOnly = true,
					toolTip = "Spawns a locally simulated coin.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Ban Hammer",
					enableMethod = new Action(Experimental.BanHammer),
					disableMethod = new Action(Experimental.UBanHammer),
					adminOnly = true,
					toolTip = "Spawns the ban hammer prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Axe",
					enableMethod = new Action(Experimental.Axe),
					disableMethod = new Action(Experimental.UAxe),
					adminOnly = true,
					toolTip = "Spawns the axe prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Nuke",
					enableMethod = new Action(Experimental.Nuke),
					disableMethod = new Action(Experimental.UNuke),
					adminOnly = true,
					toolTip = "Drops a local nuke prop. No remote velocity is applied.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Physics Gun",
					enableMethod = new Action(Experimental.PhysicsGun),
					disableMethod = new Action(Experimental.UPhysicsGun),
					adminOnly = true,
					toolTip = "Spawns the physics gun prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Pistol",
					enableMethod = new Action(Experimental.Pistol),
					disableMethod = new Action(Experimental.UPistol),
					adminOnly = true,
					toolTip = "Spawns the pistol prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Diamond Sword",
					enableMethod = new Action(Experimental.DiamondSword),
					disableMethod = new Action(Experimental.UDiamondSword),
					adminOnly = true,
					toolTip = "Spawns the diamond sword locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Hamburger Sword",
					enableMethod = new Action(Experimental.HamburgerSword),
					disableMethod = new Action(Experimental.UHamburgerSword),
					adminOnly = true,
					toolTip = "Spawns the hamburger sword locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Concert",
					enableMethod = new Action(Experimental.Concert),
					disableMethod = new Action(Experimental.UConcert),
					adminOnly = true,
					toolTip = "Spawns the concert stage locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Concert Video: ",
					overlapText = Experimental.ConcertVideoLabel,
					enableMethod = new Action(Experimental.ChangeConcertVideo),
					disableMethod = new Action(Experimental.ChangeConcertVideoBack),
					isTogglable = false,
					incremental = true,
					adminOnly = true,
					toolTip = "Changes the concert video selection.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Mod Menu",
					enableMethod = new Action(Experimental.ModMenu),
					disableMethod = new Action(Experimental.UModMenu),
					adminOnly = true,
					toolTip = "Spawns the mod menu prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Boombox",
					enableMethod = new Action(Experimental.Boombox),
					disableMethod = new Action(Experimental.UBoombox),
					adminOnly = true,
					toolTip = "Spawns the boombox prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Donation Nuke",
					enableMethod = new Action(Experimental.DonationNuke),
					disableMethod = new Action(Experimental.UDonationNuke),
					adminOnly = true,
					toolTip = "Spawns the donation nuke prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "WiiRemote",
					enableMethod = new Action(Experimental.WiiRemote),
					disableMethod = new Action(Experimental.UWiiRemote),
					adminOnly = true,
					toolTip = "Spawns the Wii remote prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Roblox Sword",
					enableMethod = new Action(Experimental.MySword),
					disableMethod = new Action(Experimental.UMySword),
					adminOnly = true,
					toolTip = "Spawns the Roblox sword locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Shreksophone",
					enableMethod = new Action(Experimental.Shrek),
					disableMethod = new Action(Experimental.UShrek),
					adminOnly = true,
					toolTip = "Spawns the Shreksophone prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Video Player",
					enableMethod = new Action(Experimental.VideoPlayer),
					disableMethod = new Action(Experimental.UVideoPlayer),
					adminOnly = true,
					toolTip = "Spawns a local video player.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Video Player Video: ",
					overlapText = Experimental.VideoPlayerLabel,
					enableMethod = new Action(Experimental.ChangeVideo),
					disableMethod = new Action(Experimental.ChangeVideoBack),
					isTogglable = false,
					incremental = true,
					adminOnly = true,
					toolTip = "Changes the video player selection.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Samsung Phone",
					enableMethod = new Action(Experimental.SamsungPhone),
					disableMethod = new Action(Experimental.USamsungPhone),
					adminOnly = true,
					toolTip = "Spawns the Samsung phone prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "IPhone",
					enableMethod = new Action(Experimental.IPhone),
					disableMethod = new Action(Experimental.UIPhone),
					adminOnly = true,
					toolTip = "Spawns the iPhone prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Flash Effects",
					enableMethod = new Action(Experimental.FlashEffects),
					disableMethod = new Action(Experimental.UFlashEffects),
					adminOnly = true,
					toolTip = "Spawns a local flash trail.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Flash Effect: ",
					overlapText = Experimental.FlashEffectLabel,
					enableMethod = new Action(Experimental.ChangeFlashEffect),
					disableMethod = new Action(Experimental.ChangeFlashEffectBack),
					isTogglable = false,
					incremental = true,
					adminOnly = true,
					toolTip = "Changes the flash effect selection.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Cherry Bomb",
					enableMethod = new Action(Experimental.CherryBomb),
					disableMethod = new Action(Experimental.UCherryBomb),
					adminOnly = true,
					toolTip = "Spawns the cherry bomb prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Cheezburger",
					enableMethod = new Action(Experimental.Cheezburger),
					disableMethod = new Action(Experimental.UCheezburger),
					adminOnly = true,
					toolTip = "Spawns the cheezburger prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "TV & Sofa",
					enableMethod = new Action(Experimental.TvSofa),
					disableMethod = new Action(Experimental.UTvSofa),
					adminOnly = true,
					toolTip = "Spawns a local TV and sofa.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Karambit",
					enableMethod = new Action(Experimental.Karambit),
					disableMethod = new Action(Experimental.UKarambit),
					adminOnly = true,
					toolTip = "Spawns the karambit prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "B-Tools",
					enableMethod = new Action(Experimental.BTools),
					disableMethod = new Action(Experimental.UBTools),
					adminOnly = true,
					toolTip = "Spawns the B-Tools prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Bright Fog",
					enableMethod = new Action(Experimental.Fog),
					disableMethod = new Action(Experimental.UFog),
					adminOnly = true,
					toolTip = "Adds local bright fog.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Dark Fog",
					enableMethod = new Action(Experimental.DarkFog),
					disableMethod = new Action(Experimental.UDarkFog),
					adminOnly = true,
					toolTip = "Adds local dark fog.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Jail Gun",
					enableMethod = new Action(Experimental.JailGun),
					disableMethod = new Action(Experimental.UJailGun),
					adminOnly = true,
					toolTip = "Spawns a local jail prop.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Rat Gun",
					enableMethod = new Action(Experimental.RatGun),
					disableMethod = new Action(Experimental.URatGun),
					adminOnly = true,
					toolTip = "Spawns the rat prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "NoliStar [G/T]",
					enableMethod = new Action(Experimental.NoliStar),
					disableMethod = new Action(Experimental.UNoliStar),
					adminOnly = true,
					toolTip = "Spawns the NoliStar prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Shiba Holdable",
					enableMethod = new Action(Experimental.shibaholdable.Enable),
					disableMethod = new Action(Experimental.shibaholdable.Disable),
					adminOnly = true,
					toolTip = "Spawns the Shiba holdable locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Pigeon",
					enableMethod = new Action(Experimental.pigeon.Enable),
					disableMethod = new Action(Experimental.pigeon.Disable),
					adminOnly = true,
					toolTip = "Spawns the pigeon prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Industrys Ravenger",
					enableMethod = new Action(Experimental.IndustrysGoonenger),
					disableMethod = new Action(Experimental.NoIndustrysGoonenger),
					adminOnly = true,
					toolTip = "Spawns the Industrys Ravenger prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Image Renderer",
					enableMethod = new Action(Experimental.ImageRenderer),
					disableMethod = new Action(Experimental.DestroyImageRenderer),
					adminOnly = true,
					toolTip = "Spawns the image renderer prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "MC Torch",
					enableMethod = new Action(Experimental.McTorch),
					disableMethod = new Action(Experimental.DestroyMcTorch),
					adminOnly = true,
					toolTip = "Spawns the MC torch prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Basketball",
					enableMethod = new Action(Experimental.Basketball),
					disableMethod = new Action(Experimental.UBasketball),
					adminOnly = true,
					toolTip = "Spawns the basketball prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Scary Larry",
					enableMethod = new Action(Experimental.ScaryLarry),
					disableMethod = new Action(Experimental.UScaryLarry),
					adminOnly = true,
					toolTip = "Spawns the Scary Larry prop locally.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Battle Arena",
					enableMethod = new Action(Experimental.Arena),
					disableMethod = new Action(Experimental.UArena),
					adminOnly = true,
					toolTip = "Spawns a local arena screen.",
					legal = true
				},
				new ButtonInfo
				{
					buttonText = "Heaven",
					enableMethod = new Action(Experimental.Heaven),
					disableMethod = new Action(Experimental.destroyHeaven),
					adminOnly = true,
					toolTip = "Spawns the local Heaven effects.",
					legal = true
				}
			}
		};

		// Token: 0x040004AE RID: 1198
		public static string[] categoryNames = new string[]
		{
			"Main",
			"Settings",
			"Menu Settings",
			"Room Settings",
			"Movement Settings",
			"Projectile Settings",
			"Room Mods",
			"Important Mods",
			"Safety Mods",
			"Movement Mods",
			"Advantage Mods",
			"Visual Mods",
			"Fun Mods",
			"Rebind Settings",
			"Sound Mods",
			"Projectile Mods",
			"Master Mods",
			"Overpowered Mods",
			"Soundboard",
			"Favorite Mods",
			"Menu Presets",
			"Advantage Settings",
			"Visual Settings",
			"Admin Mods",
			"Enabled Mods",
			"Internal Mods",
			"Sound Library",
			"Experimental Mods",
			"Safety Settings",
			"Temporary Category",
			"Soundboard Settings",
			"Overpowered Settings",
			"Keybind Settings",
			"Plugin Settings",
			"Friends",
			"Friend Settings",
			"Fun Settings",
			"Players",
			"Credits",
			"Custom Map Mods",
			"Mod Givers",
			"Chat Messages",
			"Macros",
			"Detected Mods",
			"Detected Settings",
			"Achievements",
			"Mod List",
			"Patreon Mods",
			"Patreon Settings",
			"Voice Changers",
			"Sound Properties",
			"Admin Console Assets"
		};

		// Token: 0x040004AF RID: 1199
		public static int _currentCategoryIndex;

		// Token: 0x040004B1 RID: 1201
		[TupleElementNames(new string[]
		{
			"Category",
			"Index"
		})]
		private static readonly Dictionary<string, ValueTuple<int, int>> cacheGetIndex = new Dictionary<string, ValueTuple<int, int>>();
	}
}
