using System;
using SeralythReborn.Menu;
using SeralythReborn.Utilities;

namespace SeralythReborn.Extensions
{
	// Token: 0x0200011B RID: 283
	public static class StringExtensions
	{
		// Token: 0x06000E44 RID: 3652 RVA: 0x000B2683 File Offset: 0x000B0883
		public static string ClearTags(this string input)
		{
			return Main.NoRichtextTags(input, "");
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x000B2690 File Offset: 0x000B0890
		public static string ToTitleCase(this string input)
		{
			return Main.ToTitleCase(input);
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x000B2698 File Offset: 0x000B0898
		public static string Hash(this string input)
		{
			return Main.GetSHA256(input);
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x000B26A0 File Offset: 0x000B08A0
		public static string EnforceLength(this string str, int maxLength)
		{
			if (str.Length <= maxLength)
			{
				return str;
			}
			return str.Substring(0, maxLength);
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x000B26B5 File Offset: 0x000B08B5
		public static string Random(this string _, int length)
		{
			return RandomUtilities.RandomString(length);
		}
	}
}
