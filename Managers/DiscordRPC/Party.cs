using System;
using SeralythReborn.Managers.DiscordRPC.Helper;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC
{
	// Token: 0x020000D0 RID: 208
	[Serializable]
	public class Party
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x000AD709 File Offset: 0x000AB909
		// (set) Token: 0x06000C58 RID: 3160 RVA: 0x000AD711 File Offset: 0x000AB911
		[JsonProperty("id", NullValueHandling = 1)]
		public string ID
		{
			get
			{
				return this._partyid;
			}
			set
			{
				this._partyid = value.GetNullOrString();
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x000AD71F File Offset: 0x000AB91F
		// (set) Token: 0x06000C5A RID: 3162 RVA: 0x000AD727 File Offset: 0x000AB927
		[JsonIgnore]
		public int Size { get; set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x000AD730 File Offset: 0x000AB930
		// (set) Token: 0x06000C5C RID: 3164 RVA: 0x000AD738 File Offset: 0x000AB938
		[JsonIgnore]
		public int Max { get; set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x000AD741 File Offset: 0x000AB941
		// (set) Token: 0x06000C5E RID: 3166 RVA: 0x000AD749 File Offset: 0x000AB949
		[JsonProperty("privacy", NullValueHandling = 0, DefaultValueHandling = 0)]
		public Party.PrivacySetting Privacy { get; set; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x000AD754 File Offset: 0x000AB954
		// (set) Token: 0x06000C60 RID: 3168 RVA: 0x000AD787 File Offset: 0x000AB987
		[JsonProperty("size", NullValueHandling = 1)]
		private int[] _size
		{
			get
			{
				int num = Math.Max(1, this.Size);
				return new int[]
				{
					num,
					Math.Max(num, this.Max)
				};
			}
			set
			{
				if (value.Length != 2)
				{
					this.Size = 0;
					this.Max = 0;
					return;
				}
				this.Size = value[0];
				this.Max = value[1];
			}
		}

		// Token: 0x040006EE RID: 1774
		private string _partyid;

		// Token: 0x020002FF RID: 767
		public enum PrivacySetting
		{
			// Token: 0x04000F67 RID: 3943
			Private,
			// Token: 0x04000F68 RID: 3944
			Public
		}
	}
}
