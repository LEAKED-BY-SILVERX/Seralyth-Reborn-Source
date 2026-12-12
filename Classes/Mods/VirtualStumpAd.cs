using System;
using GorillaExtensions;
using SeralythReborn.Menu;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

namespace SeralythReborn.Classes.Mods
{
	// Token: 0x02000125 RID: 293
	public class VirtualStumpAd : MonoBehaviour
	{
		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x000B340F File Offset: 0x000B160F
		// (set) Token: 0x06000E93 RID: 3731 RVA: 0x000B3416 File Offset: 0x000B1616
		public static VirtualStumpAd Instance { get; private set; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x000B341E File Offset: 0x000B161E
		// (set) Token: 0x06000E95 RID: 3733 RVA: 0x000B3425 File Offset: 0x000B1625
		public static SpriteRenderer SpriteRenderer { get; private set; }

		// Token: 0x06000E96 RID: 3734 RVA: 0x000B342D File Offset: 0x000B162D
		private void Awake()
		{
			VirtualStumpAd.Instance = this;
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x000B3438 File Offset: 0x000B1638
		private void OnDisable()
		{
			this.hasSetupFeaturedMapVideo = false;
			VirtualStumpAd.MapInfoText.GetComponent<TextMeshPro>().text = this.oldText;
			VirtualStumpAd.MapInfoText.SetActive(false);
			VirtualStumpAd.LoadingText.SetActive(true);
			foreach (object obj in VirtualStumpAd.DisplayTextObj.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.name.ToLower().EndsWith("tmp"))
				{
					transform.gameObject.SetActive(!transform.gameObject.activeSelf);
				}
			}
			Transform transform2 = VirtualStumpAd.FeaturedMaps.transform.Find("FeaturedMapImage");
			GameObject gameObject = (transform2 != null) ? transform2.gameObject : null;
			if (gameObject == null)
			{
				return;
			}
			Object.Destroy(gameObject.GetOrAddComponent<MeshFilter>());
			Object.Destroy(gameObject.GetOrAddComponent<MeshRenderer>());
			gameObject.transform.localScale = this.oldLocalScale;
			Object.Destroy(gameObject.GetOrAddComponent<VideoPlayer>());
			this.ApplySpriteRenderer(gameObject);
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x000B3554 File Offset: 0x000B1754
		private void Update()
		{
			if (this.hasSetupFeaturedMapVideo && !this.videoPlayer.isPlaying && this.videoPlayer.enabled)
			{
				if (!this.videoPlayer.isLooping)
				{
					this.videoPlayer.isLooping = true;
				}
				this.videoPlayer.Play();
			}
			if (this.hasSetupFeaturedMapVideo)
			{
				return;
			}
			VirtualStumpAd.LoadingText = Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/LoadingText");
			VirtualStumpAd.MapInfoText = Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/MapInfo_TMP");
			VirtualStumpAd.FeaturedMaps = Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/ModIOFeaturedMapsDisplay");
			VirtualStumpAd.DisplayTextObj = Main.GetObject("Environment Objects/LocalObjects_Prefab/TreeRoom/ModIOFeaturedMapsDisplay/DisplayText");
			if (VirtualStumpAd.DisplayTextObj != null)
			{
				foreach (object obj in VirtualStumpAd.DisplayTextObj.transform)
				{
					Transform transform = (Transform)obj;
					if (transform.name.ToLower().EndsWith("tmp"))
					{
						transform.gameObject.SetActive(!transform.gameObject.activeSelf);
					}
				}
			}
			if (VirtualStumpAd.MapInfoText == null || VirtualStumpAd.FeaturedMaps == null)
			{
				return;
			}
			try
			{
				TextMeshPro component = VirtualStumpAd.MapInfoText.GetComponent<TextMeshPro>();
				if (component != null)
				{
					this.oldText = component.text;
					component.text = "<b><color=#7C00FA>Seralyth Reborn</color></b>";
					VirtualStumpAd.MapInfoText.SetActive(true);
				}
				GameObject loadingText = VirtualStumpAd.LoadingText;
				if (loadingText != null)
				{
					loadingText.SetActive(false);
				}
				Transform transform2 = VirtualStumpAd.FeaturedMaps.transform.Find("FeaturedMapImage");
				GameObject gameObject = (transform2 != null) ? transform2.gameObject : null;
				if (!(gameObject == null))
				{
					this.CacheAndRemoveSpriteRenderer(gameObject);
					gameObject.GetOrAddComponent<MeshFilter>().mesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
					MeshRenderer orAddComponent = gameObject.GetOrAddComponent<MeshRenderer>();
					Material material = new Material(Shader.Find("Unlit/Texture"));
					orAddComponent.material = material;
					this.videoPlayer = gameObject.GetOrAddComponent<VideoPlayer>();
					this.videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
					this.videoPlayer.url = "https://raw.githubusercontent.com/Seralyth/Seralyth-Menu/master/Resources/Server/Videos/vstump-video.mp4";
					RenderTexture renderTexture = new RenderTexture(512, 512, 0);
					this.videoPlayer.targetTexture = renderTexture;
					orAddComponent.material.mainTexture = renderTexture;
					if (this.oldLocalScale == Vector3.zero)
					{
						this.oldLocalScale = gameObject.transform.localScale;
					}
					gameObject.transform.localScale = new Vector3(0.845f, 0.445f, 1f);
					this.videoPlayer.isLooping = true;
					this.videoPlayer.Play();
					gameObject.SetActive(true);
					this.hasSetupFeaturedMapVideo = true;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x000B382C File Offset: 0x000B1A2C
		private void CacheAndRemoveSpriteRenderer(GameObject target)
		{
			VirtualStumpAd.SpriteRenderer = target.GetComponent<SpriteRenderer>();
			if (VirtualStumpAd.SpriteRenderer == null)
			{
				return;
			}
			this.cachedSpriteRendererData = new SpriteRendererData
			{
				Sprite = VirtualStumpAd.SpriteRenderer.sprite,
				Material = VirtualStumpAd.SpriteRenderer.material,
				Color = VirtualStumpAd.SpriteRenderer.color,
				SortingLayerID = VirtualStumpAd.SpriteRenderer.sortingLayerID,
				SortingOrder = VirtualStumpAd.SpriteRenderer.sortingOrder,
				FlipX = VirtualStumpAd.SpriteRenderer.flipX,
				FlipY = VirtualStumpAd.SpriteRenderer.flipY,
				DrawMode = VirtualStumpAd.SpriteRenderer.drawMode,
				Size = VirtualStumpAd.SpriteRenderer.size
			};
			Object.Destroy(VirtualStumpAd.SpriteRenderer);
		}

		// Token: 0x06000E9A RID: 3738 RVA: 0x000B38F8 File Offset: 0x000B1AF8
		private void ApplySpriteRenderer(GameObject target)
		{
			if (this.cachedSpriteRendererData == null)
			{
				return;
			}
			VirtualStumpAd.SpriteRenderer = target.AddComponent<SpriteRenderer>();
			VirtualStumpAd.SpriteRenderer.sprite = this.cachedSpriteRendererData.Sprite;
			VirtualStumpAd.SpriteRenderer.material = this.cachedSpriteRendererData.Material;
			VirtualStumpAd.SpriteRenderer.color = this.cachedSpriteRendererData.Color;
			VirtualStumpAd.SpriteRenderer.sortingLayerID = this.cachedSpriteRendererData.SortingLayerID;
			VirtualStumpAd.SpriteRenderer.sortingOrder = this.cachedSpriteRendererData.SortingOrder;
			VirtualStumpAd.SpriteRenderer.flipX = this.cachedSpriteRendererData.FlipX;
			VirtualStumpAd.SpriteRenderer.flipY = this.cachedSpriteRendererData.FlipY;
			VirtualStumpAd.SpriteRenderer.drawMode = this.cachedSpriteRendererData.DrawMode;
			VirtualStumpAd.SpriteRenderer.size = this.cachedSpriteRendererData.Size;
		}

		// Token: 0x040007C8 RID: 1992
		private bool hasSetupFeaturedMapVideo;

		// Token: 0x040007C9 RID: 1993
		private VideoPlayer videoPlayer;

		// Token: 0x040007CA RID: 1994
		public static GameObject LoadingText;

		// Token: 0x040007CB RID: 1995
		public static GameObject MapInfoText;

		// Token: 0x040007CC RID: 1996
		public static GameObject FeaturedMaps;

		// Token: 0x040007CD RID: 1997
		public static GameObject DisplayTextObj;

		// Token: 0x040007CE RID: 1998
		private Vector3 oldLocalScale = Vector3.zero;

		// Token: 0x040007CF RID: 1999
		private string oldText = "";

		// Token: 0x040007D0 RID: 2000
		private SpriteRendererData cachedSpriteRendererData;
	}
}
