using System;

namespace SeralythReborn.Managers.DiscordRPC.Helper
{
	// Token: 0x02000100 RID: 256
	internal class BackoffDelay
	{
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x000B1527 File Offset: 0x000AF727
		// (set) Token: 0x06000DC4 RID: 3524 RVA: 0x000B152F File Offset: 0x000AF72F
		public int Maximum { get; private set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x000B1538 File Offset: 0x000AF738
		// (set) Token: 0x06000DC6 RID: 3526 RVA: 0x000B1540 File Offset: 0x000AF740
		public int Minimum { get; private set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x000B1549 File Offset: 0x000AF749
		public int Current
		{
			get
			{
				return this._current;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x000B1551 File Offset: 0x000AF751
		public int Fails
		{
			get
			{
				return this._fails;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x000B1559 File Offset: 0x000AF759
		// (set) Token: 0x06000DCA RID: 3530 RVA: 0x000B1561 File Offset: 0x000AF761
		public Random Random { get; set; }

		// Token: 0x06000DCB RID: 3531 RVA: 0x000B156A File Offset: 0x000AF76A
		private BackoffDelay()
		{
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x000B1572 File Offset: 0x000AF772
		public BackoffDelay(int min, int max) : this(min, max, new Random())
		{
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x000B1581 File Offset: 0x000AF781
		public BackoffDelay(int min, int max, Random random)
		{
			this.Minimum = min;
			this.Maximum = max;
			this._current = min;
			this._fails = 0;
			this.Random = random;
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x000B15AC File Offset: 0x000AF7AC
		public void Reset()
		{
			this._fails = 0;
			this._current = this.Minimum;
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x000B15C4 File Offset: 0x000AF7C4
		public int NextDelay()
		{
			this._fails++;
			double num = (double)((float)(this.Maximum - this.Minimum) / 100f);
			this._current = (int)Math.Floor(num * (double)this._fails) + this.Minimum;
			return Math.Min(Math.Max(this._current, this.Minimum), this.Maximum);
		}

		// Token: 0x040007AD RID: 1965
		private int _current;

		// Token: 0x040007AE RID: 1966
		private int _fails;
	}
}
