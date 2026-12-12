using System;
using HarmonyLib;
using SeralythReborn.Menu;
using UnityEngine;

namespace SeralythReborn.Patches.Menu
{
	// Token: 0x0200008D RID: 141
	[HarmonyPatch(typeof(GameObject), "CreatePrimitive")]
	public class ShaderFix
	{
		// Token: 0x0600028D RID: 653 RVA: 0x0001246C File Offset: 0x0001066C
		private static void Postfix(GameObject __result)
		{
			if (Main.crystallizeMenu && Main.CrystalMaterial != null)
			{
				__result.GetComponent<Renderer>().material = Main.CrystalMaterial;
			}
			else if (Main.transparentMenu)
			{
				Material material = __result.GetComponent<Renderer>().material;
				material.shader = Shader.Find(Main.shinyMenu ? "Universal Render Pipeline/Lit" : "Universal Render Pipeline/Unlit");
				material.SetFloat("_Surface", 1f);
				material.SetFloat("_Blend", 0f);
				material.SetFloat("_SrcBlend", 5f);
				material.SetFloat("_DstBlend", 10f);
				material.SetFloat("_ZWrite", 0f);
				material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
				material.renderQueue = 3000;
			}
			else
			{
				__result.GetComponent<Renderer>().material.shader = Shader.Find(Main.shinyMenu ? "Universal Render Pipeline/Lit" : "GorillaTag/UberShader");
			}
			__result.GetComponent<Renderer>().material.color = Main.backgroundColor.GetColor(0);
		}
	}
}
