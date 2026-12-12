using System;
using System.Linq;
using System.Text;

namespace SeralythReborn.Managers.DiscordRPC.Helper
{
	// Token: 0x02000101 RID: 257
	public static class StringTools
	{
		// Token: 0x06000DD0 RID: 3536 RVA: 0x000B162D File Offset: 0x000AF82D
		public static string GetNullOrString(this string str)
		{
			if (str.Length != 0 && !string.IsNullOrEmpty(str.Trim()))
			{
				return str;
			}
			return null;
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x000B1647 File Offset: 0x000AF847
		public static bool WithinLength(this string str, int bytes)
		{
			return str.WithinLength(bytes, Encoding.UTF8);
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x000B1655 File Offset: 0x000AF855
		public static bool WithinLength(this string str, int bytes, Encoding encoding)
		{
			return encoding.GetByteCount(str) <= bytes;
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x000B1664 File Offset: 0x000AF864
		public static string ToCamelCase(this string str)
		{
			if (str != null)
			{
				return Enumerable.Aggregate<string, string>(Enumerable.Select<string, string>(str.ToLowerInvariant().Split(new string[]
				{
					"_",
					" "
				}, StringSplitOptions.RemoveEmptyEntries), (string s) => char.ToUpper(s[0]).ToString() + s.Substring(1, s.Length - 1)), string.Empty, (string s1, string s2) => s1 + s2);
			}
			return null;
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x000B16E5 File Offset: 0x000AF8E5
		public static string ToSnakeCase(this string str)
		{
			if (str == null)
			{
				return null;
			}
			return string.Concat(Enumerable.ToArray<string>(Enumerable.Select<char, string>(str, delegate(char x, int i)
			{
				if (i <= 0 || !char.IsUpper(x))
				{
					return x.ToString();
				}
				return "_" + x.ToString();
			}))).ToUpperInvariant();
		}
	}
}
