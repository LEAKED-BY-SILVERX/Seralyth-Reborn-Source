using System;
using SeralythReborn.Managers.DiscordRPC.Exceptions;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC
{
	// Token: 0x020000CE RID: 206
	[Serializable]
	public class Assets
	{
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000C3C RID: 3132 RVA: 0x000AD41C File Offset: 0x000AB61C
		// (set) Token: 0x06000C3D RID: 3133 RVA: 0x000AD424 File Offset: 0x000AB624
		[JsonProperty("large_image", NullValueHandling = 1)]
		public string LargeImageKey
		{
			get
			{
				return this._largeimagekey;
			}
			set
			{
				if (!BaseRichPresence.ValidateString(value, out this._largeimagekey, false, 256, null))
				{
					throw new StringOutOfRangeException(256);
				}
				this.LargeImageID = null;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x000AD44D File Offset: 0x000AB64D
		// (set) Token: 0x06000C3F RID: 3135 RVA: 0x000AD455 File Offset: 0x000AB655
		[JsonProperty("large_text", NullValueHandling = 1)]
		public string LargeImageText
		{
			get
			{
				return this._largeimagetext;
			}
			set
			{
				if (!BaseRichPresence.ValidateString(value, out this._largeimagetext, false, 128, null))
				{
					throw new StringOutOfRangeException(128);
				}
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x000AD477 File Offset: 0x000AB677
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x000AD47F File Offset: 0x000AB67F
		[JsonProperty("large_url", NullValueHandling = 1)]
		public string LargeImageUrl
		{
			get
			{
				return this._largeimageurl;
			}
			set
			{
				if (!BaseRichPresence.ValidateString(value, out this._largeimageurl, false, 256, null))
				{
					throw new StringOutOfRangeException(256);
				}
				if (!BaseRichPresence.ValidateUrl(this._largeimageurl))
				{
					throw new ArgumentException("Url must be a valid URI");
				}
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x000AD4B9 File Offset: 0x000AB6B9
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x000AD4C1 File Offset: 0x000AB6C1
		[JsonIgnore]
		public string LargeImageID { get; private set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000C44 RID: 3140 RVA: 0x000AD4CA File Offset: 0x000AB6CA
		// (set) Token: 0x06000C45 RID: 3141 RVA: 0x000AD4D2 File Offset: 0x000AB6D2
		[JsonIgnore]
		public bool IsLargeImageKeyExternal { get; private set; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x000AD4DB File Offset: 0x000AB6DB
		// (set) Token: 0x06000C47 RID: 3143 RVA: 0x000AD4E3 File Offset: 0x000AB6E3
		[JsonProperty("small_image", NullValueHandling = 1)]
		public string SmallImageKey
		{
			get
			{
				return this._smallimagekey;
			}
			set
			{
				if (!BaseRichPresence.ValidateString(value, out this._smallimagekey, false, 256, null))
				{
					throw new StringOutOfRangeException(256);
				}
				this.SmallImageID = null;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x000AD50C File Offset: 0x000AB70C
		// (set) Token: 0x06000C49 RID: 3145 RVA: 0x000AD514 File Offset: 0x000AB714
		[JsonProperty("small_text", NullValueHandling = 1)]
		public string SmallImageText
		{
			get
			{
				return this._smallimagetext;
			}
			set
			{
				if (!BaseRichPresence.ValidateString(value, out this._smallimagetext, false, 128, null))
				{
					throw new StringOutOfRangeException(128);
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x000AD536 File Offset: 0x000AB736
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x000AD53E File Offset: 0x000AB73E
		[JsonProperty("small_url", NullValueHandling = 1)]
		public string SmallImageUrl
		{
			get
			{
				return this._smallimageurl;
			}
			set
			{
				if (!BaseRichPresence.ValidateString(value, out this._smallimageurl, false, 256, null))
				{
					throw new StringOutOfRangeException(256);
				}
				if (!BaseRichPresence.ValidateUrl(this._smallimageurl))
				{
					throw new ArgumentException("Url must be a valid URI");
				}
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x000AD578 File Offset: 0x000AB778
		// (set) Token: 0x06000C4D RID: 3149 RVA: 0x000AD580 File Offset: 0x000AB780
		[JsonIgnore]
		public string SmallImageID { get; private set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000C4E RID: 3150 RVA: 0x000AD589 File Offset: 0x000AB789
		// (set) Token: 0x06000C4F RID: 3151 RVA: 0x000AD591 File Offset: 0x000AB791
		[JsonIgnore]
		public bool IsSmallImageKeyExternal { get; private set; }

		// Token: 0x06000C50 RID: 3152 RVA: 0x000AD59C File Offset: 0x000AB79C
		internal void Merge(Assets other)
		{
			this._smallimagetext = other._smallimagetext;
			this._smallimageurl = other._smallimageurl;
			this._largeimagetext = other._largeimagetext;
			this._largeimageurl = other._largeimageurl;
			string text = other._largeimagekey ?? "";
			ulong num;
			if (text.StartsWith("mp:external"))
			{
				this.IsLargeImageKeyExternal = true;
				this.LargeImageID = text;
			}
			else if (ulong.TryParse(text, out num))
			{
				this.IsLargeImageKeyExternal = false;
				this.LargeImageID = text;
			}
			else
			{
				this.IsLargeImageKeyExternal = false;
				this.LargeImageID = null;
				this._largeimagekey = text;
			}
			string text2 = other._smallimagekey ?? "";
			if (text2.StartsWith("mp:external"))
			{
				this.IsSmallImageKeyExternal = true;
				this.SmallImageID = text2;
				return;
			}
			if (ulong.TryParse(text2, out num))
			{
				this.IsSmallImageKeyExternal = false;
				this.SmallImageID = text2;
				return;
			}
			this.IsSmallImageKeyExternal = false;
			this.SmallImageID = null;
			this._smallimagekey = text2;
		}

		// Token: 0x040006E1 RID: 1761
		private const string EXTERNAL_KEY_PREFIX = "mp:external";

		// Token: 0x040006E2 RID: 1762
		private string _largeimagekey;

		// Token: 0x040006E3 RID: 1763
		private string _largeimagetext;

		// Token: 0x040006E4 RID: 1764
		private string _largeimageurl;

		// Token: 0x040006E7 RID: 1767
		private string _smallimagekey;

		// Token: 0x040006E8 RID: 1768
		private string _smallimagetext;

		// Token: 0x040006E9 RID: 1769
		private string _smallimageurl;
	}
}
