using System;
using SeralythReborn.Utilities;
using TMPro;
using UnityEngine;

namespace SeralythReborn.Extensions
{
	// Token: 0x0200011C RID: 284
	public static class TextMeshProExtensions
	{
		// Token: 0x06000E49 RID: 3657 RVA: 0x000B26BD File Offset: 0x000B08BD
		public static void SafeSetText(this TMP_Text tmp, string text)
		{
			if (tmp == null)
			{
				return;
			}
			if (tmp.text != text)
			{
				tmp.text = text;
			}
		}

		// Token: 0x06000E4A RID: 3658 RVA: 0x000B26DE File Offset: 0x000B08DE
		public static void SafeSetFont(this TMP_Text tmp, TMP_FontAsset font)
		{
			if (tmp == null)
			{
				return;
			}
			if (font == null)
			{
				return;
			}
			if (tmp.font == null || tmp.font.hashCode != font.hashCode)
			{
				tmp.font = font;
			}
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x000B271C File Offset: 0x000B091C
		public static void SafeSetFontSize(this TMP_Text tmp, float size)
		{
			if (tmp == null)
			{
				return;
			}
			if (Math.Abs(tmp.fontSize - size) > 0.01f)
			{
				tmp.fontSize = size;
			}
		}

		// Token: 0x06000E4C RID: 3660 RVA: 0x000B2743 File Offset: 0x000B0943
		public static void SafeSetFontStyle(this TMP_Text tmp, FontStyles style)
		{
			if (tmp == null)
			{
				return;
			}
			if (tmp.fontStyle != style)
			{
				tmp.fontStyle = style;
			}
		}

		// Token: 0x06000E4D RID: 3661 RVA: 0x000B275F File Offset: 0x000B095F
		public static void SafeSetCharacterSpacing(this TMP_Text tmp, float targetSpacing)
		{
			if (tmp == null)
			{
				return;
			}
			if (!Mathf.Approximately(tmp.characterSpacing, targetSpacing))
			{
				tmp.characterSpacing = targetSpacing;
			}
		}

		// Token: 0x06000E4E RID: 3662 RVA: 0x000B2780 File Offset: 0x000B0980
		public static void SafeSetWrappingMode(this TMP_Text tmp, TextWrappingModes mode)
		{
			if (tmp == null)
			{
				return;
			}
			if (tmp.textWrappingMode != mode)
			{
				tmp.textWrappingMode = mode;
			}
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x000B279C File Offset: 0x000B099C
		public static void SafeSetOverflowMode(this TMP_Text tmp, TextOverflowModes mode)
		{
			if (tmp == null)
			{
				return;
			}
			if (tmp.overflowMode != mode)
			{
				tmp.overflowMode = mode;
			}
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x000B27B8 File Offset: 0x000B09B8
		public static void SafeSetAlignment(this TMP_Text tmp, TextAlignmentOptions mode)
		{
			if (tmp == null)
			{
				return;
			}
			if (tmp.alignment != mode)
			{
				tmp.alignment = mode;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x000B27D4 File Offset: 0x000B09D4
		public static Shader TmpShader
		{
			get
			{
				if (TextMeshProExtensions._tmpShader == null)
				{
					TextMeshProExtensions._tmpShader = AssetUtilities.LoadAsset<Shader>("TMP_SDF-Mobile Overlay");
				}
				return TextMeshProExtensions._tmpShader;
			}
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x000B27F8 File Offset: 0x000B09F8
		public static void Chams(this TMP_Text tmp)
		{
			if (tmp == null)
			{
				return;
			}
			Material fontMaterial = tmp.fontMaterial;
			if (fontMaterial != null && fontMaterial.shader != TextMeshProExtensions.TmpShader)
			{
				fontMaterial.shader = TextMeshProExtensions.TmpShader;
			}
		}

		// Token: 0x040007B6 RID: 1974
		private static Shader _tmpShader;
	}
}
