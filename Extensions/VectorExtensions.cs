using System;
using SeralythReborn.Utilities;
using UnityEngine;

namespace SeralythReborn.Extensions
{
	// Token: 0x0200011D RID: 285
	public static class VectorExtensions
	{
		// Token: 0x06000E53 RID: 3667 RVA: 0x000B283C File Offset: 0x000B0A3C
		public static float Distance(this Vector3 point, Vector3 to)
		{
			return Vector3.Distance(point, to);
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x000B2845 File Offset: 0x000B0A45
		public static Vector3 Lerp(this Vector3 a, Vector3 b, float t)
		{
			return Vector3.Lerp(a, b, t);
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x000B284F File Offset: 0x000B0A4F
		public static Vector3 XyZ(this Vector3 a)
		{
			return new Vector3(a.x, Mathf.Max(a.y, 0f), a.z);
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x000B2872 File Offset: 0x000B0A72
		public static long Pack(this Vector3 vec)
		{
			return BitPackUtils.PackWorldPosForNetwork(vec);
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x000B287A File Offset: 0x000B0A7A
		public static Vector3 Random(this Vector3 _, float power = 1f)
		{
			return RandomUtilities.RandomVector3(power);
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x000B2882 File Offset: 0x000B0A82
		public static Vector3 ClampMagnitude(this Vector3 vec, float magnitude)
		{
			return Vector3.ClampMagnitude(vec, magnitude);
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x000B288C File Offset: 0x000B0A8C
		public static Vector3 ClampSqrMagnitude(this Vector3 vec, float sqrMagnitude)
		{
			float sqrMagnitude2 = vec.sqrMagnitude;
			if (sqrMagnitude2 <= sqrMagnitude || sqrMagnitude2 <= 0f)
			{
				return vec;
			}
			float d = MathF.Sqrt(sqrMagnitude / sqrMagnitude2);
			vec *= d;
			return vec;
		}
	}
}
