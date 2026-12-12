using System;
using UnityEngine;

namespace SeralythReborn.Utilities
{
	// Token: 0x02000035 RID: 53
	public class RandomUtilities
	{
		// Token: 0x060001A8 RID: 424 RVA: 0x0000F475 File Offset: 0x0000D675
		public static Vector3 RandomVector3(float range = 1f)
		{
			return new Vector3(Random.Range(-range, range), Random.Range(-range, range), Random.Range(-range, range));
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000F494 File Offset: 0x0000D694
		public static Quaternion RandomQuaternion(float range = 360f)
		{
			return Quaternion.Euler(Random.Range(0f, range), Random.Range(0f, range), Random.Range(0f, range));
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000F4BC File Offset: 0x0000D6BC
		public static Color RandomColor(byte range = 255, byte alpha = 255)
		{
			return new Color32((byte)Random.Range(0, (int)range), (byte)Random.Range(0, (int)range), (byte)Random.Range(0, (int)range), alpha);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000F4E4 File Offset: 0x0000D6E4
		public static string RandomString(int length = 4)
		{
			string text = "";
			for (int i = 0; i < length; i++)
			{
				int num = Random.Range(0, 36);
				text += ((num < 26) ? ((char)(65 + num)) : ((char)(48 + (num - 26)))).ToString();
			}
			return text;
		}
	}
}
