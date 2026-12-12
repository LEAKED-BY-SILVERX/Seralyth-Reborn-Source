using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using GorillaNetworking;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Mods;
using SeralythReborn.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SeralythReborn.Menu
{
	// Token: 0x020000BA RID: 186
	public class UI : MonoBehaviour
	{
		// Token: 0x06000B07 RID: 2823 RVA: 0x000A1638 File Offset: 0x0009F838
		private void Awake()
		{
			UI.<>c__DisplayClass2_0 CS$<>8__locals1 = new UI.<>c__DisplayClass2_0();
			CS$<>8__locals1.<>4__this = this;
			UI.Instance = this;
			if (File.Exists(this.hideGUIPath))
			{
				this.isOpen = false;
			}
			this.uiPrefab = AssetUtilities.LoadObject<GameObject>("UI");
			if (this.uiPrefab == null)
			{
				return;
			}
			Transform transform = this.uiPrefab.transform.Find("Canvas");
			if (transform == null)
			{
				return;
			}
			Transform transform2 = transform.Find("Watermark");
			this.watermark = ((transform2 != null) ? transform2.GetComponent<Image>() : null);
			Transform transform3 = transform.Find("VersionLabel");
			this.versionLabel = ((transform3 != null) ? transform3.GetComponent<TextMeshProUGUI>() : null);
			Transform transform4 = transform.Find("RoomStatus");
			this.roomStatus = ((transform4 != null) ? transform4.GetComponent<TextMeshProUGUI>() : null);
			Transform transform5 = transform.Find("Arraylist");
			this.arraylist = ((transform5 != null) ? transform5.GetComponent<TextMeshProUGUI>() : null);
			Transform transform6 = transform.Find("ControlUI");
			this.controlBackground = ((transform6 != null) ? transform6.GetComponent<Image>() : null);
			Transform transform7 = transform.Find("DebugUI");
			this.debugUI = ((transform7 != null) ? transform7.gameObject : null);
			if (this.debugUI != null)
			{
				this.debugUI.AddComponent<UIDragWindow>();
			}
			GameObject gameObject = this.debugUI;
			GameObject gameObject2;
			if (gameObject == null)
			{
				gameObject2 = null;
			}
			else
			{
				Transform transform8 = gameObject.transform.Find("Lines/Line");
				gameObject2 = ((transform8 != null) ? transform8.gameObject : null);
			}
			this.templateLine = gameObject2;
			Transform transform9 = transform.Find("ControlUI/R");
			this.r = ((transform9 != null) ? transform9.GetComponent<TMP_InputField>() : null);
			Transform transform10 = transform.Find("ControlUI/G");
			this.g = ((transform10 != null) ? transform10.GetComponent<TMP_InputField>() : null);
			Transform transform11 = transform.Find("ControlUI/B");
			this.b = ((transform11 != null) ? transform11.GetComponent<TMP_InputField>() : null);
			Transform transform12 = transform.Find("ControlUI/TextInput");
			this.textInput = ((transform12 != null) ? transform12.GetComponent<TMP_InputField>() : null);
			Transform transform13 = transform.Find("ControlUI/QueueButton");
			Button button = (transform13 != null) ? transform13.GetComponent<Button>() : null;
			if (button != null)
			{
				button.onClick.AddListener(delegate()
				{
					TMP_InputField tmp_InputField = CS$<>8__locals1.<>4__this.textInput;
					Important.QueueRoom(((tmp_InputField != null) ? tmp_InputField.text : null) ?? "");
				});
			}
			Transform transform14 = transform.Find("ControlUI/JoinButton");
			Button button2 = (transform14 != null) ? transform14.GetComponent<Button>() : null;
			if (button2 != null)
			{
				button2.onClick.AddListener(delegate()
				{
					PhotonNetworkController instance = PhotonNetworkController.Instance;
					if (instance == null)
					{
						return;
					}
					TMP_InputField tmp_InputField = CS$<>8__locals1.<>4__this.textInput;
					instance.AttemptToJoinSpecificRoom(((tmp_InputField != null) ? tmp_InputField.text : null) ?? "", JoinType.Solo);
				});
			}
			Transform transform15 = transform.Find("ControlUI/ColorButton");
			Button button3 = (transform15 != null) ? transform15.GetComponent<Button>() : null;
			if (button3 != null)
			{
				button3.onClick.AddListener(delegate()
				{
					TMP_InputField tmp_InputField = CS$<>8__locals1.<>4__this.r;
					byte b;
					if (byte.TryParse((tmp_InputField != null) ? tmp_InputField.text : null, out b))
					{
						TMP_InputField tmp_InputField2 = CS$<>8__locals1.<>4__this.g;
						byte b2;
						if (byte.TryParse((tmp_InputField2 != null) ? tmp_InputField2.text : null, out b2))
						{
							TMP_InputField tmp_InputField3 = CS$<>8__locals1.<>4__this.b;
							byte b3;
							if (byte.TryParse((tmp_InputField3 != null) ? tmp_InputField3.text : null, out b3))
							{
								Main.ChangeColor(new Color32(b, b2, b3, byte.MaxValue), null);
							}
						}
					}
				});
			}
			Transform transform16 = transform.Find("ControlUI/NameButton");
			Button button4 = (transform16 != null) ? transform16.GetComponent<Button>() : null;
			if (button4 != null)
			{
				button4.onClick.AddListener(delegate()
				{
					TMP_InputField tmp_InputField = CS$<>8__locals1.<>4__this.textInput;
					Main.ChangeName(((tmp_InputField != null) ? tmp_InputField.text : null) ?? "", false);
				});
			}
			UI.<>c__DisplayClass2_0 CS$<>8__locals2 = CS$<>8__locals1;
			GameObject gameObject3 = this.debugUI;
			TMP_InputField inputField;
			if (gameObject3 == null)
			{
				inputField = null;
			}
			else
			{
				Transform transform17 = gameObject3.transform.Find("TextInput");
				inputField = ((transform17 != null) ? transform17.gameObject.GetComponent<TMP_InputField>() : null);
			}
			CS$<>8__locals2.inputField = inputField;
			if (CS$<>8__locals1.inputField != null)
			{
				CS$<>8__locals1.inputField.onSelect.AddListener(delegate(string _)
				{
					CS$<>8__locals1.<>4__this.focusedOnDebug = true;
				});
				CS$<>8__locals1.inputField.onDeselect.AddListener(delegate(string _)
				{
					CS$<>8__locals1.<>4__this.focusedOnDebug = false;
				});
				CS$<>8__locals1.inputField.onEndEdit.AddListener(delegate(string text)
				{
					if (CS$<>8__locals1.<>4__this.focusedOnDebug && !CS$<>8__locals1.inputField.text.IsNullOrEmpty())
					{
						CS$<>8__locals1.<>4__this.HandleDebugCommand(text);
					}
					CS$<>8__locals1.inputField.text = string.Empty;
				});
			}
			List<TextMeshProUGUI> list = new List<TextMeshProUGUI>();
			Transform transform18 = transform.Find("ControlUI/TextInput/Text Area/Text");
			list.Add((transform18 != null) ? transform18.GetComponent<TextMeshProUGUI>() : null);
			Transform transform19 = transform.Find("ControlUI/R/Text Area/Text");
			list.Add((transform19 != null) ? transform19.GetComponent<TextMeshProUGUI>() : null);
			Transform transform20 = transform.Find("ControlUI/G/Text Area/Text");
			list.Add((transform20 != null) ? transform20.GetComponent<TextMeshProUGUI>() : null);
			Transform transform21 = transform.Find("ControlUI/B/Text Area/Text");
			list.Add((transform21 != null) ? transform21.GetComponent<TextMeshProUGUI>() : null);
			Transform transform22 = transform.Find("ControlUI/QueueButton/Text");
			list.Add((transform22 != null) ? transform22.GetComponent<TextMeshProUGUI>() : null);
			Transform transform23 = transform.Find("ControlUI/JoinButton/Text");
			list.Add((transform23 != null) ? transform23.GetComponent<TextMeshProUGUI>() : null);
			Transform transform24 = transform.Find("ControlUI/ColorButton/Text");
			list.Add((transform24 != null) ? transform24.GetComponent<TextMeshProUGUI>() : null);
			Transform transform25 = transform.Find("ControlUI/NameButton/Text");
			list.Add((transform25 != null) ? transform25.GetComponent<TextMeshProUGUI>() : null);
			Transform transform26 = transform.Find("HideMessage");
			list.Add((transform26 != null) ? transform26.GetComponent<TextMeshProUGUI>() : null);
			this.textObjects = Enumerable.ToList<TextMeshProUGUI>(Enumerable.Where<TextMeshProUGUI>(list, (TextMeshProUGUI textObject) => textObject != null));
			List<Image> list2 = new List<Image>();
			Transform transform27 = transform.Find("ControlUI/TextInput");
			list2.Add((transform27 != null) ? transform27.GetComponent<Image>() : null);
			Transform transform28 = transform.Find("ControlUI/R");
			list2.Add((transform28 != null) ? transform28.GetComponent<Image>() : null);
			Transform transform29 = transform.Find("ControlUI/G");
			list2.Add((transform29 != null) ? transform29.GetComponent<Image>() : null);
			Transform transform30 = transform.Find("ControlUI/B");
			list2.Add((transform30 != null) ? transform30.GetComponent<Image>() : null);
			Transform transform31 = transform.Find("ControlUI/QueueButton");
			list2.Add((transform31 != null) ? transform31.GetComponent<Image>() : null);
			Transform transform32 = transform.Find("ControlUI/JoinButton");
			list2.Add((transform32 != null) ? transform32.GetComponent<Image>() : null);
			Transform transform33 = transform.Find("ControlUI/ColorButton");
			list2.Add((transform33 != null) ? transform33.GetComponent<Image>() : null);
			Transform transform34 = transform.Find("ControlUI/NameButton");
			list2.Add((transform34 != null) ? transform34.GetComponent<Image>() : null);
			GameObject gameObject4 = this.debugUI;
			Image item;
			if (gameObject4 == null)
			{
				item = null;
			}
			else
			{
				Transform transform35 = gameObject4.transform.Find("TextInput");
				item = ((transform35 != null) ? transform35.GetComponent<Image>() : null);
			}
			list2.Add(item);
			GameObject gameObject5 = this.debugUI;
			Image item2;
			if (gameObject5 == null)
			{
				item2 = null;
			}
			else
			{
				Transform transform36 = gameObject5.transform.Find("Lines");
				item2 = ((transform36 != null) ? transform36.GetComponent<Image>() : null);
			}
			list2.Add(item2);
			this.imageObjects = Enumerable.ToList<Image>(Enumerable.Where<Image>(list2, (Image imageObject) => imageObject != null));
			if (this.watermark != null)
			{
				this.watermark.material = new Material(this.watermark.material);
			}
			UI.watermarkImage = AssetUtilities.LoadTextureFromResource("SeralythReborn.Resources.Client.icon.png");
			if (!Bootstrapper.FirstLaunch)
			{
				Transform transform37 = this.uiPrefab.transform.Find("Canvas");
				object obj;
				if (transform37 == null)
				{
					obj = null;
				}
				else
				{
					Transform transform38 = transform37.Find("HideMessage");
					obj = ((transform38 != null) ? transform38.gameObject : null);
				}
				object obj2 = obj;
				if (obj2 != null)
				{
					obj2.SetActive(false);
				}
			}
			if (this.versionLabel != null)
			{
				this.versionLabelDefaultAnchorMin = this.versionLabel.rectTransform.anchorMin;
				this.versionLabelDefaultAnchorMax = this.versionLabel.rectTransform.anchorMax;
				this.versionLabelDefaultPivot = this.versionLabel.rectTransform.pivot;
				this.versionLabelDefaultPosition = this.versionLabel.rectTransform.anchoredPosition;
			}
			this.Update();
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x000A1D2C File Offset: 0x0009FF2C
		private void Update()
		{
			if (this.uiPrefab == null)
			{
				return;
			}
			Keyboard current = Keyboard.current;
			if (current != null && current.backslashKey.wasPressedThisFrame)
			{
				this.ToggleGUI();
			}
			if (!this.isOpen)
			{
				this.uiPrefab.SetActive(false);
				return;
			}
			this.uiPrefab.SetActive(true);
			Keyboard current2 = Keyboard.current;
			if (current2 != null && current2.backquoteKey.wasPressedThisFrame)
			{
				this.ToggleDebug();
			}
			Color color = Buttons.GetIndex("Swap GUI Colors").enabled ? Main.textColors[1].GetCurrentColor(0f) : Main.backgroundColor.GetCurrentColor(0f);
			if (this.versionLabel != null)
			{
				this.versionLabel.color = color;
			}
			if (this.roomStatus != null)
			{
				this.roomStatus.color = color;
			}
			if (this.arraylist != null)
			{
				this.arraylist.color = color;
			}
			if (this.watermark != null)
			{
				this.watermark.color = color;
				this.watermark.gameObject.SetActive(!Main.disableWatermark);
			}
			this.versionLabel.SafeSetFont(Main.activeFont);
			this.roomStatus.SafeSetFont(Main.activeFont);
			this.arraylist.SafeSetFont(Main.activeFont);
			this.versionLabel.SafeSetFontStyle(Main.activeFontStyle);
			this.roomStatus.SafeSetFontStyle(Main.activeFontStyle);
			this.arraylist.SafeSetFontStyle(Main.activeFontStyle);
			if (this.controlBackground != null)
			{
				this.controlBackground.color = Main.menuBackgroundColor.GetCurrentColor(0f);
			}
			foreach (TextMeshProUGUI textMeshProUGUI in this.textObjects)
			{
				if (!(textMeshProUGUI == null))
				{
					textMeshProUGUI.color = Main.textColors[1].GetCurrentColor(0f);
					textMeshProUGUI.SafeSetFont(Main.activeFont);
					textMeshProUGUI.SafeSetFontStyle(Main.activeFontStyle);
				}
			}
			foreach (Image image in this.imageObjects)
			{
				if (image != null)
				{
					image.color = Main.buttonColors[0].GetCurrentColor(0f);
				}
			}
			if (this.watermark != null)
			{
				this.watermark.transform.rotation = Quaternion.Euler(0f, 0f, Main.rockWatermark ? (Mathf.Sin(Time.time * 2f) * 10f) : 0f);
			}
			if (this.versionLabel.text.IsNullOrEmpty() || this.versionLabel.text.Contains("discord.gg"))
			{
				this.versionLabel.SafeSetText(Main.FollowMenuSettings("Build", true, false) + " 5.0.1\n" + Main.serverLink.Replace("https://", ""));
			}
			if (this.versionLabel != null)
			{
				if (Main.disableWatermark)
				{
					this.versionLabel.rectTransform.anchorMin = new Vector2(1f, this.versionLabel.rectTransform.anchorMin.y);
					this.versionLabel.rectTransform.anchorMax = new Vector2(1f, this.versionLabel.rectTransform.anchorMax.y);
					this.versionLabel.rectTransform.pivot = new Vector2(1f, 0.5f);
					this.versionLabel.rectTransform.anchoredPosition = new Vector2(-10f, this.versionLabel.rectTransform.anchoredPosition.y);
				}
				else
				{
					this.versionLabel.rectTransform.anchorMin = this.versionLabelDefaultAnchorMin;
					this.versionLabel.rectTransform.anchorMax = this.versionLabelDefaultAnchorMax;
					this.versionLabel.rectTransform.pivot = this.versionLabelDefaultPivot;
					this.versionLabel.rectTransform.anchoredPosition = this.versionLabelDefaultPosition;
				}
			}
			bool inRoom = NetworkSystem.Instance.InRoom;
			string text = inRoom ? PhotonNetwork.CurrentRoom.Name : "";
			if (inRoom != this.lastInRoom || text != this.lastRoomName)
			{
				this.lastInRoom = inRoom;
				this.lastRoomName = text;
				this.roomStatus.SafeSetText(Main.FollowMenuSettings((!inRoom) ? "Not connected to room" : "Connected to room ", true, false) + text);
			}
			if (this.debugUI != null && this.debugUI.activeSelf)
			{
				Image component = this.debugUI.GetComponent<Image>();
				if (component != null)
				{
					component.color = Main.backgroundColor.GetCurrentColor(0f);
				}
				List<TextMeshProUGUI> list = new List<TextMeshProUGUI>();
				Transform transform = this.debugUI.transform.Find("Title");
				list.Add((transform != null) ? transform.GetComponent<TextMeshProUGUI>() : null);
				Transform transform2 = this.debugUI.transform.Find("TextInput/Text Area/Text");
				list.Add((transform2 != null) ? transform2.GetComponent<TextMeshProUGUI>() : null);
				Transform transform3 = this.debugUI.transform.Find("TextInput/Text Area/Placeholder");
				list.Add((transform3 != null) ? transform3.GetComponent<TextMeshProUGUI>() : null);
				List<TextMeshProUGUI> list2 = Enumerable.ToList<TextMeshProUGUI>(Enumerable.Where<TextMeshProUGUI>(list, (TextMeshProUGUI textObject) => textObject != null));
				Transform transform4 = this.debugUI.transform.Find("Lines");
				if (transform4 != null)
				{
					list2.AddRange(transform4.GetComponentsInChildren<TextMeshProUGUI>());
				}
				foreach (TextMeshProUGUI textMeshProUGUI2 in list2)
				{
					textMeshProUGUI2.color = Main.textColors[1].GetCurrentColor(0f);
					textMeshProUGUI2.SafeSetFont(Main.activeFont);
					textMeshProUGUI2.SafeSetFontStyle(Main.activeFontStyle);
				}
				Transform transform5 = this.debugUI.transform.Find("Title");
				TextMeshProUGUI textMeshProUGUI3 = (transform5 != null) ? transform5.GetComponent<TextMeshProUGUI>() : null;
				if (textMeshProUGUI3 != null)
				{
					textMeshProUGUI3.color = Main.textColors[0].GetCurrentColor(0f);
				}
			}
			if (Time.time <= this.uiUpdateDelay)
			{
				return;
			}
			Texture2D texture2D = Main.customWatermark ?? UI.watermarkImage;
			if (this.watermark != null && texture2D != null && (this.watermark.sprite == null || this.watermark.sprite.texture == null || this.watermark.sprite.texture != texture2D))
			{
				Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, (float)texture2D.width, (float)texture2D.height), new Vector2(0.5f, 0.5f), 100f);
				this.watermark.sprite = sprite;
			}
			if (Main.flipArraylist)
			{
				if (this.controlBackground != null)
				{
					this.controlBackground.rectTransform.anchoredPosition = new Vector2(10f, -10f);
					this.controlBackground.rectTransform.anchorMin = new Vector2(0f, 1f);
					this.controlBackground.rectTransform.anchorMax = new Vector2(0f, 1f);
				}
				if (this.arraylist != null)
				{
					this.arraylist.rectTransform.anchoredPosition = new Vector2(-837.5001f, -523f);
					this.arraylist.rectTransform.anchorMin = new Vector2(1f, 1f);
					this.arraylist.rectTransform.anchorMax = new Vector2(1f, 1f);
					this.arraylist.alignment = TextAlignmentOptions.TopRight;
				}
			}
			else
			{
				if (this.controlBackground != null)
				{
					this.controlBackground.rectTransform.anchoredPosition = new Vector2(-250f, -10f);
					this.controlBackground.rectTransform.anchorMin = new Vector2(1f, 1f);
					this.controlBackground.rectTransform.anchorMax = new Vector2(1f, 1f);
				}
				if (this.arraylist != null)
				{
					this.arraylist.rectTransform.anchoredPosition = new Vector2(837.5001f, -523f);
					this.arraylist.rectTransform.anchorMin = new Vector2(0f, 1f);
					this.arraylist.rectTransform.anchorMax = new Vector2(0f, 1f);
					this.arraylist.alignment = TextAlignmentOptions.TopLeft;
				}
			}
			this.uiUpdateDelay = Time.time + (Main.advancedArraylist ? 0.1f : 0.5f);
			List<string> list3 = new List<string>();
			int num = 0;
			foreach (ButtonInfo[] array in Buttons.buttons)
			{
				foreach (ButtonInfo buttonInfo in array)
				{
					try
					{
						if (buttonInfo != null && buttonInfo.enabled && (!Main.hideSettings || !Buttons.categoryNames[num].Contains("Settings")))
						{
							if (!Enumerable.Contains<ButtonInfo>(Buttons.buttons[Buttons.GetCategory("Temporary Category")], buttonInfo) && !buttonInfo.hideFromArraylist)
							{
								if (buttonInfo.enabled && (!Main.hideSettings || (Main.hideSettings && !Buttons.categoryNames[num].Contains("Settings"))))
								{
									string text2 = buttonInfo.overlapText ?? buttonInfo.buttonText;
									if (Main.inputTextColor != "green")
									{
										text2 = text2.Replace(" <color=grey>[</color><color=green>", " <color=grey>[</color><color=" + Main.inputTextColor + ">");
									}
									text2 = Main.FixTMProTags(text2);
									text2 = Main.FollowMenuSettings(text2, true, false);
									list3.Add(text2);
								}
							}
						}
					}
					catch
					{
					}
				}
				num++;
			}
			string[] array2 = Enumerable.ToArray<string>(Enumerable.Select<ValueTuple<string, float>, string>(Enumerable.OrderByDescending<ValueTuple<string, float>, float>(Enumerable.Select<string, ValueTuple<string, float>>(list3, (string s) => new ValueTuple<string, float>(s, (this.arraylist != null) ? this.arraylist.GetPreferredValues(Main.NoRichtextTags(s, "")).x : ((float)s.Length))), ([TupleElementNames(new string[]
			{
				"text",
				"width"
			})] ValueTuple<string, float> t) => t.Item2), ([TupleElementNames(new string[]
			{
				"text",
				"width"
			})] ValueTuple<string, float> t) => t.Item1));
			string text3 = "";
			for (int k = 0; k < array2.Length; k++)
			{
				if (Main.advancedArraylist)
				{
					text3 = text3 + (Main.flipArraylist ? string.Concat(new string[]
					{
						"<mark=#",
						Main.ColorToHex(Main.backgroundColor.GetCurrentColor((float)k * -0.1f)),
						"C0> ",
						array2[k],
						" </mark><mark=#",
						Main.ColorToHex(Main.buttonColors[1].GetCurrentColor((float)k * -0.1f)),
						"> </mark>"
					}) : string.Concat(new string[]
					{
						"<mark=#",
						Main.ColorToHex(Main.buttonColors[1].GetCurrentColor((float)k * -0.1f)),
						"> </mark><mark=#",
						Main.ColorToHex(Main.backgroundColor.GetCurrentColor((float)k * -0.1f)),
						"C0> ",
						array2[k],
						" </mark>"
					})) + "\n";
				}
				else
				{
					text3 = text3 + array2[k] + "\n";
				}
			}
			this.arraylist.SafeSetText(text3);
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x000A296C File Offset: 0x000A0B6C
		private void ToggleGUI()
		{
			this.isOpen = !this.isOpen;
			try
			{
				if (this.isOpen)
				{
					if (File.Exists(this.hideGUIPath))
					{
						File.Delete(this.hideGUIPath);
					}
				}
				else if (!File.Exists(this.hideGUIPath))
				{
					File.WriteAllText(this.hideGUIPath, "Text file generated with Seralyth Reborn");
				}
			}
			catch
			{
			}
			GameObject gameObject = this.uiPrefab;
			object obj;
			if (gameObject == null)
			{
				obj = null;
			}
			else
			{
				Transform transform = gameObject.transform.Find("Canvas");
				if (transform == null)
				{
					obj = null;
				}
				else
				{
					Transform transform2 = transform.Find("HideMessage");
					obj = ((transform2 != null) ? transform2.gameObject : null);
				}
			}
			object obj2 = obj;
			if (obj2 == null)
			{
				return;
			}
			obj2.SetActive(false);
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x000A2A20 File Offset: 0x000A0C20
		private void ToggleDebug()
		{
			if (this.debugUI == null)
			{
				return;
			}
			if (this.debugUI.activeSelf)
			{
				this.debugUI.SetActive(false);
				return;
			}
			if (Main.dynamicSounds)
			{
				AssetUtilities.LoadSoundFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Audio/Menu/console.ogg", "Audio/Menu/console.ogg", delegate(AudioClip clip)
				{
					clip.Play((float)Main.buttonClickVolume / 10f);
				});
			}
			this.debugUI.SetActive(true);
		}

		// Token: 0x06000B0B RID: 2827 RVA: 0x000A2A98 File Offset: 0x000A0C98
		public void DebugPrint(string text)
		{
			if (this.debugUI == null || this.templateLine == null || !this.debugUI.activeSelf)
			{
				return;
			}
			Transform transform = this.debugUI.transform.Find("Lines");
			if (transform == null)
			{
				return;
			}
			GameObject gameObject = Object.Instantiate<GameObject>(this.templateLine, transform, false);
			gameObject.SetActive(true);
			TextMeshProUGUI component = gameObject.GetComponent<TextMeshProUGUI>();
			if (component != null)
			{
				component.text = text;
			}
			if (transform.childCount > 14)
			{
				Object.Destroy(transform.GetChild(1).gameObject);
			}
		}

		// Token: 0x06000B0C RID: 2828 RVA: 0x000A2B34 File Offset: 0x000A0D34
		public void HandleDebugCommand(string command)
		{
			if (string.IsNullOrWhiteSpace(command))
			{
				return;
			}
			string[] array = command.Split(' ', StringSplitOptions.None);
			string text = array[0].ToLower();
			if (text != null)
			{
				switch (text.Length)
				{
				case 4:
				{
					char c = text[0];
					if (c != 'b')
					{
						if (c != 'e')
						{
							if (c != 'q')
							{
								goto IL_3B8;
							}
							if (!(text == "quit"))
							{
								goto IL_3B8;
							}
						}
						else if (!(text == "exit"))
						{
							goto IL_3B8;
						}
					}
					else
					{
						if (!(text == "beta"))
						{
							goto IL_3B8;
						}
						PluginInfo.BetaBuild = (array.Length > 1 && array[1].ToLower() == "true");
						this.DebugPrint(string.Format("PluginInfo.BetaBuild is now {0}", PluginInfo.BetaBuild));
						return;
					}
					break;
				}
				case 5:
				{
					char c = text[0];
					if (c != 'a')
					{
						if (c != 'c')
						{
							if (c != 'p')
							{
								goto IL_3B8;
							}
							if (!(text == "print"))
							{
								goto IL_3B8;
							}
							this.DebugPrint(Enumerable.Skip<string>(array, 1).Join(" "));
							return;
						}
						else if (!(text == "close"))
						{
							goto IL_3B8;
						}
					}
					else
					{
						if (!(text == "admin"))
						{
							goto IL_3B8;
						}
						string text2;
						if (array.Length <= 1)
						{
							Player localPlayer = PhotonNetwork.LocalPlayer;
							text2 = ((localPlayer != null) ? localPlayer.UserId : null);
						}
						else
						{
							text2 = array[1];
						}
						string text3 = text2;
						string text4;
						if (array.Length <= 2)
						{
							Player localPlayer2 = PhotonNetwork.LocalPlayer;
							text4 = ((localPlayer2 != null) ? localPlayer2.NickName : null);
						}
						else
						{
							text4 = array[2];
						}
						string text5 = text4;
						if (!string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text5))
						{
							ServerData.LocalAdmins.Add(text3, text5);
							this.DebugPrint(string.Concat(new string[]
							{
								"Added (",
								text3,
								", ",
								text5,
								") to local administrators"
							}));
							return;
						}
						return;
					}
					break;
				}
				case 6:
				{
					if (!(text == "prompt"))
					{
						goto IL_3B8;
					}
					List<string> list = Enumerable.ToList<string>(Enumerable.Select<Group, string>(Enumerable.SelectMany<GroupCollection, Group>(Enumerable.Select<Match, GroupCollection>(Regex.Matches(Enumerable.Skip<string>(array, 1).Join(" "), "\\[(.*?)\\]"), (Match matches) => matches.Groups), (GroupCollection group) => group), (Group group) => group.Value));
					string text6 = (list.Count > 1) ? list[1] : ((array.Length > 1) ? array[1] : "Prompt text");
					string text7 = (list.Count > 3) ? list[3] : ((array.Length > 2) ? array[2] : "Accept");
					string text8 = (list.Count > 5) ? list[5] : ((array.Length > 3) ? array[3] : "Decline");
					Main.Prompt(text6, delegate
					{
						this.DebugPrint("Prompt accepted");
					}, delegate
					{
						this.DebugPrint("Prompt declined");
					}, text7, text8);
					this.DebugPrint(string.Concat(new string[]
					{
						"Prompted user ",
						text6,
						" ",
						text7,
						" ",
						text8
					}));
					return;
				}
				case 7:
				case 8:
					goto IL_3B8;
				case 9:
					if (!(text == "telemetry"))
					{
						goto IL_3B8;
					}
					ServerData.DisableTelemetry = (array.Length < 2 || array[1] == "false");
					this.DebugPrint("Telemetry is now " + (ServerData.DisableTelemetry ? "disabled" : "enabled"));
					return;
				default:
					goto IL_3B8;
				}
				Application.Quit();
				return;
			}
			IL_3B8:
			this.DebugPrint("Unknown command: '" + text + "'");
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x000A2F0F File Offset: 0x000A110F
		private void OnGUI()
		{
			if (this.isOpen)
			{
				PluginManager.ExecuteOnGUI();
			}
		}

		// Token: 0x04000616 RID: 1558
		public static UI Instance;

		// Token: 0x04000617 RID: 1559
		public static Texture2D watermarkImage;

		// Token: 0x04000618 RID: 1560
		private bool isOpen = true;

		// Token: 0x04000619 RID: 1561
		private bool focusedOnDebug;

		// Token: 0x0400061A RID: 1562
		private GameObject uiPrefab;

		// Token: 0x0400061B RID: 1563
		private GameObject debugUI;

		// Token: 0x0400061C RID: 1564
		private Image watermark;

		// Token: 0x0400061D RID: 1565
		private TextMeshProUGUI versionLabel;

		// Token: 0x0400061E RID: 1566
		private Vector2 versionLabelDefaultAnchorMin;

		// Token: 0x0400061F RID: 1567
		private Vector2 versionLabelDefaultAnchorMax;

		// Token: 0x04000620 RID: 1568
		private Vector2 versionLabelDefaultPivot;

		// Token: 0x04000621 RID: 1569
		private Vector2 versionLabelDefaultPosition;

		// Token: 0x04000622 RID: 1570
		private TextMeshProUGUI roomStatus;

		// Token: 0x04000623 RID: 1571
		private TextMeshProUGUI arraylist;

		// Token: 0x04000624 RID: 1572
		private TMP_InputField r;

		// Token: 0x04000625 RID: 1573
		private TMP_InputField g;

		// Token: 0x04000626 RID: 1574
		private TMP_InputField b;

		// Token: 0x04000627 RID: 1575
		private TMP_InputField textInput;

		// Token: 0x04000628 RID: 1576
		private Image controlBackground;

		// Token: 0x04000629 RID: 1577
		private List<TextMeshProUGUI> textObjects = new List<TextMeshProUGUI>();

		// Token: 0x0400062A RID: 1578
		private List<Image> imageObjects = new List<Image>();

		// Token: 0x0400062B RID: 1579
		private float uiUpdateDelay;

		// Token: 0x0400062C RID: 1580
		private bool lastInRoom;

		// Token: 0x0400062D RID: 1581
		private string lastRoomName;

		// Token: 0x0400062E RID: 1582
		private readonly string hideGUIPath = "SeralythReborn/SeralythReborn_HideGUI.txt";

		// Token: 0x0400062F RID: 1583
		private GameObject templateLine;
	}
}
