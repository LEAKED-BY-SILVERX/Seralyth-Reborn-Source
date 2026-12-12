using System;
using System.Text;
using SeralythReborn.Managers.DiscordRPC.Exceptions;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC
{
	// Token: 0x020000CF RID: 207
	public class Button
	{
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x000AD697 File Offset: 0x000AB897
		// (set) Token: 0x06000C53 RID: 3155 RVA: 0x000AD69F File Offset: 0x000AB89F
		[JsonProperty("label")]
		public string Label
		{
			get
			{
				return this._label;
			}
			set
			{
				if (!BaseRichPresence.ValidateString(value, out this._label, true, 31, Encoding.UTF8))
				{
					throw new StringOutOfRangeException(31);
				}
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000C54 RID: 3156 RVA: 0x000AD6BF File Offset: 0x000AB8BF
		// (set) Token: 0x06000C55 RID: 3157 RVA: 0x000AD6C7 File Offset: 0x000AB8C7
		[JsonProperty("url")]
		public string Url
		{
			get
			{
				return this._url;
			}
			set
			{
				if (!BaseRichPresence.ValidateString(value, out this._url, false, 512, null))
				{
					throw new StringOutOfRangeException(512);
				}
				if (!BaseRichPresence.ValidateUrl(this._url))
				{
					throw new ArgumentException("Url must be a valid URI");
				}
			}
		}

		// Token: 0x040006EC RID: 1772
		private string _label;

		// Token: 0x040006ED RID: 1773
		private string _url;
	}
}
