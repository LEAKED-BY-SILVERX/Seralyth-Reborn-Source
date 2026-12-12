using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SeralythReborn.Classes.Menu;

namespace SeralythReborn.Mods.CustomMaps.Maps
{
	// Token: 0x020000B6 RID: 182
	public class MiningSimulator : CustomMap
	{
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x000727D3 File Offset: 0x000709D3
		public override long MapID
		{
			get
			{
				return 4977315L;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x000727DC File Offset: 0x000709DC
		public override ButtonInfo[] Buttons
		{
			get
			{
				ButtonInfo[] array = new ButtonInfo[3];
				int num = 0;
				ButtonInfo buttonInfo = new ButtonInfo();
				buttonInfo.buttonText = "Instant Mine";
				Action enableMethod;
				if ((enableMethod = MiningSimulator.<>O.<0>__InstantMine) == null)
				{
					enableMethod = (MiningSimulator.<>O.<0>__InstantMine = new Action(MiningSimulator.InstantMine));
				}
				buttonInfo.enableMethod = enableMethod;
				Action disableMethod;
				if ((disableMethod = MiningSimulator.<>O.<1>__DisableInstantMine) == null)
				{
					disableMethod = (MiningSimulator.<>O.<1>__DisableInstantMine = new Action(MiningSimulator.DisableInstantMine));
				}
				buttonInfo.disableMethod = disableMethod;
				buttonInfo.toolTip = "Instantly mines any blocks with your pickaxe.";
				array[num] = buttonInfo;
				int num2 = 1;
				ButtonInfo buttonInfo2 = new ButtonInfo();
				buttonInfo2.buttonText = "Mine Anything";
				Action enableMethod2;
				if ((enableMethod2 = MiningSimulator.<>O.<2>__MineAnything) == null)
				{
					enableMethod2 = (MiningSimulator.<>O.<2>__MineAnything = new Action(MiningSimulator.MineAnything));
				}
				buttonInfo2.enableMethod = enableMethod2;
				Action disableMethod2;
				if ((disableMethod2 = MiningSimulator.<>O.<3>__DisableMineAnything) == null)
				{
					disableMethod2 = (MiningSimulator.<>O.<3>__DisableMineAnything = new Action(MiningSimulator.DisableMineAnything));
				}
				buttonInfo2.disableMethod = disableMethod2;
				buttonInfo2.toolTip = "Lets you mine any block.";
				array[num2] = buttonInfo2;
				int num3 = 2;
				ButtonInfo buttonInfo3 = new ButtonInfo();
				buttonInfo3.buttonText = "Infinite Backpack";
				Action enableMethod3;
				if ((enableMethod3 = MiningSimulator.<>O.<4>__InfiniteBackpack) == null)
				{
					enableMethod3 = (MiningSimulator.<>O.<4>__InfiniteBackpack = new Action(MiningSimulator.InfiniteBackpack));
				}
				buttonInfo3.enableMethod = enableMethod3;
				Action disableMethod3;
				if ((disableMethod3 = MiningSimulator.<>O.<5>__DisableInfiniteBackpack) == null)
				{
					disableMethod3 = (MiningSimulator.<>O.<5>__DisableInfiniteBackpack = new Action(MiningSimulator.DisableInfiniteBackpack));
				}
				buttonInfo3.disableMethod = disableMethod3;
				buttonInfo3.toolTip = "Lets you mine more blocks even if your inventory is full.";
				array[num3] = buttonInfo3;
				return array;
			}
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0007290F File Offset: 0x00070B0F
		public static void InstantMine()
		{
			Manager.ModifyCustomScript(new Dictionary<int, string>
			{
				{
					974,
					"lastMinedTime = 0"
				}
			});
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0007292B File Offset: 0x00070B2B
		public static void DisableInstantMine()
		{
			Manager.RevertCustomScript(974);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x00072937 File Offset: 0x00070B37
		public static void MineAnything()
		{
			Manager.ModifyCustomScript(new Dictionary<int, string>
			{
				{
					965,
					"if true then"
				}
			});
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x00072953 File Offset: 0x00070B53
		public static void DisableMineAnything()
		{
			Manager.RevertCustomScript(965);
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0007295F File Offset: 0x00070B5F
		public static void InfiniteBackpack()
		{
			Manager.ModifyCustomScript(new Dictionary<int, string>
			{
				{
					981,
					"if false then"
				}
			});
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0007297B File Offset: 0x00070B7B
		public static void DisableInfiniteBackpack()
		{
			Manager.RevertCustomScript(981);
		}

		// Token: 0x020002A0 RID: 672
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000DD6 RID: 3542
			public static Action <0>__InstantMine;

			// Token: 0x04000DD7 RID: 3543
			public static Action <1>__DisableInstantMine;

			// Token: 0x04000DD8 RID: 3544
			public static Action <2>__MineAnything;

			// Token: 0x04000DD9 RID: 3545
			public static Action <3>__DisableMineAnything;

			// Token: 0x04000DDA RID: 3546
			public static Action <4>__InfiniteBackpack;

			// Token: 0x04000DDB RID: 3547
			public static Action <5>__DisableInfiniteBackpack;
		}
	}
}
