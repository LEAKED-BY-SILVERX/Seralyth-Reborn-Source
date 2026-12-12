using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SeralythReborn.Classes.Menu;

namespace SeralythReborn.Mods.CustomMaps.Maps
{
	// Token: 0x020000B5 RID: 181
	public class FlightSimulator : CustomMap
	{
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x00072726 File Offset: 0x00070926
		public override long MapID
		{
			get
			{
				return 5024157L;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x00072730 File Offset: 0x00070930
		public override ButtonInfo[] Buttons
		{
			get
			{
				ButtonInfo[] array = new ButtonInfo[1];
				int num = 0;
				ButtonInfo buttonInfo = new ButtonInfo();
				buttonInfo.buttonText = "Steal Pilot";
				Action enableMethod;
				if ((enableMethod = FlightSimulator.<>O.<0>__StealPilot) == null)
				{
					enableMethod = (FlightSimulator.<>O.<0>__StealPilot = new Action(FlightSimulator.StealPilot));
				}
				buttonInfo.enableMethod = enableMethod;
				Action disableMethod;
				if ((disableMethod = FlightSimulator.<>O.<1>__DisableStealPilot) == null)
				{
					disableMethod = (FlightSimulator.<>O.<1>__DisableStealPilot = new Action(FlightSimulator.DisableStealPilot));
				}
				buttonInfo.disableMethod = disableMethod;
				buttonInfo.toolTip = "Allows you to steal the pilot position from other people's planes.";
				array[num] = buttonInfo;
				return array;
			}
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x000727A3 File Offset: 0x000709A3
		public static void StealPilot()
		{
			Manager.ModifyCustomScript(new Dictionary<int, string>
			{
				{
					373,
					"if isButtonPressed(pilotClaimButtonJet) then"
				}
			});
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x000727BF File Offset: 0x000709BF
		public static void DisableStealPilot()
		{
			Manager.RevertCustomScript(373);
		}

		// Token: 0x0200029F RID: 671
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x04000DD4 RID: 3540
			public static Action <0>__StealPilot;

			// Token: 0x04000DD5 RID: 3541
			public static Action <1>__DisableStealPilot;
		}
	}
}
