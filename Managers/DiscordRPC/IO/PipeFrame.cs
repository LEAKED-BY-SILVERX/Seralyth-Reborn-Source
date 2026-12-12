using System;
using System.IO;
using System.Text;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC.IO
{
	// Token: 0x020000FE RID: 254
	public struct PipeFrame : IEquatable<PipeFrame>
	{
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x000B1208 File Offset: 0x000AF408
		// (set) Token: 0x06000DAA RID: 3498 RVA: 0x000B1210 File Offset: 0x000AF410
		public Opcode Opcode { readonly get; set; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000DAB RID: 3499 RVA: 0x000B1219 File Offset: 0x000AF419
		public uint Length
		{
			get
			{
				return (uint)this.Data.Length;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x000B1223 File Offset: 0x000AF423
		// (set) Token: 0x06000DAD RID: 3501 RVA: 0x000B122B File Offset: 0x000AF42B
		public byte[] Data { readonly get; set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x000B1234 File Offset: 0x000AF434
		// (set) Token: 0x06000DAF RID: 3503 RVA: 0x000B123C File Offset: 0x000AF43C
		public string Message
		{
			get
			{
				return this.GetMessage();
			}
			set
			{
				this.SetMessage(value);
			}
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x000B1245 File Offset: 0x000AF445
		public PipeFrame(Opcode opcode, object data)
		{
			this.Opcode = opcode;
			this.Data = null;
			this.SetObject(data);
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x000B125C File Offset: 0x000AF45C
		public Encoding MessageEncoding
		{
			get
			{
				return Encoding.UTF8;
			}
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x000B1263 File Offset: 0x000AF463
		private void SetMessage(string str)
		{
			this.Data = this.MessageEncoding.GetBytes(str);
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x000B1277 File Offset: 0x000AF477
		private string GetMessage()
		{
			return this.MessageEncoding.GetString(this.Data);
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x000B128C File Offset: 0x000AF48C
		public void SetObject(object obj)
		{
			string message = JsonConvert.SerializeObject(obj);
			this.SetMessage(message);
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x000B12A7 File Offset: 0x000AF4A7
		public void SetObject(Opcode opcode, object obj)
		{
			this.Opcode = opcode;
			this.SetObject(obj);
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x000B12B7 File Offset: 0x000AF4B7
		public T GetObject<T>()
		{
			return JsonConvert.DeserializeObject<T>(this.GetMessage());
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x000B12C4 File Offset: 0x000AF4C4
		public bool ReadStream(Stream stream)
		{
			uint opcode;
			if (!this.TryReadUInt32(stream, out opcode))
			{
				return false;
			}
			uint num;
			if (!this.TryReadUInt32(stream, out num))
			{
				return false;
			}
			uint num2 = num;
			bool result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				uint num3 = (uint)this.Min(2048, num);
				byte[] array = new byte[num3];
				int count;
				while ((count = stream.Read(array, 0, this.Min(array.Length, num2))) > 0)
				{
					num2 -= num3;
					memoryStream.Write(array, 0, count);
				}
				byte[] array2 = memoryStream.ToArray();
				if ((long)array2.Length != (long)((ulong)num))
				{
					result = false;
				}
				else
				{
					this.Opcode = (Opcode)opcode;
					this.Data = array2;
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x000B137C File Offset: 0x000AF57C
		private int Min(int a, uint b)
		{
			if ((ulong)b < (ulong)((long)a))
			{
				return (int)b;
			}
			return a;
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x000B1388 File Offset: 0x000AF588
		private bool TryReadUInt32(Stream stream, out uint value)
		{
			byte[] array = new byte[4];
			if (stream.Read(array, 0, array.Length) != 4)
			{
				value = 0U;
				return false;
			}
			value = BitConverter.ToUInt32(array, 0);
			return true;
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x000B13BC File Offset: 0x000AF5BC
		public void WriteStream(Stream stream)
		{
			byte[] bytes = BitConverter.GetBytes((uint)this.Opcode);
			byte[] bytes2 = BitConverter.GetBytes(this.Length);
			byte[] array = new byte[bytes.Length + bytes2.Length + this.Data.Length];
			bytes.CopyTo(array, 0);
			bytes2.CopyTo(array, bytes.Length);
			this.Data.CopyTo(array, bytes.Length + bytes2.Length);
			stream.Write(array, 0, array.Length);
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x000B1427 File Offset: 0x000AF627
		public bool Equals(PipeFrame other)
		{
			return this.Opcode == other.Opcode && this.Length == other.Length && this.Data == other.Data;
		}

		// Token: 0x040007A5 RID: 1957
		public static readonly int MAX_SIZE = 16384;
	}
}
