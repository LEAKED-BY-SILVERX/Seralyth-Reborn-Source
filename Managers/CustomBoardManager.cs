using System;
using System.Collections.Generic;
using System.Linq;
using GorillaNetworking;
using SeralythReborn.Extensions;
using SeralythReborn.Menu;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SeralythReborn.Managers
{
	// Token: 0x020000BF RID: 191
	public class CustomBoardManager : MonoBehaviour
	{
		// Token: 0x06000B2D RID: 2861 RVA: 0x000A3993 File Offset: 0x000A1B93
		public void Awake()
		{
			CustomBoardManager.instance = this;
			SceneManager.sceneLoaded += this.SceneLoaded;
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x000A39AC File Offset: 0x000A1BAC
		// (set) Token: 0x06000B2F RID: 2863 RVA: 0x000A39B4 File Offset: 0x000A1BB4
		public static bool CustomBoardsEnabled
		{
			get
			{
				return CustomBoardManager._customBoardsEnabled;
			}
			set
			{
				CustomBoardManager._customBoardsEnabled = value;
				if (value)
				{
					CustomBoardManager.instance.ReloadBoards();
					CustomBoardManager.instance.motdTitle.SetActive(true);
					CustomBoardManager.instance.motdText.SetActive(true);
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/motdBodyText").SetActive(false);
					Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/motdHeadingText").SetActive(false);
					return;
				}
				foreach (GorillaNetworkJoinTrigger gorillaNetworkJoinTrigger in PhotonNetworkController.Instance.allJoinTriggers)
				{
					try
					{
						JoinTriggerUITemplate template = gorillaNetworkJoinTrigger.ui.template;
						if (CustomBoardManager._screenRed == null)
						{
							CustomBoardManager._screenRed = new Material(Shader.Find("GorillaTag/UberShader"))
							{
								color = new Color32(226, 73, 41, byte.MaxValue)
							};
						}
						if (CustomBoardManager._screenBlack == null)
						{
							CustomBoardManager._screenBlack = new Material(Shader.Find("GorillaTag/UberShader"))
							{
								color = new Color32(39, 34, 28, byte.MaxValue)
							};
						}
						template.ScreenBG_AbandonPartyAndSoloJoin = CustomBoardManager._screenRed;
						template.ScreenBG_AlreadyInRoom = CustomBoardManager._screenBlack;
						template.ScreenBG_Error = CustomBoardManager._screenRed;
					}
					catch
					{
					}
				}
				List<GameObject> list = Enumerable.ToList<GameObject>(Enumerable.Where<GameObject>(Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom").transform.Children(), (GameObject x) => x.name.Contains("UnityTempFile")));
				if (3 < list.Count)
				{
					GameObject gameObject = list[3];
					if (gameObject != null && CustomBoardManager.instance.stumpMaterial != null)
					{
						gameObject.GetComponent<Renderer>().material = CustomBoardManager.instance.stumpMaterial;
					}
				}
				List<GameObject> list2 = Enumerable.ToList<GameObject>(Enumerable.Where<GameObject>(Main.GetObject("Environment Objects/LocalObjects_Prefab/Forest").transform.Children(), (GameObject x) => x.name.Contains("UnityTempFile")));
				if (6 < list2.Count)
				{
					GameObject gameObject2 = list2[6];
					if (gameObject2 != null && CustomBoardManager.instance.forestMaterial != null)
					{
						gameObject2.GetComponent<Renderer>().material = CustomBoardManager.instance.forestMaterial;
					}
				}
				foreach (GameObject obj in CustomBoardManager.instance.objectBoards.Values)
				{
					Object.Destroy(obj);
				}
				CustomBoardManager.instance.objectBoards.Clear();
				CustomBoardManager.instance.motdTitle.SetActive(false);
				CustomBoardManager.instance.motdText.SetActive(false);
				Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/motdHeadingText").SetActive(true);
				Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/motdBodyText").SetActive(true);
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x000A3CB4 File Offset: 0x000A1EB4
		// (set) Token: 0x06000B31 RID: 2865 RVA: 0x000A3CBC File Offset: 0x000A1EBC
		public static bool CustomBoardFonts
		{
			get
			{
				return CustomBoardManager._customBoardFonts;
			}
			set
			{
				if (!value && CustomBoardManager._customBoardFonts)
				{
					foreach (TextMeshPro textMeshPro in CustomBoardManager.instance.textMeshPro)
					{
						if (textMeshPro.isActiveAndEnabled)
						{
							textMeshPro.SafeSetFont(CustomBoardManager.instance.archiveGorillaTagFont);
							textMeshPro.SafeSetFontStyle(FontStyles.Normal);
							float characterSpacing;
							if (CustomBoardManager.characterDistanceArchive.TryGetValue(textMeshPro, out characterSpacing))
							{
								textMeshPro.characterSpacing = characterSpacing;
							}
						}
					}
				}
				CustomBoardManager._customBoardFonts = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000B32 RID: 2866 RVA: 0x000A3D54 File Offset: 0x000A1F54
		// (set) Token: 0x06000B33 RID: 2867 RVA: 0x000A3D5B File Offset: 0x000A1F5B
		public static Material BoardMaterial
		{
			get
			{
				return CustomBoardManager._boardMaterial;
			}
			set
			{
				if (value == null)
				{
					value = new Material(Shader.Find("GorillaTag/UberShader"));
				}
				CustomBoardManager._boardMaterial = value;
				CustomBoardManager.instance.ReloadBoards();
			}
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x000A3D87 File Offset: 0x000A1F87
		public void ReloadBoards()
		{
			this.hasFoundAllBoards = false;
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x000A3D90 File Offset: 0x000A1F90
		private void RebuildMotdText()
		{
			this.cachedMotdHeading = Main.FollowMenuSettings("Thanks for using " + (Main.doCustomName ? Main.customMenuName : Main.menuName) + "!", true, false);
			this.cachedMotdBody = Main.FollowMenuSettings(string.Format(CustomBoardManager.motdTemplate, new object[]
			{
				"5.0.1",
				Main.fullModAmount,
				PluginInfo.BetaBuild ? "Beta" : "Release",
				"2026-12-06T22:28:27Z"
			}), true, false);
			CustomBoardManager.motdTextDirty = false;
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x000A3E24 File Offset: 0x000A2024
		public void Update()
		{
			if (!this.hasFoundAllBoards)
			{
				try
				{
					foreach (GameObject obj in this.objectBoards.Values)
					{
						Object.Destroy(obj);
					}
					this.objectBoards.Clear();
					List<GameObject> list = Enumerable.ToList<GameObject>(Enumerable.Where<GameObject>(Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom").transform.Children(), (GameObject x) => x.name.Contains("UnityTempFile")));
					if (3 < list.Count)
					{
						GameObject gameObject = list[3];
						if (gameObject != null && this.stumpMaterial == null)
						{
							this.stumpMaterial = gameObject.GetComponent<Renderer>().material;
						}
					}
					List<GameObject> list2 = Enumerable.ToList<GameObject>(Enumerable.Where<GameObject>(Main.GetObject("Environment Objects/LocalObjects_Prefab/Forest").transform.Children(), (GameObject x) => x.name.Contains("UnityTempFile")));
					if (6 < list2.Count)
					{
						GameObject gameObject2 = list2[6];
						if (gameObject2 != null && this.forestMaterial == null)
						{
							this.forestMaterial = gameObject2.GetComponent<Renderer>().material;
						}
					}
					foreach (GorillaNetworkJoinTrigger gorillaNetworkJoinTrigger in PhotonNetworkController.Instance.allJoinTriggers)
					{
						try
						{
							TextMeshPro screenText = gorillaNetworkJoinTrigger.ui.screenText;
							if (!this.textMeshPro.Contains(screenText))
							{
								this.textMeshPro.Add(screenText);
							}
						}
						catch
						{
						}
					}
					PhotonNetworkController.Instance.UpdateTriggerScreens();
					foreach (string text in new string[]
					{
						"Environment Objects/LocalObjects_Prefab/TreeRoom/CodeOfConductHeadingText",
						"Environment Objects/LocalObjects_Prefab/TreeRoom/COCBodyText_TitleData",
						"Environment Objects/LocalObjects_Prefab/TreeRoom/Data",
						"Environment Objects/LocalObjects_Prefab/TreeRoom/FunctionSelect"
					})
					{
						GameObject @object = Main.GetObject(text);
						if (@object != null)
						{
							TextMeshPro component = @object.GetComponent<TextMeshPro>();
							if (!this.textMeshPro.Contains(component))
							{
								this.textMeshPro.Add(component);
							}
						}
						else
						{
							LogManager.Log("Could not find " + text);
						}
					}
					Transform transform = Main.GetObject("Environment Objects/LocalObjects_Prefab/Forest/ForestScoreboardAnchor/GorillaScoreBoard").transform;
					for (int j = 0; j < transform.transform.childCount; j++)
					{
						GameObject gameObject3 = transform.GetChild(j).gameObject;
						if ((gameObject3.name.Contains("Board Text") || gameObject3.name.Contains("Scoreboard_OfflineText")) && gameObject3.activeSelf)
						{
							TextMeshPro component2 = gameObject3.GetComponent<TextMeshPro>();
							if (!this.textMeshPro.Contains(component2))
							{
								this.textMeshPro.Add(component2);
							}
						}
					}
					this.hasFoundAllBoards = true;
				}
				catch (Exception ex)
				{
					LogManager.LogError("Error with board colors at " + ex.StackTrace + ": " + ex.Message);
					this.hasFoundAllBoards = false;
				}
			}
			if (this.computerMonitor == null)
			{
				this.computerMonitor = Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/TreeRoomInteractables/GorillaComputerObject/ComputerUI/monitor/monitorScreen");
			}
			try
			{
				if (this.motdTitle == null)
				{
					GameObject object2 = Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/motdHeadingText");
					this.motdTitle = Object.Instantiate<GameObject>(object2, object2.transform.parent);
					object2.SetActive(false);
				}
				TextMeshPro component3 = this.motdTitle.GetComponent<TextMeshPro>();
				if (!this.textMeshPro.Contains(component3))
				{
					this.textMeshPro.Add(component3);
				}
				if (CustomBoardManager.motdTextDirty)
				{
					this.RebuildMotdText();
				}
				component3.richText = true;
				component3.SafeSetFontSize(100f);
				component3.SafeSetText(this.cachedMotdHeading);
				component3.SafeSetFontStyle(Main.activeFontStyle);
				component3.SafeSetFont(Main.activeFont);
				Main.FollowMenuSettings(component3, new float?(-4f));
				component3.SafeSetText(Main.FollowMenuSettings(component3.text, true, false));
				component3.color = Main.textColors[0].GetCurrentColor(0f);
				component3.overflowMode = TextOverflowModes.Overflow;
				if (this.motdText == null)
				{
					GameObject object3 = Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/motdBodyText");
					this.motdText = Object.Instantiate<GameObject>(object3, object3.transform.parent);
					object3.SetActive(false);
					this.motdText.GetComponent<PlayFabTitleDataTextDisplay>().enabled = false;
				}
				TextMeshPro component4 = this.motdText.GetComponent<TextMeshPro>();
				if (!this.textMeshPro.Contains(component4))
				{
					this.textMeshPro.Add(component4);
				}
				component4.richText = true;
				component4.SafeSetFontSize(100f);
				component4.color = Main.textColors[0].GetCurrentColor(0f);
				component4.SafeSetFontStyle(Main.activeFontStyle);
				component4.SafeSetFont(Main.activeFont);
				Main.FollowMenuSettings(component4, new float?(-4f));
				if (CustomBoardManager.motdTextDirty)
				{
					this.RebuildMotdText();
				}
				component4.SafeSetText(this.cachedMotdBody);
			}
			catch
			{
			}
			try
			{
				Color color = Main.textColors[0].GetCurrentColor(0f);
				if (!CustomBoardManager.CustomBoardsEnabled || !CustomBoardManager.CustomBoardTextEnabled)
				{
					color = Color.white;
				}
				foreach (TextMeshPro textMeshPro in this.textMeshPro)
				{
					if (textMeshPro.isActiveAndEnabled)
					{
						textMeshPro.color = color;
						if (CustomBoardManager.CustomBoardFonts)
						{
							if (this.archiveGorillaTagFont == null)
							{
								this.archiveGorillaTagFont = textMeshPro.font;
							}
							if (!CustomBoardManager.characterDistanceArchive.ContainsKey(textMeshPro))
							{
								CustomBoardManager.characterDistanceArchive[textMeshPro] = textMeshPro.characterSpacing;
							}
							textMeshPro.characterSpacing = 0f;
							textMeshPro.SafeSetFont(Main.activeFont);
							textMeshPro.SafeSetFontStyle(Main.activeFontStyle);
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x000A44B0 File Offset: 0x000A26B0
		public void SceneLoaded(Scene scene, LoadSceneMode mode)
		{
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x000A44B4 File Offset: 0x000A26B4
		public void CreateObjectBoard(string scene, string gameObject, Vector3? position = null, Vector3? rotation = null, Vector3? scale = null)
		{
			try
			{
				GameObject gameObject2;
				if (this.objectBoards.TryGetValue(scene, out gameObject2))
				{
					if (gameObject2 != null)
					{
						Object.Destroy(gameObject2);
					}
					this.objectBoards.Remove(scene);
				}
				GameObject gameObject3 = GameObject.CreatePrimitive(PrimitiveType.Plane);
				gameObject3.transform.parent = Main.GetObject(gameObject).transform;
				gameObject3.transform.localPosition = (position ?? new Vector3(-22.1964f, -34.9f, 0.57f));
				gameObject3.transform.localRotation = Quaternion.Euler(rotation ?? new Vector3(270f, 0f, 0f));
				gameObject3.transform.localScale = (scale ?? new Vector3(21.6f, 2.4f, 22f));
				Object.Destroy(gameObject3.GetComponent<Collider>());
				gameObject3.GetComponent<Renderer>().material = CustomBoardManager.BoardMaterial;
				this.objectBoards.Add(scene, gameObject3);
			}
			catch (Exception arg)
			{
				LogManager.LogError(string.Format("Failed to create object board for scene {0}: {1}", scene, arg));
			}
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x000A4630 File Offset: 0x000A2830
		// Note: this type is marked as 'beforefieldinit'.
		static CustomBoardManager()
		{
			Dictionary<string, CustomBoardManager.BoardInformation> dictionary = new Dictionary<string, CustomBoardManager.BoardInformation>();
			dictionary["Canyon2"] = new CustomBoardManager.BoardInformation("Canyon/CanyonScoreboardAnchor/GorillaScoreBoard", new Vector3(-24.5019f, -28.7746f, 0.1f), new Vector3(270f, 0f, 0f), new Vector3(21.5946f, 1f, 22.1782f));
			dictionary["Skyjungle"] = new CustomBoardManager.BoardInformation("skyjungle/UI/Scoreboard/GorillaScoreBoard", new Vector3(-21.2764f, -32.1928f, 0f), new Vector3(270.2987f, 0.2f, 359.9f), new Vector3(21.6f, 0.1f, 20.4909f));
			dictionary["Mountain"] = new CustomBoardManager.BoardInformation("Mountain/MountainScoreboardAnchor/GorillaScoreBoard", Vector3.zero, Vector3.zero, Vector3.one);
			dictionary["Metropolis"] = new CustomBoardManager.BoardInformation("MetroMain/ComputerArea/Scoreboard/GorillaScoreBoard", new Vector3(-25.1f, -31f, 0.1502f), new Vector3(270.1958f, 0.2086f, 0f), new Vector3(21f, 102.9727f, 21.4f));
			dictionary["Bayou"] = new CustomBoardManager.BoardInformation("BayouMain/ComputerArea/GorillaScoreBoardPhysical", new Vector3(-28.3419f, -26.851f, 0.3f), new Vector3(270f, 0f, 0f), new Vector3(21.3636f, 38f, 21f));
			dictionary["Beach"] = new CustomBoardManager.BoardInformation("BeachScoreboardAnchor/GorillaScoreBoard", new Vector3(-22.1964f, -33.7126f, 0.1f), new Vector3(270.056f, 0f, 0f), new Vector3(21.2f, 2f, 21.6f));
			dictionary["Cave"] = new CustomBoardManager.BoardInformation("Cave_Main_Prefab/CrystalCaveScoreboardAnchor/GorillaScoreBoard", new Vector3(-22.1964f, -33.7126f, 0.1f), new Vector3(270.056f, 0f, 0f), new Vector3(21.2f, 2f, 21.6f));
			dictionary["Rotating"] = new CustomBoardManager.BoardInformation("RotatingPermanentEntrance/UI (1)/RotatingScoreboard/RotatingScoreboardAnchor/GorillaScoreBoard", new Vector3(-22.1964f, -33.7126f, 0.1f), new Vector3(270.056f, 0f, 0f), new Vector3(21.2f, 2f, 21.6f));
			dictionary["MonkeBlocks"] = new CustomBoardManager.BoardInformation("Environment Objects/MonkeBlocksRoomPersistent/AtticScoreBoard/AtticScoreboardAnchor/GorillaScoreBoard", new Vector3(-22.1964f, -24.5091f, 0.57f), new Vector3(270.1856f, 0.1f, 0f), new Vector3(21.6f, 1.2f, 20.8f));
			dictionary["Basement"] = new CustomBoardManager.BoardInformation("Basement/BasementScoreboardAnchor/GorillaScoreBoard/", new Vector3(-22.1964f, -24.5091f, 0.57f), new Vector3(270.1856f, 0.1f, 0f), new Vector3(21.6f, 1.2f, 20.8f));
			dictionary["City"] = new CustomBoardManager.BoardInformation("City_Pretty/CosmeticsScoreboardAnchor/GorillaScoreBoard", new Vector3(-22.1964f, -34.9f, 0.57f), new Vector3(270f, 0f, 0f), new Vector3(21.6f, 2.4f, 22f));
			CustomBoardManager.BoardInformations = dictionary;
		}

		// Token: 0x0400063E RID: 1598
		public static CustomBoardManager instance;

		// Token: 0x0400063F RID: 1599
		private static bool _customBoardsEnabled = true;

		// Token: 0x04000640 RID: 1600
		private static readonly Dictionary<TextMeshPro, float> characterDistanceArchive = new Dictionary<TextMeshPro, float>();

		// Token: 0x04000641 RID: 1601
		private static bool _customBoardFonts;

		// Token: 0x04000642 RID: 1602
		private static Material _screenRed;

		// Token: 0x04000643 RID: 1603
		private static Material _screenBlack;

		// Token: 0x04000644 RID: 1604
		public static bool CustomBoardTextEnabled = true;

		// Token: 0x04000645 RID: 1605
		private static Material _boardMaterial = new Material(Shader.Find("GorillaTag/UberShader"));

		// Token: 0x04000646 RID: 1606
		public const int StumpLeaderboardIndex = 3;

		// Token: 0x04000647 RID: 1607
		public const int ForestLeaderboardIndex = 6;

		// Token: 0x04000648 RID: 1608
		public static bool motdTextDirty = true;

		// Token: 0x04000649 RID: 1609
		public static string motdTemplate = "You are using build {0}. This menu was created by Seralyth Reborn. This menu is completely free and open sourced, if you paid for this menu you have been scammed. There are a total of <b>{1}</b> mods on this menu. <color=red>SeralythReborn is not responsible for any bans using this menu.</color> If you get banned while using this, it's your responsibility.\n\nCurrent menu status: <b>Loading...</b>\nMade with <3 by the community.\n\n<alpha=128>{2} {0} {3}<alpha=255>";

		// Token: 0x0400064A RID: 1610
		public Material forestMaterial;

		// Token: 0x0400064B RID: 1611
		public Material stumpMaterial;

		// Token: 0x0400064C RID: 1612
		public GameObject motdTitle;

		// Token: 0x0400064D RID: 1613
		public GameObject motdText;

		// Token: 0x0400064E RID: 1614
		private TMP_FontAsset archiveGorillaTagFont;

		// Token: 0x0400064F RID: 1615
		private string cachedMotdHeading;

		// Token: 0x04000650 RID: 1616
		private string cachedMotdBody;

		// Token: 0x04000651 RID: 1617
		private bool hasFoundAllBoards;

		// Token: 0x04000652 RID: 1618
		public readonly Dictionary<string, GameObject> objectBoards = new Dictionary<string, GameObject>();

		// Token: 0x04000653 RID: 1619
		public List<GorillaNetworkJoinTrigger> triggers = new List<GorillaNetworkJoinTrigger>();

		// Token: 0x04000654 RID: 1620
		public readonly List<TextMeshPro> textMeshPro = new List<TextMeshPro>();

		// Token: 0x04000655 RID: 1621
		public GameObject computerMonitor;

		// Token: 0x04000656 RID: 1622
		private static readonly Dictionary<string, CustomBoardManager.BoardInformation> BoardInformations;

		// Token: 0x020002C8 RID: 712
		private readonly struct BoardInformation
		{
			// Token: 0x06001BE1 RID: 7137 RVA: 0x000D4834 File Offset: 0x000D2A34
			public BoardInformation(string path, Vector3 pos, Vector3 rot, Vector3 scale)
			{
				this.GameObjectPath = path;
				this.Position = pos;
				this.Rotation = rot;
				this.Scale = scale;
			}

			// Token: 0x04000E96 RID: 3734
			public readonly string GameObjectPath;

			// Token: 0x04000E97 RID: 3735
			public readonly Vector3 Position;

			// Token: 0x04000E98 RID: 3736
			public readonly Vector3 Rotation;

			// Token: 0x04000E99 RID: 3737
			public readonly Vector3 Scale;
		}
	}
}
