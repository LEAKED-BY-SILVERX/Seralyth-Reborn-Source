using System;
using System.Collections.Generic;
using System.Linq;
using SeralythReborn.Extensions;
using SeralythReborn.Mods;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Managers
{
	// Token: 0x020000BD RID: 189
	public class BadgeManager : MonoBehaviour
	{
		// Token: 0x06000B1D RID: 2845 RVA: 0x000A337C File Offset: 0x000A157C
		public void Awake()
		{
			BadgeManager.instance = this;
		}

		// Token: 0x06000B1E RID: 2846 RVA: 0x000A3384 File Offset: 0x000A1584
		public static bool IsBadged(VRRig rig)
		{
			string text;
			if (rig == null)
			{
				text = null;
			}
			else
			{
				NetPlayer creator = rig.Creator;
				text = ((creator != null) ? creator.UserId : null);
			}
			string text2 = text;
			return !string.IsNullOrEmpty(text2) && BadgeManager.BadgeIds.ContainsKey(text2);
		}

		// Token: 0x06000B1F RID: 2847 RVA: 0x000A33BF File Offset: 0x000A15BF
		public static bool IsBadged(NetPlayer player)
		{
			return player != null && !string.IsNullOrEmpty(player.UserId) && BadgeManager.BadgeIds.ContainsKey(player.UserId);
		}

		// Token: 0x06000B20 RID: 2848 RVA: 0x000A33E3 File Offset: 0x000A15E3
		public static void BadgeNameTags()
		{
			BadgeManager.BadgesEnabled = true;
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x000A33EC File Offset: 0x000A15EC
		public static void DisableBadgeNameTags()
		{
			BadgeManager.BadgesEnabled = false;
			if (BadgeManager.instance == null)
			{
				return;
			}
			foreach (KeyValuePair<VRRig, GameObject> keyValuePair in BadgeManager.instance.badgePool)
			{
				if (keyValuePair.Value != null)
				{
					Object.Destroy(keyValuePair.Value);
				}
			}
			BadgeManager.instance.badgePool.Clear();
		}

		// Token: 0x06000B22 RID: 2850 RVA: 0x000A347C File Offset: 0x000A167C
		private void Update()
		{
			if (!BadgeManager.BadgesEnabled)
			{
				if (this.badgePool.Count > 0)
				{
					BadgeManager.DisableBadgeNameTags();
				}
				return;
			}
			if (!NetworkSystem.Instance.InRoom || Camera.main == null)
			{
				if (this.badgePool.Count > 0)
				{
					this.ClearAll();
				}
				return;
			}
			foreach (VRRig key in Enumerable.ToList<VRRig>(Enumerable.Select<KeyValuePair<VRRig, GameObject>, VRRig>(Enumerable.Where<KeyValuePair<VRRig, GameObject>>(this.badgePool, (KeyValuePair<VRRig, GameObject> pair) => pair.Value == null || !pair.Key.Active() || !BadgeManager.IsBadged(pair.Key)), (KeyValuePair<VRRig, GameObject> pair) => pair.Key)))
			{
				if (this.badgePool[key] != null)
				{
					Object.Destroy(this.badgePool[key]);
				}
				this.badgePool.Remove(key);
			}
			foreach (VRRig vrrig in VRRigExtensions.ActiveRigs)
			{
				if (BadgeManager.IsBadged(vrrig))
				{
					GameObject gameObject;
					if (!this.badgePool.TryGetValue(vrrig, out gameObject) || gameObject == null)
					{
						gameObject = this.BuildBadge(vrrig);
						if (gameObject == null)
						{
							continue;
						}
						this.badgePool[vrrig] = gameObject;
					}
					Transform nameTagTransform = Visuals.GetNameTagTransform(vrrig);
					float scaleFactor = vrrig.scaleFactor;
					gameObject.transform.position = Visuals.GetNameTagPosition(vrrig) + nameTagTransform.up * (0.35f * scaleFactor);
					gameObject.transform.localScale = new Vector3(0.45f * scaleFactor, 0.45f * scaleFactor, 0.45f * scaleFactor);
					gameObject.transform.LookAt(Camera.main.transform.position);
					gameObject.transform.Rotate(0f, 180f, 0f);
				}
			}
		}

		// Token: 0x06000B23 RID: 2851 RVA: 0x000A36AC File Offset: 0x000A18AC
		private GameObject BuildBadge(VRRig rig)
		{
			string text;
			if (rig == null)
			{
				text = null;
			}
			else
			{
				NetPlayer creator = rig.Creator;
				text = ((creator != null) ? creator.UserId : null);
			}
			string text2 = text;
			string url;
			if (string.IsNullOrEmpty(text2) || !BadgeManager.BadgeIds.TryGetValue(text2, out url))
			{
				return null;
			}
			Texture2D texture = this.GetTexture(text2, url);
			if (texture == null)
			{
				return null;
			}
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
			gameObject.name = "SeralythReborn_Badge";
			Collider component = gameObject.GetComponent<Collider>();
			if (component != null)
			{
				Object.Destroy(component);
			}
			Renderer component2 = gameObject.GetComponent<Renderer>();
			component2.material = this.GetMaterial();
			component2.material.mainTexture = texture;
			component2.material.color = Color.white;
			return gameObject;
		}

		// Token: 0x06000B24 RID: 2852 RVA: 0x000A3754 File Offset: 0x000A1954
		private Material GetMaterial()
		{
			if (this.badgeMaterial != null)
			{
				return this.badgeMaterial;
			}
			this.badgeMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
			this.badgeMaterial.SetFloat("_Surface", 1f);
			this.badgeMaterial.SetFloat("_Blend", 0f);
			this.badgeMaterial.SetFloat("_SrcBlend", 5f);
			this.badgeMaterial.SetFloat("_DstBlend", 10f);
			this.badgeMaterial.SetFloat("_ZWrite", 0f);
			this.badgeMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
			this.badgeMaterial.renderQueue = 3000;
			return this.badgeMaterial;
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x000A381C File Offset: 0x000A1A1C
		private Texture2D GetTexture(string userId, string url)
		{
			Texture2D texture2D;
			if (this.badgeTextures.TryGetValue(userId, out texture2D) && texture2D != null)
			{
				return texture2D;
			}
			Texture2D result;
			try
			{
				Texture2D texture2D2 = AssetUtilities.LoadTextureFromURL(url, "Images/Badge/" + userId + ".png");
				if (texture2D2 == null)
				{
					result = null;
				}
				else
				{
					this.badgeTextures[userId] = texture2D2;
					result = texture2D2;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x000A3890 File Offset: 0x000A1A90
		private void ClearAll()
		{
			foreach (GameObject gameObject in this.badgePool.Values)
			{
				if (gameObject != null)
				{
					Object.Destroy(gameObject);
				}
			}
			this.badgePool.Clear();
		}

		// Token: 0x04000634 RID: 1588
		public static BadgeManager instance = null;

		// Token: 0x04000635 RID: 1589
		public static readonly Dictionary<string, string> BadgeIds = new Dictionary<string, string>
		{
			{
				"EDDAE2957EA24879",
				"https://res.cloudinary.com/udtiwuqg/image/upload/f_auto,q_auto/608ab2ae0517f5000437ccbe"
			}
		};

		// Token: 0x04000636 RID: 1590
		public static readonly Dictionary<string, string> BadgeNames = new Dictionary<string, string>
		{
			{
				"EDDAE2957EA24879",
				"xrt"
			}
		};

		// Token: 0x04000637 RID: 1591
		public static bool BadgesEnabled = true;

		// Token: 0x04000638 RID: 1592
		private const float BadgeHeight = 0.35f;

		// Token: 0x04000639 RID: 1593
		private const float BadgeSize = 0.45f;

		// Token: 0x0400063A RID: 1594
		private Material badgeMaterial;

		// Token: 0x0400063B RID: 1595
		private readonly Dictionary<VRRig, GameObject> badgePool = new Dictionary<VRRig, GameObject>();

		// Token: 0x0400063C RID: 1596
		private readonly Dictionary<string, Texture2D> badgeTextures = new Dictionary<string, Texture2D>();
	}
}
