using System;
using System.Linq;
using SeralythReborn.Extensions;
using SeralythReborn.Menu;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Classes.Menu
{
	// Token: 0x0200012C RID: 300
	public class ExtGradient
	{
		// Token: 0x06000EB9 RID: 3769 RVA: 0x000B42B7 File Offset: 0x000B24B7
		public static GradientColorKey[] GetSolidGradient(Color color)
		{
			return new GradientColorKey[]
			{
				new GradientColorKey(color, 0f),
				new GradientColorKey(color, 1f)
			};
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x000B42E3 File Offset: 0x000B24E3
		public static GradientColorKey[] GetSimpleGradient(Color a, Color b)
		{
			return new GradientColorKey[]
			{
				new GradientColorKey(a, 0f),
				new GradientColorKey(b, 0.5f),
				new GradientColorKey(a, 1f)
			};
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x000B4324 File Offset: 0x000B2524
		public Color GetColor(int index)
		{
			if (this.rainbow)
			{
				return Color.HSVToRGB((Time.time + (float)(index / 8)) % 1f, 1f, 1f);
			}
			if (this.pastelRainbow)
			{
				return Color.HSVToRGB(Time.time + (float)(index / 8), 0.3f, 1f);
			}
			if (this.epileptic)
			{
				return RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue);
			}
			if (this.copyRigColor)
			{
				return VRRig.LocalRig.GetColor();
			}
			if (this.transparent)
			{
				Color color = this.colors[index].color;
				color.a = 0f;
				return color;
			}
			if (this.customColor == null)
			{
				return this.colors[index].color;
			}
			Func<Color> func = this.customColor;
			if (func == null)
			{
				return Color.magenta;
			}
			return func();
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x000B4400 File Offset: 0x000B2600
		public void SetColor(int index, Color color, bool setMirror = true)
		{
			this.rainbow = false;
			this.pastelRainbow = false;
			this.epileptic = false;
			this.copyRigColor = false;
			this.customColor = null;
			if (this.colors.Length <= 2)
			{
				Color color2 = this.colors[0].color;
				GradientColorKey[] array = this.colors;
				this.colors = ExtGradient.GetSimpleGradient(color2, array[array.Length - 1].color);
			}
			if (setMirror && index == 0)
			{
				this.colors[0].color = color;
				GradientColorKey[] array2 = this.colors;
				array2[array2.Length - 1].color = color;
				return;
			}
			this.colors[index].color = color;
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x000B44B0 File Offset: 0x000B26B0
		public void SetColors(Color color)
		{
			this.rainbow = false;
			this.pastelRainbow = false;
			this.epileptic = false;
			this.copyRigColor = false;
			this.customColor = null;
			for (int i = 0; i < this.colors.Length; i++)
			{
				this.colors[i].color = color;
			}
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x000B4508 File Offset: 0x000B2708
		public Color GetColorTime(float time)
		{
			if (ExtGradient.getColorGradient == null)
			{
				ExtGradient.getColorGradient = new Gradient();
			}
			if (this.rainbow)
			{
				return Color.HSVToRGB(time, 1f, 1f);
			}
			if (this.pastelRainbow)
			{
				return Color.HSVToRGB(time, 0.3f, 1f);
			}
			if (this.epileptic)
			{
				return RandomUtilities.RandomColor(byte.MaxValue, byte.MaxValue);
			}
			if (this.copyRigColor)
			{
				return VRRig.LocalRig.GetColor();
			}
			if (this.transparent)
			{
				Color result = ExtGradient.getColorGradient.Evaluate(time);
				result.a = 0f;
				return result;
			}
			if (this.customColor == null)
			{
				ExtGradient.getColorGradient.colorKeys = this.colors;
				return ExtGradient.getColorGradient.Evaluate(time);
			}
			Func<Color> func = this.customColor;
			if (func == null)
			{
				return Color.magenta;
			}
			return func();
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x000B45DE File Offset: 0x000B27DE
		public Color GetCurrentColor(float offset = 0f)
		{
			return this.GetColorTime((offset + Time.time / (Main.slowFadeColors ? 10f : 2f)) % 1f);
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x000B4608 File Offset: 0x000B2808
		public bool IsFlat()
		{
			if (this.rainbow || this.pastelRainbow || this.epileptic || this.copyRigColor || this.colors.Length == 0)
			{
				return false;
			}
			Color color = this.colors[0].color;
			for (int i = 1; i < this.colors.Length; i++)
			{
				if (this.colors[i].color != color)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x000B4684 File Offset: 0x000B2884
		public ExtGradient Clone()
		{
			ExtGradient extGradient = new ExtGradient();
			extGradient.rainbow = this.rainbow;
			extGradient.pastelRainbow = this.pastelRainbow;
			extGradient.epileptic = this.epileptic;
			extGradient.copyRigColor = this.copyRigColor;
			extGradient.customColor = this.customColor;
			extGradient.colors = Enumerable.ToArray<GradientColorKey>(Enumerable.Select<GradientColorKey, GradientColorKey>(this.colors, (GradientColorKey c) => new GradientColorKey(c.color, c.time)));
			return extGradient;
		}

		// Token: 0x04000805 RID: 2053
		public GradientColorKey[] colors = ExtGradient.GetSolidGradient(Color.magenta);

		// Token: 0x04000806 RID: 2054
		private static Gradient getColorGradient;

		// Token: 0x04000807 RID: 2055
		public bool rainbow;

		// Token: 0x04000808 RID: 2056
		public bool pastelRainbow;

		// Token: 0x04000809 RID: 2057
		public bool epileptic;

		// Token: 0x0400080A RID: 2058
		public bool copyRigColor;

		// Token: 0x0400080B RID: 2059
		public bool transparent;

		// Token: 0x0400080C RID: 2060
		public Func<Color> customColor;
	}
}
