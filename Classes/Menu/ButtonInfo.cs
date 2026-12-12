using System;
using SeralythReborn.Managers;

namespace SeralythReborn.Classes.Menu
{
	// Token: 0x02000129 RID: 297
	public class ButtonInfo
	{
		// Token: 0x06000EA3 RID: 3747 RVA: 0x000B3D1C File Offset: 0x000B1F1C
		public T GetValue<T>()
		{
			T result;
			if (this.value == null)
			{
				result = default(T);
				return result;
			}
			Type typeFromHandle = typeof(T);
			try
			{
				if (typeFromHandle.IsEnum)
				{
					string text = this.value as string;
					result = ((text != null) ? ((T)((object)Enum.Parse(typeFromHandle, text, true))) : ((T)((object)Enum.ToObject(typeFromHandle, this.value))));
				}
				else
				{
					result = (T)((object)Convert.ChangeType(this.value, typeFromHandle));
				}
			}
			catch (Exception ex)
			{
				LogManager.Log(string.Format("GetValue<{0}> failed: value was '{1}' (actual type: {2}). {3}", new object[]
				{
					typeFromHandle.Name,
					this.value,
					this.value.GetType().Name,
					ex.Message
				}));
				throw;
			}
			return result;
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x000B3DEC File Offset: 0x000B1FEC
		public void SetValue<T>(T v)
		{
			this.value = v;
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x000B3DFA File Offset: 0x000B1FFA
		public void SetEnabled(bool value, bool save = true)
		{
			this.enabled = value;
			if (save && !this.excludeFromSave)
			{
				Preferences.SaveButton(this);
			}
		}

		// Token: 0x040007DD RID: 2013
		public string buttonText = "-";

		// Token: 0x040007DE RID: 2014
		public string overlapText;

		// Token: 0x040007DF RID: 2015
		public string[] aliases;

		// Token: 0x040007E0 RID: 2016
		public string toolTip = "This button doesn't have a tooltip/tutorial.";

		// Token: 0x040007E1 RID: 2017
		public Action method;

		// Token: 0x040007E2 RID: 2018
		public Action postMethod;

		// Token: 0x040007E3 RID: 2019
		public Action enableMethod;

		// Token: 0x040007E4 RID: 2020
		public Action disableMethod;

		// Token: 0x040007E5 RID: 2021
		public bool enabled;

		// Token: 0x040007E6 RID: 2022
		public bool isTogglable = true;

		// Token: 0x040007E7 RID: 2023
		public bool hideFromArraylist;

		// Token: 0x040007E8 RID: 2024
		public bool label;

		// Token: 0x040007E9 RID: 2025
		public bool incremental;

		// Token: 0x040007EA RID: 2026
		public bool detected;

		// Token: 0x040007EB RID: 2027
		public bool undetected;

		// Token: 0x040007EC RID: 2028
		public bool legal;

		// Token: 0x040007ED RID: 2029
		public bool adminOnly;

		// Token: 0x040007EE RID: 2030
		public bool Client = true;

		// Token: 0x040007EF RID: 2031
		public string customBind;

		// Token: 0x040007F0 RID: 2032
		public string rebindKey;

		// Token: 0x040007F1 RID: 2033
		public bool isSetting;

		// Token: 0x040007F2 RID: 2034
		public object value;

		// Token: 0x040007F3 RID: 2035
		public Action onValueChanged;

		// Token: 0x040007F4 RID: 2036
		public Action<bool> cycleValue;

		// Token: 0x040007F5 RID: 2037
		public bool excludeFromSave;

		// Token: 0x040007F6 RID: 2038
		internal bool firstFrame = true;
	}
}
