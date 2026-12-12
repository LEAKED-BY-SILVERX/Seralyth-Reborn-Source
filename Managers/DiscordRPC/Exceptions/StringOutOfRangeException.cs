using System;

namespace SeralythReborn.Managers.DiscordRPC.Exceptions
{
	// Token: 0x02000105 RID: 261
	public class StringOutOfRangeException : Exception
	{
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x000B173B File Offset: 0x000AF93B
		// (set) Token: 0x06000DD9 RID: 3545 RVA: 0x000B1743 File Offset: 0x000AF943
		public int MaximumLength { get; private set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x000B174C File Offset: 0x000AF94C
		// (set) Token: 0x06000DDB RID: 3547 RVA: 0x000B1754 File Offset: 0x000AF954
		public int MinimumLength { get; private set; }

		// Token: 0x06000DDC RID: 3548 RVA: 0x000B175D File Offset: 0x000AF95D
		internal StringOutOfRangeException(string message, int min, int max) : base(message)
		{
			this.MinimumLength = min;
			this.MaximumLength = max;
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x000B1774 File Offset: 0x000AF974
		internal StringOutOfRangeException(int minumum, int max) : this(string.Format("Length of string is out of range. Expected a value between {0} and {1}", minumum, max), minumum, max)
		{
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x000B1794 File Offset: 0x000AF994
		internal StringOutOfRangeException(int max) : this(string.Format("Length of string is out of range. Expected a value with a maximum length of {0}", max), 0, max)
		{
		}
	}
}
