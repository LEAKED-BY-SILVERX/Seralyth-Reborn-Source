using System;
using UnityEngine;

namespace SeralythReborn.Extensions
{
	// Token: 0x02000119 RID: 281
	public static class QuaternionExtensions
	{
		// Token: 0x06000E41 RID: 3649 RVA: 0x000B2568 File Offset: 0x000B0768
		public static Quaternion Lerp(this Quaternion a, Quaternion b, float t)
		{
			return Quaternion.Lerp(a, b, t);
		}
	}
}
