using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using GameObjectScheduling;
using GorillaExtensions;
using GorillaGameModes;
using GorillaLocomotion;
using GorillaNetworking;
using GorillaTag.Rendering;
using GorillaTagScripts;
using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;
using SeralythReborn.Classes.Menu;
using SeralythReborn.Classes.Mods;
using SeralythReborn.Extensions;
using SeralythReborn.Managers;
using SeralythReborn.Menu;
using SeralythReborn.Patches.Menu;
using SeralythReborn.Utilities;
using TMPro;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.UI;

namespace SeralythReborn.Mods
{
	// Token: 0x020000AE RID: 174
	public class Visuals
	{
		// Token: 0x06000956 RID: 2390 RVA: 0x0005FAAC File Offset: 0x0005DCAC
		public static void Visualize(PrimitiveType shape, Vector3 position, Quaternion rotation, Vector3 scale, Color color, long? indexId = null, float alpha = 0.25f, float rangeKeyComponent = 0f)
		{
			long item = indexId ?? BitPackUtils.PackWorldPosForNetwork(position);
			ValueTuple<long, float, PrimitiveType> key = new ValueTuple<long, float, PrimitiveType>(item, rangeKeyComponent, shape);
			GameObject gameObject;
			if (!Visuals.visualizePool.TryGetValue(key, out gameObject))
			{
				gameObject = GameObject.CreatePrimitive(shape);
				Object.Destroy(gameObject.GetComponent<Collider>());
				Visuals.visualizePool.Add(key, gameObject);
			}
			gameObject.SetActive(true);
			gameObject.transform.position = position;
			gameObject.transform.localScale = scale;
			gameObject.transform.rotation = rotation;
			if (Buttons.GetIndex("Hidden on Camera").enabled)
			{
				gameObject.layer = 19;
			}
			Renderer component = gameObject.GetComponent<Renderer>();
			Color color2 = color;
			color2.a = alpha;
			component.material.shader = Shader.Find("GUI/Text Shader");
			component.material.color = color2;
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x0005FB84 File Offset: 0x0005DD84
		public static void ConductDebug()
		{
			if (Time.time < Visuals.debugUpdateTimer)
			{
				return;
			}
			Visuals.debugUpdateTimer = Time.time + 1f;
			TextMeshPro component = Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/CodeOfConductHeadingText").GetComponent<TextMeshPro>();
			TextMeshPro component2 = Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/COCBodyText_TitleData").GetComponent<TextMeshPro>();
			component.text = "DEBUG INFO";
			component2.richText = true;
			string text = "";
			text = text + string.Format("<color=blue><b>SeralythReborn</b></color> {0}  <color=grey>|</color>  Users Online:  {1}", "5.0.1", ServerData.onlineUsers) + "\\n \\n";
			string text2 = "<color=red>" + MathF.Floor(PlayerPrefs.GetFloat("redValue") * 255f).ToString() + "</color>";
			string text3 = ", <color=green>" + MathF.Floor(PlayerPrefs.GetFloat("greenValue") * 255f).ToString() + "</color>";
			string text4 = ", <color=blue>" + MathF.Floor(PlayerPrefs.GetFloat("blueValue") * 255f).ToString() + "</color>";
			string text5 = "<color=red>" + MathF.Round(PlayerPrefs.GetFloat("redValue") * 9f).ToString() + "</color>";
			string text6 = ", <color=green>" + MathF.Round(PlayerPrefs.GetFloat("greenValue") * 9f).ToString() + "</color>";
			string text7 = ", <color=blue>" + MathF.Round(PlayerPrefs.GetFloat("blueValue") * 9f).ToString() + "</color>";
			text = string.Concat(new string[]
			{
				text,
				"<color=green>Color</color><color=grey>:</color> ",
				text2,
				text3,
				text4,
				" <color=grey>[</color>",
				text5,
				text6,
				text7,
				"<color=grey>]</color>\\n"
			});
			string text8 = (NetworkSystem.Instance.InRoom && PhotonNetwork.IsMasterClient) ? "<color=grey> [</color><color=red>Master</color><color=grey>]</color>" : "";
			string[] array = new string[5];
			array[0] = text;
			array[1] = "<color=green>Name</color><color=grey>:</color> ";
			int num = 2;
			Player localPlayer = PhotonNetwork.LocalPlayer;
			array[num] = ((localPlayer != null) ? localPlayer.NickName : null);
			array[3] = text8;
			array[4] = "\\n";
			text = string.Concat(array);
			string str = text;
			string str2 = "<color=green>ID</color><color=grey>:</color> ";
			string str3;
			if (!Settings.hideId)
			{
				Player localPlayer2 = PhotonNetwork.LocalPlayer;
				str3 = ((localPlayer2 != null) ? localPlayer2.UserId : null);
			}
			else
			{
				str3 = "Hidden";
			}
			text = str + str2 + str3 + "\\n";
			string systemCopyBuffer = GUIUtility.systemCopyBuffer;
			text = text + "<color=green>Clip</color><color=grey>:</color> " + ((systemCopyBuffer != null && systemCopyBuffer.Length > 35) ? systemCopyBuffer.Substring(0, 35) : systemCopyBuffer) + "\\n";
			text = string.Concat(new string[]
			{
				text,
				Main.lastDeltaTime.ToString(),
				" <color=green>FPS</color> <color=grey>|</color> ",
				PhotonNetwork.GetPing().ToString(),
				" <color=green>Ping</color>\\n"
			});
			string text9 = NetworkSystem.Instance.InRoom ? (NetworkSystem.Instance.SessionIsPrivate ? "Private" : "Public") : "Not in room";
			text = string.Concat(new string[]
			{
				text,
				"<color=green>",
				NetworkSystem.Instance.regionNames[NetworkSystem.Instance.currentRegionIndex].ToUpper(),
				"</color> ",
				PhotonNetwork.PlayerList.Length.ToString(),
				" <color=green>Players</color> <color=grey>|</color> ",
				text9,
				"\\n \\n"
			});
			string text10 = "";
			if (Time.time > 5f)
			{
				Dictionary<string, string> administrators = ServerData.Administrators;
				Player localPlayer3 = PhotonNetwork.LocalPlayer;
				string text11;
				if (administrators.TryGetValue(((localPlayer3 != null) ? localPlayer3.UserId : null) ?? string.Empty, out text11))
				{
					text10 = " <color=grey>|</color> <color=red>Console " + (ServerData.SuperAdministrators.Contains(text11) ? "Super " : "") + "Admin</color>";
				}
			}
			text = string.Concat(new string[]
			{
				text,
				"<color=green>Theme</color> ",
				Main.themeType.ToString(),
				text10,
				"\n"
			});
			text = text + "<color=green>Preferences Directory</color><color=grey>:</color> " + FileUtilities.GetGamePath() + "/SeralythReborn";
			component2.SafeSetText(text);
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0005FFB0 File Offset: 0x0005E1B0
		public static void ToggleSnow(bool enable)
		{
			GameObject gameObject = Main.GetObject("Environment Objects/LocalObjects_Prefab/Forest/Environment/WeatherDayNight").transform.Find("snow").gameObject;
			gameObject.SetActive(enable);
			gameObject.transform.position += Vector3.one * (enable ? 0.001f : -0.001f);
			gameObject.GetComponent<TimeOfDayDependentAudio>().enabled = !enable;
			gameObject.transform.Find("snow partic").gameObject.SetActive(enable);
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x0006003C File Offset: 0x0005E23C
		public static void WeatherChange(bool rain)
		{
			for (int i = 0; i < BetterDayNightManager.instance.weatherCycle.Length; i++)
			{
				BetterDayNightManager.instance.weatherCycle[i] = (rain ? BetterDayNightManager.WeatherType.Raining : BetterDayNightManager.WeatherType.None);
			}
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x00060077 File Offset: 0x0005E277
		public static void DisableFog()
		{
			ZoneShaderSettings.activeInstance.SetGroundFogValue(Color.clear, 0f, 0f, 0f);
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x00060097 File Offset: 0x0005E297
		public static void EnableFog()
		{
			ZoneShaderSettings.activeInstance.SetGroundFogValue(new Color(0.9569f, 0.6941f, 0.502f, 0.1216f), 40f, 10f, 40f);
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x000600CC File Offset: 0x0005E2CC
		public static void DisableAmbience()
		{
			foreach (TimeOfDayDependentAudio timeOfDayDependentAudio in Main.GetAllType<TimeOfDayDependentAudio>(5f))
			{
				if (timeOfDayDependentAudio.currentVolume != 0f && !Visuals.ambientObjects.ContainsKey(timeOfDayDependentAudio))
				{
					Visuals.ambientObjects.Add(timeOfDayDependentAudio, timeOfDayDependentAudio.currentVolume);
					timeOfDayDependentAudio.currentVolume = 0f;
				}
			}
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0006012C File Offset: 0x0005E32C
		public static void EnableAmbience()
		{
			foreach (KeyValuePair<TimeOfDayDependentAudio, float> keyValuePair in Visuals.ambientObjects)
			{
				keyValuePair.Key.currentVolume = keyValuePair.Value;
			}
			Visuals.ambientObjects.Clear();
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00060194 File Offset: 0x0005E394
		public static void ResetFog()
		{
			ZoneShaderSettings.activeInstance.CopySettings(ZoneShaderSettings.defaultsInstance, false);
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x000601A8 File Offset: 0x0005E3A8
		public static void CoreESP()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Transparent Theme").enabled;
			Color color = enabled ? Main.backgroundColor.GetCurrentColor(0f) : new Color(0.41f, 0.05f, 0.7f);
			if (enabled2)
			{
				color.a = 0.5f;
			}
			List<GameEntity> list = Enumerable.ToList<GameEntity>(Enumerable.Where<GameEntity>(ManagerRegistry.GhostReactor.GameEntityManager.entities, (GameEntity entity) => entity != null && entity.typeId == Overpowered.ObjectByName["GhostReactorCollectibleCore"]));
			if (list.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i].transform;
				Visuals.Visualize(PrimitiveType.Sphere, transform.position, transform.rotation, transform.lossyScale, color, new long?((long)(i + 29875)), color.a, 0f);
			}
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x000602AC File Offset: 0x0005E4AC
		public static void CritterESP()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Transparent Theme").enabled;
			Color color = enabled ? Main.backgroundColor.GetCurrentColor(0f) : Color.green;
			if (enabled2)
			{
				color.a = 0.5f;
			}
			List<CrittersPawn> crittersPawns = CrittersManager.instance.crittersPawns;
			if (crittersPawns.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < crittersPawns.Count; i++)
			{
				Transform transform = crittersPawns[i].transform;
				Visuals.Visualize(PrimitiveType.Sphere, transform.position, transform.rotation, transform.lossyScale, color, new long?((long)(i - 192398)), color.a, 0f);
			}
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00060378 File Offset: 0x0005E578
		public static void CreatureESP()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Transparent Theme").enabled;
			Color color = enabled ? Main.backgroundColor.GetCurrentColor(0f) : Color.green;
			if (enabled2)
			{
				color.a = 0.5f;
			}
			ThrowableBug[] allType = Main.GetAllType<ThrowableBug>(5f);
			if (allType.Length == 0)
			{
				return;
			}
			for (int i = 0; i < allType.Length; i++)
			{
				Transform transform = allType[i].transform;
				Visuals.Visualize(PrimitiveType.Sphere, transform.position, transform.rotation, transform.lossyScale, color, new long?((long)(i - 201782)), color.a, 0f);
			}
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00060438 File Offset: 0x0005E638
		public static void EnemyESP()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Transparent Theme").enabled;
			Color color = enabled ? Main.backgroundColor.GetCurrentColor(0f) : new Color(0.41f, 0.05f, 0.7f);
			if (enabled2)
			{
				color.a = 0.5f;
			}
			List<GameEntity> list = Enumerable.ToList<GameEntity>(Enumerable.Where<GameEntity>(ManagerRegistry.GhostReactor.GameEntityManager.entities, (GameEntity entity) => entity != null && entity.gameObject.name.ToLower().Contains("enemy")));
			if (list.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i].transform;
				Visuals.Visualize(PrimitiveType.Sphere, transform.position, transform.rotation, transform.lossyScale, color, new long?((long)(i + 451980)), color.a, 0f);
			}
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0006053C File Offset: 0x0005E73C
		public static void ResourceESP()
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Transparent Theme").enabled;
			Color color = enabled ? Main.backgroundColor.GetCurrentColor(0f) : Color.green;
			if (enabled2)
			{
				color.a = 0.5f;
			}
			List<GameEntity> list = Enumerable.ToList<GameEntity>(Enumerable.Where<GameEntity>(ManagerRegistry.SuperInfection.GameEntityManager.entities, (GameEntity entity) => entity != null && entity.gameObject.name.Contains("Resource")));
			if (list.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				Transform transform = list[i].transform;
				Visuals.Visualize(PrimitiveType.Sphere, transform.position, transform.rotation, transform.lossyScale, color, new long?((long)(i + 451961280)), color.a, 0f);
			}
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0006062E File Offset: 0x0005E82E
		public static void SetFullbrightStatus(bool fullBright)
		{
			if (fullBright)
			{
				Visuals.previousFullbrightStatus = GameLightingManager.instance.customVertexLightingEnabled;
				GameLightingManager.instance.SetCustomDynamicLightingEnabled(false);
				return;
			}
			if (Visuals.previousFullbrightStatus)
			{
				GameLightingManager.instance.SetCustomDynamicLightingEnabled(true);
			}
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00060668 File Offset: 0x0005E868
		public static void RemoveBlindfold()
		{
			if (NetworkSystem.Instance.InRoom && Time.time > Visuals.removeBlindfoldDelay)
			{
				Visuals.removeBlindfoldDelay = Time.time + 0.5f;
				GameObject @object = Main.GetObject("Player Objects/Player VR Controller/GorillaPlayer/TurnParent/Main Camera");
				int childCount = @object.transform.childCount;
				for (int i = 0; i < childCount; i++)
				{
					GameObject gameObject = @object.transform.GetChild(i).gameObject;
					if (gameObject.name == "PropHunt_Blindfold_ForCameras_Prefab(Clone)")
					{
						Object.Destroy(gameObject);
					}
				}
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000966 RID: 2406 RVA: 0x000606EC File Offset: 0x0005E8EC
		public static TMP_SpriteAsset InfoSprites
		{
			get
			{
				if (Visuals._infoSpriteAsset == null)
				{
					Visuals._infoSpriteAsset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
					Visuals._infoSpriteAsset.name = "SeralythReborn_InfoSprites";
					Visuals.<>c__DisplayClass23_0 CS$<>8__locals1;
					CS$<>8__locals1.textureList = new List<Texture2D>();
					CS$<>8__locals1.spriteDataList = new List<ValueTuple<string, int>>();
					Visuals.<get_InfoSprites>g__AddSprite|23_0("Steam", AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Visuals/steam.png", "Images/Mods/Visuals/steam.png"), ref CS$<>8__locals1);
					Visuals.<get_InfoSprites>g__AddSprite|23_0("Standalone", AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Visuals/oculus.png", "Images/Mods/Visuals/oculus.png"), ref CS$<>8__locals1);
					Visuals.<get_InfoSprites>g__AddSprite|23_0("PC", AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Visuals/pc.png", "Images/Mods/Visuals/pc.png"), ref CS$<>8__locals1);
					for (int i = 1; i <= 5; i++)
					{
						Visuals.<get_InfoSprites>g__AddSprite|23_0(string.Format("Ping{0}", i), AssetUtilities.LoadTextureFromURL(string.Format("{0}/Images/Mods/Visuals/ping{1}.png", "https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server", i), string.Format("Images/Mods/Visuals/ping{0}.png", i)), ref CS$<>8__locals1);
					}
					int num = 512;
					Texture2D texture2D = new Texture2D(num, num);
					Rect[] array = texture2D.PackTextures(CS$<>8__locals1.textureList.ToArray(), 2, num);
					Visuals._infoSpriteAsset.spriteSheet = texture2D;
					Visuals._infoSpriteAsset.material = new Material(Shader.Find("TextMeshPro/Sprite"))
					{
						mainTexture = texture2D
					};
					Visuals._infoSpriteAsset.spriteInfoList = new List<TMP_Sprite>();
					Traverse.Create(Visuals._infoSpriteAsset).Field("m_Version").SetValue("1.1.0");
					Visuals._infoSpriteAsset.spriteGlyphTable.Clear();
					for (int j = 0; j < CS$<>8__locals1.spriteDataList.Count; j++)
					{
						Rect rect = array[j];
						TMP_SpriteGlyph item = new TMP_SpriteGlyph
						{
							index = (uint)j,
							metrics = new GlyphMetrics(rect.width * (float)texture2D.width, rect.height * (float)texture2D.height, -(rect.width * (float)texture2D.width) / 2f, rect.height * (float)texture2D.height * 0.8f, rect.width * (float)texture2D.width),
							glyphRect = new GlyphRect((int)(rect.x * (float)texture2D.width), (int)(rect.y * (float)texture2D.height), (int)(rect.width * (float)texture2D.width), (int)(rect.height * (float)texture2D.height)),
							scale = 1f,
							atlasIndex = 0
						};
						Visuals._infoSpriteAsset.spriteGlyphTable.Add(item);
					}
					Visuals._infoSpriteAsset.spriteCharacterTable.Clear();
					for (int k = 0; k < CS$<>8__locals1.spriteDataList.Count; k++)
					{
						string item2 = CS$<>8__locals1.spriteDataList[k].Item1;
						TMP_SpriteCharacter item3 = new TMP_SpriteCharacter(65534U, Visuals._infoSpriteAsset.spriteGlyphTable[k])
						{
							name = item2,
							scale = 1f,
							glyphIndex = (uint)k
						};
						Visuals._infoSpriteAsset.spriteCharacterTable.Add(item3);
					}
					Visuals._infoSpriteAsset.UpdateLookupTables();
				}
				return Visuals._infoSpriteAsset;
			}
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x00060A08 File Offset: 0x0005EC08
		public static void LeaderboardInfo()
		{
			foreach (GorillaScoreBoard gorillaScoreBoard in GorillaScoreboardTotalUpdater.allScoreboards)
			{
				gorillaScoreBoard.boardText.richText = true;
				TextMeshPro boardText = gorillaScoreBoard.boardText;
				if (boardText.spriteAsset == null)
				{
					boardText.spriteAsset = Visuals.InfoSprites;
				}
			}
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x00060A7C File Offset: 0x0005EC7C
		public static void InstantiateWatch()
		{
			GameObject gameObject = Object.Instantiate<GameObject>(VRRig.LocalRig.transform.Find("rig/hand.L/huntcomputer (1)").gameObject, Main.rightHand ? VRRig.LocalRig.transform.Find("rig/hand.R").transform : VRRig.LocalRig.transform.Find("rig/hand.L").transform, false);
			Object.DestroyImmediate(gameObject.GetComponent<GorillaHuntComputer>());
			Transform transform = gameObject.transform.Find("HuntWatch_ScreenLocal/Canvas/Anchor");
			transform.Find("Hat").gameObject.SetActive(false);
			transform.Find("Face").gameObject.SetActive(false);
			transform.Find("Badge").gameObject.SetActive(false);
			transform.Find("Material").gameObject.SetActive(false);
			transform.Find("Right Hand").gameObject.SetActive(false);
			transform.Find("Left Hand").gameObject.SetActive(false);
			GameObject gameObject2 = gameObject.transform.Find("HuntWatch_ScreenLocal").gameObject;
			if (Main.rightHand)
			{
				gameObject2.transform.localRotation = Quaternion.Euler(0f, 140f, 0f);
				gameObject2.transform.parent.localPosition += new Vector3(0.025f, 0f, 0f);
				gameObject2.transform.localPosition += new Vector3(0.025f, 0f, -0.035f);
			}
			GameObject gameObject3 = transform.Find("Text").gameObject;
			Object.DestroyImmediate(gameObject3.GetComponent<Text>());
			TextMeshProUGUI textMeshProUGUI = gameObject3.AddComponent<TextMeshProUGUI>();
			textMeshProUGUI.SafeSetFont(Main.activeFont);
			textMeshProUGUI.SafeSetFontStyle(Main.activeFontStyle);
			textMeshProUGUI.SafeSetFontSize(10f);
			textMeshProUGUI.SafeSetWrappingMode(TextWrappingModes.Normal);
			textMeshProUGUI.SafeSetOverflowMode(TextOverflowModes.Truncate);
			Main.Watches.Add(new Main.WatchInfo
			{
				gameObject = gameObject,
				text = textMeshProUGUI,
				shell = gameObject2,
				indicator = transform.Find("Left Hand").gameObject.GetComponent<Image>()
			});
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x00060CA8 File Offset: 0x0005EEA8
		public static void WatchOn()
		{
			Main.Watches[1].gameObject.SetActive(true);
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00060CC0 File Offset: 0x0005EEC0
		public static void WatchStep()
		{
			TextMeshProUGUI text = Main.Watches[1].text;
			if (text)
			{
				bool flag = !Visuals.infoWatchMenuName && !Visuals.infoWatchTime && !Visuals.infoWatchClip && !Visuals.infoWatchFPS && !Visuals.infoWatchCode;
				string text2 = "";
				if (Visuals.infoWatchMenuName || flag)
				{
					text2 = (Main.doCustomName ? Main.NoRichtextTags(Main.customMenuName, "") : "Seralyth Reborn") + "\n<color=grey>";
				}
				else if (!Visuals.infoWatchMenuName && !flag)
				{
					text2 = "<color=grey>";
				}
				if (Visuals.infoWatchFPS || flag)
				{
					text2 = text2 + Main.lastDeltaTime.ToString() + " FPS\n";
				}
				if (Visuals.infoWatchTime || flag)
				{
					text2 = text2 + DateTime.Now.ToString("hh:mm tt") + "\n";
				}
				if (Visuals.infoWatchCode)
				{
					text2 = text2 + (NetworkSystem.Instance.InRoom ? PhotonNetwork.CurrentRoom.Name : "Not in room") + "\n";
				}
				if (Visuals.infoWatchClip)
				{
					string systemCopyBuffer = GUIUtility.systemCopyBuffer;
					text2 = text2 + "Clip: " + ((systemCopyBuffer.Length > 20) ? systemCopyBuffer.Substring(0, 20) : systemCopyBuffer) + "\n";
				}
				text2 += "</color>";
				text.SafeSetText(Main.lowercaseMode ? text2.ToLower() : (Main.uppercaseMode ? text2.ToUpper() : text2));
				return;
			}
			LogManager.LogError("Watch text component not found");
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x00060E44 File Offset: 0x0005F044
		public static void WatchOff()
		{
			Main.Watches[1].gameObject.SetActive(false);
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x00060E5C File Offset: 0x0005F05C
		public static void DoCustomSkyboxColor()
		{
			Visuals.oldSkyMat = Main.GetObject("Environment Objects/LocalObjects_Prefab/Standard Sky").GetComponent<Renderer>().material;
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x00060E77 File Offset: 0x0005F077
		public static void CustomSkyboxColor()
		{
			Main.GetObject("Environment Objects/LocalObjects_Prefab/Standard Sky").GetComponent<Renderer>().material = CustomBoardManager.BoardMaterial;
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x00060E92 File Offset: 0x0005F092
		public static void UnCustomSkyboxColor()
		{
			Main.GetObject("Environment Objects/LocalObjects_Prefab/Standard Sky").GetComponent<Renderer>().material = Visuals.oldSkyMat;
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x00060EB0 File Offset: 0x0005F0B0
		public static void DrawGun()
		{
			if (Main.GetGunInput(false))
			{
				GameObject item = Main.RenderGun(new int?(GTPlayer.Instance.locomotionEnabledLayers)).Item2;
				if (Visuals.trailRenderer == null)
				{
					Visuals.trailRenderer = new GameObject("SeralythReborn_DrawGunTrail").AddComponent<TrailRenderer>();
					Visuals.trailRenderer.startWidth = 0.1f;
					Visuals.trailRenderer.endWidth = 0.1f;
					Visuals.trailRenderer.minVertexDistance = 0.05f;
					Visuals.trailRenderer.material.shader = Shader.Find("GUI/Text Shader");
					Visuals.trailRenderer.time = float.PositiveInfinity;
					Visuals.trailRenderer.startColor = Color.black;
					Visuals.trailRenderer.endColor = Color.black;
					if (Main.smoothLines)
					{
						Visuals.trailRenderer.numCapVertices = 10;
						Visuals.trailRenderer.numCornerVertices = 5;
					}
				}
				Visuals.trailRenderer.emitting = Main.GetGunInput(true);
				Visuals.trailRenderer.gameObject.transform.position = item.transform.position;
			}
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x00060FCB File Offset: 0x0005F1CB
		public static void DisableDrawGun()
		{
			if (Visuals.trailRenderer != null)
			{
				Object.Destroy(Visuals.trailRenderer.gameObject);
			}
			Visuals.trailRenderer = null;
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00060FF0 File Offset: 0x0005F1F0
		public static void OnHandTapGamesenseRing(VRRig rig, Vector3 position)
		{
			if (rig.isLocal)
			{
				return;
			}
			if (Vector3.Distance(GorillaTagger.Instance.bodyCollider.transform.position, position) > 20f)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
			Object.Destroy(gameObject.GetComponent<Collider>());
			if (enabled2)
			{
				gameObject.layer = 19;
			}
			if (Visuals.tapMat == null)
			{
				Visuals.tapMat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
				Visuals.tapMat.SetFloat("_Surface", 1f);
				Visuals.tapMat.SetFloat("_Blend", 0f);
				Visuals.tapMat.SetFloat("_SrcBlend", 5f);
				Visuals.tapMat.SetFloat("_DstBlend", 10f);
				Visuals.tapMat.SetFloat("_ZWrite", 0f);
				Visuals.tapMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
				Visuals.tapMat.renderQueue = 3000;
			}
			if (Visuals.tapTxt == null)
			{
				Visuals.tapTxt = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Visuals/footstep.png", "footstep.png");
			}
			if (Visuals.warningTxt == null)
			{
				Visuals.warningTxt = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Visuals/warning.png", "warning.png");
			}
			Renderer component = gameObject.GetComponent<Renderer>();
			component.material = Visuals.tapMat;
			component.material.mainTexture = ((VRRig.LocalRig.IsTagged() == rig.IsTagged()) ? Visuals.tapTxt : Visuals.warningTxt);
			Color color = rig.GetColor();
			if (enabled)
			{
				color = Main.backgroundColor.GetCurrentColor(0f);
			}
			if (enabled3)
			{
				color = new Color(color.r, color.g, color.b, 0.5f);
			}
			component.material.color = color;
			Visuals.handTaps.Add(new object[]
			{
				rig,
				position,
				Time.time,
				gameObject,
				color
			});
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x00061214 File Offset: 0x0005F414
		public static void GamesenseRing()
		{
			for (int i = Visuals.handTaps.Count - 1; i >= 0; i--)
			{
				object[] array = Visuals.handTaps[i];
				Vector3 a = (Vector3)array[1];
				float num = (float)array[2];
				GameObject gameObject = (GameObject)array[3];
				Color color = (Color)array[4];
				float num2 = Time.time - num;
				if (num2 > 1f || gameObject == null)
				{
					if (gameObject != null)
					{
						Object.Destroy(gameObject);
					}
					Visuals.handTaps.RemoveAt(i);
				}
				else
				{
					float x = Vector3.Dot((a - Camera.main.transform.position).normalized, Camera.main.transform.right);
					float y = Vector3.Dot((a - Camera.main.transform.position).normalized, Camera.main.transform.up);
					Vector2 vector = new Vector2(x, y);
					gameObject.transform.position = Camera.main.transform.position + Camera.main.transform.forward * 0.5f + (Camera.main.transform.right * vector.x + Camera.main.transform.up * vector.y) * 0.2f;
					gameObject.transform.rotation = Quaternion.LookRotation(gameObject.transform.position - Camera.main.transform.position, Camera.main.transform.up);
					gameObject.transform.localScale = new Vector3(0.05f, 0.05f, 0.01f);
					float a2 = Mathf.Clamp01(1f - num2);
					gameObject.GetComponent<Renderer>().material.color = new Color(color.r, color.g, color.b, a2);
				}
			}
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x00061434 File Offset: 0x0005F634
		public static void DisableGamesenseRing()
		{
			foreach (object[] array in Visuals.handTaps)
			{
				GameObject gameObject = (GameObject)array[3];
				if (gameObject != null)
				{
					Object.Destroy(gameObject);
				}
			}
			Visuals.handTaps.Clear();
			Delegate onHandTap = HandTapPatch.OnHandTap;
			Action<VRRig, Vector3> value;
			if ((value = Visuals.<>O.<0>__OnHandTapGamesenseRing) == null)
			{
				value = (Visuals.<>O.<0>__OnHandTapGamesenseRing = new Action<VRRig, Vector3>(Visuals.OnHandTapGamesenseRing));
			}
			HandTapPatch.OnHandTap = (Action<VRRig, Vector3>)Delegate.Remove(onHandTap, value);
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x000614D0 File Offset: 0x0005F6D0
		public static void ApplyPerformanceModeVisualStep(int index)
		{
			Visuals.PerformanceModeStepIndex = index;
			Visuals.PerformanceModeStep = (float)index / 10f;
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x000614E8 File Offset: 0x0005F6E8
		public static float GetLabelDistance(bool leftHand)
		{
			List<int> list;
			if (!Visuals.labelDistances.TryGetValue(leftHand, out list))
			{
				list = new List<int>
				{
					Time.frameCount
				};
				Visuals.labelDistances[leftHand] = list;
				return 0.2f;
			}
			if (list[0] == Time.frameCount)
			{
				list.Add(Time.frameCount);
				return 0.1f + (float)Time.frameCount * 0.1f;
			}
			list.Clear();
			list.Add(Time.frameCount);
			return 0.1f + (float)list.Count * 0.1f;
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00061578 File Offset: 0x0005F778
		public static void GetLabel(string codeName, bool leftHand, string text, Color color)
		{
			GameObject gameObject;
			if (!Visuals.labelDictionary.TryGetValue(codeName, out gameObject))
			{
				gameObject = new GameObject(codeName);
				if (Buttons.GetIndex("Hidden Labels").enabled)
				{
					gameObject.layer = 19;
				}
				gameObject.transform.localScale = Vector3.one * (0.25f * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f));
				Visuals.labelDictionary.Add(codeName, gameObject);
			}
			gameObject.SetActive(true);
			TextMeshPro orAddComponent = gameObject.GetOrAddComponent<TextMeshPro>();
			orAddComponent.color = color;
			orAddComponent.fontSize = 2.4f;
			orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
			orAddComponent.SafeSetFont(Main.activeFont);
			orAddComponent.alignment = TextAlignmentOptions.Center;
			orAddComponent.SafeSetText(text);
			gameObject.transform.position = (leftHand ? GorillaTagger.Instance.leftHandTransform : GorillaTagger.Instance.rightHandTransform).position + Vector3.up * (Visuals.GetLabelDistance(leftHand) * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f));
			gameObject.transform.LookAt(Camera.main.transform.position);
			gameObject.transform.Rotate(0f, 180f, 0f);
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x000616C4 File Offset: 0x0005F8C4
		public static void UpdatePlaytime()
		{
			CoroutineManager.instance.StartCoroutine(Visuals.Updateplaytime());
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x000616D6 File Offset: 0x0005F8D6
		private static IEnumerator Updateplaytime()
		{
			return new Visuals.<Updateplaytime>d__61(0);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x000616E0 File Offset: 0x0005F8E0
		public static void ExtraRoomInfo(bool? overlapInRoom = null)
		{
			if (overlapInRoom ?? NetworkSystem.Instance.InRoom)
			{
				object obj;
				NetworkSystem.Instance.CurrentRoom.CustomProps.TryGetValue("platform", out obj);
				object obj2;
				NetworkSystem.Instance.CurrentRoom.CustomProps.TryGetValue("language", out obj2);
				object obj3;
				NetworkSystem.Instance.CurrentRoom.CustomProps.TryGetValue("mmrTier", out obj3);
				NotificationManager.information["Language"] = (((obj2 != null) ? obj2.ToString() : null) ?? "Unknown");
				NotificationManager.information["Platform"] = (((obj != null) ? obj.ToString() : null) ?? "Unknown");
				if (obj3 != null)
				{
					NotificationManager.information["MMR Tier"] = obj3.ToString();
					return;
				}
			}
			else
			{
				NotificationManager.information.Remove("Language");
				NotificationManager.information.Remove("MMR Tier");
			}
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x000617E8 File Offset: 0x0005F9E8
		public static void VelocityLabel()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			Visuals.GetLabel("Velocity", false, string.Format("{0:F1}m/s", GorillaTagger.Instance.rigidbody.linearVelocity.magnitude), (GorillaTagger.Instance.rigidbody.linearVelocity.magnitude >= GTPlayer.Instance.maxJumpSpeed) ? Color.green : Color.white);
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00061860 File Offset: 0x0005FA60
		private static string FormatTimer(int seconds)
		{
			int num = seconds / 60;
			int num2 = seconds % 60;
			return string.Format("{0:D2}:{1:D2}", num, num2);
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00061890 File Offset: 0x0005FA90
		public static void TimeLabel()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			if (NetworkSystem.Instance.InRoom)
			{
				if (GameModeUtilities.InfectedList().Count > 0)
				{
					bool flag = VRRig.LocalRig.IsTagged();
					if (flag)
					{
						if (!Visuals.lastWasTagged)
						{
							Visuals.endTime = Time.time - Visuals.startTime;
						}
					}
					else if (Visuals.lastWasTagged)
					{
						Visuals.startTime = Time.time;
					}
					Visuals.lastWasTagged = flag;
					Visuals.GetLabel("Time", false, Visuals.FormatTimer(Mathf.FloorToInt(flag ? Visuals.endTime : (Time.time - Visuals.startTime))), flag ? Color.green : Color.white);
					return;
				}
				Visuals.startTime = Time.time;
			}
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00061948 File Offset: 0x0005FB48
		public static void PingOverlay()
		{
			Player masterClient = PhotonNetwork.MasterClient;
			VRRig vrrig = (masterClient != null) ? masterClient.VRRig() : null;
			if (!NetworkSystem.Instance.InRoom || PhotonNetwork.IsMasterClient || vrrig == null || !Main.playerPing.ContainsKey(vrrig))
			{
				NotificationManager.information["Ping"] = PhotonNetwork.GetPing().ToString() + "ms";
				return;
			}
			NotificationManager.information["Ping"] = (vrrig.GetPing() + PhotonNetwork.GetPing()).ToString() + "ms";
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x000619E4 File Offset: 0x0005FBE4
		public static void NearbyTaggerOverlay()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			float num = float.MaxValue;
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (vrrig.IsTagged() != VRRig.LocalRig.IsTagged())
				{
					float num2 = Vector3.Distance(GorillaTagger.Instance.headCollider.transform.position, vrrig.headMesh.transform.position);
					if (num2 < num)
					{
						num = num2;
					}
				}
			}
			if (!Mathf.Approximately(num, 3.4028235E+38f))
			{
				NotificationManager.information["Nearby"] = string.Format("{0:F1}m", num);
				return;
			}
			NotificationManager.information.Remove("Nearby");
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00061ABC File Offset: 0x0005FCBC
		public static void InfoOverlayGun()
		{
			if (Main.GetGunInput(false))
			{
				RaycastHit item = Main.RenderGun(null).Item1;
				if (Main.gunLocked && Main.lockTarget != null)
				{
					NotificationManager.information["Name"] = Main.lockTarget.GetName();
					NotificationManager.information["Color"] = Main.lockTarget.GetColor().ToRGBString(255);
					NotificationManager.information["ID"] = Main.lockTarget.GetPlayer().UserId;
					NotificationManager.information["Platform"] = Main.lockTarget.GetPlatform();
					NotificationManager.information["Ping"] = Main.lockTarget.GetPing().ToString();
					NotificationManager.information["FPS"] = Main.lockTarget.fps.ToString();
					NotificationManager.information["Creation Date"] = Main.lockTarget.GetCreationDate(null, "MMMM dd, yyyy h:mm tt");
					NotificationManager.information["Turn"] = string.Format("{0} {1}", Main.lockTarget.turnType.ToTitleCase(), Main.lockTarget.turnFactor);
				}
				if (Main.GetGunInput(true))
				{
					VRRig componentInParent = item.collider.GetComponentInParent<VRRig>();
					if (componentInParent && !componentInParent.IsLocal(true))
					{
						Main.gunLocked = true;
						Main.lockTarget = componentInParent;
						return;
					}
				}
			}
			else if (Main.gunLocked)
			{
				NotificationManager.information.Remove("Name");
				NotificationManager.information.Remove("Color");
				NotificationManager.information.Remove("ID");
				NotificationManager.information.Remove("Platform");
				NotificationManager.information.Remove("Ping");
				NotificationManager.information.Remove("FPS");
				NotificationManager.information.Remove("Creation Date");
				NotificationManager.information.Remove("Turn");
			}
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00061CD0 File Offset: 0x0005FED0
		public static void EnableDebugHUD()
		{
			DebugHudStats component = Camera.main.transform.Find("DebugCanvas").GetComponent<DebugHudStats>();
			FieldInfo field = typeof(DebugHudStats).GetField("_builder", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field != null)
			{
				field.SetValue(component, new StringBuilder());
			}
			FieldInfo field2 = typeof(DebugHudStats).GetField("_drawCallsRecorder", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field2 != null)
			{
				field2.SetValue(component, ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count", 1, ProfilerRecorderOptions.Default));
			}
			FieldInfo field3 = typeof(DebugHudStats).GetField("_trisRecorder", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field3 != null)
			{
				field3.SetValue(component, ProfilerRecorder.StartNew(ProfilerCategory.Render, "Tris Count", 1, ProfilerRecorderOptions.Default));
			}
			component.gameObject.SetActive(true);
			component.text.gameObject.SetActive(true);
			component.enabled = true;
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00061DB4 File Offset: 0x0005FFB4
		public static void DisableDebugHUD()
		{
			Camera.main.transform.Find("DebugCanvas").GetComponent<DebugHudStats>().gameObject.SetActive(false);
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x00061DDC File Offset: 0x0005FFDC
		public static void NearbyTaggerLabel()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			if (!VRRig.LocalRig.IsTagged())
			{
				float num = float.MaxValue;
				foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
				{
					if (vrrig.IsTagged() != VRRig.LocalRig.IsTagged())
					{
						float num2 = Vector3.Distance(GorillaTagger.Instance.headCollider.transform.position, vrrig.headMesh.transform.position);
						if (num2 < num)
						{
							num = num2;
						}
					}
				}
				if (!Mathf.Approximately(num, 3.4028235E+38f))
				{
					Color color = Color.green;
					if (num < 30f)
					{
						color = Color.yellow;
					}
					if (num < 20f)
					{
						color = new Color32(byte.MaxValue, 90, 0, byte.MaxValue);
					}
					if (num < 10f)
					{
						color = Color.red;
					}
					Visuals.GetLabel("NearbyTagger", true, string.Format("{0:F1}m", num), color);
				}
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00061EF8 File Offset: 0x000600F8
		public static void LastLabel()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			if (NetworkSystem.Instance.InRoom)
			{
				bool flag = GameModeUtilities.InfectedList().Count > 0;
				int num = PhotonNetwork.PlayerList.Length - GameModeUtilities.InfectedList().Count;
				if (flag)
				{
					Visuals.GetLabel("LastLabel", true, num.ToString() + " left", (num <= 1 && !VRRig.LocalRig.IsTagged()) ? Color.green : Color.white);
				}
			}
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00061F73 File Offset: 0x00060173
		public static void FakeUnbanSelf()
		{
			PhotonNetworkController.Instance.UpdateTriggerScreens();
			GorillaScoreboardTotalUpdater.instance.ClearOfflineFailureText();
			GorillaComputer.instance.screenText.DisableFailedState();
			GorillaComputer.instance.functionSelectText.DisableFailedState();
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00061FAD File Offset: 0x000601AD
		public static void CreateAudioVisualizer()
		{
			Visuals.visualizerObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
			Visuals.visualizerOutline = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
			Object.Destroy(Visuals.visualizerObject.GetComponent<Collider>());
			Object.Destroy(Visuals.visualizerOutline.GetComponent<Collider>());
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00061FE4 File Offset: 0x000601E4
		public static void AudioVisualizer()
		{
			Visuals.visualizerObject.GetComponent<Renderer>().material.color = Main.backgroundColor.GetCurrentColor(0f);
			Visuals.visualizerOutline.GetComponent<Renderer>().material.color = Main.buttonColors[0].GetCurrentColor(0f);
			RaycastHit raycastHit;
			Physics.Raycast(GorillaTagger.Instance.bodyCollider.transform.position - new Vector3(0f, 0.2f, 0f), Vector3.down, out raycastHit, 512f, GTPlayer.Instance.locomotionEnabledLayers);
			Visuals.visualizerObject.transform.position = raycastHit.point;
			Visuals.visualizerObject.transform.rotation = Quaternion.LookRotation(raycastHit.normal) * Quaternion.Euler(90f, 0f, 0f);
			float num = 0f;
			GorillaSpeakerLoudness component = VRRig.LocalRig.GetComponent<GorillaSpeakerLoudness>();
			if (component != null)
			{
				num = component.Loudness;
			}
			num *= 16f;
			Visuals.visualizerObject.transform.localScale = new Vector3(num, 0.05f, num);
			Visuals.visualizerObject.GetComponent<Renderer>().enabled = (num > 0.05f);
			Visuals.visualizerOutline.GetComponent<Renderer>().enabled = (num > 0.05f);
			Visuals.visualizerOutline.transform.position = Visuals.visualizerObject.transform.position;
			Visuals.visualizerOutline.transform.rotation = Visuals.visualizerObject.transform.rotation;
			Visuals.visualizerOutline.transform.localScale = new Vector3(num + 0.05f, 0.025f, num + 0.05f);
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x000621A6 File Offset: 0x000603A6
		public static void DestroyAudioVisualizer()
		{
			Object.Destroy(Visuals.visualizerObject);
			Object.Destroy(Visuals.visualizerOutline);
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x000621BC File Offset: 0x000603BC
		public static void ShowServerPosition()
		{
			if (Visuals.headPos == null)
			{
				Visuals.headPos = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				Object.Destroy(Visuals.headPos.GetComponent<Collider>());
				Visuals.headPos.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
			}
			if (Visuals.leftHandPos == null)
			{
				Visuals.leftHandPos = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				Object.Destroy(Visuals.leftHandPos.GetComponent<Collider>());
				Visuals.leftHandPos.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
			}
			if (Visuals.rightHandPos == null)
			{
				Visuals.rightHandPos = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				Object.Destroy(Visuals.rightHandPos.GetComponent<Collider>());
				Visuals.rightHandPos.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
			}
			Visuals.headPos.transform.position = Main.ServerPos;
			Visuals.leftHandPos.transform.position = Main.ServerLeftHandPos;
			Visuals.rightHandPos.transform.position = Main.ServerRightHandPos;
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x000622E4 File Offset: 0x000604E4
		public static void ShowScheduledObjects()
		{
			foreach (GameObjectScheduler gameObjectScheduler in Main.GetAllType<GameObjectScheduler>(5f))
			{
				gameObjectScheduler.gameObject.SetActive(true);
				GameObject[] scheduledGameObject = gameObjectScheduler.scheduledGameObject;
				for (int j = 0; j < scheduledGameObject.Length; j++)
				{
					scheduledGameObject[j].SetActive(true);
				}
				foreach (object obj in gameObjectScheduler.gameObject.transform)
				{
					((Transform)obj).gameObject.SetActive(true);
				}
				gameObjectScheduler.enabled = false;
			}
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x000623A8 File Offset: 0x000605A8
		public static void DisableShowServerPosition()
		{
			if (Visuals.headPos != null)
			{
				Object.Destroy(Visuals.headPos);
			}
			if (Visuals.leftHandPos != null)
			{
				Object.Destroy(Visuals.leftHandPos);
			}
			if (Visuals.rightHandPos != null)
			{
				Object.Destroy(Visuals.rightHandPos);
			}
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x000623FC File Offset: 0x000605FC
		public static void JumpPredictions()
		{
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, LineRenderer> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, LineRenderer>>(Visuals.predictions, (KeyValuePair<VRRig, LineRenderer> lines) => !VRRigExtensions.ActiveRigs.Contains(lines.Key)))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value.gameObject);
			}
			foreach (VRRig key in list)
			{
				Visuals.predictions.Remove(key);
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled4 = Buttons.GetIndex("Thin Tracers").enabled;
			foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal))
			{
				LineRenderer lineRenderer;
				if (!Visuals.predictions.TryGetValue(vrrig, out lineRenderer))
				{
					lineRenderer = new GameObject("LineObject").AddComponent<LineRenderer>();
					if (Main.smoothLines)
					{
						lineRenderer.numCapVertices = 10;
						lineRenderer.numCornerVertices = 5;
					}
					lineRenderer.material.shader = Shader.Find("GUI/Text Shader");
					lineRenderer.startWidth = 0.025f;
					lineRenderer.endWidth = 0.025f;
					lineRenderer.positionCount = 25;
					lineRenderer.useWorldSpace = true;
					Visuals.predictions.Add(vrrig, lineRenderer);
				}
				if (enabled2)
				{
					lineRenderer.gameObject.layer = 19;
				}
				Color color = vrrig.GetColor();
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color = new Color(color.r, color.g, color.b, 0.5f);
				}
				float num = enabled4 ? 0.0075f : 0.025f;
				lineRenderer.startWidth = num;
				lineRenderer.endWidth = num;
				lineRenderer.startColor = color;
				lineRenderer.endColor = color;
				Vector3 syncPos = vrrig.syncPos;
				Vector3 velocity = vrrig.LatestVelocity();
				if (velocity.magnitude >= 1.5f)
				{
					Visuals.DrawTrajectory(syncPos, velocity, lineRenderer, null, null);
				}
			}
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x000626EC File Offset: 0x000608EC
		public static void DisableJumpPredictions()
		{
			foreach (KeyValuePair<VRRig, LineRenderer> keyValuePair in Visuals.predictions)
			{
				Object.Destroy(keyValuePair.Value.gameObject);
			}
			Visuals.predictions.Clear();
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00062754 File Offset: 0x00060954
		public static void HitboxPredictions()
		{
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Visuals.hitboxESP, (KeyValuePair<VRRig, GameObject> box) => !VRRigExtensions.ActiveRigs.Contains(box.Key)))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				Visuals.hitboxESP.Remove(key);
			}
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				GameObject gameObject;
				if (!Visuals.hitboxESP.TryGetValue(vrrig2, out gameObject))
				{
					gameObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
					Object.Destroy(gameObject.GetComponent<BoxCollider>());
					gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0f);
					gameObject.GetComponent<Renderer>().material.shader = Shader.Find("GUI/Text Shader");
					Visuals.hitboxESP.Add(vrrig2, gameObject);
				}
				Color color = vrrig2.playerColor;
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color.a = 0.5f;
				}
				if (enabled2)
				{
					gameObject.layer = 19;
				}
				Vector3 a = vrrig2.LatestVelocity();
				gameObject.GetComponent<Renderer>().enabled = (a.magnitude > 1f);
				gameObject.GetComponent<Renderer>().material.color = color;
				gameObject.transform.position = vrrig2.transform.position + a * 0.5f;
			}
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x000629E4 File Offset: 0x00060BE4
		public static void DisableHitboxPredictions()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.hitboxESP)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.hitboxESP.Clear();
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00062A48 File Offset: 0x00060C48
		public static void PaintbrawlTrajectories()
		{
			Visuals.<>c__DisplayClass96_0 CS$<>8__locals1;
			CS$<>8__locals1.fmt = Buttons.GetIndex("Follow Menu Theme").enabled;
			CS$<>8__locals1.hoc = Buttons.GetIndex("Hidden on Camera").enabled;
			CS$<>8__locals1.tt = Buttons.GetIndex("Transparent Theme").enabled;
			CS$<>8__locals1.thinTracers = Buttons.GetIndex("Thin Tracers").enabled;
			List<SlingshotProjectile> list = new List<SlingshotProjectile>();
			foreach (KeyValuePair<SlingshotProjectile, LineRenderer> keyValuePair in Visuals.trajectoryPool)
			{
				if (!keyValuePair.Value.gameObject.activeSelf)
				{
					list.Add(keyValuePair.Key);
					Object.Destroy(keyValuePair.Value.gameObject);
				}
				else
				{
					keyValuePair.Value.gameObject.SetActive(false);
				}
			}
			foreach (SlingshotProjectile key in list)
			{
				Visuals.trajectoryPool.Remove(key);
			}
			foreach (LoopingArray<ProjectileTracker.ProjectileInfo> projectileArray in ProjectileTracker.m_playerProjectiles.Values)
			{
				Visuals.<PaintbrawlTrajectories>g__LoopProjectileArray|96_0(projectileArray, ref CS$<>8__locals1);
			}
			Visuals.<PaintbrawlTrajectories>g__LoopProjectileArray|96_0(ProjectileTracker.m_localProjectiles, ref CS$<>8__locals1);
			foreach (VRRig rig in VRRigExtensions.ActiveRigs)
			{
				if (!rig.IsLocal(true))
				{
					Slingshot slingshot = rig.GetSlingshot() as Slingshot;
					if (slingshot != null && slingshot.InDrawingState() && slingshot.dummyProjectile != null)
					{
						SlingshotProjectile component = slingshot.dummyProjectile.GetComponent<SlingshotProjectile>();
						if (!(component == null) && component.gameObject.activeSelf)
						{
							LineRenderer lineRenderer;
							if (!Visuals.trajectoryPool.TryGetValue(component, out lineRenderer))
							{
								lineRenderer = new GameObject("LineObject").AddComponent<LineRenderer>();
								if (Main.smoothLines)
								{
									lineRenderer.numCapVertices = 10;
									lineRenderer.numCornerVertices = 5;
								}
								lineRenderer.material.shader = Shader.Find("GUI/Text Shader");
								lineRenderer.startWidth = 0.025f;
								lineRenderer.endWidth = 0.025f;
								lineRenderer.positionCount = 25;
								lineRenderer.useWorldSpace = true;
								Visuals.trajectoryPool.Add(component, lineRenderer);
							}
							lineRenderer.gameObject.SetActive(true);
							if (CS$<>8__locals1.hoc)
							{
								lineRenderer.gameObject.layer = 19;
							}
							Color color = rig.GetColor();
							if (CS$<>8__locals1.fmt)
							{
								color = Main.backgroundColor.GetCurrentColor(0f);
							}
							if (CS$<>8__locals1.tt)
							{
								color = new Color(color.r, color.g, color.b, 0.5f);
							}
							float num = CS$<>8__locals1.thinTracers ? 0.0075f : 0.025f;
							lineRenderer.startWidth = num;
							lineRenderer.endWidth = num;
							lineRenderer.startColor = color;
							lineRenderer.endColor = color;
							Vector3 trueLaunchPosition = slingshot.GetTrueLaunchPosition();
							Vector3 networkedLaunchVelocity = slingshot.GetNetworkedLaunchVelocity();
							Vector3 gravity = Physics.gravity;
							ConstantForce forceComponent = component.forceComponent;
							Vector3 value = gravity + ((forceComponent != null) ? forceComponent.force : Vector3.zero);
							Visuals.DrawTrajectory(trueLaunchPosition, networkedLaunchVelocity, lineRenderer, new int?(Main.NoInvisLayerMask()), new Vector3?(value));
						}
					}
				}
			}
			if (Visuals.localTrajectoryLine != null)
			{
				if (!Visuals.localTrajectoryLine.gameObject.activeSelf)
				{
					Visuals.localTrajectoryLine = null;
					Object.Destroy(Visuals.localTrajectoryLine.gameObject);
				}
				else
				{
					Visuals.localTrajectoryLine.gameObject.SetActive(false);
				}
			}
			Slingshot slingshot2 = VRRig.LocalRig.GetSlingshot() as Slingshot;
			if (slingshot2 == null || !slingshot2.InDrawingState())
			{
				return;
			}
			if (Visuals.localTrajectoryLine == null)
			{
				Visuals.localTrajectoryLine = new GameObject("LineObject").AddComponent<LineRenderer>();
				if (Main.smoothLines)
				{
					Visuals.localTrajectoryLine.numCapVertices = 10;
					Visuals.localTrajectoryLine.numCornerVertices = 5;
				}
				Visuals.localTrajectoryLine.material.shader = Shader.Find("GUI/Text Shader");
				Visuals.localTrajectoryLine.startWidth = 0.025f;
				Visuals.localTrajectoryLine.endWidth = 0.025f;
				Visuals.localTrajectoryLine.positionCount = 25;
				Visuals.localTrajectoryLine.useWorldSpace = true;
			}
			Visuals.localTrajectoryLine.gameObject.SetActive(true);
			if (CS$<>8__locals1.hoc)
			{
				Visuals.localTrajectoryLine.gameObject.layer = 19;
			}
			Color color2 = VRRig.LocalRig.GetColor();
			if (CS$<>8__locals1.fmt)
			{
				color2 = Main.backgroundColor.GetCurrentColor(0f);
			}
			if (CS$<>8__locals1.tt)
			{
				color2 = new Color(color2.r, color2.g, color2.b, 0.5f);
			}
			float num2 = CS$<>8__locals1.thinTracers ? 0.0075f : 0.025f;
			Visuals.localTrajectoryLine.startWidth = num2;
			Visuals.localTrajectoryLine.endWidth = num2;
			Visuals.localTrajectoryLine.startColor = color2;
			Visuals.localTrajectoryLine.endColor = color2;
			Vector3 trueLaunchPosition2 = slingshot2.GetTrueLaunchPosition();
			Vector3 launchVelocity = slingshot2.GetLaunchVelocity();
			Visuals.DrawTrajectory(trueLaunchPosition2, launchVelocity, Visuals.localTrajectoryLine, new int?(Main.NoInvisLayerMask()), new Vector3?(Vector3.down * 10.79f));
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x00063014 File Offset: 0x00061214
		public static void DisablePaintbrawlTrajectories()
		{
			foreach (KeyValuePair<SlingshotProjectile, LineRenderer> keyValuePair in Visuals.trajectoryPool)
			{
				Object.Destroy(keyValuePair.Value.gameObject);
			}
			Visuals.trajectoryPool.Clear();
			if (Visuals.localTrajectoryLine != null)
			{
				Object.Destroy(Visuals.localTrajectoryLine.gameObject);
				Visuals.localTrajectoryLine = null;
			}
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x0006309C File Offset: 0x0006129C
		public static void DrawTrajectory(Vector3 position, Vector3 velocity, LineRenderer lineRenderer, int? overrideLayerMask = null, Vector3? overrideGravity = null)
		{
			lineRenderer.enabled = true;
			int num = 25;
			Vector3[] array = new Vector3[num];
			VRRig vrrig = null;
			int i = 0;
			while (i < num)
			{
				array[i] = position;
				Vector3 vector = velocity + (overrideGravity ?? Physics.gravity) * 0.1f;
				Vector3 vector2 = position + velocity * 0.1f;
				RaycastHit raycastHit;
				if (i >= 1 && Physics.Raycast(position, vector2 - position, out raycastHit, (vector2 - position).magnitude, overrideLayerMask ?? GTPlayer.Instance.locomotionEnabledLayers))
				{
					array[i] = raycastHit.point;
					i++;
					VRRig componentInParent = raycastHit.collider.GetComponentInParent<VRRig>();
					if (componentInParent)
					{
						vrrig = componentInParent;
						break;
					}
					break;
				}
				else
				{
					position = vector2;
					velocity = vector;
					i++;
				}
			}
			Color color = lineRenderer.startColor;
			if (vrrig != null)
			{
				color = (vrrig.IsLocal(true) ? Color.red : Color.green);
			}
			lineRenderer.startColor = color;
			lineRenderer.endColor = color;
			Vector3[] array2 = new Vector3[i];
			Array.Copy(array, array2, i);
			lineRenderer.positionCount = array2.Length;
			lineRenderer.SetPositions(array2);
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x000631F4 File Offset: 0x000613F4
		public static void VisualizeNetworkTriggers()
		{
			GameObject @object = Main.GetObject("Environment Objects/TriggerZones_Prefab/JoinRoomTriggers_Prefab");
			for (int i = 0; i < @object.transform.childCount; i++)
			{
				try
				{
					Transform child = @object.transform.GetChild(i);
					if (child.gameObject.activeSelf)
					{
						Visuals.Visualize(PrimitiveType.Cube, child.position, child.rotation, child.lossyScale, Color.red, null, 0.25f, 0f);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x00063284 File Offset: 0x00061484
		public static void VisualizeWindBarriers()
		{
			foreach (ForceVolume forceVolume in Main.GetAllType<ForceVolume>(5f))
			{
				try
				{
					Visuals.Visualize(PrimitiveType.Cube, forceVolume.transform.position, forceVolume.transform.rotation, forceVolume.transform.lossyScale, Color.blue, null, 0.25f, 0f);
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x00063304 File Offset: 0x00061504
		public static void VisualizeMapTriggers()
		{
			GameObject @object = Main.GetObject("Environment Objects/TriggerZones_Prefab/ZoneTransitions_Prefab");
			for (int i = 0; i < @object.transform.childCount; i++)
			{
				try
				{
					Transform child = @object.transform.GetChild(i);
					if (child.gameObject.activeSelf)
					{
						Visuals.Visualize(PrimitiveType.Cube, child.position, child.rotation, child.lossyScale, Main.backgroundColor.GetCurrentColor(0f), null, 0.25f, 0f);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0006339C File Offset: 0x0006159C
		public static float GetTagDistance(VRRig rig)
		{
			if (!Visuals.ntDistanceList.ContainsKey(rig))
			{
				Visuals.ntDistanceList.Add(rig, new List<int>
				{
					Time.frameCount
				});
				return 0.4f * rig.scaleFactor;
			}
			if (Visuals.ntDistanceList[rig][0] == Time.frameCount)
			{
				Visuals.ntDistanceList[rig].Add(Time.frameCount);
				return (0.25f + (float)Visuals.ntDistanceList[rig].Count * 0.15f) * rig.scaleFactor;
			}
			Visuals.ntDistanceList[rig].Clear();
			Visuals.ntDistanceList[rig].Add(Time.frameCount);
			return (0.25f + (float)Visuals.ntDistanceList[rig].Count * 0.15f) * rig.scaleFactor;
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x0006347C File Offset: 0x0006167C
		public static bool NameTagOptimize()
		{
			if (Time.time < Visuals.optimizeDelay)
			{
				if (Time.frameCount != Visuals.optimizeChangeStep)
				{
					return false;
				}
			}
			else
			{
				Visuals.optimizeDelay = Time.time + (Visuals.PerformanceVisuals ? Visuals.PerformanceVisualDelay : 0.1f);
				Visuals.optimizeChangeStep = Time.frameCount;
			}
			return true;
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x000634CC File Offset: 0x000616CC
		public static Vector3 GetNameTagPosition(VRRig rig)
		{
			Transform transform = Visuals.anchorNameTag ? rig.transform : rig.headMesh.transform;
			return transform.position + transform.up * Visuals.GetTagDistance(rig);
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00063510 File Offset: 0x00061710
		public static Transform GetNameTagTransform(VRRig rig)
		{
			if (!Visuals.anchorNameTag)
			{
				return rig.headMesh.transform;
			}
			return rig.transform;
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0006352C File Offset: 0x0006172C
		public static void NameTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.nametags), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.nametags.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal || Visuals.selfNameTag))
			{
				if (!Visuals.nametags.ContainsKey(vrrig2))
				{
					GameObject gameObject = new GameObject("SeralythReborn_Nametag");
					gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
					TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
					textMeshPro.fontSize = 4.8f;
					textMeshPro.alignment = TextAlignmentOptions.Center;
					Visuals.nametags.Add(vrrig2, gameObject);
				}
				GameObject gameObject2 = Visuals.nametags[vrrig2];
				TextMeshPro orAddComponent = gameObject2.GetOrAddComponent<TextMeshPro>();
				if (Visuals.NameTagOptimize())
				{
					orAddComponent.SafeSetText(Main.CleanPlayerName(RigUtilities.GetPlayerFromVRRig(vrrig2).NickName, 12));
					orAddComponent.color = vrrig2.GetColor();
					orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
					orAddComponent.SafeSetFont(Main.activeFont);
				}
				if (Visuals.nameTagChams)
				{
					orAddComponent.Chams();
				}
				gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig2.scaleFactor;
				gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig2);
				gameObject2.transform.LookAt(Camera.main.transform.position);
				gameObject2.transform.Rotate(0f, 180f, 0f);
			}
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00063764 File Offset: 0x00061964
		public static void DisableNameTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.nametags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.nametags.Clear();
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x000637C8 File Offset: 0x000619C8
		public static void VelocityTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.velnametags), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.velnametags.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.isLocal || Visuals.selfNameTag)
					{
						if (!Visuals.velnametags.ContainsKey(vrrig))
						{
							GameObject gameObject = new GameObject("SeralythReborn_Veltag");
							gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
							TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
							textMeshPro.fontSize = 4.8f;
							textMeshPro.alignment = TextAlignmentOptions.Center;
							Visuals.velnametags.Add(vrrig, gameObject);
						}
						GameObject gameObject2 = Visuals.velnametags[vrrig];
						TextMeshPro orAddComponent = gameObject2.GetOrAddComponent<TextMeshPro>();
						if (Visuals.NameTagOptimize())
						{
							orAddComponent.SafeSetText(string.Format("{0:F1}m/s", vrrig.LatestVelocity().magnitude));
							orAddComponent.color = vrrig.GetColor();
							orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
							orAddComponent.SafeSetFont(Main.activeFont);
						}
						if (Visuals.nameTagChams)
						{
							orAddComponent.Chams();
						}
						gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
						gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig);
						gameObject2.transform.LookAt(Camera.main.transform.position);
						gameObject2.transform.Rotate(0f, 180f, 0f);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00063A20 File Offset: 0x00061C20
		public static void DisableVelocityTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.velnametags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.velnametags.Clear();
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00063A84 File Offset: 0x00061C84
		public static void FPSTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.fpsNametags), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.fpsNametags.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.isLocal || Visuals.selfNameTag)
					{
						if (!Visuals.fpsNametags.ContainsKey(vrrig))
						{
							GameObject gameObject = new GameObject("SeralythReborn_FPStag");
							gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
							TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
							textMeshPro.fontSize = 4.8f;
							textMeshPro.alignment = TextAlignmentOptions.Center;
							Visuals.fpsNametags.Add(vrrig, gameObject);
						}
						GameObject gameObject2 = Visuals.fpsNametags[vrrig];
						TextMeshPro orAddComponent = gameObject2.GetOrAddComponent<TextMeshPro>();
						if (Visuals.NameTagOptimize())
						{
							orAddComponent.SafeSetText(string.Format("{0} FPS", vrrig.fps));
							orAddComponent.color = vrrig.GetColor();
							orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
							orAddComponent.SafeSetFont(Main.activeFont);
						}
						if (Visuals.nameTagChams)
						{
							orAddComponent.Chams();
						}
						gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
						gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig);
						gameObject2.transform.LookAt(Camera.main.transform.position);
						gameObject2.transform.Rotate(0f, 180f, 0f);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00063CD0 File Offset: 0x00061ED0
		public static void DisableFPSTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.fpsNametags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.fpsNametags.Clear();
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00063D34 File Offset: 0x00061F34
		public static void IDTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.idNameTags), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.idNameTags.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.isLocal || Visuals.selfNameTag)
					{
						if (!Visuals.idNameTags.ContainsKey(vrrig))
						{
							GameObject gameObject = new GameObject("SeralythReborn_IDtag");
							gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
							TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
							textMeshPro.fontSize = 4.8f;
							textMeshPro.alignment = TextAlignmentOptions.Center;
							Visuals.idNameTags.Add(vrrig, gameObject);
						}
						GameObject gameObject2 = Visuals.idNameTags[vrrig];
						TextMeshPro orAddComponent = gameObject2.GetOrAddComponent<TextMeshPro>();
						if (Visuals.NameTagOptimize())
						{
							orAddComponent.SafeSetText(RigUtilities.GetPlayerFromVRRig(vrrig).UserId);
							orAddComponent.color = vrrig.GetColor();
							orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
							orAddComponent.SafeSetFont(Main.activeFont);
						}
						if (Visuals.nameTagChams)
						{
							orAddComponent.Chams();
						}
						gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
						gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig);
						gameObject2.transform.LookAt(Camera.main.transform.position);
						gameObject2.transform.Rotate(0f, 180f, 0f);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00063F78 File Offset: 0x00062178
		public static void DisableIDTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.idNameTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.idNameTags.Clear();
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00063FDC File Offset: 0x000621DC
		public static void PlatformTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.platformTags), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.platformTags.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.isLocal || Visuals.selfNameTag)
					{
						if (!Visuals.platformTags.ContainsKey(vrrig))
						{
							GameObject gameObject = new GameObject("SeralythReborn_PlatformTag");
							gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
							TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
							textMeshPro.fontSize = 4.8f;
							textMeshPro.alignment = TextAlignmentOptions.Center;
							Visuals.platformTags.Add(vrrig, gameObject);
						}
						GameObject gameObject2 = Visuals.platformTags[vrrig];
						TextMeshPro orAddComponent = gameObject2.GetOrAddComponent<TextMeshPro>();
						if (Visuals.NameTagOptimize())
						{
							orAddComponent.SafeSetText(vrrig.GetPlatform() ?? "");
							orAddComponent.color = vrrig.GetColor();
							orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
							orAddComponent.SafeSetFont(Main.activeFont);
						}
						if (Visuals.nameTagChams)
						{
							orAddComponent.Chams();
						}
						gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
						gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig);
						gameObject2.transform.LookAt(Camera.main.transform.position);
						gameObject2.transform.Rotate(0f, 180f, 0f);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x00064224 File Offset: 0x00062424
		public static void DisablePlatformTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.platformTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.platformTags.Clear();
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00064288 File Offset: 0x00062488
		public static void KIDNameTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.kidNameTags))
			{
				if (!VRRigExtensions.ActiveRigs.Contains(keyValuePair.Key))
				{
					Object.Destroy(keyValuePair.Value);
					Visuals.kidNameTags.Remove(keyValuePair.Key);
				}
				else if (!keyValuePair.Key.IsKIDRestricted())
				{
					Object.Destroy(keyValuePair.Value);
					Visuals.kidNameTags.Remove(keyValuePair.Key);
				}
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.isLocal || Visuals.selfNameTag)
					{
						if (!Visuals.kidNameTags.ContainsKey(vrrig) && vrrig.IsKIDRestricted())
						{
							GameObject gameObject = new GameObject("SeralythReborn_Kidtag");
							gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
							TextMeshPro orAddComponent = gameObject.GetOrAddComponent<TextMeshPro>();
							orAddComponent.fontSize = 4.8f;
							orAddComponent.alignment = TextAlignmentOptions.Center;
							orAddComponent.color = new Color32(56, 126, 138, byte.MaxValue);
							orAddComponent.SafeSetText("k-ID Restricted");
							orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
							orAddComponent.SafeSetFont(Main.activeFont);
							Visuals.kidNameTags.Add(vrrig, gameObject);
						}
						GameObject gameObject2;
						if (Visuals.kidNameTags.TryGetValue(vrrig, out gameObject2))
						{
							TextMeshPro orAddComponent2 = gameObject2.GetOrAddComponent<TextMeshPro>();
							if (Visuals.nameTagChams)
							{
								orAddComponent2.Chams();
							}
							gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
							gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig);
							gameObject2.transform.LookAt(Camera.main.transform.position);
							gameObject2.transform.Rotate(0f, 180f, 0f);
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x0006450C File Offset: 0x0006270C
		public static void DisableKIDNameTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.kidNameTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.kidNameTags.Clear();
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00064570 File Offset: 0x00062770
		public static void SubscriberNameTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.subNameTags))
			{
				if (!VRRigExtensions.ActiveRigs.Contains(keyValuePair.Key))
				{
					Object.Destroy(keyValuePair.Value);
					Visuals.subNameTags.Remove(keyValuePair.Key);
				}
				else if (SubscriptionManager.GetSubscriptionDetails(keyValuePair.Key).tier <= 0)
				{
					Object.Destroy(keyValuePair.Value);
					Visuals.subNameTags.Remove(keyValuePair.Key);
				}
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.isLocal || Visuals.selfNameTag)
					{
						if (!Visuals.subNameTags.ContainsKey(vrrig) && SubscriptionManager.GetSubscriptionDetails(vrrig).tier > 0)
						{
							GameObject gameObject = new GameObject("SeralythReborn_SubscriberTag");
							gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
							TextMeshPro orAddComponent = gameObject.GetOrAddComponent<TextMeshPro>();
							orAddComponent.fontSize = 4.8f;
							orAddComponent.alignment = TextAlignmentOptions.Center;
							orAddComponent.color = SubscriptionManager.SUBSCRIBER_NAME_COLOR;
							orAddComponent.SafeSetText("VIM Subscriber");
							orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
							orAddComponent.SafeSetFont(Main.activeFont);
							Visuals.subNameTags.Add(vrrig, gameObject);
						}
						GameObject gameObject2;
						if (Visuals.subNameTags.TryGetValue(vrrig, out gameObject2))
						{
							TextMeshPro orAddComponent2 = gameObject2.GetOrAddComponent<TextMeshPro>();
							if (Visuals.nameTagChams)
							{
								orAddComponent2.Chams();
							}
							gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
							gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig);
							gameObject2.transform.LookAt(Camera.main.transform.position);
							gameObject2.transform.Rotate(0f, 180f, 0f);
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x000647EC File Offset: 0x000629EC
		public static void DisableSubscriberNameTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.subNameTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.subNameTags.Clear();
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00064850 File Offset: 0x00062A50
		public static void CreationDateTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.creationDateTags), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.creationDateTags.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.isLocal || Visuals.selfNameTag)
					{
						if (!Visuals.creationDateTags.ContainsKey(vrrig))
						{
							GameObject gameObject = new GameObject("SeralythReborn_CreationTag");
							gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
							TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
							textMeshPro.fontSize = 4.8f;
							textMeshPro.alignment = TextAlignmentOptions.Center;
							Visuals.creationDateTags.Add(vrrig, gameObject);
						}
						GameObject gameObject2 = Visuals.creationDateTags[vrrig];
						TextMeshPro orAddComponent = gameObject2.GetOrAddComponent<TextMeshPro>();
						if (Visuals.NameTagOptimize())
						{
							orAddComponent.SafeSetText(RigUtilities.GetCreationDate(RigUtilities.GetPlayerFromVRRig(vrrig).UserId, null, "MMMM dd, yyyy h:mm tt"));
							orAddComponent.color = vrrig.GetColor();
							orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
							orAddComponent.SafeSetFont(Main.activeFont);
						}
						if (Visuals.nameTagChams)
						{
							orAddComponent.Chams();
						}
						gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
						gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig);
						gameObject2.transform.LookAt(Camera.main.transform.position);
						gameObject2.transform.Rotate(0f, 180f, 0f);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00064AA0 File Offset: 0x00062CA0
		public static void DisableCreationDateTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.creationDateTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.creationDateTags.Clear();
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00064B04 File Offset: 0x00062D04
		public static void PingTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.pingNameTags), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.pingNameTags.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.isLocal || Visuals.selfNameTag)
					{
						if (!Visuals.pingNameTags.ContainsKey(vrrig))
						{
							GameObject gameObject = new GameObject("SeralythReborn_Pingtag");
							gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
							TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
							textMeshPro.fontSize = 4.8f;
							textMeshPro.alignment = TextAlignmentOptions.Center;
							Visuals.pingNameTags.Add(vrrig, gameObject);
						}
						GameObject gameObject2 = Visuals.pingNameTags[vrrig];
						TextMeshPro orAddComponent = gameObject2.GetOrAddComponent<TextMeshPro>();
						if (Visuals.NameTagOptimize())
						{
							orAddComponent.SafeSetText(string.Format("{0}ms", vrrig.GetPing()));
							orAddComponent.color = vrrig.GetColor();
							orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
							orAddComponent.SafeSetFont(Main.activeFont);
						}
						if (Visuals.nameTagChams)
						{
							orAddComponent.Chams();
						}
						gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
						gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig);
						gameObject2.transform.LookAt(Camera.main.transform.position);
						gameObject2.transform.Rotate(0f, 180f, 0f);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00064D50 File Offset: 0x00062F50
		public static void DisablePingTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.pingNameTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.pingNameTags.Clear();
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00064DB4 File Offset: 0x00062FB4
		public static void TurnTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.turnNameTags), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.turnNameTags.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.isLocal || Visuals.selfNameTag)
					{
						if (!Visuals.turnNameTags.ContainsKey(vrrig))
						{
							GameObject gameObject = new GameObject("SeralythReborn_Turntag");
							gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
							TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
							textMeshPro.fontSize = 4.8f;
							textMeshPro.alignment = TextAlignmentOptions.Center;
							Visuals.turnNameTags.Add(vrrig, gameObject);
						}
						string turnType = vrrig.turnType;
						int turnFactor = vrrig.turnFactor;
						GameObject gameObject2 = Visuals.turnNameTags[vrrig];
						TextMeshPro orAddComponent = gameObject2.GetOrAddComponent<TextMeshPro>();
						if (Visuals.NameTagOptimize())
						{
							orAddComponent.SafeSetText((turnType == "NONE") ? "None" : (Main.ToTitleCase(turnType) + " " + turnFactor.ToString()));
							orAddComponent.color = vrrig.GetColor();
							orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
							orAddComponent.SafeSetFont(Main.activeFont);
						}
						if (Visuals.nameTagChams)
						{
							orAddComponent.Chams();
						}
						gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
						gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig);
						gameObject2.transform.LookAt(Camera.main.transform.position);
						gameObject2.transform.Rotate(0f, 180f, 0f);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00065028 File Offset: 0x00063228
		public static void DisableTurnTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.turnNameTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.turnNameTags.Clear();
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x0006508C File Offset: 0x0006328C
		public static void TaggedTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.taggedNameTags), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.taggedNameTags.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.isLocal || Visuals.selfNameTag)
					{
						if (!Visuals.taggedNameTags.ContainsKey(vrrig))
						{
							GameObject gameObject = new GameObject("SeralythReborn_Taggedtag");
							gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
							TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
							textMeshPro.fontSize = 4.8f;
							textMeshPro.alignment = TextAlignmentOptions.Center;
							Visuals.taggedNameTags.Add(vrrig, gameObject);
						}
						GameObject gameObject2 = Visuals.taggedNameTags[vrrig];
						TextMeshPro orAddComponent = gameObject2.GetOrAddComponent<TextMeshPro>();
						if (Visuals.NameTagOptimize())
						{
							if (vrrig.IsTagged())
							{
								int taggedById = vrrig.taggedById;
								NetPlayer netPlayer = PhotonNetwork.NetworkingClient.CurrentRoom.GetPlayer(taggedById, false);
								if (netPlayer != null)
								{
									orAddComponent.SafeSetText("Tagged by " + ((netPlayer != null) ? netPlayer.NickName : null));
								}
							}
							else
							{
								orAddComponent.SafeSetText("");
							}
							orAddComponent.color = vrrig.GetColor();
							orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
							orAddComponent.SafeSetFont(Main.activeFont);
						}
						if (Visuals.nameTagChams)
						{
							orAddComponent.Chams();
						}
						gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
						gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig);
						gameObject2.transform.LookAt(Camera.main.transform.position);
						gameObject2.transform.Rotate(0f, 180f, 0f);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x00065318 File Offset: 0x00063518
		public static void DisableTaggedTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.taggedNameTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.taggedNameTags.Clear();
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x0006537C File Offset: 0x0006357C
		public static void ModTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.modNameTags), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.modNameTags.Remove(keyValuePair.Key);
			}
			using (List<VRRig>.Enumerator enumerator2 = VRRigExtensions.ActiveRigs.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					VRRig vrrig = enumerator2.Current;
					try
					{
						if (!vrrig.isLocal || Visuals.selfNameTag)
						{
							if (!Visuals.modNameTags.ContainsKey(vrrig))
							{
								GameObject gameObject = new GameObject("SeralythReborn_Modtag");
								gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
								TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
								textMeshPro.fontSize = 4.8f;
								textMeshPro.alignment = TextAlignmentOptions.Center;
								Visuals.modNameTags.Add(vrrig, gameObject);
							}
							GameObject gameObject2 = Visuals.modNameTags[vrrig];
							TextMeshPro orAddComponent = gameObject2.GetOrAddComponent<TextMeshPro>();
							if (Visuals.NameTagOptimize())
							{
								string text = null;
								Dictionary<string, object> customProps = new Dictionary<string, object>();
								foreach (DictionaryEntry dictionaryEntry in vrrig.GetPhotonPlayer().CustomProperties)
								{
									customProps[dictionaryEntry.Key.ToString().ToLower()] = dictionaryEntry.Value;
								}
								IEnumerable<KeyValuePair<string, string>> enumerable = Visuals.modDictionary;
								Func<KeyValuePair<string, string>, bool> func;
								Func<KeyValuePair<string, string>, bool> <>9__2;
								if ((func = <>9__2) == null)
								{
									func = (<>9__2 = ((KeyValuePair<string, string> mod) => customProps.ContainsKey(mod.Key.ToLower())));
								}
								foreach (KeyValuePair<string, string> keyValuePair2 in Enumerable.Where<KeyValuePair<string, string>>(enumerable, func))
								{
									if (text == null)
									{
										text = keyValuePair2.Value;
									}
									else if (text.Contains("&"))
									{
										text = keyValuePair2.Value + ", " + text;
									}
									else
									{
										text = text + " & " + keyValuePair2.Value;
									}
								}
								if (Enumerable.Any<CosmeticsController.CosmeticItem>(vrrig.cosmeticSet.items, (CosmeticsController.CosmeticItem cosmetic) => !cosmetic.isNullItem && !vrrig.Cosmetics().Contains(cosmetic.itemName)))
								{
									if (text == null)
									{
										text = "Cosmetx";
									}
									else if (text.Contains("&"))
									{
										text = "Cosmetx, " + text;
									}
									else
									{
										text += " & Cosmetx";
									}
								}
								orAddComponent.SafeSetText(text);
								orAddComponent.color = vrrig.GetColor();
								orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
								orAddComponent.SafeSetFont(Main.activeFont);
								if (Visuals.nameTagChams)
								{
									orAddComponent.Chams();
								}
							}
							if (!string.IsNullOrEmpty(orAddComponent.text))
							{
								gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
								gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig);
								gameObject2.transform.LookAt(Camera.main.transform.position);
								gameObject2.transform.Rotate(0f, 180f, 0f);
							}
						}
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x000657A0 File Offset: 0x000639A0
		public static void DisableModTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.modNameTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.modNameTags.Clear();
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00065804 File Offset: 0x00063A04
		public static void CosmeticTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.cosmeticNameTags), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.cosmeticNameTags.Remove(keyValuePair.Key);
			}
			using (List<VRRig>.Enumerator enumerator2 = VRRigExtensions.ActiveRigs.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					VRRig vrrig = enumerator2.Current;
					try
					{
						if ((!vrrig.isLocal || Visuals.selfNameTag) && Visuals.cosmetics == null)
						{
							if (!Visuals.cosmeticNameTags.ContainsKey(vrrig))
							{
								GameObject gameObject = new GameObject("SeralythReborn_Modtag");
								gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
								TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
								textMeshPro.fontSize = 4.8f;
								textMeshPro.alignment = TextAlignmentOptions.Center;
								Visuals.cosmeticNameTags.Add(vrrig, gameObject);
							}
							GameObject gameObject2 = Visuals.cosmeticNameTags[vrrig];
							TextMeshPro orAddComponent = gameObject2.GetOrAddComponent<TextMeshPro>();
							if (Visuals.NameTagOptimize())
							{
								string text = null;
								IEnumerable<KeyValuePair<string, string>> enumerable = Visuals.specialCosmetics;
								Func<KeyValuePair<string, string>, bool> func;
								Func<KeyValuePair<string, string>, bool> <>9__1;
								if ((func = <>9__1) == null)
								{
									func = (<>9__1 = ((KeyValuePair<string, string> cosmetic) => vrrig.Cosmetics().Contains(cosmetic.Key)));
								}
								foreach (KeyValuePair<string, string> keyValuePair2 in Enumerable.Where<KeyValuePair<string, string>>(enumerable, func))
								{
									if (text == null)
									{
										text = keyValuePair2.Value;
									}
									else if (text.Contains("&"))
									{
										text = keyValuePair2.Value + ", " + text;
									}
									else
									{
										text = text + " & " + keyValuePair2.Value;
									}
								}
								orAddComponent.SafeSetText(text);
								orAddComponent.color = vrrig.GetColor();
								orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
								orAddComponent.SafeSetFont(Main.activeFont);
							}
							if (Visuals.nameTagChams)
							{
								orAddComponent.Chams();
							}
							gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
							gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig);
							gameObject2.transform.LookAt(Camera.main.transform.position);
							gameObject2.transform.Rotate(0f, 180f, 0f);
						}
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00065B38 File Offset: 0x00063D38
		public static void DisableCosmeticTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.cosmeticNameTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.cosmeticNameTags.Clear();
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00065B9C File Offset: 0x00063D9C
		public static void VerifiedTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.verifiedNameTags), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.verifiedNameTags.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.isLocal || Visuals.selfNameTag)
					{
						if (!Visuals.verifiedNameTags.ContainsKey(vrrig))
						{
							string userId = RigUtilities.GetPlayerFromVRRig(vrrig).UserId;
							string text;
							string text2;
							if (Visuals.verifiedDictionary.TryGetValue(userId, out text))
							{
								GameObject gameObject = new GameObject("SeralythReborn_Verifiedtag");
								gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
								TextMeshPro orAddComponent = gameObject.GetOrAddComponent<TextMeshPro>();
								orAddComponent.fontSize = 4.8f;
								orAddComponent.alignment = TextAlignmentOptions.Center;
								orAddComponent.SafeSetText(text);
								Visuals.verifiedNameTags.Add(vrrig, gameObject);
							}
							else if (ServerData.Administrators.TryGetValue(userId, out text2))
							{
								GameObject gameObject2 = new GameObject("SeralythReborn_Verifiedtag");
								gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
								TextMeshPro orAddComponent2 = gameObject2.GetOrAddComponent<TextMeshPro>();
								orAddComponent2.fontSize = 4.8f;
								orAddComponent2.alignment = TextAlignmentOptions.Center;
								orAddComponent2.SafeSetText(text2);
								Visuals.verifiedNameTags.Add(vrrig, gameObject2);
							}
						}
						GameObject gameObject3;
						if (Visuals.verifiedNameTags.TryGetValue(vrrig, out gameObject3))
						{
							TextMeshPro orAddComponent3 = gameObject3.GetOrAddComponent<TextMeshPro>();
							orAddComponent3.color = vrrig.GetColor();
							if (Visuals.NameTagOptimize())
							{
								orAddComponent3.SafeSetFontStyle(Main.activeFontStyle);
								orAddComponent3.SafeSetFont(Main.activeFont);
							}
							if (Visuals.nameTagChams)
							{
								orAddComponent3.Chams();
							}
							gameObject3.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
							gameObject3.transform.position = Visuals.GetNameTagPosition(vrrig);
							gameObject3.transform.LookAt(Camera.main.transform.position);
							gameObject3.transform.Rotate(0f, 180f, 0f);
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00065E70 File Offset: 0x00064070
		public static void DisableVerifiedTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.verifiedNameTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.verifiedNameTags.Clear();
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00065ED4 File Offset: 0x000640D4
		public static void CrashedTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.crashedNameTags))
			{
				if (!VRRigExtensions.ActiveRigs.Contains(keyValuePair.Key))
				{
					Object.Destroy(keyValuePair.Value);
					Visuals.crashedNameTags.Remove(keyValuePair.Key);
				}
				else if (keyValuePair.Key.GetTruePing() <= 500)
				{
					Object.Destroy(keyValuePair.Value);
					Visuals.crashedNameTags.Remove(keyValuePair.Key);
				}
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.isLocal || Visuals.selfNameTag)
					{
						if (!Visuals.crashedNameTags.ContainsKey(vrrig))
						{
							int truePing = vrrig.GetTruePing();
							if (truePing > 500)
							{
								Color color = Color.yellow;
								if (truePing > 5000)
								{
									color = Color.black;
								}
								else if (truePing > 2500)
								{
									color = Color.red;
								}
								else if (truePing > 1500)
								{
									color = new Color32(byte.MaxValue, 128, 0, byte.MaxValue);
								}
								GameObject gameObject = new GameObject("SeralythReborn_Crashedtag");
								gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
								TextMeshPro orAddComponent = gameObject.GetOrAddComponent<TextMeshPro>();
								orAddComponent.fontSize = 4.8f;
								orAddComponent.alignment = TextAlignmentOptions.Center;
								orAddComponent.color = color;
								orAddComponent.SafeSetText("Lagging");
								orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
								orAddComponent.SafeSetFont(Main.activeFont);
								Visuals.crashedNameTags.Add(vrrig, gameObject);
							}
						}
						GameObject gameObject2;
						if (Visuals.crashedNameTags.TryGetValue(vrrig, out gameObject2))
						{
							double num = Math.Abs(vrrig.velocityHistoryList[0].time * 1000.0 - (double)PhotonNetwork.ServerTimestamp);
							Color color2 = Color.yellow;
							if (num > 2500.0)
							{
								color2 = Color.red;
							}
							else if (num > 1500.0)
							{
								color2 = new Color32(byte.MaxValue, 128, 0, byte.MaxValue);
							}
							TextMeshPro orAddComponent2 = gameObject2.GetOrAddComponent<TextMeshPro>();
							orAddComponent2.color = color2;
							if (Visuals.nameTagChams)
							{
								orAddComponent2.Chams();
							}
							gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
							gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig);
							gameObject2.transform.LookAt(Camera.main.transform.position);
							gameObject2.transform.Rotate(0f, 180f, 0f);
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0006621C File Offset: 0x0006441C
		public static void DisableCrashedTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.crashedNameTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.crashedNameTags.Clear();
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00066280 File Offset: 0x00064480
		public static string GetPrettyPlatform(VRRig vrrig)
		{
			string platform = vrrig.GetPlatform();
			string result;
			if (!(platform == "PC"))
			{
				if (!(platform == "Steam"))
				{
					if (!(platform == "Standalone"))
					{
						result = platform;
					}
					else
					{
						result = "<color=green>Standalone</color>";
					}
				}
				else
				{
					result = "<color=blue>Steam</color>";
				}
			}
			else
			{
				result = "<color=#00FFFF>PC</color>";
			}
			return result;
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x000662D8 File Offset: 0x000644D8
		public static string GetPrettyPing(VRRig vrrig)
		{
			int ping = vrrig.GetPing();
			if (ping < 300)
			{
				return string.Format("<color=green>{0}</color>", ping);
			}
			if (ping >= 1000)
			{
				return string.Format("<color=red>{0}</color>", ping);
			}
			return string.Format("<color=yellow>{0}</color>", ping);
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00066330 File Offset: 0x00064530
		public static string GetPrettyFPS(VRRig vrrig)
		{
			int fps = vrrig.fps;
			if (fps < 30)
			{
				return string.Format("<color=red>{0}</color>", fps);
			}
			if (fps >= 60)
			{
				return string.Format("<color=green>{0}</color>", fps);
			}
			return string.Format("<color=yellow>{0}</color>", fps);
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x00066380 File Offset: 0x00064580
		public static void CompactTags()
		{
			bool enabled = Buttons.GetIndex("Hidden on Camera").enabled;
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.compactNameTags), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Object.Destroy(Visuals.compactTagBackgrounds[keyValuePair.Key]);
				Visuals.compactNameTags.Remove(keyValuePair.Key);
				Visuals.compactTagBackgrounds.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.isLocal || Visuals.selfNameTag)
					{
						if (!Visuals.compactNameTags.ContainsKey(vrrig))
						{
							GameObject gameObject = new GameObject("seralythreborn_vrctag_text");
							if (enabled)
							{
								gameObject.layer = 19;
							}
							TextMeshPro textMeshPro = new GameObject("infotag")
							{
								transform = 
								{
									parent = gameObject.transform,
									localPosition = new Vector3(0f, 0.5f, 0f),
									localScale = Vector3.one
								}
							}.AddComponent<TextMeshPro>();
							textMeshPro.fontSize = 2.4f;
							textMeshPro.alignment = TextAlignmentOptions.Center;
							textMeshPro.color = Color.white;
							textMeshPro.richText = true;
							TextMeshPro textMeshPro2 = new GameObject("nametag")
							{
								transform = 
								{
									parent = gameObject.transform,
									localPosition = Vector3.zero,
									localScale = Vector3.one
								}
							}.AddComponent<TextMeshPro>();
							textMeshPro2.fontSize = 3.2f;
							textMeshPro2.alignment = TextAlignmentOptions.Center;
							textMeshPro2.richText = true;
							GameObject gameObject2 = new GameObject("seralythreborn_vrctag_background");
							if (enabled)
							{
								gameObject2.layer = 19;
							}
							GameObject gameObject3 = new GameObject("infobg");
							gameObject3.transform.parent = gameObject2.transform;
							gameObject3.transform.localPosition = new Vector3(0f, 0.5f, 0f);
							gameObject3.transform.localScale = Vector3.one;
							gameObject3.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
							Object.Destroy(gameObject3.GetComponent<Collider>());
							LineRenderer lineRenderer = gameObject3.AddComponent<LineRenderer>();
							lineRenderer.material.shader = (Visuals.nameTagChams ? AssetUtilities.LoadAsset<Shader>("Chams") : Shader.Find("Sprites/Default"));
							lineRenderer.material.color = new Color(0.2f, 0.2f, 0.2f, 0.6f);
							lineRenderer.numCapVertices = 10;
							lineRenderer.numCornerVertices = 5;
							lineRenderer.useWorldSpace = false;
							lineRenderer.positionCount = 2;
							lineRenderer.startWidth = 0.05f;
							lineRenderer.endWidth = 0.05f;
							GameObject gameObject4 = new GameObject("namebg");
							gameObject4.transform.parent = gameObject2.transform;
							gameObject4.transform.localPosition = Vector3.zero;
							gameObject4.transform.localScale = Vector3.one;
							gameObject4.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
							Object.Destroy(gameObject4.GetComponent<Collider>());
							LineRenderer lineRenderer2 = gameObject4.AddComponent<LineRenderer>();
							lineRenderer2.material.shader = (Visuals.nameTagChams ? AssetUtilities.LoadAsset<Shader>("Chams") : Shader.Find("Sprites/Default"));
							lineRenderer2.material.color = new Color(0.2f, 0.2f, 0.2f, 0.6f);
							lineRenderer2.numCapVertices = 10;
							lineRenderer2.numCornerVertices = 5;
							lineRenderer2.useWorldSpace = false;
							lineRenderer2.positionCount = 2;
							lineRenderer2.startWidth = 0.1f;
							lineRenderer2.endWidth = 0.1f;
							Visuals.compactNameTags.Add(vrrig, gameObject);
							Visuals.compactTagBackgrounds.Add(vrrig, gameObject2);
						}
						GameObject gameObject5 = Visuals.compactNameTags[vrrig];
						GameObject gameObject6 = Visuals.compactTagBackgrounds[vrrig];
						Transform transform = gameObject5.transform.Find("infotag");
						Transform transform2 = gameObject5.transform.Find("nametag");
						Transform transform3 = gameObject6.transform.Find("infobg");
						Transform transform4 = gameObject6.transform.Find("namebg");
						string text = string.Concat(new string[]
						{
							(vrrig.GetTruePing() > 2500 && !vrrig.IsLocal(true)) ? "[<color=red>Crashed</color>] | " : "",
							"[<color=#00FFFF>",
							RigUtilities.GetCreationDate(vrrig.GetPlayer().UserId, null, "MMM dd, yyyy"),
							"</color>] | [",
							Visuals.GetPrettyPlatform(vrrig),
							"] | [Ping: ",
							Visuals.GetPrettyPing(vrrig),
							"] | [FPS: ",
							Visuals.GetPrettyFPS(vrrig),
							"]",
							vrrig.IsVIMSubscriber() ? " | [<color=yellow>VIM Subscriber</color>]" : "",
							vrrig.GetPlayer().IsMasterClient ? " | [<color=#00FFFF>Master</color>]" : ""
						});
						if (Visuals.NameTagOptimize())
						{
							transform.GetComponent<TextMeshPro>().SafeSetText(text);
							transform.GetComponent<TextMeshPro>().SafeSetFontStyle(Main.activeFontStyle);
							transform.GetComponent<TextMeshPro>().SafeSetFont(Main.activeFont);
						}
						TextMeshPro component = transform.GetComponent<TextMeshPro>();
						if (Visuals.nameTagChams)
						{
							component.Chams();
						}
						string text2 = Main.NoRichtextTags(text, "");
						float num = component.GetPreferredValues(text2).x * 0.65f + 0.15f;
						string text3 = Main.CleanPlayerName(vrrig.GetPlayer().NickName, 12);
						TextMeshPro component2 = transform2.GetComponent<TextMeshPro>();
						if (Visuals.NameTagOptimize())
						{
							component2.SafeSetText(text3);
							component2.SafeSetFontStyle(Main.activeFontStyle);
							component2.SafeSetFont(Main.activeFont);
						}
						if (Visuals.nameTagChams)
						{
							component2.Chams();
						}
						component2.color = vrrig.playerColor;
						float num2 = component2.GetPreferredValues(text3).x * 0.5f + 0.2f;
						Color color = Main.DarkenColor(vrrig.playerColor, 0.5f);
						color.a = 0.6f;
						transform4.GetComponent<LineRenderer>().material.color = color;
						float num3 = 0.15f * vrrig.scaleFactor;
						gameObject5.transform.localScale = new Vector3(num3, num3, num3);
						gameObject6.transform.localScale = new Vector3(num3, num3, num3);
						LineRenderer component3 = transform3.GetComponent<LineRenderer>();
						component3.startWidth = 0.05f * vrrig.scaleFactor;
						component3.endWidth = 0.05f * vrrig.scaleFactor;
						component3.SetPosition(0, new Vector3(0f, -num, 0f));
						component3.SetPosition(1, new Vector3(0f, num, 0f));
						LineRenderer component4 = transform4.GetComponent<LineRenderer>();
						component4.startWidth = 0.1f * vrrig.scaleFactor;
						component4.endWidth = 0.1f * vrrig.scaleFactor;
						component4.SetPosition(0, new Vector3(0f, -num2, 0f));
						component4.SetPosition(1, new Vector3(0f, num2, 0f));
						Vector3 nameTagPosition = Visuals.GetNameTagPosition(vrrig);
						gameObject5.transform.position = nameTagPosition;
						gameObject5.transform.LookAt(Camera.main.transform.position);
						gameObject5.transform.Rotate(0f, 180f, 0f);
						gameObject6.transform.position = nameTagPosition - gameObject5.transform.forward * 0.01f;
						gameObject6.transform.LookAt(Camera.main.transform.position);
						gameObject6.transform.Rotate(0f, 180f, 0f);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00066BE0 File Offset: 0x00064DE0
		public static void DisableCompactTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.compactNameTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair2 in Visuals.compactTagBackgrounds)
			{
				Object.Destroy(keyValuePair2.Value);
			}
			Visuals.compactNameTags.Clear();
			Visuals.compactTagBackgrounds.Clear();
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x00066C94 File Offset: 0x00064E94
		public static void MinecraftTags()
		{
			bool enabled = Buttons.GetIndex("Hidden on Camera").enabled;
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.minecraftNameTags), (KeyValuePair<VRRig, GameObject> tag) => !VRRigExtensions.ActiveRigs.Contains(tag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Object.Destroy(Visuals.minecraftTagBackgrounds[keyValuePair.Key]);
				Visuals.minecraftNameTags.Remove(keyValuePair.Key);
				Visuals.minecraftTagBackgrounds.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal || Visuals.selfNameTag)
				{
					if (!Visuals.minecraftNameTags.ContainsKey(vrrig))
					{
						GameObject gameObject = new GameObject("SeralythReborn_MinecraftTag");
						if (enabled)
						{
							gameObject.layer = 19;
						}
						GameObject gameObject2 = new GameObject("text");
						gameObject2.transform.SetParent(gameObject.transform, false);
						TextMeshPro textMeshPro = gameObject2.AddComponent<TextMeshPro>();
						textMeshPro.fontSize = 2.6f;
						textMeshPro.alignment = TextAlignmentOptions.Center;
						textMeshPro.color = Color.white;
						textMeshPro.richText = false;
						GameObject gameObject3 = GameObject.CreatePrimitive(PrimitiveType.Quad);
						Object.Destroy(gameObject3.GetComponent<Collider>());
						gameObject3.name = "bg";
						gameObject3.transform.SetParent(gameObject.transform, false);
						gameObject3.transform.localPosition = new Vector3(0f, 0f, 0.01f);
						gameObject3.GetComponent<Renderer>().material.shader = Shader.Find("GUI/Text Shader");
						gameObject3.GetComponent<Renderer>().material.color = new Color32(0, 0, 0, 128);
						Visuals.minecraftNameTags.Add(vrrig, gameObject);
						Visuals.minecraftTagBackgrounds.Add(vrrig, gameObject3);
					}
					GameObject gameObject4 = Visuals.minecraftNameTags[vrrig];
					GameObject gameObject5 = Visuals.minecraftTagBackgrounds[vrrig];
					TextMeshPro component = gameObject4.transform.Find("text").GetComponent<TextMeshPro>();
					if (Visuals.NameTagOptimize())
					{
						component.SafeSetText(Main.CleanPlayerName(RigUtilities.GetPlayerFromVRRig(vrrig).NickName, 12));
						component.SafeSetFontStyle(FontStyles.Normal);
						component.SafeSetFont(Main.Minecraft);
						component.margin = Vector4.zero;
					}
					if (Visuals.nameTagChams)
					{
						component.Chams();
					}
					Vector2 vector = component.textBounds.size;
					float num = 0.1f;
					float num2 = 0.03f;
					gameObject5.transform.localScale = new Vector3(vector.x + num, vector.y + num2, 1f);
					gameObject5.transform.localPosition = new Vector3(component.textBounds.center.x, component.textBounds.center.y, 0.01f);
					gameObject4.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f) * vrrig.scaleFactor;
					Vector3 nameTagPosition = Visuals.GetNameTagPosition(vrrig);
					gameObject4.transform.position = nameTagPosition;
					gameObject4.transform.LookAt(Camera.main.transform.position);
					gameObject4.transform.Rotate(0f, 180f, 0f);
					gameObject4.layer = (enabled ? 19 : gameObject4.layer);
					gameObject5.layer = (enabled ? 19 : gameObject5.layer);
				}
			}
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x0006709C File Offset: 0x0006529C
		public static void DisableMinecraftTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.minecraftNameTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair2 in Visuals.minecraftTagBackgrounds)
			{
				Object.Destroy(keyValuePair2.Value);
			}
			Visuals.minecraftNameTags.Clear();
			Visuals.minecraftTagBackgrounds.Clear();
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x00067150 File Offset: 0x00065350
		public static void CastingTags()
		{
			bool enabled = Buttons.GetIndex("Hidden on Camera").enabled;
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.castingNameTags), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.castingNameTags.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				try
				{
					if (!vrrig.isLocal || Visuals.selfNameTag)
					{
						if (!Visuals.castingNameTags.ContainsKey(vrrig))
						{
							GameObject gameObject = new GameObject("SeralythReborn_CastingTag");
							gameObject.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
							TextMeshPro textMeshPro = gameObject.AddComponent<TextMeshPro>();
							textMeshPro.fontSize = 4.8f;
							textMeshPro.alignment = TextAlignmentOptions.Center;
							textMeshPro.richText = true;
							textMeshPro.spriteAsset = Visuals.InfoSprites;
							Visuals.castingNameTags.Add(vrrig, gameObject);
						}
						GameObject gameObject2 = Visuals.castingNameTags[vrrig];
						TextMeshPro orAddComponent = gameObject2.GetOrAddComponent<TextMeshPro>();
						if (enabled)
						{
							gameObject2.layer = 19;
						}
						else
						{
							gameObject2.layer = 0;
						}
						if (Visuals.NameTagOptimize())
						{
							string str = "<size=120%><sprite name=\"" + vrrig.GetPlatform() + "\"></size>";
							string str2 = Main.CleanPlayerName(RigUtilities.GetPlayerFromVRRig(vrrig).NickName, 12);
							orAddComponent.SafeSetText(str + "<space=-0.2em>" + str2);
							orAddComponent.color = Color.white;
							orAddComponent.SafeSetFontStyle(Main.activeFontStyle);
							orAddComponent.SafeSetFont(Main.activeFont);
						}
						if (Visuals.nameTagChams)
						{
							orAddComponent.Chams();
						}
						gameObject2.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * vrrig.scaleFactor;
						gameObject2.transform.position = Visuals.GetNameTagPosition(vrrig);
						gameObject2.transform.LookAt(Camera.main.transform.position);
						gameObject2.transform.Rotate(0f, 180f, 0f);
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x00067408 File Offset: 0x00065608
		public static void DisableCastingTags()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.castingNameTags)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.castingNameTags.Clear();
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0006746C File Offset: 0x0006566C
		public static void FixRigColors()
		{
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => vrrig.mainSkin.sharedMaterial.name.Contains("gorilla_body") && vrrig.mainSkin.sharedMaterial.shader == Shader.Find("GorillaTag/UberShader")))
			{
				vrrig2.mainSkin.material.color = vrrig2.playerColor;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x000674EC File Offset: 0x000656EC
		public static string LeavesName
		{
			get
			{
				if (Visuals._leavesName == null)
				{
					GameObject forest = Main.GetObject("Environment Objects/LocalObjects_Prefab/Forest");
					IGrouping<string, Transform> grouping = Enumerable.FirstOrDefault<IGrouping<string, Transform>>(Enumerable.OrderByDescending<IGrouping<string, Transform>, int>(Enumerable.Where<IGrouping<string, Transform>>(Enumerable.GroupBy<Transform, string>(Enumerable.Where<Transform>(forest.GetComponentsInChildren<Transform>(true), (Transform t) => t.name.StartsWith("UnityTempFile") && t.parent != null && t.parent == forest.transform), (Transform t) => t.name), (IGrouping<string, Transform> g) => Enumerable.Count<Transform>(g) == 3), (IGrouping<string, Transform> g) => Enumerable.First<Transform>(g).GetSiblingIndex()));
					Visuals._leavesName = (((grouping != null) ? grouping.Key : null) ?? "UnityTempFile");
				}
				return Visuals._leavesName;
			}
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x000675C8 File Offset: 0x000657C8
		public static void EnableRemoveLeaves()
		{
			GameObject @object = Main.GetObject("Environment Objects/LocalObjects_Prefab/Forest");
			if (@object != null)
			{
				for (int i = 0; i < @object.transform.childCount; i++)
				{
					GameObject gameObject = @object.transform.GetChild(i).gameObject;
					if (gameObject.name.Contains(Visuals.LeavesName))
					{
						gameObject.SetActive(false);
						Visuals.leaves.Add(gameObject);
					}
				}
			}
			GameObject object2 = Main.GetObject("RankedMain/Ranked_Layout/Ranked_Forest_prefab");
			if (object2 != null)
			{
				for (int j = 0; j < object2.transform.childCount; j++)
				{
					GameObject gameObject2 = object2.transform.GetChild(j).gameObject;
					if (gameObject2.name.Contains(Visuals.LeavesName))
					{
						gameObject2.SetActive(false);
						Visuals.leaves.Add(gameObject2);
					}
				}
			}
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x000676A0 File Offset: 0x000658A0
		public static void DisableRemoveLeaves()
		{
			foreach (GameObject gameObject in Visuals.leaves)
			{
				gameObject.SetActive(true);
			}
			Visuals.leaves.Clear();
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x000676FC File Offset: 0x000658FC
		public static void EnableStreamerRemoveLeaves()
		{
			GameObject @object = Main.GetObject("Environment Objects/LocalObjects_Prefab/Forest");
			if (@object != null)
			{
				for (int i = 0; i < @object.transform.childCount; i++)
				{
					GameObject gameObject = @object.transform.GetChild(i).gameObject;
					if (gameObject.name.Contains(Visuals.LeavesName))
					{
						gameObject.layer = 21;
						Visuals.leaves.Add(gameObject);
					}
				}
			}
			GameObject object2 = Main.GetObject("RankedMain/Ranked_Layout/Ranked_Forest_prefab");
			if (object2 != null)
			{
				for (int j = 0; j < object2.transform.childCount; j++)
				{
					GameObject gameObject2 = object2.transform.GetChild(j).gameObject;
					if (gameObject2.name.Contains(Visuals.LeavesName))
					{
						gameObject2.layer = 21;
						Visuals.leaves.Add(gameObject2);
					}
				}
			}
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x000677D4 File Offset: 0x000659D4
		public static void DisableStreamerRemoveLeaves()
		{
			foreach (GameObject gameObject in Visuals.leaves)
			{
				gameObject.layer = 0;
			}
			Visuals.leaves.Clear();
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00067830 File Offset: 0x00065A30
		public static void DisableCosmetics()
		{
			try
			{
				Transform y = VRRig.LocalRig.mainCamera.transform.Find("HeadCosmetics");
				Transform y2 = VRRig.LocalRig.transform.Find("rig/head");
				foreach (GameObject gameObject in VRRig.LocalRig.cosmetics)
				{
					if (gameObject.activeSelf && (gameObject.transform.parent == y || gameObject.transform.parent == y2))
					{
						Visuals.cosmetics.Add(gameObject);
						gameObject.SetActive(false);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00067900 File Offset: 0x00065B00
		public static void EnableCosmetics()
		{
			foreach (GameObject gameObject in Visuals.cosmetics)
			{
				gameObject.SetActive(true);
			}
			Visuals.cosmetics.Clear();
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0006795C File Offset: 0x00065B5C
		public static void Xray()
		{
			if (Main.rightTrigger > 0.5f)
			{
				if (Visuals.disabledRenderers.Count > 0)
				{
					return;
				}
				using (IEnumerator<Renderer> enumerator = Enumerable.Where<Renderer>(Main.GetAllType<Renderer>(5f), (Renderer rend) => rend != null && rend.gameObject != null && !(rend is SkinnedMeshRenderer) && rend.enabled && rend.gameObject.activeSelf).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Renderer renderer = enumerator.Current;
						renderer.enabled = false;
						Visuals.disabledRenderers.Add(renderer);
					}
					return;
				}
			}
			if (Visuals.disabledRenderers.Count > 0)
			{
				foreach (Renderer renderer2 in Enumerable.Where<Renderer>(Visuals.disabledRenderers, (Renderer rend) => rend != null && rend.gameObject != null))
				{
					renderer2.enabled = true;
				}
				Visuals.disabledRenderers.Clear();
			}
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x00067A6C File Offset: 0x00065C6C
		public static void NoSmoothRigs()
		{
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				vrrig2.lerpValueBody = 2f;
				vrrig2.lerpValueFingers = 1f;
			}
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00067AEC File Offset: 0x00065CEC
		public static void ReSmoothRigs()
		{
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				vrrig2.lerpValueBody = VRRig.LocalRig.lerpValueBody;
				vrrig2.lerpValueFingers = VRRig.LocalRig.lerpValueFingers;
			}
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x00067B74 File Offset: 0x00065D74
		public static IEnumerator LerpRig(VRRig rig)
		{
			Visuals.<LerpRig>d__191 <LerpRig>d__ = new Visuals.<LerpRig>d__191(0);
			<LerpRig>d__.rig = rig;
			return <LerpRig>d__;
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x00067B84 File Offset: 0x00065D84
		public static void BetterRigLerping(VRRig rig)
		{
			Coroutine routine;
			if (Visuals.rigLerpCoroutines.TryGetValue(rig, out routine))
			{
				CoroutineManager.instance.StopCoroutine(routine);
			}
			Visuals.rigLerpCoroutines[rig] = CoroutineManager.instance.StartCoroutine(Visuals.LerpRig(rig));
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x00067BC8 File Offset: 0x00065DC8
		public static void CosmeticIndicators()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.cosmeticIndicators), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.cosmeticIndicators.Remove(keyValuePair.Key);
			}
			List<ValueTuple<string, string>> list = new List<ValueTuple<string, string>>
			{
				new ValueTuple<string, string>("LBAAD.", "admin"),
				new ValueTuple<string, string>("LBAAK.", "stick"),
				new ValueTuple<string, string>("LMAPY.", "forestguide"),
				new ValueTuple<string, string>("LBADE.", "fingerpainter"),
				new ValueTuple<string, string>("LBAGS.", "illustrator"),
				new ValueTuple<string, string>("LBANI.", "aa")
			};
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				string text = null;
				foreach (ValueTuple<string, string> valueTuple in list)
				{
					string item = valueTuple.Item1;
					string item2 = valueTuple.Item2;
					if (vrrig.Cosmetics().Contains(item))
					{
						text = item2;
						break;
					}
				}
				GameObject obj;
				if (!vrrig.isLocal && text != null)
				{
					GameObject gameObject;
					if (!Visuals.cosmeticIndicators.TryGetValue(vrrig, out gameObject))
					{
						gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
						Object.Destroy(gameObject.GetComponent<Collider>());
						if (Visuals.cosmeticMat == null)
						{
							Visuals.cosmeticMat = new Material(AssetUtilities.LoadAsset<Shader>("Chams"));
						}
						gameObject.GetComponent<Renderer>().material = Visuals.cosmeticMat;
						Visuals.cosmeticIndicators.Add(vrrig, gameObject);
					}
					Texture2D texture2D;
					if (!Visuals.cosmeticTextures.TryGetValue(text, out texture2D))
					{
						texture2D = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Visuals/" + text + ".png", "Images/Mods/Visuals/" + text + ".png");
						Visuals.cosmeticTextures.Add(text, texture2D);
					}
					gameObject.GetComponent<Renderer>().material.mainTexture = texture2D;
					gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.01f) * vrrig.scaleFactor;
					gameObject.transform.position = vrrig.headMesh.transform.position + vrrig.headMesh.transform.up * (Console.GetIndicatorDistance(vrrig) * vrrig.scaleFactor);
					gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
				}
				else if (text == null && Visuals.cosmeticIndicators.TryGetValue(vrrig, out obj))
				{
					Object.Destroy(obj);
					Visuals.cosmeticIndicators.Remove(vrrig);
				}
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00067F2C File Offset: 0x0006612C
		public static void DisableCosmeticIndicators()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.cosmeticIndicators)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.cosmeticIndicators.Clear();
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00067F90 File Offset: 0x00066190
		private static Texture2D GetPlatformTexture(VRRig rig)
		{
			string platform = rig.GetPlatform();
			Texture2D result;
			if (!(platform == "Steam"))
			{
				if (!(platform == "Standalone"))
				{
					if (!(platform == "PC"))
					{
						result = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Visuals/unknown.png", "Images/Mods/Visuals/unknown.png");
					}
					else
					{
						result = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Visuals/pc.png", "Images/Mods/Visuals/pc.png");
					}
				}
				else
				{
					result = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Visuals/oculus.png", "Images/Mods/Visuals/oculus.png");
				}
			}
			else
			{
				result = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Visuals/steam.png", "Images/Mods/Visuals/steam.png");
			}
			return result;
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x00068014 File Offset: 0x00066214
		public static void PlatformIndicators()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.platformIndicators), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.platformIndicators.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal || Visuals.selfNameTag))
			{
				GameObject gameObject;
				if (!Visuals.platformIndicators.TryGetValue(vrrig2, out gameObject))
				{
					gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
					Object.Destroy(gameObject.GetComponent<Collider>());
					if (Visuals.platformMat == null)
					{
						Visuals.platformMat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
						Visuals.platformMat.SetFloat("_Surface", 1f);
						Visuals.platformMat.SetFloat("_Blend", 0f);
						Visuals.platformMat.SetFloat("_SrcBlend", 5f);
						Visuals.platformMat.SetFloat("_DstBlend", 10f);
						Visuals.platformMat.SetFloat("_ZWrite", 0f);
						Visuals.platformMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
						Visuals.platformMat.renderQueue = 3000;
					}
					gameObject.GetComponent<Renderer>().material = Visuals.platformMat;
					Visuals.platformIndicators.Add(vrrig2, gameObject);
				}
				gameObject.GetComponent<Renderer>().material.mainTexture = Visuals.GetPlatformTexture(vrrig2);
				gameObject.GetComponent<Renderer>().material.color = vrrig2.GetColor();
				gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.01f) * vrrig2.scaleFactor;
				gameObject.transform.position = vrrig2.headMesh.transform.position + vrrig2.headMesh.transform.up * (Console.GetIndicatorDistance(vrrig2) * vrrig2.scaleFactor);
				gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
			}
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x000682BC File Offset: 0x000664BC
		public static void PlatformESP()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.platformIndicators), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.platformIndicators.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal || Visuals.selfNameTag))
			{
				GameObject gameObject;
				if (!Visuals.platformIndicators.TryGetValue(vrrig2, out gameObject))
				{
					gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
					Object.Destroy(gameObject.GetComponent<Collider>());
					gameObject.GetComponent<Renderer>().material.shader = Shader.Find("GUI/Text Shader");
					if (Visuals.platformEspMat == null)
					{
						Visuals.platformEspMat = new Material(Shader.Find("GUI/Text Shader"));
					}
					gameObject.GetComponent<Renderer>().material = Visuals.platformEspMat;
					Visuals.platformIndicators.Add(vrrig2, gameObject);
				}
				gameObject.GetComponent<Renderer>().material.mainTexture = Visuals.GetPlatformTexture(vrrig2);
				gameObject.GetComponent<Renderer>().material.color = vrrig2.GetColor();
				gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.01f) * vrrig2.scaleFactor;
				gameObject.transform.position = vrrig2.headMesh.transform.position + vrrig2.headMesh.transform.up * (Console.GetIndicatorDistance(vrrig2) * vrrig2.scaleFactor);
				gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
			}
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x000684F8 File Offset: 0x000666F8
		public static void DisablePlatformIndicators()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.platformIndicators)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.platformIndicators.Clear();
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x0006855C File Offset: 0x0006675C
		public static void VoiceIndicators()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.voiceIndicators), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.voiceIndicators.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal || Visuals.selfNameTag)
				{
					float num = 0f;
					GorillaSpeakerLoudness component = vrrig.GetComponent<GorillaSpeakerLoudness>();
					if (component != null)
					{
						num = component.Loudness * 3f;
					}
					GameObject obj;
					if (num > 0f)
					{
						GameObject gameObject;
						if (!Visuals.voiceIndicators.TryGetValue(vrrig, out gameObject))
						{
							gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
							Object.Destroy(gameObject.GetComponent<Collider>());
							if (Visuals.voiceMat == null)
							{
								Visuals.voiceMat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
								if (Visuals.voiceTxt == null)
								{
									Visuals.voiceTxt = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Visuals/speak.png", "Images/Mods/Visuals/speak.png");
								}
								Visuals.voiceMat.mainTexture = Visuals.voiceTxt;
								Visuals.voiceMat.SetFloat("_Surface", 1f);
								Visuals.voiceMat.SetFloat("_Blend", 0f);
								Visuals.voiceMat.SetFloat("_SrcBlend", 5f);
								Visuals.voiceMat.SetFloat("_DstBlend", 10f);
								Visuals.voiceMat.SetFloat("_ZWrite", 0f);
								Visuals.voiceMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
								Visuals.voiceMat.renderQueue = 3000;
							}
							gameObject.GetComponent<Renderer>().material = Visuals.voiceMat;
							Visuals.voiceIndicators.Add(vrrig, gameObject);
						}
						gameObject.GetComponent<Renderer>().material.color = vrrig.GetColor();
						gameObject.transform.localScale = new Vector3(num, num, 0.01f) * vrrig.scaleFactor;
						gameObject.transform.position = vrrig.headMesh.transform.position + vrrig.headMesh.transform.up * (Console.GetIndicatorDistance(vrrig) * vrrig.scaleFactor);
						gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
					}
					else if (Visuals.voiceIndicators.TryGetValue(vrrig, out obj))
					{
						Object.Destroy(obj);
						Visuals.voiceIndicators.Remove(vrrig);
					}
				}
			}
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00068864 File Offset: 0x00066A64
		public static void VoiceESP()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.voiceIndicators), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.voiceIndicators.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal)
				{
					float num = vrrig.GetRecorderLoudness() * 3f;
					GameObject obj;
					if (num > 0f)
					{
						GameObject gameObject;
						if (!Visuals.voiceIndicators.TryGetValue(vrrig, out gameObject))
						{
							gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
							Object.Destroy(gameObject.GetComponent<Collider>());
							if (Visuals.voiceEspMat == null)
							{
								Visuals.voiceEspMat = new Material(Shader.Find("GUI/Text Shader"));
							}
							if (Visuals.voiceTxt == null)
							{
								Visuals.voiceTxt = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Visuals/speak.png", "Images/Mods/Visuals/speak.png");
							}
							Visuals.voiceEspMat.mainTexture = Visuals.voiceTxt;
							gameObject.GetComponent<Renderer>().material = Visuals.voiceEspMat;
							Visuals.voiceIndicators.Add(vrrig, gameObject);
						}
						gameObject.GetComponent<Renderer>().material.color = vrrig.GetColor();
						gameObject.transform.localScale = new Vector3(num, num, 0.01f) * vrrig.scaleFactor;
						gameObject.transform.position = vrrig.headMesh.transform.position + vrrig.headMesh.transform.up * (Console.GetIndicatorDistance(vrrig) * vrrig.scaleFactor);
						gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
					}
					else if (Visuals.voiceIndicators.TryGetValue(vrrig, out obj))
					{
						Object.Destroy(obj);
						Visuals.voiceIndicators.Remove(vrrig);
					}
				}
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x00068AC8 File Offset: 0x00066CC8
		public static void DisableVoiceIndicators()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.voiceIndicators)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.voiceIndicators.Clear();
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x00068B2C File Offset: 0x00066D2C
		public static void GripESP()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Enumerable.ToList<KeyValuePair<VRRig, GameObject>>(Visuals.gripIndicators), (KeyValuePair<VRRig, GameObject> nametag) => !VRRigExtensions.ActiveRigs.Contains(nametag.Key)))
			{
				Object.Destroy(keyValuePair.Value);
				Visuals.gripIndicators.Remove(keyValuePair.Key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.IsLocal(true))
				{
					bool flag = vrrig.IsLeftHandGrabbable() || vrrig.IsRightHandGrabbable();
					GameObject gameObject;
					if (!Visuals.gripIndicators.TryGetValue(vrrig, out gameObject) || gameObject == null)
					{
						gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
						Object.Destroy(gameObject.GetComponent<Collider>());
						if (Visuals.gripEspMat == null)
						{
							Visuals.gripEspMat = new Material(Shader.Find("Sprites/Default"));
							if (Visuals.nameTagChams)
							{
								Visuals.gripEspMat.SetInt("_SrcBlend", 1);
								Visuals.gripEspMat.SetInt("_DstBlend", 0);
								Visuals.gripEspMat.SetInt("_ZWrite", 0);
								Visuals.gripEspMat.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
								Visuals.gripEspMat.renderQueue = 4000;
							}
							if (Visuals.gripTxt == null)
							{
								Visuals.gripTxt = AssetUtilities.LoadTextureFromURL("https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Images/Mods/Visuals/grip.png", "Images/Mods/Visuals/grip.png");
							}
							Visuals.gripEspMat.mainTexture = Visuals.gripTxt;
						}
						gameObject.GetComponent<Renderer>().material = Visuals.gripEspMat;
						Visuals.gripIndicators.Add(vrrig, gameObject);
					}
					Renderer component = gameObject.GetComponent<Renderer>();
					component.enabled = flag;
					if (flag)
					{
						Vector3 nameTagPosition = Visuals.GetNameTagPosition(vrrig);
						component.material.color = vrrig.GetColor();
						gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0.01f) * vrrig.scaleFactor;
						gameObject.transform.position = nameTagPosition;
						gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
					}
				}
			}
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00068DB0 File Offset: 0x00066FB0
		public static void DisableGripESP()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.gripIndicators)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.gripIndicators.Clear();
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00068E14 File Offset: 0x00067014
		private static void UpdateLimbColor()
		{
			Color color = VRRig.LocalRig.GetColor();
			Visuals.l.GetComponent<Renderer>().material.color = color;
			Visuals.r.GetComponent<Renderer>().material.color = color;
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00068E58 File Offset: 0x00067058
		public static void StartNoLimb()
		{
			Visuals.l = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			Object.Destroy(Visuals.l.GetComponent<SphereCollider>());
			Visuals.l.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
			Visuals.r = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			Object.Destroy(Visuals.r.GetComponent<SphereCollider>());
			Visuals.r.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
			Visuals.UpdateLimbColor();
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x00068EE4 File Offset: 0x000670E4
		public static void NoLimbMode()
		{
			Visuals.l.transform.position = ControllerUtilities.GetTrueLeftHand().Item1;
			Visuals.r.transform.position = ControllerUtilities.GetTrueRightHand().Item1;
			VRRig.LocalRig.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
			VRRig.LocalRig.mainSkin.material.color = new Color(VRRig.LocalRig.mainSkin.sharedMaterial.color.r, VRRig.LocalRig.mainSkin.sharedMaterial.color.g, VRRig.LocalRig.mainSkin.sharedMaterial.color.b, 0f);
			Visuals.UpdateLimbColor();
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00068FB0 File Offset: 0x000671B0
		public static void EndNoLimb()
		{
			Object.Destroy(Visuals.l);
			Object.Destroy(Visuals.r);
			VRRig.LocalRig.mainSkin.material.shader = Shader.Find("GorillaTag/UberShader");
			VRRig.LocalRig.mainSkin.material.color = new Color(VRRig.LocalRig.mainSkin.sharedMaterial.color.r, VRRig.LocalRig.mainSkin.sharedMaterial.color.g, VRRig.LocalRig.mainSkin.sharedMaterial.color.b, 1f);
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00069058 File Offset: 0x00067258
		public static void CasualBoneESP()
		{
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled4 = Buttons.GetIndex("Thin Tracers").enabled;
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, List<LineRenderer>> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, List<LineRenderer>>>(Visuals.boneESP, (KeyValuePair<VRRig, List<LineRenderer>> boness) => !VRRigExtensions.ActiveRigs.Contains(boness.Key)))
			{
				list.Add(keyValuePair.Key);
				foreach (LineRenderer obj in keyValuePair.Value)
				{
					Object.Destroy(obj);
				}
			}
			foreach (VRRig key in list)
			{
				Visuals.boneESP.Remove(key);
			}
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				List<LineRenderer> list2;
				if (!Visuals.boneESP.TryGetValue(vrrig2, out list2))
				{
					list2 = new List<LineRenderer>();
					LineRenderer orAddComponent = vrrig2.head.rigTarget.gameObject.GetOrAddComponent<LineRenderer>();
					if (Main.smoothLines)
					{
						orAddComponent.numCapVertices = 10;
						orAddComponent.numCornerVertices = 5;
					}
					orAddComponent.material.shader = Shader.Find("GUI/Text Shader");
					list2.Add(orAddComponent);
					for (int i = 0; i < 19; i++)
					{
						LineRenderer orAddComponent2 = vrrig2.mainSkin.bones[Visuals.bones[i * 2]].gameObject.GetOrAddComponent<LineRenderer>();
						if (Main.smoothLines)
						{
							orAddComponent2.numCapVertices = 10;
							orAddComponent2.numCornerVertices = 5;
						}
						orAddComponent2.material.shader = Shader.Find("GUI/Text Shader");
						list2.Add(orAddComponent2);
					}
					Visuals.boneESP.Add(vrrig2, list2);
				}
				LineRenderer lineRenderer = list2[0];
				Color color = vrrig2.playerColor;
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color.a = 0.5f;
				}
				if (enabled2)
				{
					lineRenderer.gameObject.layer = 19;
				}
				lineRenderer.startWidth = (enabled4 ? 0.0075f : 0.025f);
				lineRenderer.endWidth = (enabled4 ? 0.0075f : 0.025f);
				lineRenderer.startColor = color;
				lineRenderer.endColor = color;
				lineRenderer.SetPosition(0, vrrig2.head.rigTarget.transform.position + new Vector3(0f, 0.16f, 0f));
				lineRenderer.SetPosition(1, vrrig2.head.rigTarget.transform.position - new Vector3(0f, 0.4f, 0f));
				for (int j = 0; j < 19; j++)
				{
					lineRenderer = list2[j + 1];
					if (enabled2)
					{
						lineRenderer.gameObject.layer = 19;
					}
					lineRenderer.startWidth = (enabled4 ? 0.0075f : 0.025f);
					lineRenderer.endWidth = (enabled4 ? 0.0075f : 0.025f);
					lineRenderer.startColor = color;
					lineRenderer.endColor = color;
					lineRenderer.material.shader = Shader.Find("GUI/Text Shader");
					lineRenderer.SetPosition(0, vrrig2.mainSkin.bones[Visuals.bones[j * 2]].position);
					lineRenderer.SetPosition(1, vrrig2.mainSkin.bones[Visuals.bones[j * 2 + 1]].position);
				}
			}
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x000694E0 File Offset: 0x000676E0
		public static void InfectionBoneESP()
		{
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled4 = Buttons.GetIndex("Thin Tracers").enabled;
			bool flag = VRRig.LocalRig.IsTagged();
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, List<LineRenderer>> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, List<LineRenderer>>>(Visuals.boneESP, (KeyValuePair<VRRig, List<LineRenderer>> boness) => !VRRigExtensions.ActiveRigs.Contains(boness.Key)))
			{
				list.Add(keyValuePair.Key);
				foreach (LineRenderer obj in keyValuePair.Value)
				{
					Object.Destroy(obj);
				}
			}
			foreach (VRRig key in list)
			{
				Visuals.boneESP.Remove(key);
			}
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				List<LineRenderer> list2;
				if (!Visuals.boneESP.TryGetValue(vrrig2, out list2))
				{
					list2 = new List<LineRenderer>();
					LineRenderer orAddComponent = vrrig2.head.rigTarget.gameObject.GetOrAddComponent<LineRenderer>();
					if (Main.smoothLines)
					{
						orAddComponent.numCapVertices = 10;
						orAddComponent.numCornerVertices = 5;
					}
					orAddComponent.material.shader = Shader.Find("GUI/Text Shader");
					list2.Add(orAddComponent);
					for (int i = 0; i < 19; i++)
					{
						LineRenderer orAddComponent2 = vrrig2.mainSkin.bones[Visuals.bones[i * 2]].gameObject.GetOrAddComponent<LineRenderer>();
						if (Main.smoothLines)
						{
							orAddComponent2.numCapVertices = 10;
							orAddComponent2.numCornerVertices = 5;
						}
						orAddComponent2.material.shader = Shader.Find("GUI/Text Shader");
						list2.Add(orAddComponent2);
					}
					Visuals.boneESP.Add(vrrig2, list2);
				}
				LineRenderer lineRenderer = list2[0];
				bool flag2 = vrrig2.IsTagged();
				Color color = flag ? vrrig2.playerColor : vrrig2.GetColor();
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color.a = 0.5f;
				}
				if (enabled2)
				{
					lineRenderer.gameObject.layer = 19;
				}
				lineRenderer.startWidth = (enabled4 ? 0.0075f : 0.025f);
				lineRenderer.endWidth = (enabled4 ? 0.0075f : 0.025f);
				lineRenderer.startColor = color;
				lineRenderer.endColor = color;
				lineRenderer.enabled = ((flag ? (!flag2) : flag2) || GameModeUtilities.InfectedList().Count <= 0);
				lineRenderer.SetPosition(0, vrrig2.head.rigTarget.transform.position + new Vector3(0f, 0.16f, 0f));
				lineRenderer.SetPosition(1, vrrig2.head.rigTarget.transform.position - new Vector3(0f, 0.4f, 0f));
				for (int j = 0; j < 19; j++)
				{
					lineRenderer = list2[j + 1];
					if (enabled2)
					{
						lineRenderer.gameObject.layer = 19;
					}
					lineRenderer.startWidth = (enabled4 ? 0.0075f : 0.025f);
					lineRenderer.endWidth = (enabled4 ? 0.0075f : 0.025f);
					lineRenderer.startColor = color;
					lineRenderer.endColor = color;
					lineRenderer.material.shader = Shader.Find("GUI/Text Shader");
					lineRenderer.enabled = ((flag ? (!flag2) : flag2) || GameModeUtilities.InfectedList().Count <= 0);
					lineRenderer.SetPosition(0, vrrig2.mainSkin.bones[Visuals.bones[j * 2]].position);
					lineRenderer.SetPosition(1, vrrig2.mainSkin.bones[Visuals.bones[j * 2 + 1]].position);
				}
			}
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x000699DC File Offset: 0x00067BDC
		public static void HuntBoneESP()
		{
			if (!NetworkSystem.Instance.InRoom || GorillaGameManager.instance.GameType() != GameModeType.HuntDown)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled4 = Buttons.GetIndex("Thin Tracers").enabled;
			List<VRRig> list = new List<VRRig>();
			GorillaHuntManager gorillaHuntManager = (GorillaHuntManager)GorillaGameManager.instance;
			NetPlayer targetOf = gorillaHuntManager.GetTargetOf(NetworkSystem.Instance.LocalPlayer);
			foreach (KeyValuePair<VRRig, List<LineRenderer>> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, List<LineRenderer>>>(Visuals.boneESP, (KeyValuePair<VRRig, List<LineRenderer>> boness) => !VRRigExtensions.ActiveRigs.Contains(boness.Key)))
			{
				list.Add(keyValuePair.Key);
				foreach (LineRenderer obj in keyValuePair.Value)
				{
					Object.Destroy(obj);
				}
			}
			foreach (VRRig key in list)
			{
				Visuals.boneESP.Remove(key);
			}
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				List<LineRenderer> list2;
				if (!Visuals.boneESP.TryGetValue(vrrig2, out list2))
				{
					list2 = new List<LineRenderer>();
					LineRenderer orAddComponent = vrrig2.head.rigTarget.gameObject.GetOrAddComponent<LineRenderer>();
					if (Main.smoothLines)
					{
						orAddComponent.numCapVertices = 10;
						orAddComponent.numCornerVertices = 5;
					}
					orAddComponent.material.shader = Shader.Find("GUI/Text Shader");
					list2.Add(orAddComponent);
					for (int i = 0; i < 19; i++)
					{
						LineRenderer orAddComponent2 = vrrig2.mainSkin.bones[Visuals.bones[i * 2]].gameObject.GetOrAddComponent<LineRenderer>();
						if (Main.smoothLines)
						{
							orAddComponent2.numCapVertices = 10;
							orAddComponent2.numCornerVertices = 5;
						}
						orAddComponent2.material.shader = Shader.Find("GUI/Text Shader");
						list2.Add(orAddComponent2);
					}
					Visuals.boneESP.Add(vrrig2, list2);
				}
				LineRenderer lineRenderer = list2[0];
				NetPlayer playerFromVRRig = RigUtilities.GetPlayerFromVRRig(vrrig2);
				NetPlayer targetOf2 = gorillaHuntManager.GetTargetOf(playerFromVRRig);
				Color color = (playerFromVRRig == targetOf) ? vrrig2.GetColor() : ((targetOf2 == NetworkSystem.Instance.LocalPlayer) ? Color.red : Color.clear);
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color.a = 0.5f;
				}
				if (enabled2)
				{
					lineRenderer.gameObject.layer = 19;
				}
				lineRenderer.startWidth = (enabled4 ? 0.0075f : 0.025f);
				lineRenderer.endWidth = (enabled4 ? 0.0075f : 0.025f);
				lineRenderer.startColor = color;
				lineRenderer.endColor = color;
				lineRenderer.enabled = (playerFromVRRig == targetOf || targetOf2 == NetworkSystem.Instance.LocalPlayer);
				lineRenderer.SetPosition(0, vrrig2.head.rigTarget.transform.position + new Vector3(0f, 0.16f, 0f));
				lineRenderer.SetPosition(1, vrrig2.head.rigTarget.transform.position - new Vector3(0f, 0.4f, 0f));
				for (int j = 0; j < 19; j++)
				{
					lineRenderer = list2[j + 1];
					if (enabled2)
					{
						lineRenderer.gameObject.layer = 19;
					}
					lineRenderer.startWidth = (enabled4 ? 0.0075f : 0.025f);
					lineRenderer.endWidth = (enabled4 ? 0.0075f : 0.025f);
					lineRenderer.startColor = color;
					lineRenderer.endColor = color;
					lineRenderer.material.shader = Shader.Find("GUI/Text Shader");
					lineRenderer.enabled = (playerFromVRRig == targetOf || targetOf2 == NetworkSystem.Instance.LocalPlayer);
					lineRenderer.SetPosition(0, vrrig2.mainSkin.bones[Visuals.bones[j * 2]].position);
					lineRenderer.SetPosition(1, vrrig2.mainSkin.bones[Visuals.bones[j * 2 + 1]].position);
				}
			}
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00069F10 File Offset: 0x00068110
		public static void DisableBoneESP()
		{
			foreach (LineRenderer obj in Enumerable.SelectMany<KeyValuePair<VRRig, List<LineRenderer>>, LineRenderer>(Visuals.boneESP, (KeyValuePair<VRRig, List<LineRenderer>> bones) => bones.Value))
			{
				Object.Destroy(obj);
			}
			Visuals.boneESP.Clear();
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x00069F88 File Offset: 0x00068188
		public static void CasualSkeletonESP()
		{
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				vrrig2.skeleton.renderer.enabled = true;
				vrrig2.skeleton.renderer.material.shader = Shader.Find("GUI/Text Shader");
				vrrig2.skeleton.renderer.material.color = vrrig2.playerColor;
				if (Buttons.GetIndex("Follow Menu Theme").enabled)
				{
					vrrig2.skeleton.renderer.material.color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (Buttons.GetIndex("Transparent Theme").enabled)
				{
					vrrig2.skeleton.renderer.material.color = new Color(vrrig2.skeleton.renderer.material.color.r, vrrig2.skeleton.renderer.material.color.g, vrrig2.skeleton.renderer.material.color.b, 0.5f);
				}
			}
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0006A104 File Offset: 0x00068304
		public static void InfectionSkeletonESP()
		{
			bool flag = false;
			using (List<VRRig>.Enumerator enumerator = VRRigExtensions.ActiveRigs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsTagged())
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				if (!VRRig.LocalRig.IsTagged())
				{
					using (List<VRRig>.Enumerator enumerator = VRRigExtensions.ActiveRigs.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							VRRig vrrig4 = enumerator.Current;
							if (vrrig4.IsTagged() && !vrrig4.isLocal)
							{
								vrrig4.skeleton.renderer.enabled = true;
								vrrig4.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
								vrrig4.skeleton.renderer.material.color = vrrig4.GetColor();
								if (Buttons.GetIndex("Follow Menu Theme").enabled)
								{
									vrrig4.skeleton.renderer.material.color = Main.backgroundColor.GetCurrentColor(0f);
								}
								if (Buttons.GetIndex("Transparent Theme").enabled)
								{
									vrrig4.skeleton.renderer.material.color = new Color(vrrig4.skeleton.renderer.material.color.r, vrrig4.skeleton.renderer.material.color.g, vrrig4.skeleton.renderer.material.color.b, 0.5f);
								}
							}
							else
							{
								vrrig4.skeleton.renderer.enabled = false;
								vrrig4.skeleton.renderer.material.shader = Shader.Find("GorillaTag/UberShader");
								if (vrrig4.skeleton.renderer.sharedMaterial.name.Contains("gorilla_body"))
								{
									vrrig4.skeleton.renderer.material.color = vrrig4.playerColor;
								}
							}
						}
						return;
					}
				}
				using (IEnumerator<VRRig> enumerator2 = Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.IsTagged() && !vrrig.isLocal).GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						VRRig vrrig2 = enumerator2.Current;
						vrrig2.skeleton.renderer.enabled = true;
						vrrig2.skeleton.renderer.material.shader = Shader.Find("GUI/Text Shader");
						vrrig2.skeleton.renderer.material.color = vrrig2.playerColor;
						if (Buttons.GetIndex("Follow Menu Theme").enabled)
						{
							vrrig2.skeleton.renderer.material.color = Main.backgroundColor.GetCurrentColor(0f);
						}
						if (Buttons.GetIndex("Transparent Theme").enabled)
						{
							vrrig2.skeleton.renderer.material.color = new Color(vrrig2.skeleton.renderer.sharedMaterial.color.r, vrrig2.skeleton.renderer.sharedMaterial.color.g, vrrig2.skeleton.renderer.sharedMaterial.color.b, 0.5f);
						}
					}
					return;
				}
			}
			foreach (VRRig vrrig3 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				vrrig3.skeleton.renderer.enabled = true;
				vrrig3.skeleton.renderer.material.shader = Shader.Find("GUI/Text Shader");
				if (vrrig3.skeleton.renderer.sharedMaterial.name.Contains("gorilla_body"))
				{
					vrrig3.skeleton.renderer.material.color = vrrig3.playerColor;
				}
			}
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0006A59C File Offset: 0x0006879C
		public static void HuntSkeletonESP()
		{
			if (!NetworkSystem.Instance.InRoom || GorillaGameManager.instance.GameType() != GameModeType.HuntDown)
			{
				return;
			}
			GorillaHuntManager gorillaHuntManager = (GorillaHuntManager)GorillaGameManager.instance;
			NetPlayer targetOf = gorillaHuntManager.GetTargetOf(PhotonNetwork.LocalPlayer);
			Player[] playerList = PhotonNetwork.PlayerList;
			for (int i = 0; i < playerList.Length; i++)
			{
				NetPlayer netPlayer = playerList[i];
				VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
				if (netPlayer == targetOf)
				{
					vrrigFromPlayer.skeleton.renderer.enabled = true;
					vrrigFromPlayer.skeleton.renderer.material.shader = Shader.Find("GUI/Text Shader");
					vrrigFromPlayer.skeleton.renderer.material.color = vrrigFromPlayer.playerColor;
					if (Buttons.GetIndex("Follow Menu Theme").enabled)
					{
						vrrigFromPlayer.skeleton.renderer.material.color = Main.backgroundColor.GetCurrentColor(0f);
					}
					if (Buttons.GetIndex("Transparent Theme").enabled)
					{
						vrrigFromPlayer.skeleton.renderer.material.color = new Color(vrrigFromPlayer.skeleton.renderer.sharedMaterial.color.r, vrrigFromPlayer.skeleton.renderer.sharedMaterial.color.g, vrrigFromPlayer.skeleton.renderer.sharedMaterial.color.b, 0.5f);
					}
				}
				else if (gorillaHuntManager.GetTargetOf(netPlayer) == PhotonNetwork.LocalPlayer)
				{
					vrrigFromPlayer.skeleton.renderer.enabled = true;
					vrrigFromPlayer.skeleton.renderer.material.shader = Shader.Find("GUI/Text Shader");
					vrrigFromPlayer.skeleton.renderer.material.color = Color.red;
					if (Buttons.GetIndex("Transparent Theme").enabled)
					{
						vrrigFromPlayer.skeleton.renderer.material.color = new Color(vrrigFromPlayer.skeleton.renderer.sharedMaterial.color.r, vrrigFromPlayer.skeleton.renderer.sharedMaterial.color.g, vrrigFromPlayer.skeleton.renderer.sharedMaterial.color.b, 0.5f);
					}
				}
				else
				{
					vrrigFromPlayer.skeleton.renderer.enabled = false;
					vrrigFromPlayer.skeleton.renderer.material.shader = Shader.Find("GorillaTag/UberShader");
					if (vrrigFromPlayer.skeleton.renderer.sharedMaterial.name.Contains("gorilla_body"))
					{
						vrrigFromPlayer.skeleton.renderer.material.color = vrrigFromPlayer.playerColor;
					}
				}
			}
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0006A880 File Offset: 0x00068A80
		public static void DisableSkeletonESP()
		{
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				vrrig2.skeleton.renderer.enabled = false;
				vrrig2.skeleton.renderer.material.shader = Shader.Find("GorillaTag/UberShader");
				if (vrrig2.skeleton.renderer.sharedMaterial.name.Contains("gorilla_body"))
				{
					vrrig2.skeleton.renderer.material.color = vrrig2.playerColor;
				}
			}
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0006A958 File Offset: 0x00068B58
		public static void CasualWireframeESP()
		{
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, Visuals.SkinnedWireframeRenderer> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, Visuals.SkinnedWireframeRenderer>>(Visuals.wireframes, (KeyValuePair<VRRig, Visuals.SkinnedWireframeRenderer> lines) => !VRRigExtensions.ActiveRigs.Contains(lines.Key)))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				Visuals.wireframes.Remove(key);
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal))
			{
				Visuals.SkinnedWireframeRenderer skinnedWireframeRenderer;
				if (!Visuals.wireframes.TryGetValue(vrrig, out skinnedWireframeRenderer))
				{
					skinnedWireframeRenderer = vrrig.mainSkin.AddComponent<Visuals.SkinnedWireframeRenderer>();
					Visuals.wireframes.Add(vrrig, skinnedWireframeRenderer);
				}
				if (enabled2)
				{
					skinnedWireframeRenderer.wireframeObj.layer = 19;
				}
				Color color = vrrig.GetColor();
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color = new Color(color.r, color.g, color.b, 0.5f);
				}
				skinnedWireframeRenderer.meshRenderer.material.color = color;
				Vector3 to = vrrig.transform.position - GorillaTagger.Instance.headCollider.transform.position;
				bool flag = Vector3.Angle(GorillaTagger.Instance.headCollider.transform.forward, to) <= Camera.main.fieldOfView / 1.75f;
				flag &= (Vector3.Distance(vrrig.transform.position, GorillaTagger.Instance.headCollider.transform.position) < 35f && Vector3.Distance(vrrig.headMesh.transform.position, GorillaTagger.Instance.headCollider.transform.position) < 35f && Vector3.Distance(vrrig.leftHandTransform.position, GorillaTagger.Instance.headCollider.transform.position) < 35f && Vector3.Distance(vrrig.rightHandTransform.position, GorillaTagger.Instance.headCollider.transform.position) < 35f);
				skinnedWireframeRenderer.enabled = flag;
				skinnedWireframeRenderer.meshRenderer.enabled = flag;
				if (!flag)
				{
					Visuals.FixRigMaterialESPColors(vrrig);
					vrrig.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
					vrrig.mainSkin.material.color = color;
				}
				else
				{
					vrrig.mainSkin.material.shader = Shader.Find("GorillaTag/UberShader");
					if (vrrig.mainSkin.sharedMaterial.name.Contains("gorilla_body"))
					{
						vrrig.mainSkin.material.color = vrrig.playerColor;
					}
				}
			}
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x0006AD30 File Offset: 0x00068F30
		public static void InfectionWireframeESP()
		{
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, Visuals.SkinnedWireframeRenderer> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, Visuals.SkinnedWireframeRenderer>>(Visuals.wireframes, (KeyValuePair<VRRig, Visuals.SkinnedWireframeRenderer> lines) => !VRRigExtensions.ActiveRigs.Contains(lines.Key)))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				Visuals.wireframes.Remove(key);
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			bool flag = VRRig.LocalRig.IsTagged();
			foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal))
			{
				Visuals.SkinnedWireframeRenderer skinnedWireframeRenderer;
				if (!Visuals.wireframes.TryGetValue(vrrig, out skinnedWireframeRenderer))
				{
					skinnedWireframeRenderer = vrrig.mainSkin.AddComponent<Visuals.SkinnedWireframeRenderer>();
					Visuals.wireframes.Add(vrrig, skinnedWireframeRenderer);
				}
				bool flag2 = vrrig.IsTagged();
				Color color = flag ? vrrig.playerColor : vrrig.GetColor();
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color.a = 0.5f;
				}
				if (enabled2)
				{
					skinnedWireframeRenderer.wireframeObj.layer = 19;
				}
				skinnedWireframeRenderer.meshRenderer.material.color = color;
				bool flag3 = (flag ? (!flag2) : flag2) || GameModeUtilities.InfectedList().Count <= 0;
				Vector3 to = vrrig.transform.position - GorillaTagger.Instance.headCollider.transform.position;
				float num = Vector3.Angle(GorillaTagger.Instance.headCollider.transform.forward, to);
				flag3 &= (num <= Camera.main.fieldOfView / 1.75f);
				flag3 &= (Vector3.Distance(vrrig.transform.position, GorillaTagger.Instance.headCollider.transform.position) < 35f && Vector3.Distance(vrrig.headMesh.transform.position, GorillaTagger.Instance.headCollider.transform.position) < 35f && Vector3.Distance(vrrig.leftHandTransform.position, GorillaTagger.Instance.headCollider.transform.position) < 35f && Vector3.Distance(vrrig.rightHandTransform.position, GorillaTagger.Instance.headCollider.transform.position) < 35f);
				skinnedWireframeRenderer.enabled = flag3;
				skinnedWireframeRenderer.meshRenderer.enabled = flag3;
				if (!flag3)
				{
					Visuals.FixRigMaterialESPColors(vrrig);
					vrrig.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
					vrrig.mainSkin.material.color = color;
				}
				else
				{
					vrrig.mainSkin.material.shader = Shader.Find("GorillaTag/UberShader");
					if (vrrig.mainSkin.sharedMaterial.name.Contains("gorilla_body"))
					{
						vrrig.mainSkin.material.color = vrrig.playerColor;
					}
				}
			}
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0006B140 File Offset: 0x00069340
		public static void HuntWireframeESP()
		{
			if (!NetworkSystem.Instance.InRoom || GorillaGameManager.instance.GameType() != GameModeType.HuntDown)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, Visuals.SkinnedWireframeRenderer> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, Visuals.SkinnedWireframeRenderer>>(Visuals.wireframes, (KeyValuePair<VRRig, Visuals.SkinnedWireframeRenderer> lines) => !VRRigExtensions.ActiveRigs.Contains(lines.Key)))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				Visuals.wireframes.Remove(key);
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			GorillaHuntManager gorillaHuntManager = (GorillaHuntManager)GorillaGameManager.instance;
			NetPlayer targetOf = gorillaHuntManager.GetTargetOf(NetworkSystem.Instance.LocalPlayer);
			foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal))
			{
				Visuals.SkinnedWireframeRenderer skinnedWireframeRenderer;
				if (!Visuals.wireframes.TryGetValue(vrrig, out skinnedWireframeRenderer))
				{
					skinnedWireframeRenderer = vrrig.mainSkin.AddComponent<Visuals.SkinnedWireframeRenderer>();
					Visuals.wireframes.Add(vrrig, skinnedWireframeRenderer);
				}
				NetPlayer player = vrrig.GetPlayer();
				NetPlayer targetOf2 = gorillaHuntManager.GetTargetOf(player);
				Color color = (player == targetOf) ? vrrig.GetColor() : ((targetOf2 == NetworkSystem.Instance.LocalPlayer) ? Color.red : Color.clear);
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color.a = 0.5f;
				}
				if (enabled2)
				{
					skinnedWireframeRenderer.wireframeObj.layer = 19;
				}
				skinnedWireframeRenderer.meshRenderer.material.color = color;
				bool flag = player == targetOf || targetOf2 == NetworkSystem.Instance.LocalPlayer;
				Vector3 to = vrrig.transform.position - GorillaTagger.Instance.headCollider.transform.position;
				float num = Vector3.Angle(GorillaTagger.Instance.headCollider.transform.forward, to);
				flag &= (num <= Camera.main.fieldOfView / 1.75f);
				flag &= (Vector3.Distance(vrrig.transform.position, GorillaTagger.Instance.headCollider.transform.position) < 35f && Vector3.Distance(vrrig.headMesh.transform.position, GorillaTagger.Instance.headCollider.transform.position) < 35f && Vector3.Distance(vrrig.leftHandTransform.position, GorillaTagger.Instance.headCollider.transform.position) < 35f && Vector3.Distance(vrrig.rightHandTransform.position, GorillaTagger.Instance.headCollider.transform.position) < 35f);
				skinnedWireframeRenderer.enabled = flag;
				skinnedWireframeRenderer.meshRenderer.enabled = flag;
				if (!flag)
				{
					Visuals.FixRigMaterialESPColors(vrrig);
					vrrig.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
					vrrig.mainSkin.material.color = color;
				}
				else
				{
					vrrig.mainSkin.material.shader = Shader.Find("GorillaTag/UberShader");
					if (vrrig.mainSkin.sharedMaterial.name.Contains("gorilla_body"))
					{
						vrrig.mainSkin.material.color = vrrig.playerColor;
					}
				}
			}
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0006B594 File Offset: 0x00069794
		public static void DisableWireframeESP()
		{
			foreach (KeyValuePair<VRRig, Visuals.SkinnedWireframeRenderer> keyValuePair in Visuals.wireframes)
			{
				keyValuePair.Key.mainSkin.sharedMaterial.shader = Shader.Find("GorillaTag/UberShader");
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.wireframes.Clear();
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x0006B618 File Offset: 0x00069818
		public static void FixRigMaterialESPColors(VRRig rig)
		{
			if (!Visuals.convertedRigs.Contains(rig))
			{
				Visuals.convertedRigs.Add(rig);
				rig.mainSkin.sharedMesh.colors32 = Enumerable.ToArray<Color32>(Enumerable.Repeat<Color32>(Color.white, rig.mainSkin.sharedMesh.colors32.Length));
				rig.mainSkin.sharedMesh.colors = Enumerable.ToArray<Color>(Enumerable.Repeat<Color>(Color.white, rig.mainSkin.sharedMesh.colors.Length));
			}
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x0006B6A4 File Offset: 0x000698A4
		public static void Chams()
		{
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal && vrrig.colorInitialized && vrrig.initializedCosmetics && vrrig.mainSkin.material.shader.name != "Custom/UberChams"))
			{
				if (!Visuals.uberChams)
				{
					Visuals.uberChams = AssetUtilities.LoadAsset<Shader>("UberChams");
				}
				SkinnedMeshRenderer mainSkin = vrrig2.mainSkin;
				if (!Visuals.originalMaterials.ContainsKey(mainSkin))
				{
					Material[] array = new Material[mainSkin.sharedMaterials.Length];
					for (int i = 0; i < mainSkin.sharedMaterials.Length; i++)
					{
						array[i] = new Material(mainSkin.materials[i]);
					}
					Visuals.originalMaterials[mainSkin] = array;
				}
				Material[] sharedMaterials = mainSkin.sharedMaterials;
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					Visuals.<Chams>g__updateShader|243_1(sharedMaterials[j], (j == 0) ? vrrig2.materialsToChangeTo[vrrig2.setMatIndex] : Visuals.originalMaterials[mainSkin][j], sharedMaterials[j].color, false);
				}
				Renderer targetFaceRenderer = vrrig2.myMouthFlap.targetFaceRenderer;
				if (!Visuals.originalMaterials.ContainsKey(targetFaceRenderer))
				{
					Visuals.originalMaterials[targetFaceRenderer] = new Material[]
					{
						new Material(targetFaceRenderer.material)
					};
				}
				Visuals.<Chams>g__updateShader|243_1(targetFaceRenderer.sharedMaterial, Visuals.originalMaterials[targetFaceRenderer][0], Color.white, true);
				if (Buttons.GetIndex("Show Cosmetics").enabled)
				{
					foreach (GameObject gameObject in vrrig2.cosmetics)
					{
						foreach (Renderer renderer in gameObject.GetComponentsInChildren<Renderer>())
						{
							if (!Visuals.originalMaterials.ContainsKey(renderer))
							{
								Material[] array2 = new Material[renderer.sharedMaterials.Length];
								for (int l = 0; l < renderer.sharedMaterials.Length; l++)
								{
									array2[l] = new Material(renderer.sharedMaterials[l]);
								}
								Visuals.originalMaterials[renderer] = array2;
							}
							Visuals.<Chams>g__updateShader|243_1(renderer.sharedMaterial, Visuals.originalMaterials[renderer][0], renderer.sharedMaterial.color, false);
						}
					}
				}
			}
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0006B944 File Offset: 0x00069B44
		public static void DisableShaderChams()
		{
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal)
				{
					SkinnedMeshRenderer mainSkin = vrrig.mainSkin;
					if (Visuals.originalMaterials.ContainsKey(mainSkin))
					{
						Material[] array = new Material[Visuals.originalMaterials[mainSkin].Length];
						for (int i = 0; i < array.Length; i++)
						{
							array[i] = new Material(Visuals.originalMaterials[mainSkin][i]);
						}
						mainSkin.materials = array;
						Visuals.originalMaterials.Remove(mainSkin);
					}
					Renderer targetFaceRenderer = vrrig.myMouthFlap.targetFaceRenderer;
					if (Visuals.originalMaterials.ContainsKey(targetFaceRenderer))
					{
						targetFaceRenderer.material = new Material(Visuals.originalMaterials[targetFaceRenderer][0]);
						Visuals.originalMaterials.Remove(targetFaceRenderer);
					}
					foreach (GameObject gameObject in vrrig.cosmetics)
					{
						foreach (Renderer renderer in gameObject.GetComponentsInChildren<Renderer>())
						{
							if (Visuals.originalMaterials.ContainsKey(renderer))
							{
								Material[] array2 = new Material[Visuals.originalMaterials[renderer].Length];
								for (int k = 0; k < array2.Length; k++)
								{
									array2[k] = new Material(Visuals.originalMaterials[renderer][k]);
								}
								renderer.materials = array2;
								Visuals.originalMaterials.Remove(renderer);
							}
						}
					}
				}
			}
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x0006BB24 File Offset: 0x00069D24
		public static void CasualChams()
		{
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				Visuals.FixRigMaterialESPColors(vrrig2);
				vrrig2.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
				vrrig2.mainSkin.material.color = vrrig2.playerColor;
				if (Buttons.GetIndex("Follow Menu Theme").enabled)
				{
					vrrig2.mainSkin.material.color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (Buttons.GetIndex("Transparent Theme").enabled)
				{
					vrrig2.mainSkin.material.color = new Color(vrrig2.mainSkin.material.color.r, vrrig2.mainSkin.material.color.g, vrrig2.mainSkin.material.color.b, 0.5f);
				}
			}
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x0006BC64 File Offset: 0x00069E64
		public static void InfectionChams()
		{
			bool flag = false;
			using (List<VRRig>.Enumerator enumerator = VRRigExtensions.ActiveRigs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsTagged())
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				if (!VRRig.LocalRig.IsTagged())
				{
					using (List<VRRig>.Enumerator enumerator = VRRigExtensions.ActiveRigs.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							VRRig vrrig4 = enumerator.Current;
							if (vrrig4.IsTagged() && !vrrig4.isLocal)
							{
								Visuals.FixRigMaterialESPColors(vrrig4);
								vrrig4.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
								vrrig4.mainSkin.material.color = vrrig4.GetColor();
								if (Buttons.GetIndex("Follow Menu Theme").enabled)
								{
									vrrig4.mainSkin.material.color = Main.backgroundColor.GetCurrentColor(0f);
								}
								if (Buttons.GetIndex("Transparent Theme").enabled)
								{
									vrrig4.mainSkin.material.color = new Color(vrrig4.mainSkin.material.color.r, vrrig4.mainSkin.material.color.g, vrrig4.mainSkin.material.color.b, 0.5f);
								}
							}
							else
							{
								vrrig4.mainSkin.material.shader = Shader.Find("GorillaTag/UberShader");
								if (vrrig4.mainSkin.sharedMaterial.name.Contains("gorilla_body"))
								{
									vrrig4.mainSkin.material.color = vrrig4.playerColor;
								}
							}
						}
						return;
					}
				}
				using (IEnumerator<VRRig> enumerator2 = Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.IsTagged() && !vrrig.isLocal).GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						VRRig vrrig2 = enumerator2.Current;
						Visuals.FixRigMaterialESPColors(vrrig2);
						vrrig2.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
						vrrig2.mainSkin.material.color = vrrig2.playerColor;
						if (Buttons.GetIndex("Follow Menu Theme").enabled)
						{
							vrrig2.mainSkin.material.color = Main.backgroundColor.GetCurrentColor(0f);
						}
						if (Buttons.GetIndex("Transparent Theme").enabled)
						{
							vrrig2.mainSkin.material.color = new Color(vrrig2.mainSkin.material.color.r, vrrig2.mainSkin.material.color.g, vrrig2.mainSkin.material.color.b, 0.5f);
						}
					}
					return;
				}
			}
			foreach (VRRig vrrig3 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				Visuals.FixRigMaterialESPColors(vrrig3);
				vrrig3.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
				if (vrrig3.mainSkin.sharedMaterial.name.Contains("gorilla_body"))
				{
					vrrig3.mainSkin.material.color = vrrig3.playerColor;
				}
			}
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x0006C068 File Offset: 0x0006A268
		public static void HuntChams()
		{
			if (!NetworkSystem.Instance.InRoom || GorillaGameManager.instance.GameType() != GameModeType.HuntDown)
			{
				return;
			}
			GorillaHuntManager gorillaHuntManager = (GorillaHuntManager)GorillaGameManager.instance;
			NetPlayer targetOf = gorillaHuntManager.GetTargetOf(PhotonNetwork.LocalPlayer);
			Player[] playerList = PhotonNetwork.PlayerList;
			for (int i = 0; i < playerList.Length; i++)
			{
				NetPlayer netPlayer = playerList[i];
				VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(netPlayer);
				if (netPlayer == targetOf)
				{
					Visuals.FixRigMaterialESPColors(vrrigFromPlayer);
					vrrigFromPlayer.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
					vrrigFromPlayer.mainSkin.material.color = vrrigFromPlayer.playerColor;
					if (Buttons.GetIndex("Follow Menu Theme").enabled)
					{
						vrrigFromPlayer.mainSkin.material.color = Main.backgroundColor.GetCurrentColor(0f);
					}
					if (Buttons.GetIndex("Transparent Theme").enabled)
					{
						vrrigFromPlayer.mainSkin.material.color = new Color(vrrigFromPlayer.mainSkin.material.color.r, vrrigFromPlayer.mainSkin.material.color.g, vrrigFromPlayer.mainSkin.material.color.b, 0.5f);
					}
				}
				else if (gorillaHuntManager.GetTargetOf(netPlayer) == PhotonNetwork.LocalPlayer)
				{
					vrrigFromPlayer.mainSkin.material.shader = Shader.Find("GUI/Text Shader");
					vrrigFromPlayer.mainSkin.material.color = Color.red;
					if (Buttons.GetIndex("Transparent Theme").enabled)
					{
						vrrigFromPlayer.mainSkin.material.color = new Color(vrrigFromPlayer.mainSkin.material.color.r, vrrigFromPlayer.mainSkin.material.color.g, vrrigFromPlayer.mainSkin.material.color.b, 0.5f);
					}
				}
				else
				{
					vrrigFromPlayer.mainSkin.material.shader = Shader.Find("GorillaTag/UberShader");
					if (vrrigFromPlayer.mainSkin.sharedMaterial.name.Contains("gorilla_body"))
					{
						vrrigFromPlayer.mainSkin.material.color = vrrigFromPlayer.playerColor;
					}
				}
			}
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0006C2CC File Offset: 0x0006A4CC
		public static void DisableChams()
		{
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				Material[] sharedMaterials = vrrig2.mainSkin.sharedMaterials;
				for (int i = 0; i < sharedMaterials.Length; i++)
				{
					sharedMaterials[i].shader = Shader.Find("GorillaTag/UberShader");
				}
				if (vrrig2.mainSkin.sharedMaterial.name.Contains("gorilla_body"))
				{
					vrrig2.mainSkin.material.color = vrrig2.playerColor;
				}
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x0006C394 File Offset: 0x0006A594
		public static void CasualBoxESP()
		{
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Visuals.boxESP, (KeyValuePair<VRRig, GameObject> box) => !VRRigExtensions.ActiveRigs.Contains(box.Key)))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				Visuals.boxESP.Remove(key);
			}
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				GameObject gameObject;
				if (!Visuals.boxESP.TryGetValue(vrrig2, out gameObject))
				{
					gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
					Object.Destroy(gameObject.GetComponent<BoxCollider>());
					gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0f);
					gameObject.GetComponent<Renderer>().material.shader = Shader.Find("GUI/Text Shader");
					Visuals.boxESP.Add(vrrig2, gameObject);
				}
				Color color = vrrig2.playerColor;
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color.a = 0.5f;
				}
				if (enabled2)
				{
					gameObject.layer = 19;
				}
				gameObject.GetComponent<Renderer>().material.color = color;
				gameObject.transform.position = vrrig2.transform.position;
				gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
			}
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x0006C610 File Offset: 0x0006A810
		public static void InfectionBoxESP()
		{
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			bool flag = VRRig.LocalRig.IsTagged();
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Visuals.boxESP, (KeyValuePair<VRRig, GameObject> box) => !VRRigExtensions.ActiveRigs.Contains(box.Key)))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				Visuals.boxESP.Remove(key);
			}
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				GameObject gameObject;
				if (!Visuals.boxESP.TryGetValue(vrrig2, out gameObject))
				{
					gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
					Object.Destroy(gameObject.GetComponent<BoxCollider>());
					gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0f);
					gameObject.GetComponent<Renderer>().material.shader = Shader.Find("GUI/Text Shader");
					Visuals.boxESP.Add(vrrig2, gameObject);
				}
				Color color = flag ? vrrig2.playerColor : vrrig2.GetColor();
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color.a = 0.5f;
				}
				if (enabled2)
				{
					gameObject.layer = 19;
				}
				gameObject.GetComponent<Renderer>().material.color = color;
				bool flag2 = vrrig2.IsTagged();
				gameObject.SetActive((flag ? (!flag2) : flag2) || GameModeUtilities.InfectedList().Count <= 0);
				gameObject.transform.position = vrrig2.transform.position;
				gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
			}
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x0006C8D8 File Offset: 0x0006AAD8
		public static void HuntBoxESP()
		{
			if (!NetworkSystem.Instance.InRoom || GorillaGameManager.instance.GameType() != GameModeType.HuntDown)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			List<VRRig> list = new List<VRRig>();
			GorillaHuntManager gorillaHuntManager = (GorillaHuntManager)GorillaGameManager.instance;
			NetPlayer targetOf = gorillaHuntManager.GetTargetOf(NetworkSystem.Instance.LocalPlayer);
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Visuals.boxESP, (KeyValuePair<VRRig, GameObject> box) => !VRRigExtensions.ActiveRigs.Contains(box.Key)))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				Visuals.boxESP.Remove(key);
			}
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				GameObject gameObject;
				if (!Visuals.boxESP.TryGetValue(vrrig2, out gameObject))
				{
					gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
					Object.Destroy(gameObject.GetComponent<BoxCollider>());
					gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0f);
					gameObject.GetComponent<Renderer>().material.shader = Shader.Find("GUI/Text Shader");
					Visuals.boxESP.Add(vrrig2, gameObject);
				}
				NetPlayer playerFromVRRig = RigUtilities.GetPlayerFromVRRig(vrrig2);
				NetPlayer targetOf2 = gorillaHuntManager.GetTargetOf(playerFromVRRig);
				Color color = (playerFromVRRig == targetOf) ? vrrig2.GetColor() : ((targetOf2 == NetworkSystem.Instance.LocalPlayer) ? Color.red : Color.clear);
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color.a = 0.5f;
				}
				if (enabled2)
				{
					gameObject.layer = 19;
				}
				gameObject.GetComponent<Renderer>().material.color = color;
				gameObject.SetActive(playerFromVRRig == targetOf || targetOf2 == NetworkSystem.Instance.LocalPlayer);
				gameObject.transform.position = vrrig2.transform.position;
				gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
			}
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x0006CBE0 File Offset: 0x0006ADE0
		public static void DisableBoxESP()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.boxESP)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.boxESP.Clear();
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x0006CC44 File Offset: 0x0006AE44
		public static void CasualHollowBoxESP()
		{
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled4 = Buttons.GetIndex("Thin Tracers").enabled;
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Visuals.hollowBoxESP, (KeyValuePair<VRRig, GameObject> box) => !VRRigExtensions.ActiveRigs.Contains(box.Key)))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				Visuals.hollowBoxESP.Remove(key);
			}
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				GameObject gameObject;
				if (!Visuals.hollowBoxESP.TryGetValue(vrrig2, out gameObject))
				{
					gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject.transform.position = vrrig2.transform.position;
					Object.Destroy(gameObject.GetComponent<BoxCollider>());
					gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0f);
					gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
					Renderer component = gameObject.GetComponent<Renderer>();
					component.enabled = false;
					component.material.shader = Shader.Find("GUI/Text Shader");
					GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject2.transform.SetParent(gameObject.transform);
					gameObject2.transform.localPosition = new Vector3(0f, 0.5f, 0f);
					Object.Destroy(gameObject2.GetComponent<BoxCollider>());
					gameObject2.transform.localScale = new Vector3(1f, enabled4 ? 0.025f : 0.1f, 1f);
					gameObject2.transform.localRotation = Quaternion.identity;
					gameObject2.AddComponent<ClampColor>().targetRenderer = component;
					GameObject gameObject3 = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject3.transform.SetParent(gameObject.transform);
					gameObject3.transform.localPosition = new Vector3(0f, -0.5f, 0f);
					Object.Destroy(gameObject3.GetComponent<BoxCollider>());
					gameObject3.transform.localScale = new Vector3(enabled4 ? 1.025f : 1.1f, enabled4 ? 0.025f : 0.1f, 1f);
					gameObject3.transform.localRotation = Quaternion.identity;
					gameObject3.AddComponent<ClampColor>().targetRenderer = component;
					GameObject gameObject4 = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject4.transform.SetParent(gameObject.transform);
					gameObject4.transform.localPosition = new Vector3(0.5f, 0f, 0f);
					Object.Destroy(gameObject4.GetComponent<BoxCollider>());
					gameObject4.transform.localScale = new Vector3(enabled4 ? 0.025f : 0.1f, enabled4 ? 1.025f : 1.1f, 1f);
					gameObject4.transform.localRotation = Quaternion.identity;
					gameObject4.AddComponent<ClampColor>().targetRenderer = component;
					GameObject gameObject5 = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject5.transform.SetParent(gameObject.transform);
					gameObject5.transform.localPosition = new Vector3(-0.5f, 0f, 0f);
					Object.Destroy(gameObject5.GetComponent<BoxCollider>());
					gameObject5.transform.localScale = new Vector3(enabled4 ? 0.025f : 0.1f, enabled4 ? 1.025f : 1.1f, 1f);
					gameObject5.transform.localRotation = Quaternion.identity;
					gameObject5.AddComponent<ClampColor>().targetRenderer = component;
					Visuals.hollowBoxESP.Add(vrrig2, gameObject);
				}
				Color color = vrrig2.playerColor;
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color.a = 0.5f;
				}
				if (enabled2)
				{
					gameObject.layer = 19;
				}
				gameObject.GetComponent<Renderer>().material.color = color;
				gameObject.transform.position = vrrig2.transform.position;
				gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
			}
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x0006D154 File Offset: 0x0006B354
		public static void HollowInfectionBoxESP()
		{
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled4 = Buttons.GetIndex("Thin Tracers").enabled;
			bool flag = VRRig.LocalRig.IsTagged();
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Visuals.hollowBoxESP, (KeyValuePair<VRRig, GameObject> box) => !VRRigExtensions.ActiveRigs.Contains(box.Key)))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				Visuals.hollowBoxESP.Remove(key);
			}
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				GameObject gameObject;
				if (!Visuals.hollowBoxESP.TryGetValue(vrrig2, out gameObject))
				{
					gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject.transform.position = vrrig2.transform.position;
					Object.Destroy(gameObject.GetComponent<BoxCollider>());
					gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0f);
					gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
					Renderer component = gameObject.GetComponent<Renderer>();
					component.enabled = false;
					component.material.shader = Shader.Find("GUI/Text Shader");
					GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject2.transform.SetParent(gameObject.transform);
					gameObject2.transform.localPosition = new Vector3(0f, 0.5f, 0f);
					Object.Destroy(gameObject2.GetComponent<BoxCollider>());
					gameObject2.transform.localScale = new Vector3(1f, enabled4 ? 0.025f : 0.1f, 1f);
					gameObject2.transform.localRotation = Quaternion.identity;
					gameObject2.AddComponent<ClampColor>().targetRenderer = component;
					GameObject gameObject3 = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject3.transform.SetParent(gameObject.transform);
					gameObject3.transform.localPosition = new Vector3(0f, -0.5f, 0f);
					Object.Destroy(gameObject3.GetComponent<BoxCollider>());
					gameObject3.transform.localScale = new Vector3(enabled4 ? 1.025f : 1.1f, enabled4 ? 0.025f : 0.1f, 1f);
					gameObject3.transform.localRotation = Quaternion.identity;
					gameObject3.AddComponent<ClampColor>().targetRenderer = component;
					GameObject gameObject4 = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject4.transform.SetParent(gameObject.transform);
					gameObject4.transform.localPosition = new Vector3(0.5f, 0f, 0f);
					Object.Destroy(gameObject4.GetComponent<BoxCollider>());
					gameObject4.transform.localScale = new Vector3(enabled4 ? 0.025f : 0.1f, enabled4 ? 1.025f : 1.1f, 1f);
					gameObject4.transform.localRotation = Quaternion.identity;
					gameObject4.AddComponent<ClampColor>().targetRenderer = component;
					GameObject gameObject5 = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject5.transform.SetParent(gameObject.transform);
					gameObject5.transform.localPosition = new Vector3(-0.5f, 0f, 0f);
					Object.Destroy(gameObject5.GetComponent<BoxCollider>());
					gameObject5.transform.localScale = new Vector3(enabled4 ? 0.025f : 0.1f, enabled4 ? 1.025f : 1.1f, 1f);
					gameObject5.transform.localRotation = Quaternion.identity;
					gameObject5.AddComponent<ClampColor>().targetRenderer = component;
					Visuals.hollowBoxESP.Add(vrrig2, gameObject);
				}
				Color color = flag ? vrrig2.playerColor : vrrig2.GetColor();
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color.a = 0.5f;
				}
				if (enabled2)
				{
					gameObject.layer = 19;
				}
				gameObject.GetComponent<Renderer>().material.color = color;
				bool flag2 = vrrig2.IsTagged();
				gameObject.SetActive((flag ? (!flag2) : flag2) || GameModeUtilities.InfectedList().Count <= 0);
				gameObject.transform.position = vrrig2.transform.position;
				gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
			}
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0006D6B0 File Offset: 0x0006B8B0
		public static void HollowHuntBoxESP()
		{
			if (!NetworkSystem.Instance.InRoom || GorillaGameManager.instance.GameType() != GameModeType.HuntDown)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled4 = Buttons.GetIndex("Thin Tracers").enabled;
			List<VRRig> list = new List<VRRig>();
			GorillaHuntManager gorillaHuntManager = (GorillaHuntManager)GorillaGameManager.instance;
			NetPlayer targetOf = gorillaHuntManager.GetTargetOf(NetworkSystem.Instance.LocalPlayer);
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, GameObject>>(Visuals.hollowBoxESP, (KeyValuePair<VRRig, GameObject> box) => !VRRigExtensions.ActiveRigs.Contains(box.Key)))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				Visuals.hollowBoxESP.Remove(key);
			}
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig vrrig) => !vrrig.isLocal))
			{
				GameObject gameObject;
				if (!Visuals.hollowBoxESP.TryGetValue(vrrig2, out gameObject))
				{
					gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject.transform.position = vrrig2.transform.position;
					Object.Destroy(gameObject.GetComponent<BoxCollider>());
					gameObject.transform.localScale = new Vector3(0.5f, 0.5f, 0f);
					gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
					Renderer component = gameObject.GetComponent<Renderer>();
					component.enabled = false;
					component.material.shader = Shader.Find("GUI/Text Shader");
					GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject2.transform.SetParent(gameObject.transform);
					gameObject2.transform.localPosition = new Vector3(0f, 0.5f, 0f);
					Object.Destroy(gameObject2.GetComponent<BoxCollider>());
					gameObject2.transform.localScale = new Vector3(1f, enabled4 ? 0.025f : 0.1f, 1f);
					gameObject2.transform.localRotation = Quaternion.identity;
					gameObject2.AddComponent<ClampColor>().targetRenderer = component;
					GameObject gameObject3 = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject3.transform.SetParent(gameObject.transform);
					gameObject3.transform.localPosition = new Vector3(0f, -0.5f, 0f);
					Object.Destroy(gameObject3.GetComponent<BoxCollider>());
					gameObject3.transform.localScale = new Vector3(enabled4 ? 1.025f : 1.1f, enabled4 ? 0.025f : 0.1f, 1f);
					gameObject3.transform.localRotation = Quaternion.identity;
					gameObject3.AddComponent<ClampColor>().targetRenderer = component;
					GameObject gameObject4 = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject4.transform.SetParent(gameObject.transform);
					gameObject4.transform.localPosition = new Vector3(0.5f, 0f, 0f);
					Object.Destroy(gameObject4.GetComponent<BoxCollider>());
					gameObject4.transform.localScale = new Vector3(enabled4 ? 0.025f : 0.1f, enabled4 ? 1.025f : 1.1f, 1f);
					gameObject4.transform.localRotation = Quaternion.identity;
					gameObject4.AddComponent<ClampColor>().targetRenderer = component;
					GameObject gameObject5 = GameObject.CreatePrimitive(PrimitiveType.Cube);
					gameObject5.transform.SetParent(gameObject.transform);
					gameObject5.transform.localPosition = new Vector3(-0.5f, 0f, 0f);
					Object.Destroy(gameObject5.GetComponent<BoxCollider>());
					gameObject5.transform.localScale = new Vector3(enabled4 ? 0.025f : 0.1f, enabled4 ? 1.025f : 1.1f, 1f);
					gameObject5.transform.localRotation = Quaternion.identity;
					gameObject5.AddComponent<ClampColor>().targetRenderer = component;
					Visuals.hollowBoxESP.Add(vrrig2, gameObject);
				}
				NetPlayer playerFromVRRig = RigUtilities.GetPlayerFromVRRig(vrrig2);
				NetPlayer targetOf2 = gorillaHuntManager.GetTargetOf(playerFromVRRig);
				Color color = (playerFromVRRig == targetOf) ? vrrig2.GetColor() : ((targetOf2 == NetworkSystem.Instance.LocalPlayer) ? Color.red : Color.clear);
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color.a = 0.5f;
				}
				if (enabled2)
				{
					gameObject.layer = 19;
				}
				gameObject.GetComponent<Renderer>().material.color = color;
				gameObject.SetActive(playerFromVRRig == targetOf || targetOf2 == NetworkSystem.Instance.LocalPlayer);
				gameObject.transform.position = vrrig2.transform.position;
				gameObject.transform.LookAt(GorillaTagger.Instance.headCollider.transform.position);
			}
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x0006DC4C File Offset: 0x0006BE4C
		public static void DisableHollowBoxESP()
		{
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in Visuals.hollowBoxESP)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.hollowBoxESP.Clear();
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x0006DCB0 File Offset: 0x0006BEB0
		public static void CasualBreadcrumbs()
		{
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, TrailRenderer> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, TrailRenderer>>(Visuals.breadcrumbs, (KeyValuePair<VRRig, TrailRenderer> lines) => !VRRigExtensions.ActiveRigs.Contains(lines.Key)))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				Visuals.breadcrumbs.Remove(key);
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled4 = Buttons.GetIndex("Thin Tracers").enabled;
			bool enabled5 = Buttons.GetIndex("Short Breadcrumbs").enabled;
			foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal))
			{
				TrailRenderer orAddComponent;
				if (!Visuals.breadcrumbs.TryGetValue(vrrig, out orAddComponent))
				{
					orAddComponent = vrrig.head.rigTarget.gameObject.GetOrAddComponent<TrailRenderer>();
					orAddComponent.minVertexDistance = 0.05f;
					if (Main.smoothLines)
					{
						orAddComponent.numCapVertices = 10;
						orAddComponent.numCornerVertices = 5;
					}
					orAddComponent.material.shader = Shader.Find("GUI/Text Shader");
					orAddComponent.time = (enabled5 ? 1f : 10f);
					Visuals.breadcrumbs.Add(vrrig, orAddComponent);
				}
				orAddComponent.startWidth = (enabled4 ? 0.0075f : 0.025f);
				orAddComponent.endWidth = (enabled4 ? 0.0075f : 0.025f);
				if (enabled2)
				{
					orAddComponent.gameObject.layer = 19;
				}
				Color color = vrrig.GetColor();
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color = new Color(color.r, color.g, color.b, 0.5f);
				}
				orAddComponent.startColor = color;
				orAddComponent.endColor = color;
			}
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x0006DF78 File Offset: 0x0006C178
		public static void InfectionBreadcrumbs()
		{
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, TrailRenderer> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, TrailRenderer>>(Visuals.breadcrumbs, (KeyValuePair<VRRig, TrailRenderer> lines) => !VRRigExtensions.ActiveRigs.Contains(lines.Key)))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				Visuals.breadcrumbs.Remove(key);
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled4 = Buttons.GetIndex("Thin Tracers").enabled;
			bool enabled5 = Buttons.GetIndex("Short Breadcrumbs").enabled;
			bool flag = VRRig.LocalRig.IsTagged();
			foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal))
			{
				TrailRenderer orAddComponent;
				if (!Visuals.breadcrumbs.TryGetValue(vrrig, out orAddComponent))
				{
					orAddComponent = vrrig.head.rigTarget.gameObject.GetOrAddComponent<TrailRenderer>();
					orAddComponent.minVertexDistance = 0.05f;
					if (Main.smoothLines)
					{
						orAddComponent.numCapVertices = 10;
						orAddComponent.numCornerVertices = 5;
					}
					orAddComponent.material.shader = Shader.Find("GUI/Text Shader");
					orAddComponent.time = (enabled5 ? 1f : 10f);
					Visuals.breadcrumbs.Add(vrrig, orAddComponent);
				}
				orAddComponent.startWidth = (enabled4 ? 0.0075f : 0.025f);
				orAddComponent.endWidth = (enabled4 ? 0.0075f : 0.025f);
				bool flag2 = vrrig.IsTagged();
				Color color = flag ? vrrig.playerColor : vrrig.GetColor();
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color.a = 0.5f;
				}
				if (enabled2)
				{
					orAddComponent.gameObject.layer = 19;
				}
				orAddComponent.startColor = color;
				orAddComponent.endColor = color;
				orAddComponent.enabled = ((flag ? (!flag2) : flag2) || GameModeUtilities.InfectedList().Count <= 0);
			}
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x0006E274 File Offset: 0x0006C474
		public static void HuntBreadcrumbs()
		{
			if (!NetworkSystem.Instance.InRoom || GorillaGameManager.instance.GameType() != GameModeType.HuntDown)
			{
				return;
			}
			List<VRRig> list = new List<VRRig>();
			foreach (KeyValuePair<VRRig, TrailRenderer> keyValuePair in Enumerable.Where<KeyValuePair<VRRig, TrailRenderer>>(Visuals.breadcrumbs, (KeyValuePair<VRRig, TrailRenderer> lines) => !VRRigExtensions.ActiveRigs.Contains(lines.Key)))
			{
				list.Add(keyValuePair.Key);
				Object.Destroy(keyValuePair.Value);
			}
			foreach (VRRig key in list)
			{
				Visuals.breadcrumbs.Remove(key);
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled3 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled4 = Buttons.GetIndex("Thin Tracers").enabled;
			bool enabled5 = Buttons.GetIndex("Short Breadcrumbs").enabled;
			GorillaHuntManager gorillaHuntManager = (GorillaHuntManager)GorillaGameManager.instance;
			NetPlayer targetOf = gorillaHuntManager.GetTargetOf(NetworkSystem.Instance.LocalPlayer);
			foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig rig) => !rig.isLocal))
			{
				TrailRenderer orAddComponent;
				if (!Visuals.breadcrumbs.TryGetValue(vrrig, out orAddComponent))
				{
					orAddComponent = vrrig.head.rigTarget.gameObject.GetOrAddComponent<TrailRenderer>();
					orAddComponent.minVertexDistance = 0.05f;
					if (Main.smoothLines)
					{
						orAddComponent.numCapVertices = 10;
						orAddComponent.numCornerVertices = 5;
					}
					orAddComponent.material.shader = Shader.Find("GUI/Text Shader");
					orAddComponent.time = (enabled5 ? 1f : 10f);
					Visuals.breadcrumbs.Add(vrrig, orAddComponent);
				}
				orAddComponent.startWidth = (enabled4 ? 0.0075f : 0.025f);
				orAddComponent.endWidth = (enabled4 ? 0.0075f : 0.025f);
				NetPlayer player = vrrig.GetPlayer();
				NetPlayer targetOf2 = gorillaHuntManager.GetTargetOf(player);
				Color color = (player == targetOf) ? vrrig.GetColor() : ((targetOf2 == NetworkSystem.Instance.LocalPlayer) ? Color.red : Color.clear);
				if (enabled)
				{
					color = Main.backgroundColor.GetCurrentColor(0f);
				}
				if (enabled3)
				{
					color.a = 0.5f;
				}
				if (enabled2)
				{
					orAddComponent.gameObject.layer = 19;
				}
				orAddComponent.startColor = color;
				orAddComponent.endColor = color;
				orAddComponent.enabled = (player == targetOf || targetOf2 == NetworkSystem.Instance.LocalPlayer);
			}
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x0006E5B4 File Offset: 0x0006C7B4
		public static void DisableBreadcrumbs()
		{
			foreach (KeyValuePair<VRRig, TrailRenderer> keyValuePair in Visuals.breadcrumbs)
			{
				Object.Destroy(keyValuePair.Value);
			}
			Visuals.breadcrumbs.Clear();
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x0006E618 File Offset: 0x0006C818
		public static bool DoPerformanceCheck()
		{
			if (Visuals.PerformanceVisuals)
			{
				if (Time.time < Visuals.PerformanceVisualDelay)
				{
					if (Time.frameCount != Visuals.DelayChangeStep)
					{
						return true;
					}
				}
				else
				{
					Visuals.PerformanceVisualDelay = Time.time + Visuals.PerformanceModeStep;
					Visuals.DelayChangeStep = Time.frameCount;
				}
			}
			return false;
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x0006E658 File Offset: 0x0006C858
		public static void ShowButtonColliders()
		{
			if (Visuals.LeftSphere == null || Visuals.RightSphere == null)
			{
				if (Visuals.LeftSphere == null)
				{
					Visuals.LeftSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
					Object.Destroy(Visuals.LeftSphere.GetComponent<SphereCollider>());
					Visuals.LeftSphere.transform.parent = GorillaTagger.Instance.leftHandTransform;
					Visuals.LeftSphere.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
				}
				if (Visuals.RightSphere == null)
				{
					Visuals.RightSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
					Object.Destroy(Visuals.RightSphere.GetComponent<SphereCollider>());
					Visuals.RightSphere.transform.parent = GorillaTagger.Instance.leftHandTransform;
					Visuals.RightSphere.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
				}
			}
			Visuals.LeftSphere.GetComponent<Renderer>().material.color = Main.backgroundColor.GetCurrentColor(0f);
			Visuals.LeftSphere.transform.localPosition = Main.pointerOffset;
			Visuals.RightSphere.GetComponent<Renderer>().material.color = Main.backgroundColor.GetCurrentColor(0f);
			Visuals.RightSphere.transform.localPosition = Main.pointerOffset;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x0006E7B6 File Offset: 0x0006C9B6
		public static void HideButtonColliders()
		{
			Object.Destroy(Visuals.LeftSphere);
			Object.Destroy(Visuals.RightSphere);
			Visuals.LeftSphere = null;
			Visuals.RightSphere = null;
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x0006E7D8 File Offset: 0x0006C9D8
		public static void AutomaticESP(Action infection, Action hunt, Action other)
		{
			if (!NetworkSystem.Instance.InRoom)
			{
				return;
			}
			try
			{
				switch (GorillaGameManager.instance.GameType())
				{
				case GameModeType.Infection:
				case GameModeType.Ambush:
				case GameModeType.FreezeTag:
				case GameModeType.Ghost:
				case GameModeType.PropHunt:
				case GameModeType.InfectionCompetitive:
					infection();
					goto IL_61;
				case GameModeType.HuntDown:
					hunt();
					goto IL_61;
				}
				other();
				IL_61:;
			}
			catch
			{
			}
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x0006E85C File Offset: 0x0006CA5C
		public static void CasualTracers()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			if (GorillaGameManager.instance == null)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Transparent Theme").enabled;
			float num = (Buttons.GetIndex("Thin Tracers").enabled ? 0.0075f : 0.025f) * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
			Color currentColor = Main.backgroundColor.GetCurrentColor(0f);
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal)
				{
					Color color = vrrig.playerColor;
					LineRenderer lineRender = Visuals.GetLineRender();
					if (enabled)
					{
						color = currentColor;
					}
					if (enabled2)
					{
						color.a = 0.5f;
					}
					lineRender.startColor = color;
					lineRender.endColor = color;
					lineRender.startWidth = num;
					lineRender.endWidth = num;
					lineRender.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
					lineRender.SetPosition(1, vrrig.transform.position);
				}
			}
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x0006E99C File Offset: 0x0006CB9C
		public static void NearestTracer()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			if (GorillaGameManager.instance == null)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Transparent Theme").enabled;
			float num = (Buttons.GetIndex("Thin Tracers").enabled ? 0.0075f : 0.025f) * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
			Color currentColor = Main.backgroundColor.GetCurrentColor(0f);
			float distance = float.MaxValue;
			VRRig vrrig = VRRig.LocalRig;
			IEnumerable<VRRig> activeRigs = VRRigExtensions.ActiveRigs;
			Func<VRRig, bool> <>9__0;
			Func<VRRig, bool> func;
			if ((func = <>9__0) == null)
			{
				func = (<>9__0 = ((VRRig rig) => distance > Vector3.Distance(rig.transform.position, VRRig.LocalRig.transform.position) && !rig.isLocal));
			}
			foreach (VRRig vrrig2 in Enumerable.Where<VRRig>(activeRigs, func))
			{
				distance = Vector3.Distance(vrrig2.transform.position, VRRig.LocalRig.transform.position);
				vrrig = vrrig2;
			}
			if (!vrrig.isLocal)
			{
				Color color = vrrig.playerColor;
				LineRenderer lineRender = Visuals.GetLineRender();
				if (enabled)
				{
					color = currentColor;
				}
				if (enabled2)
				{
					color.a = 0.5f;
				}
				lineRender.startColor = color;
				lineRender.endColor = color;
				lineRender.startWidth = num;
				lineRender.endWidth = num;
				lineRender.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
				lineRender.SetPosition(1, vrrig.transform.position);
			}
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x0006EB40 File Offset: 0x0006CD40
		public static void InfectionTracers()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			if (GorillaGameManager.instance == null)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Transparent Theme").enabled;
			float num = (Buttons.GetIndex("Thin Tracers").enabled ? 0.0075f : 0.025f) * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
			bool flag = VRRig.LocalRig.IsTagged();
			bool flag2 = GameModeUtilities.InfectedList().Count == 0;
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal)
				{
					Color color = vrrig.playerColor;
					if (!flag2)
					{
						if (flag)
						{
							if (vrrig.IsTagged())
							{
								continue;
							}
						}
						else
						{
							if (!vrrig.IsTagged())
							{
								continue;
							}
							color = vrrig.GetColor();
						}
					}
					LineRenderer lineRender = Visuals.GetLineRender();
					if (enabled)
					{
						color.a = 0.5f;
					}
					lineRender.startColor = color;
					lineRender.endColor = color;
					lineRender.startWidth = num;
					lineRender.endWidth = num;
					lineRender.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
					lineRender.SetPosition(1, vrrig.transform.position);
				}
			}
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x0006EC9C File Offset: 0x0006CE9C
		public static void HuntTracers()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			if (GorillaGameManager.instance == null)
			{
				return;
			}
			if (GorillaGameManager.instance.GameType() != GameModeType.HuntDown)
			{
				return;
			}
			GorillaHuntManager gorillaHuntManager = (GorillaHuntManager)GorillaGameManager.instance;
			if (gorillaHuntManager == null)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Transparent Theme").enabled;
			float num = (Buttons.GetIndex("Thin Tracers").enabled ? 0.0075f : 0.025f) * (Main.scaleWithPlayer ? GTPlayer.Instance.scale : 1f);
			NetPlayer targetOf = gorillaHuntManager.GetTargetOf(PhotonNetwork.LocalPlayer);
			foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig playerRig) => !playerRig.isLocal))
			{
				if (RigUtilities.GetPlayerFromVRRig(vrrig) == targetOf)
				{
					Color playerColor = vrrig.playerColor;
					LineRenderer lineRender = Visuals.GetLineRender();
					if (enabled)
					{
						playerColor.a = 0.5f;
					}
					lineRender.startColor = playerColor;
					lineRender.endColor = playerColor;
					lineRender.startWidth = num;
					lineRender.endWidth = num;
					lineRender.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
					lineRender.SetPosition(1, vrrig.transform.position);
				}
				else if (gorillaHuntManager.IsTargetOf(RigUtilities.GetPlayerFromVRRig(vrrig), PhotonNetwork.LocalPlayer))
				{
					Color red = Color.red;
					LineRenderer lineRender2 = Visuals.GetLineRender();
					if (enabled)
					{
						red.a = 0.5f;
					}
					lineRender2.startColor = red;
					lineRender2.endColor = red;
					lineRender2.startWidth = num;
					lineRender2.endWidth = num;
					lineRender2.SetPosition(0, GorillaTagger.Instance.rightHandTransform.position);
					lineRender2.SetPosition(1, vrrig.transform.position);
				}
			}
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x0006EE98 File Offset: 0x0006D098
		public static void CasualBeacons()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			if (GorillaGameManager.instance == null)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled3 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled4 = Buttons.GetIndex("Thin Tracers").enabled;
			Color currentColor = Main.backgroundColor.GetCurrentColor(0f);
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal)
				{
					Color color = vrrig.playerColor;
					LineRenderer lineRender = Visuals.GetLineRender();
					if (enabled)
					{
						color = currentColor;
					}
					if (enabled2)
					{
						color.a = 0.5f;
					}
					lineRender.startColor = color;
					lineRender.endColor = color;
					float num = enabled4 ? 0.0075f : 0.025f;
					lineRender.startWidth = num;
					lineRender.endWidth = num;
					lineRender.SetPosition(0, vrrig.transform.position + new Vector3(0f, 9999f, 0f));
					lineRender.SetPosition(1, vrrig.transform.position - new Vector3(0f, 9999f, 0f));
				}
			}
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0006F008 File Offset: 0x0006D208
		public static void InfectionBeacons()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			if (GorillaGameManager.instance == null)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled3 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool enabled4 = Buttons.GetIndex("Thin Tracers").enabled;
			bool flag = VRRig.LocalRig.IsTagged();
			bool flag2 = GameModeUtilities.InfectedList().Count == 0;
			Color currentColor = Main.backgroundColor.GetCurrentColor(0f);
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal)
				{
					Color color = vrrig.playerColor;
					if (!flag2)
					{
						if (flag)
						{
							if (vrrig.IsTagged())
							{
								continue;
							}
						}
						else
						{
							if (!vrrig.IsTagged())
							{
								continue;
							}
							color = vrrig.GetColor();
						}
					}
					LineRenderer lineRender = Visuals.GetLineRender();
					if (enabled)
					{
						color = currentColor;
					}
					if (enabled2)
					{
						color.a = 0.5f;
					}
					lineRender.startColor = color;
					lineRender.endColor = color;
					float num = enabled4 ? 0.0075f : 0.025f;
					lineRender.startWidth = num;
					lineRender.endWidth = num;
					lineRender.SetPosition(0, vrrig.transform.position + new Vector3(0f, 9999f, 0f));
					lineRender.SetPosition(1, vrrig.transform.position - new Vector3(0f, 9999f, 0f));
				}
			}
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0006F1C0 File Offset: 0x0006D3C0
		public static void HuntBeacons()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			if (GorillaGameManager.instance == null)
			{
				return;
			}
			if (GorillaGameManager.instance.GameType() != GameModeType.HuntDown)
			{
				return;
			}
			GorillaHuntManager gorillaHuntManager = (GorillaHuntManager)GorillaGameManager.instance;
			if (gorillaHuntManager == null)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled3 = Buttons.GetIndex("Thin Tracers").enabled;
			Color currentColor = Main.backgroundColor.GetCurrentColor(0f);
			NetPlayer targetOf = gorillaHuntManager.GetTargetOf(PhotonNetwork.LocalPlayer);
			foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig playerRig) => !playerRig.isLocal))
			{
				if (RigUtilities.GetPlayerFromVRRig(vrrig) == targetOf)
				{
					Color color = vrrig.playerColor;
					LineRenderer lineRender = Visuals.GetLineRender();
					if (enabled)
					{
						color = currentColor;
					}
					if (enabled2)
					{
						color.a = 0.5f;
					}
					lineRender.startColor = color;
					lineRender.endColor = color;
					float num = enabled3 ? 0.0075f : 0.025f;
					lineRender.startWidth = num;
					lineRender.endWidth = num;
					lineRender.SetPosition(0, vrrig.transform.position + new Vector3(0f, 9999f, 0f));
					lineRender.SetPosition(1, vrrig.transform.position - new Vector3(0f, 9999f, 0f));
				}
				else if (gorillaHuntManager.IsTargetOf(RigUtilities.GetPlayerFromVRRig(vrrig), PhotonNetwork.LocalPlayer))
				{
					Color color2 = Color.red;
					LineRenderer lineRender2 = Visuals.GetLineRender();
					if (enabled)
					{
						color2 = currentColor;
					}
					if (enabled2)
					{
						color2.a = 0.5f;
					}
					lineRender2.startColor = color2;
					lineRender2.endColor = color2;
					float num2 = enabled3 ? 0.0075f : 0.025f;
					lineRender2.startWidth = num2;
					lineRender2.endWidth = num2;
					lineRender2.SetPosition(0, vrrig.transform.position + new Vector3(0f, 9999f, 0f));
					lineRender2.SetPosition(1, vrrig.transform.position - new Vector3(0f, 9999f, 0f));
				}
			}
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x0006F454 File Offset: 0x0006D654
		public static void CasualDistanceESP()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			if (GorillaGameManager.instance == null)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled3 = Buttons.GetIndex("Hidden on Camera").enabled;
			Color currentColor = Main.backgroundColor.GetCurrentColor(0f);
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal)
				{
					Color color = enabled ? Main.textColors[0].GetCurrentColor(0f) : Color.white;
					Color color2 = vrrig.playerColor;
					if (enabled)
					{
						color2 = currentColor;
					}
					if (enabled2)
					{
						color2.a = 0.5f;
						color.a = 0.5f;
					}
					TextMeshPro nameTag = Visuals.GetNameTag(enabled3);
					nameTag.gameObject.transform.position = vrrig.transform.position + new Vector3(0f, -0.2f, 0f);
					nameTag.color = color;
					string.Format("{0:F1}m", Vector3.Distance(Camera.main.transform.position, vrrig.transform.position));
					foreach (Transform transform in nameTag.gameObject.GetComponentsInChildren<Transform>())
					{
						if (transform.gameObject.name == "bg")
						{
							transform.gameObject.GetComponent<Renderer>().material.color = color2;
							transform.localScale = new Vector3(nameTag.GetComponent<Renderer>().bounds.size.x + 0.2f, 0.2f, 0.01f);
						}
					}
				}
			}
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x0006F664 File Offset: 0x0006D864
		public static void InfectionDistanceESP()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			if (GorillaGameManager.instance == null)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled3 = Buttons.GetIndex("Hidden on Camera").enabled;
			bool flag = VRRig.LocalRig.IsTagged();
			bool flag2 = GameModeUtilities.InfectedList().Count == 0;
			Color currentColor = Main.backgroundColor.GetCurrentColor(0f);
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (!vrrig.isLocal)
				{
					Color color = enabled ? Main.textColors[0].GetCurrentColor(0f) : Color.white;
					Color color2 = vrrig.playerColor;
					if (!flag2)
					{
						if (flag)
						{
							if (vrrig.IsTagged())
							{
								continue;
							}
						}
						else
						{
							if (!vrrig.IsTagged())
							{
								continue;
							}
							color2 = vrrig.GetColor();
						}
					}
					if (enabled)
					{
						color2 = currentColor;
					}
					if (enabled2)
					{
						color2.a = 0.5f;
						color.a = 0.5f;
					}
					TextMeshPro nameTag = Visuals.GetNameTag(enabled3);
					nameTag.gameObject.transform.position = vrrig.transform.position + new Vector3(0f, -0.2f, 0f);
					nameTag.color = color;
					string.Format("{0:F1}m", Vector3.Distance(Camera.main.transform.position, vrrig.transform.position));
					foreach (Transform transform in nameTag.gameObject.GetComponentsInChildren<Transform>())
					{
						if (transform.gameObject.name == "bg")
						{
							transform.gameObject.GetComponent<Renderer>().material.color = color2;
							transform.localScale = new Vector3(nameTag.GetComponent<Renderer>().bounds.size.x + 0.2f, 0.2f, 0.01f);
						}
					}
				}
			}
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x0006F8B8 File Offset: 0x0006DAB8
		public static void HuntDistanceESP()
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			if (GorillaGameManager.instance == null)
			{
				return;
			}
			if (GorillaGameManager.instance.GameType() != GameModeType.HuntDown)
			{
				return;
			}
			GorillaHuntManager gorillaHuntManager = (GorillaHuntManager)GorillaGameManager.instance;
			if (gorillaHuntManager == null)
			{
				return;
			}
			bool enabled = Buttons.GetIndex("Follow Menu Theme").enabled;
			bool enabled2 = Buttons.GetIndex("Transparent Theme").enabled;
			bool enabled3 = Buttons.GetIndex("Hidden on Camera").enabled;
			Color currentColor = Main.backgroundColor.GetCurrentColor(0f);
			NetPlayer targetOf = gorillaHuntManager.GetTargetOf(PhotonNetwork.LocalPlayer);
			foreach (VRRig vrrig in Enumerable.Where<VRRig>(VRRigExtensions.ActiveRigs, (VRRig playerRig) => !playerRig.isLocal))
			{
				if (RigUtilities.GetPlayerFromVRRig(vrrig) == targetOf)
				{
					Color color = enabled ? Main.textColors[0].GetCurrentColor(0f) : Color.white;
					Color color2 = vrrig.playerColor;
					if (enabled)
					{
						color2 = currentColor;
					}
					if (enabled2)
					{
						color2.a = 0.5f;
						color.a = 0.5f;
					}
					TextMeshPro nameTag = Visuals.GetNameTag(enabled3);
					nameTag.gameObject.transform.position = vrrig.transform.position + new Vector3(0f, -0.2f, 0f);
					nameTag.color = color;
					string.Format("{0:F1}m", Vector3.Distance(Camera.main.transform.position, vrrig.transform.position));
					foreach (Transform transform in nameTag.gameObject.GetComponentsInChildren<Transform>())
					{
						if (transform.gameObject.name == "bg")
						{
							transform.gameObject.GetComponent<Renderer>().material.color = color2;
							transform.localScale = new Vector3(nameTag.GetComponent<Renderer>().bounds.size.x + 0.2f, 0.2f, 0.01f);
						}
					}
				}
				else if (gorillaHuntManager.IsTargetOf(RigUtilities.GetPlayerFromVRRig(vrrig), PhotonNetwork.LocalPlayer))
				{
					Color color3 = enabled ? Main.textColors[0].GetCurrentColor(0f) : Color.white;
					Color color4 = Color.red;
					if (enabled)
					{
						color4 = currentColor;
					}
					if (enabled2)
					{
						color4.a = 0.5f;
						color3.a = 0.5f;
					}
					TextMeshPro nameTag2 = Visuals.GetNameTag(enabled3);
					nameTag2.gameObject.transform.position = vrrig.transform.position + new Vector3(0f, -0.2f, 0f);
					nameTag2.color = color3;
					string.Format("{0:F1}m", Vector3.Distance(Camera.main.transform.position, vrrig.transform.position));
					foreach (Transform transform2 in nameTag2.gameObject.GetComponentsInChildren<Transform>())
					{
						if (transform2.gameObject.name == "bg")
						{
							transform2.gameObject.GetComponent<Renderer>().material.color = color4;
							transform2.localScale = new Vector3(nameTag2.GetComponent<Renderer>().bounds.size.x + 0.2f, 0.2f, 0.01f);
						}
					}
				}
			}
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x0006FC8C File Offset: 0x0006DE8C
		private static TextMeshPro GetNameTag(bool hideOnCamera)
		{
			if (Visuals.nameTagHolder == null)
			{
				Visuals.nameTagHolder = new GameObject("NameTag_Holder");
			}
			TextMeshPro finalTextMeshPro = null;
			IEnumerable<TextMeshPro> enumerable = Visuals.nameTagPool;
			Func<TextMeshPro, bool> <>9__0;
			Func<TextMeshPro, bool> func;
			if ((func = <>9__0) == null)
			{
				func = (<>9__0 = ((TextMeshPro TextMeshPro) => finalTextMeshPro == null && !TextMeshPro.gameObject.activeInHierarchy));
			}
			foreach (TextMeshPro textMeshPro in Enumerable.Where<TextMeshPro>(enumerable, func))
			{
				textMeshPro.gameObject.SetActive(true);
				textMeshPro.gameObject.transform.LookAt(Camera.main.transform.position);
				textMeshPro.gameObject.transform.Rotate(0f, 180f, 0f);
				textMeshPro.SafeSetFontStyle(Main.activeFontStyle);
				textMeshPro.SafeSetFont(Main.activeFont);
				finalTextMeshPro = textMeshPro;
			}
			if (finalTextMeshPro == null)
			{
				GameObject gameObject = new GameObject("TextMeshProObject");
				gameObject.transform.parent = Visuals.nameTagHolder.transform;
				TextMeshPro textMeshPro2 = gameObject.AddComponent<TextMeshPro>();
				Renderer component = textMeshPro2.GetComponent<Renderer>();
				textMeshPro2.fontSize = 1.8f;
				textMeshPro2.SafeSetFontStyle(Main.activeFontStyle);
				textMeshPro2.alignment = TextAlignmentOptions.Center;
				textMeshPro2.color = Color.white;
				GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
				Object.Destroy(gameObject2.GetComponent<Collider>());
				Renderer component2 = gameObject2.GetComponent<Renderer>();
				gameObject2.name = "bg";
				gameObject2.transform.parent = gameObject.transform;
				gameObject2.transform.localPosition = Vector3.zero;
				gameObject2.transform.localScale = new Vector3(component.bounds.size.x + 0.2f, 0.2f, 0.01f);
				component2.material.shader = Shader.Find("GUI/Text Shader");
				component2.material.color = Color.white;
				component.material.renderQueue = component2.sharedMaterial.renderQueue + 2;
				textMeshPro2.outlineWidth = 0.2f;
				textMeshPro2.outlineColor = Color.black;
				Visuals.nameTagPool.Add(textMeshPro2);
				finalTextMeshPro = textMeshPro2;
			}
			finalTextMeshPro.gameObject.layer = (hideOnCamera ? 19 : Visuals.nameTagHolder.layer);
			return finalTextMeshPro;
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x0006FF10 File Offset: 0x0006E110
		public static void ClearNameTagPool(bool destroy = false)
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			foreach (TextMeshPro textMeshPro in Visuals.nameTagPool)
			{
				if (destroy || Visuals.isNameTagQueued)
				{
					Object.Destroy(textMeshPro.gameObject);
				}
				else
				{
					textMeshPro.gameObject.SetActive(false);
				}
			}
			if (destroy || Visuals.isNameTagQueued)
			{
				Visuals.nameTagPool.Clear();
			}
			Visuals.isNameTagQueued = false;
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0006FFA0 File Offset: 0x0006E1A0
		public static LineRenderer GetLineRender()
		{
			bool enabled = Buttons.GetIndex("Hidden on Camera").enabled;
			if (Visuals.lineRenderHolder == null)
			{
				Visuals.lineRenderHolder = new GameObject("LineRender_Holder");
			}
			LineRenderer finalRender = null;
			IEnumerable<LineRenderer> enumerable = Visuals.linePool;
			Func<LineRenderer, bool> <>9__0;
			Func<LineRenderer, bool> func;
			if ((func = <>9__0) == null)
			{
				func = (<>9__0 = ((LineRenderer line) => finalRender == null));
			}
			foreach (LineRenderer lineRenderer in Enumerable.Where<LineRenderer>(Enumerable.Where<LineRenderer>(enumerable, func), (LineRenderer line) => !line.gameObject.activeInHierarchy))
			{
				lineRenderer.gameObject.SetActive(true);
				finalRender = lineRenderer;
			}
			if (finalRender == null)
			{
				LineRenderer lineRenderer2 = new GameObject("LineObject")
				{
					transform = 
					{
						parent = Visuals.lineRenderHolder.transform
					}
				}.AddComponent<LineRenderer>();
				if (Main.smoothLines)
				{
					lineRenderer2.numCapVertices = 10;
					lineRenderer2.numCornerVertices = 5;
				}
				lineRenderer2.material.shader = Shader.Find("GUI/Text Shader");
				lineRenderer2.startWidth = 0.025f;
				lineRenderer2.endWidth = 0.025f;
				lineRenderer2.positionCount = 2;
				lineRenderer2.useWorldSpace = true;
				Visuals.linePool.Add(lineRenderer2);
				finalRender = lineRenderer2;
			}
			finalRender.gameObject.layer = (enabled ? 19 : Visuals.lineRenderHolder.layer);
			return finalRender;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00070144 File Offset: 0x0006E344
		public static void ClearLinePool(bool destroy = false)
		{
			if (Visuals.DoPerformanceCheck())
			{
				return;
			}
			foreach (LineRenderer lineRenderer in Visuals.linePool)
			{
				if (destroy || Visuals.isLineRenderQueued)
				{
					Object.Destroy(lineRenderer.gameObject);
				}
				else
				{
					lineRenderer.gameObject.SetActive(false);
				}
			}
			if (destroy || Visuals.isLineRenderQueued)
			{
				Visuals.linePool.Clear();
			}
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x000701D0 File Offset: 0x0006E3D0
		public static void ConsoleBeacon(string id, string version, string menuName)
		{
			NetPlayer playerFromID = RigUtilities.GetPlayerFromID(id);
			VRRig vrrigFromPlayer = RigUtilities.GetVRRigFromPlayer(playerFromID);
			Color red = Color.red;
			NotificationManager.SendNotification(string.Concat(new string[]
			{
				"<color=grey>[</color><color=purple>ADMIN</color><color=grey>]</color> ",
				playerFromID.NickName,
				" is using ",
				menuName,
				" version ",
				version,
				"."
			}), 3000, true);
			VRRig.LocalRig.PlayHandTapLocal(29, false, 99999f);
			VRRig.LocalRig.PlayHandTapLocal(29, true, 99999f);
			GameObject gameObject = new GameObject("Line");
			LineRenderer lineRenderer = gameObject.AddComponent<LineRenderer>();
			lineRenderer.startColor = red;
			lineRenderer.endColor = red;
			lineRenderer.startWidth = 0.25f;
			lineRenderer.endWidth = 0.25f;
			lineRenderer.positionCount = 2;
			lineRenderer.useWorldSpace = true;
			lineRenderer.SetPosition(0, vrrigFromPlayer.transform.position + new Vector3(0f, 9999f, 0f));
			lineRenderer.SetPosition(1, vrrigFromPlayer.transform.position - new Vector3(0f, 9999f, 0f));
			lineRenderer.material.shader = Shader.Find("GUI/Text Shader");
			Object.Destroy(gameObject, 3f);
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x000710EA File Offset: 0x0006F2EA
		[CompilerGenerated]
		internal static void <get_InfoSprites>g__AddSprite|23_0(string name, Texture2D tex, ref Visuals.<>c__DisplayClass23_0 A_2)
		{
			A_2.spriteDataList.Add(new ValueTuple<string, int>(name, A_2.textureList.Count));
			A_2.textureList.Add(tex);
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x00071114 File Offset: 0x0006F314
		[CompilerGenerated]
		internal static void <PaintbrawlTrajectories>g__LoopProjectileArray|96_0(LoopingArray<ProjectileTracker.ProjectileInfo> projectileArray, ref Visuals.<>c__DisplayClass96_0 A_1)
		{
			if (projectileArray == null || projectileArray.Length <= 0)
			{
				return;
			}
			for (int i = 0; i < projectileArray.Length; i++)
			{
				SlingshotProjectile projectileInstance = projectileArray[i].projectileInstance;
				if (!(projectileInstance == null) && projectileInstance.gameObject.activeSelf && (!(VRRig.LocalRig.GetSlingshot() as Slingshot).dummyProjectile || !((VRRig.LocalRig.GetSlingshot() as Slingshot).dummyProjectile.GetComponent<SlingshotProjectile>() == projectileInstance)))
				{
					LineRenderer lineRenderer;
					if (!Visuals.trajectoryPool.TryGetValue(projectileInstance, out lineRenderer))
					{
						lineRenderer = new GameObject("LineObject").AddComponent<LineRenderer>();
						if (Main.smoothLines)
						{
							lineRenderer.numCapVertices = 10;
							lineRenderer.numCornerVertices = 5;
						}
						lineRenderer.material.shader = Shader.Find("GUI/Text Shader");
						lineRenderer.startWidth = 0.025f;
						lineRenderer.endWidth = 0.025f;
						lineRenderer.positionCount = 25;
						lineRenderer.useWorldSpace = true;
						Visuals.trajectoryPool.Add(projectileInstance, lineRenderer);
					}
					lineRenderer.gameObject.SetActive(true);
					if (A_1.hoc)
					{
						lineRenderer.gameObject.layer = 19;
					}
					Color color = projectileInstance.teamColor;
					if (A_1.fmt)
					{
						color = Main.backgroundColor.GetCurrentColor(0f);
					}
					if (A_1.tt)
					{
						color = new Color(color.r, color.g, color.b, 0.5f);
					}
					float num = A_1.thinTracers ? 0.0075f : 0.025f;
					lineRenderer.startWidth = num;
					lineRenderer.endWidth = num;
					lineRenderer.startColor = color;
					lineRenderer.endColor = color;
					Vector3 position = projectileInstance.transform.position;
					Vector3 linearVelocity = projectileInstance.projectileRigidbody.linearVelocity;
					Vector3 gravity = Physics.gravity;
					ConstantForce forceComponent = projectileInstance.forceComponent;
					Vector3 value = gravity + ((forceComponent != null) ? forceComponent.force : Vector3.zero);
					Visuals.DrawTrajectory(position, linearVelocity, lineRenderer, new int?(Main.NoInvisLayerMask()), new Vector3?(value));
				}
			}
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00071318 File Offset: 0x0006F518
		[CompilerGenerated]
		internal static void <Chams>g__updateShader|243_1(Material target, Material src, Color color, bool isFace = false)
		{
			target.shader = Visuals.uberChams;
			Texture2DArray value = src.GetTexture("_BaseMap_Atlas") as Texture2DArray;
			float @float = src.GetFloat("_BaseMap_AtlasSlice");
			target.SetTexture("_BaseMap_Atlas", value);
			target.SetFloat("_BaseMap_AtlasSlice", @float);
			if (src.HasProperty("_BaseMap_ST"))
			{
				Vector4 vector = src.GetVector("_BaseMap_ST");
				target.SetVector("_BaseMap_ST", vector);
			}
			if (isFace)
			{
				target.SetFloat("_UseMouthMap", 1f);
				if (src.HasProperty("_MouthMap"))
				{
					Texture texture = src.GetTexture("_MouthMap");
					if (texture != null)
					{
						target.SetTexture("_MouthMap", texture);
					}
				}
				if (src.HasProperty("_MouthMap_ST"))
				{
					Vector4 vector2 = src.GetVector("_MouthMap_ST");
					target.SetVector("_MouthMap_ST", vector2);
				}
			}
			else
			{
				target.SetFloat("_UseMouthMap", 0f);
			}
			target.SetColor("_Color", color);
		}

		// Token: 0x04000439 RID: 1081
		public static readonly Dictionary<ValueTuple<long, float, PrimitiveType>, GameObject> visualizePool = new Dictionary<ValueTuple<long, float, PrimitiveType>, GameObject>();

		// Token: 0x0400043A RID: 1082
		private static float debugUpdateTimer;

		// Token: 0x0400043B RID: 1083
		private static readonly Dictionary<TimeOfDayDependentAudio, float> ambientObjects = new Dictionary<TimeOfDayDependentAudio, float>();

		// Token: 0x0400043C RID: 1084
		private static bool previousFullbrightStatus;

		// Token: 0x0400043D RID: 1085
		private static float removeBlindfoldDelay;

		// Token: 0x0400043E RID: 1086
		private static TMP_SpriteAsset _infoSpriteAsset;

		// Token: 0x0400043F RID: 1087
		public static bool infoWatchMenuName;

		// Token: 0x04000440 RID: 1088
		public static bool infoWatchTime;

		// Token: 0x04000441 RID: 1089
		public static bool infoWatchClip;

		// Token: 0x04000442 RID: 1090
		public static bool infoWatchFPS;

		// Token: 0x04000443 RID: 1091
		public static bool infoWatchCode;

		// Token: 0x04000444 RID: 1092
		public static Material oldSkyMat;

		// Token: 0x04000445 RID: 1093
		public static TrailRenderer trailRenderer;

		// Token: 0x04000446 RID: 1094
		private static Material tapMat;

		// Token: 0x04000447 RID: 1095
		private static Texture2D tapTxt;

		// Token: 0x04000448 RID: 1096
		private static Texture2D warningTxt;

		// Token: 0x04000449 RID: 1097
		public static List<object[]> handTaps = new List<object[]>();

		// Token: 0x0400044A RID: 1098
		public static bool PerformanceVisuals;

		// Token: 0x0400044B RID: 1099
		public static float PerformanceModeStep = 0.2f;

		// Token: 0x0400044C RID: 1100
		public static int PerformanceModeStepIndex = 2;

		// Token: 0x0400044D RID: 1101
		public static float PerformanceVisualDelay;

		// Token: 0x0400044E RID: 1102
		public static int DelayChangeStep;

		// Token: 0x0400044F RID: 1103
		public static readonly Dictionary<string, GameObject> labelDictionary = new Dictionary<string, GameObject>();

		// Token: 0x04000450 RID: 1104
		public static readonly Dictionary<bool, List<int>> labelDistances = new Dictionary<bool, List<int>>();

		// Token: 0x04000451 RID: 1105
		public static string OverallPlaytime;

		// Token: 0x04000452 RID: 1106
		private static float playtime;

		// Token: 0x04000453 RID: 1107
		private static float startTime;

		// Token: 0x04000454 RID: 1108
		private static float endTime;

		// Token: 0x04000455 RID: 1109
		private static bool lastWasTagged;

		// Token: 0x04000456 RID: 1110
		private static GameObject visualizerObject;

		// Token: 0x04000457 RID: 1111
		private static GameObject visualizerOutline;

		// Token: 0x04000458 RID: 1112
		private static GameObject headPos;

		// Token: 0x04000459 RID: 1113
		private static GameObject leftHandPos;

		// Token: 0x0400045A RID: 1114
		private static GameObject rightHandPos;

		// Token: 0x0400045B RID: 1115
		private static readonly Dictionary<VRRig, LineRenderer> predictions = new Dictionary<VRRig, LineRenderer>();

		// Token: 0x0400045C RID: 1116
		private static readonly Dictionary<VRRig, GameObject> hitboxESP = new Dictionary<VRRig, GameObject>();

		// Token: 0x0400045D RID: 1117
		public static readonly Dictionary<SlingshotProjectile, LineRenderer> trajectoryPool = new Dictionary<SlingshotProjectile, LineRenderer>();

		// Token: 0x0400045E RID: 1118
		public static LineRenderer localTrajectoryLine;

		// Token: 0x0400045F RID: 1119
		public static readonly Dictionary<VRRig, List<int>> ntDistanceList = new Dictionary<VRRig, List<int>>();

		// Token: 0x04000460 RID: 1120
		private static int optimizeChangeStep;

		// Token: 0x04000461 RID: 1121
		private static float optimizeDelay;

		// Token: 0x04000462 RID: 1122
		private static readonly Dictionary<VRRig, GameObject> nametags = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000463 RID: 1123
		public static bool nameTagChams;

		// Token: 0x04000464 RID: 1124
		public static bool anchorNameTag;

		// Token: 0x04000465 RID: 1125
		public static bool selfNameTag;

		// Token: 0x04000466 RID: 1126
		private static readonly Dictionary<VRRig, GameObject> velnametags = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000467 RID: 1127
		private static readonly Dictionary<VRRig, GameObject> fpsNametags = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000468 RID: 1128
		private static readonly Dictionary<VRRig, GameObject> idNameTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000469 RID: 1129
		private static readonly Dictionary<VRRig, GameObject> platformTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x0400046A RID: 1130
		private static readonly Dictionary<VRRig, GameObject> kidNameTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x0400046B RID: 1131
		private static readonly Dictionary<VRRig, GameObject> subNameTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x0400046C RID: 1132
		private static readonly Dictionary<VRRig, GameObject> creationDateTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x0400046D RID: 1133
		private static readonly Dictionary<VRRig, GameObject> pingNameTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x0400046E RID: 1134
		private static readonly Dictionary<VRRig, GameObject> turnNameTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x0400046F RID: 1135
		private static readonly Dictionary<VRRig, GameObject> taggedNameTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000470 RID: 1136
		public static readonly Dictionary<string, string> modDictionary = new Dictionary<string, string>
		{
			{
				"genesis",
				"Genesis"
			},
			{
				"HP_Left",
				"Holdable Pad"
			},
			{
				"GrateVersion",
				"Grate"
			},
			{
				"void",
				"Void"
			},
			{
				"BANANAOS",
				"Banana OS"
			},
			{
				"GC",
				"Gorilla Craft"
			},
			{
				"CarName",
				"Gorilla Vehicles"
			},
			{
				"6p72ly3j85pau2g9mda6ib8px",
				"CCM V2"
			},
			{
				"FPS-Nametags for Zlothy",
				"FPS Tags"
			},
			{
				"cronos",
				"Cronos"
			},
			{
				"ORBIT",
				"Orbit"
			},
			{
				"Violet On Top",
				"Violet"
			},
			{
				"MP25",
				"Monke Phone"
			},
			{
				"GorillaWatch",
				"Gorilla Watch"
			},
			{
				"InfoWatch",
				"Gorilla Info Watch"
			},
			{
				"BananaPhone",
				"Banana Phone"
			},
			{
				"Vivid",
				"Vivid"
			},
			{
				"RGBA",
				"Custom Cosmetics"
			},
			{
				"cheese is gouda",
				"Whos Icheating"
			},
			{
				"shirtversion",
				"Gorilla Shirts"
			},
			{
				"gpronouns",
				"Gorilla Pronouns"
			},
			{
				"gfaces",
				"Gorilla Faces"
			},
			{
				"monkephone",
				"Monke Phone"
			},
			{
				"pmversion",
				"Player Models"
			},
			{
				"gtrials",
				"Gorilla Trials"
			},
			{
				"msp",
				"Monke Smartphone"
			},
			{
				"gorillastats",
				"Gorilla Stats"
			},
			{
				"using gorilladrift",
				"Gorilla Drift"
			},
			{
				"monkehavocversion",
				"Monke Havoc"
			},
			{
				"tictactoe",
				"Tic Tac Toe"
			},
			{
				"ccolor",
				"Index"
			},
			{
				"imposter",
				"Gorilla Among Us"
			},
			{
				"spectapeversion",
				"Spec Tape"
			},
			{
				"cats",
				"Cats"
			},
			{
				"made by biotest05 :3",
				"Dogs"
			},
			{
				"fys cool magic mod",
				"Fys Magic Mod"
			},
			{
				"colour",
				"Custom Cosmetics"
			},
			{
				"chainedtogether",
				"Chained Together"
			},
			{
				"goofywalkversion",
				"Goofy Walk"
			},
			{
				"void_menu_open",
				"Void"
			},
			{
				"violetpaiduser",
				"Violet Paid"
			},
			{
				"violetfree",
				"Violet Free"
			},
			{
				"obsidianmc",
				"Obsidian.Lol"
			},
			{
				"dark",
				"Shiba GT Dark"
			},
			{
				"hidden menu",
				"Hidden"
			},
			{
				"oblivionuser",
				"Oblivion"
			},
			{
				"eyerock reborn",
				"Eye Rock"
			},
			{
				"asteroidlite",
				"Asteroid Lite"
			},
			{
				"elux",
				"Elux"
			},
			{
				"cokecosmetics",
				"Coke Cosmetx"
			},
			{
				"GFaces",
				"G Faces"
			},
			{
				"github.com/maroon-shadow/SimpleBoards",
				"Simple Boards"
			},
			{
				"ObsidianMC",
				"Obsidian"
			},
			{
				"GTrials",
				"G Trials"
			},
			{
				"github.com/ZlothY29IQ/GorillaMediaDisplay",
				"Gorilla Media Display"
			},
			{
				"github.com/ZlothY29IQ/TooMuchInfo",
				"Too Much Info"
			},
			{
				"github.com/ZlothY29IQ/RoomUtils-IW",
				"Room Utils IW"
			},
			{
				"github.com/ZlothY29IQ/MonkeClick",
				"Monke Click"
			},
			{
				"github.com/ZlothY29IQ/MonkeClick-CI",
				"Monke Click CI"
			},
			{
				"github.com/ZlothY29IQ/MonkeRealism",
				"Monke Realism"
			},
			{
				"MediaPad",
				"Media Pad"
			},
			{
				"GorillaCinema",
				"Gorilla Cinema"
			},
			{
				"ChainedTogetherActive",
				"Chained Together"
			},
			{
				"GPronouns",
				"G Pronouns"
			},
			{
				"CSVersion",
				"Custom Skin"
			},
			{
				"github.com/ZlothY29IQ/Zloth-RecRoomRig",
				"Zloth Rec Room Rig"
			},
			{
				"ShirtProperties",
				"Shirts Old"
			},
			{
				"GorillaShirts",
				"Shirts"
			},
			{
				"GS",
				"Old Shirts"
			},
			{
				"6XpyykmrCthKhFeUfkYGxv7xnXpoe2",
				"CCM V2"
			},
			{
				"Body Tracking",
				"Body Track Old"
			},
			{
				"Body Estimation",
				"Han Body Est"
			},
			{
				"Gorilla Track",
				"Body Track"
			},
			{
				"CustomMaterial",
				"Custom Cosmetics"
			},
			{
				"I like cheese",
				"Rec Room Rig"
			},
			{
				"EmoteWheel",
				"Fortnite Emote Wheel"
			},
			{
				"untitled",
				"Untitled"
			},
			{
				"BoyDoILoveInformation Public",
				"BoyDoILoveInformation"
			},
			{
				"DTAOI",
				"DTAOI"
			},
			{
				"GorillaShop",
				"GorillaShop"
			},
			{
				"Fusioned",
				"Fusioned"
			},
			{
				"y u lookin in here weirdo",
				"Malachi Menu Reborn"
			},
			{
				"ØƦƁƖƬ",
				"Orbit"
			},
			{
				"Atlas",
				"Atlas"
			}
		};

		// Token: 0x04000471 RID: 1137
		private static readonly Dictionary<VRRig, GameObject> modNameTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000472 RID: 1138
		public static readonly Dictionary<string, string> specialCosmetics = new Dictionary<string, string>
		{
			{
				"LBAAD.",
				"Administrator"
			},
			{
				"LBAAK.",
				"Forest Guide"
			},
			{
				"LBADE.",
				"Finger Painter"
			},
			{
				"LBAGS.",
				"Illustrator"
			},
			{
				"LMAPY.",
				"Forest Guide"
			},
			{
				"LBANI.",
				"AA Creator"
			}
		};

		// Token: 0x04000473 RID: 1139
		private static readonly Dictionary<VRRig, GameObject> cosmeticNameTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000474 RID: 1140
		public static readonly Dictionary<string, string> verifiedDictionary = new Dictionary<string, string>
		{
			{
				"9DBC90CF7449EF64",
				"StyledSnail"
			},
			{
				"33FFCE29A8DB5BB",
				"Jmancurly?"
			},
			{
				"6FE5FF4D5DF68843",
				"Pine"
			},
			{
				"52529F0635BE0CDF",
				"PapaSmurf"
			},
			{
				"BAC5807405123060",
				"britishmonke"
			},
			{
				"A6FFC7318E1301AF",
				"jmancurly"
			},
			{
				"3B9FD2EEF24ACB3",
				"VMT"
			},
			{
				"33FFA45DBFD33B01",
				"will"
			},
			{
				"D6971CA01F82A975",
				"Elliot"
			},
			{
				"7FB16B1EDEB71A4C",
				"Elliot"
			},
			{
				"636D8846E76C9B5A",
				"Clown"
			},
			{
				"65CB0CCF1AED2BF",
				"Ethyb"
			},
			{
				"48437FE432DE48BE",
				"Rose"
			},
			{
				"61AD990FF3A423B7",
				"Boda 1"
			},
			{
				"AAB44BFD0BA34829",
				"Boda 2"
			},
			{
				"6713DA80D2E9BFB5",
				"AHauntedArmy"
			},
			{
				"B4A3FF01312B55B1",
				"Pluto"
			},
			{
				"339E0D392565DC39",
				"kishark"
			},
			{
				"F08CE3118F9E793E",
				"TurboAlligator"
			},
			{
				"5380BEF3DA4A857D",
				"Tuxedo"
			},
			{
				"D6E20BE9655C798",
				"TTTPIG 1"
			},
			{
				"71AA09D13C0F408D",
				"TTTPIG 2"
			},
			{
				"1D6E20BE9655C798",
				"TTTPIG 3"
			},
			{
				"22A7BCEFFD7A0BBA",
				"TTTPIG 4"
			},
			{
				"C3878B068886F6C3",
				"ZZEN"
			},
			{
				"6F79BE7CB34642AC",
				"CodyO'Quinn"
			},
			{
				"5AA1231973BE8A62",
				"Apollo"
			},
			{
				"7F31BEEC604AE189",
				"ElectronicWall 1"
			},
			{
				"42C809327652ECDD",
				"ElectronicWall 2"
			},
			{
				"ECDE8A2FF8510934",
				"Antoca"
			},
			{
				"80279945E7D3B57D",
				"Jolyne"
			},
			{
				"7E44E8337DF02CC1",
				"Nunya"
			},
			{
				"DE601BC40DB68CE0",
				"Graic"
			},
			{
				"F5B5C64914C13B83",
				"HatGirl"
			},
			{
				"660814E013F31EFA",
				"HOLLOWZZGT"
			},
			{
				"2E408ED946D55D51",
				"Haunted"
			},
			{
				"D345FE394607F946",
				"Bzzz the 18th"
			},
			{
				"498D4C2F23853B37",
				"POGTROLL"
			},
			{
				"BC9764E1EADF8BE0",
				"Circuit"
			},
			{
				"D0CB396539676DD8",
				"FrogIlla"
			},
			{
				"A1A99D33645E4A94",
				"STEAMVRAVTS / YEAT"
			},
			{
				"CBCCBBB6C28A94CF",
				"PTMstar"
			},
			{
				"6DC06EEFFE9DBD39",
				"Lucio"
			},
			{
				"4ACA3C76B334B17F",
				"Wihz"
			},
			{
				"571776944B6162F1",
				"CubCub"
			},
			{
				"FB5FCEBC4A0E0387",
				"PepsiDee"
			},
			{
				"8ED59EACCDC6BA86",
				"PepsiDee?"
			},
			{
				"645222265FB972B",
				"Chaotic Asriel"
			},
			{
				"BC99FA914F506AB8",
				"Lemming 1"
			},
			{
				"3A16560CA65A51DE",
				"Lemming 2"
			},
			{
				"59F3FE769DE93AB9",
				"Lemming 3"
			},
			{
				"EE9FB127CF7DBBD5",
				"NOTMARK"
			},
			{
				"54DCB69545BE0800",
				"Biffbish"
			},
			{
				"A04005517920EB0",
				"K9"
			},
			{
				"ABD60175B46E45C5",
				"Saltwater"
			},
			{
				"964C4A68F65A804C",
				"YottaBite"
			},
			{
				"8FECBBC89D69575E",
				"KyleTheScientist"
			},
			{
				"4D5EB238C8253D04",
				"Person"
			},
			{
				"8B047CEF4F695F3A",
				"AlecVR"
			},
			{
				"E5883BD27F60F99A",
				"AlecVR?"
			},
			{
				"70EEBA9507E8381E",
				"H4KPY?"
			},
			{
				"911691C9FEB63D9F",
				"H4KPY?"
			},
			{
				"D322FC7F6A9875DB",
				"DecalFree"
			},
			{
				"FBE1690495D63A05",
				"Azora"
			},
			{
				"3509A9A428FCD55C",
				"Polar"
			},
			{
				"3F179DCC75FECA1",
				"Polar"
			},
			{
				"450EE31CA7FBDE4C",
				"ProximusVR"
			},
			{
				"180E486699D14963",
				"Legion"
			},
			{
				"AC67B4E838EFB5D3",
				"PartyMonkeyGT"
			},
			{
				"4BB02313F55AA741",
				"Mosa?"
			},
			{
				"E61FD8B23F3264C0",
				"Authority"
			},
			{
				"36B456067A5E1453",
				"Lofiat"
			},
			{
				"FC8CB7FED6EFDC81",
				"CJVR"
			},
			{
				"6C85D07DC2586DC9",
				"Arctrie"
			},
			{
				"22CDF30B107A9BDB",
				"Durag"
			},
			{
				"1940CCB76316556F",
				"Genet1c"
			},
			{
				"6B4FB3EF97A8BB71",
				"Crisp"
			},
			{
				"17BCC7B56F88287A",
				"Vortex"
			},
			{
				"2D35DBED9A3BE6A0",
				"Tortise"
			},
			{
				"2D7D32651E93866",
				"Graze"
			},
			{
				"B4E45E48C5CE0656",
				"ZBR"
			},
			{
				"F7EE771EB6794ABE",
				"OfficialLemon"
			},
			{
				"36FD11C9FB61E50B",
				"Cryptik"
			},
			{
				"28579AFACDE1FB19",
				"Pepsi Dee"
			},
			{
				"8A062E735BBC89ED",
				"GLTCH"
			},
			{
				"A100E9E6C4D91E75",
				"Mycrafts 1"
			},
			{
				"7952F9E08FEF8E83",
				"Mycrafts 2"
			},
			{
				"10E12F25533C13F2",
				"Kirpi4"
			},
			{
				"10621E029A675705",
				"AA_Mike"
			},
			{
				"F8FF7B812B0B2F72",
				"Foggy"
			},
			{
				"1E8298E1E1F40CB2",
				"Faaduu"
			},
			{
				"289C8FAD58A09D6D",
				"Pixel"
			},
			{
				"172E4982BEE4A8AD",
				"H4KPY"
			},
			{
				"A339740A8ED97FC2",
				"Coffeeperson"
			},
			{
				"502575B001FE6FCD",
				"Mikeyourman"
			},
			{
				"7DC729B66A15F9DE",
				"TrumpGT"
			}
		};

		// Token: 0x04000475 RID: 1141
		private static readonly Dictionary<VRRig, GameObject> verifiedNameTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000476 RID: 1142
		private static readonly Dictionary<VRRig, GameObject> crashedNameTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000477 RID: 1143
		private static readonly Dictionary<VRRig, GameObject> compactNameTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000478 RID: 1144
		private static readonly Dictionary<VRRig, GameObject> compactTagBackgrounds = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000479 RID: 1145
		private static readonly Dictionary<VRRig, GameObject> minecraftNameTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x0400047A RID: 1146
		private static readonly Dictionary<VRRig, GameObject> minecraftTagBackgrounds = new Dictionary<VRRig, GameObject>();

		// Token: 0x0400047B RID: 1147
		private static readonly Dictionary<VRRig, GameObject> castingNameTags = new Dictionary<VRRig, GameObject>();

		// Token: 0x0400047C RID: 1148
		public static string _leavesName;

		// Token: 0x0400047D RID: 1149
		public static readonly List<GameObject> leaves = new List<GameObject>();

		// Token: 0x0400047E RID: 1150
		public static readonly List<GameObject> cosmetics = new List<GameObject>();

		// Token: 0x0400047F RID: 1151
		public static readonly List<Renderer> disabledRenderers = new List<Renderer>();

		// Token: 0x04000480 RID: 1152
		public static readonly Dictionary<VRRig, Coroutine> rigLerpCoroutines = new Dictionary<VRRig, Coroutine>();

		// Token: 0x04000481 RID: 1153
		private static readonly Dictionary<VRRig, GameObject> cosmeticIndicators = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000482 RID: 1154
		private static readonly Dictionary<string, Texture2D> cosmeticTextures = new Dictionary<string, Texture2D>();

		// Token: 0x04000483 RID: 1155
		private static Material cosmeticMat;

		// Token: 0x04000484 RID: 1156
		private static Material platformMat;

		// Token: 0x04000485 RID: 1157
		private static Material platformEspMat;

		// Token: 0x04000486 RID: 1158
		private static readonly Dictionary<VRRig, GameObject> platformIndicators = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000487 RID: 1159
		private static Material voiceMat;

		// Token: 0x04000488 RID: 1160
		private static Material voiceEspMat;

		// Token: 0x04000489 RID: 1161
		private static Texture2D voiceTxt;

		// Token: 0x0400048A RID: 1162
		private static readonly Dictionary<VRRig, GameObject> voiceIndicators = new Dictionary<VRRig, GameObject>();

		// Token: 0x0400048B RID: 1163
		private static readonly Dictionary<VRRig, GameObject> gripIndicators = new Dictionary<VRRig, GameObject>();

		// Token: 0x0400048C RID: 1164
		private static Material gripEspMat;

		// Token: 0x0400048D RID: 1165
		private static Texture2D gripTxt;

		// Token: 0x0400048E RID: 1166
		private static GameObject l;

		// Token: 0x0400048F RID: 1167
		private static GameObject r;

		// Token: 0x04000490 RID: 1168
		private static readonly Dictionary<VRRig, List<LineRenderer>> boneESP = new Dictionary<VRRig, List<LineRenderer>>();

		// Token: 0x04000491 RID: 1169
		public static readonly int[] bones = new int[]
		{
			4,
			3,
			5,
			4,
			19,
			18,
			20,
			19,
			3,
			18,
			21,
			20,
			22,
			21,
			25,
			21,
			29,
			21,
			31,
			29,
			27,
			25,
			24,
			22,
			6,
			5,
			7,
			6,
			10,
			6,
			14,
			6,
			16,
			14,
			12,
			10,
			9,
			7
		};

		// Token: 0x04000492 RID: 1170
		private static readonly Dictionary<VRRig, Visuals.SkinnedWireframeRenderer> wireframes = new Dictionary<VRRig, Visuals.SkinnedWireframeRenderer>();

		// Token: 0x04000493 RID: 1171
		public static readonly List<VRRig> convertedRigs = new List<VRRig>();

		// Token: 0x04000494 RID: 1172
		public static Shader uberChams;

		// Token: 0x04000495 RID: 1173
		private static readonly Dictionary<Renderer, Material[]> originalMaterials = new Dictionary<Renderer, Material[]>();

		// Token: 0x04000496 RID: 1174
		private static readonly Dictionary<VRRig, GameObject> boxESP = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000497 RID: 1175
		private static readonly Dictionary<VRRig, GameObject> hollowBoxESP = new Dictionary<VRRig, GameObject>();

		// Token: 0x04000498 RID: 1176
		private static readonly Dictionary<VRRig, TrailRenderer> breadcrumbs = new Dictionary<VRRig, TrailRenderer>();

		// Token: 0x04000499 RID: 1177
		private static GameObject LeftSphere;

		// Token: 0x0400049A RID: 1178
		private static GameObject RightSphere;

		// Token: 0x0400049B RID: 1179
		private static readonly List<TextMeshPro> nameTagPool = new List<TextMeshPro>();

		// Token: 0x0400049C RID: 1180
		private static GameObject nameTagHolder;

		// Token: 0x0400049D RID: 1181
		public static bool isNameTagQueued;

		// Token: 0x0400049E RID: 1182
		private static readonly List<LineRenderer> linePool = new List<LineRenderer>();

		// Token: 0x0400049F RID: 1183
		private static GameObject lineRenderHolder;

		// Token: 0x040004A0 RID: 1184
		public static bool isLineRenderQueued = false;

		// Token: 0x0200028C RID: 652
		public class SkinnedWireframeRenderer : MonoBehaviour
		{
			// Token: 0x170001AE RID: 430
			// (get) Token: 0x06001591 RID: 5521 RVA: 0x000CCF7A File Offset: 0x000CB17A
			// (set) Token: 0x06001592 RID: 5522 RVA: 0x000CCF8C File Offset: 0x000CB18C
			public Color Color
			{
				get
				{
					return this.meshRenderer.sharedMaterial.color;
				}
				set
				{
					this.meshRenderer.material.color = value;
				}
			}

			// Token: 0x06001593 RID: 5523 RVA: 0x000CCFA0 File Offset: 0x000CB1A0
			private void Awake()
			{
				this.skinnedMeshRenderer = base.GetComponent<SkinnedMeshRenderer>();
				this.wireframeObj = new GameObject("Wireframe");
				this.wireframeObj.transform.SetParent(base.transform, false);
				this.meshFilter = this.wireframeObj.AddComponent<MeshFilter>();
				this.meshRenderer = this.wireframeObj.AddComponent<MeshRenderer>();
				this.meshRenderer.material = new Material(Shader.Find("GUI/Text Shader"))
				{
					color = Color.green
				};
				this.lineMesh = new Mesh();
				this.meshFilter.mesh = this.lineMesh;
			}

			// Token: 0x06001594 RID: 5524 RVA: 0x000CD044 File Offset: 0x000CB244
			private void Update()
			{
				if (Time.frameCount % 3 > 0)
				{
					return;
				}
				Mesh mesh = new Mesh();
				this.skinnedMeshRenderer.BakeMesh(mesh);
				Vector3[] vertices = mesh.vertices;
				int[] triangles = mesh.triangles;
				List<Vector3> list = new List<Vector3>();
				List<int> list2 = new List<int>();
				for (int i = 0; i < triangles.Length; i += 3)
				{
					int num = triangles[i];
					int num2 = triangles[i + 1];
					int num3 = triangles[i + 2];
					list.Add(vertices[num]);
					list.Add(vertices[num2]);
					list.Add(vertices[num2]);
					list.Add(vertices[num3]);
					list.Add(vertices[num3]);
					list.Add(vertices[num]);
					int num4 = list.Count - 6;
					for (int j = 0; j < 6; j++)
					{
						list2.Add(num4 + j);
					}
				}
				this.lineMesh.Clear();
				this.lineMesh.SetVertices(list);
				this.lineMesh.SetIndices(list2.ToArray(), MeshTopology.Lines, 0);
			}

			// Token: 0x06001595 RID: 5525 RVA: 0x000CD15C File Offset: 0x000CB35C
			private void OnDestroy()
			{
				if (this.lineMesh != null)
				{
					Object.Destroy(this.lineMesh);
					this.lineMesh = null;
				}
				if (this.wireframeObj != null)
				{
					Object.Destroy(this.wireframeObj);
					this.wireframeObj = null;
				}
				if (this.meshRenderer != null && this.meshRenderer.material != null)
				{
					Object.Destroy(this.meshRenderer.material);
					this.meshRenderer.material = null;
				}
			}

			// Token: 0x04000D32 RID: 3378
			public SkinnedMeshRenderer skinnedMeshRenderer;

			// Token: 0x04000D33 RID: 3379
			public Mesh lineMesh;

			// Token: 0x04000D34 RID: 3380
			public MeshFilter meshFilter;

			// Token: 0x04000D35 RID: 3381
			public MeshRenderer meshRenderer;

			// Token: 0x04000D36 RID: 3382
			public GameObject wireframeObj;
		}

		// Token: 0x0200028D RID: 653
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000D37 RID: 3383
			public static Action<VRRig, Vector3> <0>__OnHandTapGamesenseRing;
		}
	}
}
