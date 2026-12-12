using System;
using System.Text;
using SeralythReborn.Managers.DiscordRPC.Exceptions;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC
{
	// Token: 0x020000D4 RID: 212
	[Serializable]
	public class Secrets
	{
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x000AE349 File Offset: 0x000AC549
		// (set) Token: 0x06000C99 RID: 3225 RVA: 0x000AE351 File Offset: 0x000AC551
		[JsonProperty("join", NullValueHandling = 1)]
		public string Join
		{
			get
			{
				return this._joinSecret;
			}
			set
			{
				if (!BaseRichPresence.ValidateString(value, out this._joinSecret, false, 128, null))
				{
					throw new StringOutOfRangeException(128);
				}
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x000AE373 File Offset: 0x000AC573
		// (set) Token: 0x06000C9B RID: 3227 RVA: 0x000AE37B File Offset: 0x000AC57B
		[Obsolete("Property name is redundant and replaced with Join.")]
		[JsonIgnore]
		public string JoinSecret
		{
			get
			{
				return this.Join;
			}
			set
			{
				this.Join = value;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000C9C RID: 3228 RVA: 0x000AE384 File Offset: 0x000AC584
		// (set) Token: 0x06000C9D RID: 3229 RVA: 0x000AE38C File Offset: 0x000AC58C
		[Obsolete("Spectating is no longer supported by Discord.")]
		[JsonIgnore]
		public string SpectateSecret { get; set; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x000AE395 File Offset: 0x000AC595
		public static Encoding Encoding
		{
			get
			{
				return Encoding.UTF8;
			}
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x000AE39C File Offset: 0x000AC59C
		public static string CreateSecret(Random random, int length = 128)
		{
			if (length < 1 || length > 128)
			{
				throw new ArgumentOutOfRangeException("length", "Secret length must be between 1 and 128 characters.");
			}
			byte[] array = new byte[length];
			random.NextBytes(array);
			return Secrets.Encoding.GetString(array);
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x000AE3E0 File Offset: 0x000AC5E0
		public static string CreateFriendlySecret(Random random, int length = 128)
		{
			if (length < 1 || length > 128)
			{
				throw new ArgumentOutOfRangeException("length", "Secret length must be between 1 and 128 characters.");
			}
			string text = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < length; i++)
			{
				stringBuilder.Append(text[random.Next(text.Length)]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040006FF RID: 1791
		[Obsolete("This feature has been deprecated my Mason in issue #152 on the offical library. Was originally used as a Notify Me feature, it has been replaced with Join / Spectate.", true)]
		[JsonIgnore]
		public string MatchSecret;

		// Token: 0x04000700 RID: 1792
		private string _joinSecret;

		// Token: 0x04000702 RID: 1794
		public const int SecretLength = 128;
	}
}
