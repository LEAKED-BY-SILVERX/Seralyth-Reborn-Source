using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using GorillaLocomotion;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Extensions;
using SeralythReborn.Menu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SeralythReborn.Managers
{
	// Token: 0x020000C3 RID: 195
	public class NotificationManager : MonoBehaviour
	{
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x000A7971 File Offset: 0x000A5B71
		// (set) Token: 0x06000B6D RID: 2925 RVA: 0x000A7978 File Offset: 0x000A5B78
		public static NotificationManager Instance { get; private set; }

		// Token: 0x06000B6E RID: 2926 RVA: 0x000A7980 File Offset: 0x000A5B80
		private void Start()
		{
			NotificationManager.Instance = this;
			LogManager.Log("Notifications loaded");
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x000A7994 File Offset: 0x000A5B94
		private void Init()
		{
			this.mainCamera = Camera.main.gameObject;
			GameObject gameObject = new GameObject("SeralythReborn_NotificationParent");
			gameObject.transform.position = this.mainCamera.transform.position;
			this.canvas = new GameObject("Canvas");
			this.canvas.AddComponent<Canvas>();
			this.canvas.AddComponent<CanvasScaler>();
			this.canvas.AddComponent<GraphicRaycaster>();
			Canvas component = this.canvas.GetComponent<Canvas>();
			component.enabled = true;
			component.renderMode = RenderMode.WorldSpace;
			component.worldCamera = this.mainCamera.GetComponent<Camera>();
			RectTransform component2 = this.canvas.GetComponent<RectTransform>();
			component2.sizeDelta = new Vector2(5f, 5f);
			component2.position = this.mainCamera.transform.position;
			this.canvas.transform.parent = gameObject.transform;
			component2.localPosition = new Vector3(0f, 0f, 1.6f);
			component2.localScale = Vector3.one;
			Vector3 eulerAngles = component2.rotation.eulerAngles;
			eulerAngles.y = -270f;
			component2.rotation = Quaternion.Euler(eulerAngles);
			NotificationManager.notificationText = this.CreateText(this.canvas.transform, new Vector3(-1f, -1f, -0.5f), new Vector2(450f, 210f), 30, TextAlignmentOptions.BottomLeft);
			NotificationManager.arraylistText = this.CreateText(this.canvas.transform, new Vector3(-1f, -1f, -0.5f), new Vector2(450f, 1000f), 20, TextAlignmentOptions.TopLeft);
			NotificationManager.informationText = this.CreateText(this.canvas.transform, new Vector3(-1f, -1f, 0.5f), new Vector2(450f, 1000f), 30, TextAlignmentOptions.TopRight);
			base.StartCoroutine(this.SetShaderAfterInit());
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x000A7B98 File Offset: 0x000A5D98
		private TextMeshProUGUI CreateText(Transform parent, Vector3 localPos, Vector2 size, int fontSize, TextAlignmentOptions anchor)
		{
			TextMeshProUGUI textMeshProUGUI = new GameObject
			{
				transform = 
				{
					parent = parent
				}
			}.AddComponent<TextMeshProUGUI>();
			textMeshProUGUI.SafeSetText("");
			textMeshProUGUI.fontSize = (float)fontSize;
			textMeshProUGUI.SafeSetFont(Main.AgencyFB);
			textMeshProUGUI.rectTransform.sizeDelta = size;
			textMeshProUGUI.alignment = anchor;
			textMeshProUGUI.overflowMode = ((anchor == TextAlignmentOptions.BottomLeft) ? TextOverflowModes.Overflow : TextOverflowModes.Truncate);
			textMeshProUGUI.rectTransform.localScale = new Vector3(0.0033333334f, 0.0033333334f, 0.33333334f);
			textMeshProUGUI.rectTransform.localPosition = localPos;
			textMeshProUGUI.characterSpacing = -9f;
			return textMeshProUGUI;
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x000A7C38 File Offset: 0x000A5E38
		private void FixedUpdate()
		{
			try
			{
				if (!this.hasInitialized && Camera.main != null)
				{
					this.Init();
					this.hasInitialized = true;
				}
				this.canvas.GetComponent<CanvasScaler>().dynamicPixelsPerUnit = 2f;
				this.canvas.transform.position = this.mainCamera.transform.TransformPoint(0f, 0f, 1.6f);
				this.canvas.transform.rotation = this.mainCamera.transform.rotation * Quaternion.Euler(0f, 90f, 0f);
				this.canvas.transform.localScale = Vector3.one * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
				NotificationManager.UpdateNotificationExpiry();
				try
				{
					NotificationManager.arraylistText.SafeSetFont(Main.activeFont);
					NotificationManager.arraylistText.SafeSetFontStyle(Main.activeFontStyle);
					NotificationManager.arraylistText.SafeSetFontSize((float)Main.arraylistScale);
					NotificationManager.arraylistText.Chams();
					NotificationManager.notificationText.SafeSetFont(Main.activeFont);
					NotificationManager.notificationText.SafeSetFontStyle(Main.activeFontStyle);
					NotificationManager.notificationText.SafeSetFontSize((float)Main.notificationScale);
					NotificationManager.notificationText.rectTransform.localPosition = new Vector3(-1f, Main.disableNotifications ? -100f : -1f, -0.5f);
					NotificationManager.notificationText.Chams();
					NotificationManager.informationText.SafeSetFont(Main.activeFont);
					NotificationManager.informationText.SafeSetFontStyle(Main.activeFontStyle);
					NotificationManager.informationText.SafeSetFontSize((float)Main.overlayScale);
					NotificationManager.informationText.Chams();
					Main.FollowMenuSettings(NotificationManager.arraylistText, null);
					Main.FollowMenuSettings(NotificationManager.notificationText, null);
					Main.FollowMenuSettings(NotificationManager.informationText, null);
				}
				catch
				{
				}
				NotificationManager.arraylistText.rectTransform.localPosition = new Vector3(-1f, -1f, Main.flipArraylist ? 0.5f : -0.5f);
				NotificationManager.arraylistText.alignment = (Main.flipArraylist ? TextAlignmentOptions.TopRight : TextAlignmentOptions.TopLeft);
				NotificationManager.informationText.rectTransform.localPosition = new Vector3(-1f, -1f, Main.flipArraylist ? -0.5f : 0.5f);
				NotificationManager.informationText.alignment = (Main.flipArraylist ? TextAlignmentOptions.TopLeft : TextAlignmentOptions.TopRight);
				if (NotificationManager.information.Count > 0)
				{
					Color targetColor = Buttons.GetIndex("Swap GUI Colors").enabled ? Main.buttonColors[1].GetCurrentColor(0f) : Main.backgroundColor.GetCurrentColor(0f);
					List<string> values = Enumerable.ToList<string>(Enumerable.Select<ValueTuple<string, float>, string>(Enumerable.OrderByDescending<ValueTuple<string, float>, float>(Enumerable.Select<string, ValueTuple<string, float>>(Enumerable.Select<KeyValuePair<string, string>, string>(NotificationManager.information, (KeyValuePair<string, string> item) => string.Concat(new string[]
					{
						"<color=#",
						Main.ColorToHex(targetColor),
						">",
						item.Key,
						"</color> <color=#",
						Main.ColorToHex(Main.textColors[1].GetColor(0)),
						">",
						item.Value,
						"</color>"
					})), (string line) => new ValueTuple<string, float>(line, NotificationManager.informationText.GetPreferredValues(Main.NoRichtextTags(line, "")).x)), ([TupleElementNames(new string[]
					{
						"text",
						"width"
					})] ValueTuple<string, float> t) => t.Item2), ([TupleElementNames(new string[]
					{
						"text",
						"width"
					})] ValueTuple<string, float> t) => t.Item1));
					NotificationManager.informationText.SafeSetText(string.Join("\n", values));
					NotificationManager.informationText.color = Color.white;
				}
				else if (!NotificationManager.informationText.text.IsNullOrEmpty())
				{
					NotificationManager.informationText.SafeSetText("");
				}
				if (Main.showEnabledModsVR)
				{
					if (Time.time > this.updateArraylistTimer)
					{
						this.updateArraylistTimer = Time.time + (Main.advancedArraylist ? 0.1f : 0.5f);
						List<string> list = new List<string>();
						int num = 0;
						foreach (ButtonInfo[] array in Buttons.buttons)
						{
							foreach (ButtonInfo buttonInfo in array)
							{
								try
								{
									if (!Enumerable.Contains<ButtonInfo>(Buttons.buttons[Buttons.GetCategory("Temporary Category")], buttonInfo) && !buttonInfo.hideFromArraylist)
									{
										if (buttonInfo.enabled && (!Main.hideSettings || (Main.hideSettings && !Buttons.categoryNames[num].Contains("Settings"))))
										{
											string text = buttonInfo.overlapText ?? buttonInfo.buttonText;
											if (Main.inputTextColor != "green")
											{
												text = text.Replace(" <color=grey>[</color><color=green>", " <color=grey>[</color><color=" + Main.inputTextColor + ">");
											}
											text = Main.FixTMProTags(text);
											text = Main.FollowMenuSettings(text, true, false);
											list.Add(text);
										}
									}
								}
								catch
								{
								}
							}
							num++;
						}
						string[] array2 = Enumerable.ToArray<string>(Enumerable.Select<ValueTuple<string, float>, string>(Enumerable.OrderByDescending<ValueTuple<string, float>, float>(Enumerable.Select<string, ValueTuple<string, float>>(list, (string s) => new ValueTuple<string, float>(s, NotificationManager.arraylistText.GetPreferredValues(Main.NoRichtextTags(s, "")).x)), ([TupleElementNames(new string[]
						{
							"text",
							"width"
						})] ValueTuple<string, float> t) => t.Item2), ([TupleElementNames(new string[]
						{
							"text",
							"width"
						})] ValueTuple<string, float> t) => t.Item1));
						StringBuilder stringBuilder = new StringBuilder();
						for (int k = 0; k < array2.Length; k++)
						{
							if (Main.advancedArraylist)
							{
								stringBuilder.Append(Main.flipArraylist ? "..." : "...").Append('\n');
							}
							else
							{
								stringBuilder.Append(array2[k]).Append('\n');
							}
						}
						NotificationManager.arraylistText.SafeSetText(stringBuilder.ToString());
						NotificationManager.arraylistText.color = (Buttons.GetIndex("Swap GUI Colors").enabled ? Main.textColors[1].GetColor(0) : Main.backgroundColor.GetCurrentColor(0f));
					}
				}
				else if (!NotificationManager.arraylistText.text.IsNullOrEmpty())
				{
					NotificationManager.arraylistText.SafeSetText("");
				}
				if (Main.lowercaseMode)
				{
					if (!NotificationManager.arraylistText.text.IsNullOrEmpty())
					{
						NotificationManager.arraylistText.SafeSetText(NotificationManager.arraylistText.text.ToLower());
					}
					if (!NotificationManager.notificationText.text.IsNullOrEmpty())
					{
						NotificationManager.notificationText.SafeSetText(NotificationManager.notificationText.text.ToLower());
					}
					if (!NotificationManager.informationText.text.IsNullOrEmpty())
					{
						NotificationManager.informationText.SafeSetText(NotificationManager.informationText.text.ToLower());
					}
				}
				if (Main.uppercaseMode)
				{
					if (!NotificationManager.arraylistText.text.IsNullOrEmpty())
					{
						NotificationManager.arraylistText.SafeSetText(NotificationManager.arraylistText.text.ToUpper());
					}
					if (!NotificationManager.notificationText.text.IsNullOrEmpty())
					{
						NotificationManager.notificationText.SafeSetText(NotificationManager.notificationText.text.ToUpper());
					}
					if (!NotificationManager.informationText.text.IsNullOrEmpty())
					{
						NotificationManager.informationText.SafeSetText(NotificationManager.informationText.text.ToUpper());
					}
				}
				this.canvas.layer = (Buttons.GetIndex("Hide Notifications on Camera").enabled ? 19 : 0);
			}
			catch (Exception log)
			{
				LogManager.Log(log);
			}
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x000A83F0 File Offset: 0x000A65F0
		public static void SendNotification(string notificationText, int clearTime = -1, bool vibrate = true)
		{
			if (clearTime < 0)
			{
				clearTime = Main.notificationDecayTime;
			}
			if (Main.disableNotifications && !Buttons.GetIndex("Conduct Notifications").enabled)
			{
				return;
			}
			try
			{
				if (Main.translate)
				{
					if (!TranslationManager.translateCache.ContainsKey(notificationText))
					{
						TranslationManager.TranslateText(notificationText, delegate
						{
							NotificationManager.SendNotification(notificationText, clearTime, true);
						});
						return;
					}
					notificationText = TranslationManager.TranslateText(notificationText, null);
				}
				if ((!NotificationManager.soundOnError || notificationText.Contains("<color=red>ERROR</color>")) && Time.time > Main.timeMenuStarted + 5f)
				{
					SoundManager.Play(SoundManager.DefaultSounds["Notification"], null, delegate(AudioClip clip)
					{
						AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, (float)Main.buttonClickVolume / 10f);
					}, null, false, false, false, vibrate);
				}
				if (Main.inputTextColor != "green")
				{
					notificationText = notificationText.Replace("<color=green>", "<color=" + Main.inputTextColor + ">");
				}
				notificationText = Main.FixTMProTags(notificationText);
				if (Main.hideBrackets)
				{
					notificationText = notificationText.Replace("[", "").Replace("]", "");
				}
				notificationText = notificationText.TrimEnd(new char[]
				{
					'\n',
					'\r'
				});
				float expireTime = Time.time + (float)clearTime / 1000f;
				NotificationManager.NotificationEntry notificationEntry;
				if (NotificationManager.activeNotifications.Count <= 0)
				{
					notificationEntry = null;
				}
				else
				{
					List<NotificationManager.NotificationEntry> list = NotificationManager.activeNotifications;
					notificationEntry = list[list.Count - 1];
				}
				NotificationManager.NotificationEntry notificationEntry2 = notificationEntry;
				if (notificationEntry2 != null && NotificationManager.PreviousNotifi == notificationText && Main.stackNotifications)
				{
					notificationEntry2.Counter++;
					notificationEntry2.ExpireTime = expireTime;
					NotificationManager.NotifiCounter = notificationEntry2.Counter;
				}
				else
				{
					NotificationManager.NotifiCounter = 0;
					NotificationManager.PreviousNotifi = notificationText;
					NotificationManager.activeNotifications.Add(new NotificationManager.NotificationEntry
					{
						RawText = notificationText,
						BaseDisplay = notificationText,
						Counter = 0,
						ExpireTime = expireTime
					});
				}
				NotificationManager.RebuildNotificationText();
				if (Main.lowercaseMode)
				{
					NotificationManager.notificationText.SafeSetText(NotificationManager.notificationText.text.ToLower());
				}
				if (Main.uppercaseMode)
				{
					NotificationManager.notificationText.SafeSetText(NotificationManager.notificationText.text.ToUpper());
				}
				if (NotificationManager.narrateNotifications)
				{
					Main.NarrateText(Main.NoRichtextTags(NotificationManager.noPrefix ? NotificationManager.RemovePrefix(notificationText) : notificationText, ""));
				}
			}
			catch (Exception ex)
			{
				LogManager.LogError("Notification failed.\nNotification: " + notificationText + "\nException: " + ex.Message);
			}
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x000A86FC File Offset: 0x000A68FC
		public static void PlayNotificationSound()
		{
			SoundManager.Play(SoundManager.DefaultSounds["Notification"], null, delegate(AudioClip clip)
			{
				AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, (float)Main.buttonClickVolume / 10f);
			}, null, false, false, false, true);
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x000A8737 File Offset: 0x000A6937
		public static void ClearAllNotifications()
		{
			NotificationManager.activeNotifications.Clear();
			NotificationManager.notificationText.SafeSetText("");
		}

		// Token: 0x06000B75 RID: 2933 RVA: 0x000A8754 File Offset: 0x000A6954
		public static void ClearPastNotifications(int amount)
		{
			if (NotificationManager.activeNotifications.Count == 0)
			{
				return;
			}
			int count = Math.Min(amount, NotificationManager.activeNotifications.Count);
			NotificationManager.activeNotifications.RemoveRange(0, count);
			NotificationManager.RebuildNotificationText();
		}

		// Token: 0x06000B76 RID: 2934 RVA: 0x000A8790 File Offset: 0x000A6990
		private static void UpdateNotificationExpiry()
		{
			if (NotificationManager.activeNotifications.Count == 0)
			{
				return;
			}
			bool flag = false;
			for (int i = NotificationManager.activeNotifications.Count - 1; i >= 0; i--)
			{
				if (Time.time >= NotificationManager.activeNotifications[i].ExpireTime)
				{
					NotificationManager.activeNotifications.RemoveAt(i);
					flag = true;
				}
			}
			if (flag)
			{
				NotificationManager.RebuildNotificationText();
			}
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x000A87F0 File Offset: 0x000A69F0
		private static void RebuildNotificationText()
		{
			List<string> list = new List<string>(NotificationManager.activeNotifications.Count);
			foreach (NotificationManager.NotificationEntry notificationEntry in NotificationManager.activeNotifications)
			{
				list.Add((notificationEntry.Counter > 0) ? string.Format("{0} <color=grey>(x{1})</color>", notificationEntry.BaseDisplay, notificationEntry.Counter + 1) : notificationEntry.BaseDisplay);
			}
			string text = string.Join(Environment.NewLine, list);
			if (NotificationManager.noRichText)
			{
				text = Main.NoRichtextTags(text, "");
			}
			NotificationManager.notificationText.SafeSetText(text);
			NotificationManager.notificationText.richText = !NotificationManager.noRichText;
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x000A88BC File Offset: 0x000A6ABC
		private IEnumerator SetShaderAfterInit()
		{
			return new NotificationManager.<SetShaderAfterInit>d__30(0);
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x000A88C4 File Offset: 0x000A6AC4
		private static string RemovePrefix(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			return NotificationManager.PrefixRegex.Replace(text, "");
		}

		// Token: 0x0400067B RID: 1659
		public GameObject canvas;

		// Token: 0x0400067C RID: 1660
		private GameObject mainCamera;

		// Token: 0x0400067D RID: 1661
		public static string PreviousNotifi;

		// Token: 0x0400067E RID: 1662
		public static readonly Dictionary<string, string> information = new Dictionary<string, string>();

		// Token: 0x0400067F RID: 1663
		public static TextMeshProUGUI notificationText;

		// Token: 0x04000680 RID: 1664
		public static TextMeshProUGUI arraylistText;

		// Token: 0x04000681 RID: 1665
		public static TextMeshProUGUI informationText;

		// Token: 0x04000682 RID: 1666
		private bool hasInitialized;

		// Token: 0x04000683 RID: 1667
		public static bool noRichText;

		// Token: 0x04000684 RID: 1668
		public static bool soundOnError;

		// Token: 0x04000685 RID: 1669
		public static bool noPrefix;

		// Token: 0x04000686 RID: 1670
		public static bool narrateNotifications;

		// Token: 0x04000687 RID: 1671
		public static int NotifiCounter;

		// Token: 0x04000688 RID: 1672
		private static readonly List<NotificationManager.NotificationEntry> activeNotifications = new List<NotificationManager.NotificationEntry>();

		// Token: 0x04000689 RID: 1673
		private float updateArraylistTimer;

		// Token: 0x0400068A RID: 1674
		private static readonly Regex PrefixRegex = new Regex("^<color=grey>\\[</color><color=[^>]+>.*?</color><color=grey>\\]</color> ", 8);

		// Token: 0x020002DD RID: 733
		private class NotificationEntry
		{
			// Token: 0x04000EFE RID: 3838
			public string RawText;

			// Token: 0x04000EFF RID: 3839
			public string BaseDisplay;

			// Token: 0x04000F00 RID: 3840
			public int Counter;

			// Token: 0x04000F01 RID: 3841
			public float ExpireTime;
		}
	}
}
