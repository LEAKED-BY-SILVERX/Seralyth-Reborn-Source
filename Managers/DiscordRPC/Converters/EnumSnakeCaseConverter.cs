using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Valve.Newtonsoft.Json;

namespace SeralythReborn.Managers.DiscordRPC.Converters
{
	// Token: 0x02000113 RID: 275
	internal class EnumSnakeCaseConverter : JsonConverter
	{
		// Token: 0x06000E11 RID: 3601 RVA: 0x000B17C4 File Offset: 0x000AF9C4
		public override bool CanConvert(Type objectType)
		{
			return objectType.IsEnum;
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x000B17CC File Offset: 0x000AF9CC
		public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
		{
			if (reader.Value == null)
			{
				return null;
			}
			object result;
			if (!this.TryParseEnum(objectType, (string)reader.Value, out result))
			{
				return existingValue;
			}
			return result;
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x000B17FC File Offset: 0x000AF9FC
		public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
		{
			Type type = value.GetType();
			string text = Enum.GetName(type, value);
			foreach (MemberInfo memberInfo in type.GetMembers(BindingFlags.Static | BindingFlags.Public))
			{
				if (memberInfo.Name.Equals(text))
				{
					object[] customAttributes = memberInfo.GetCustomAttributes(typeof(EnumValueAttribute), true);
					if (customAttributes.Length != 0)
					{
						text = ((EnumValueAttribute)customAttributes[0]).Value;
					}
				}
			}
			writer.WriteValue(text);
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x000B1870 File Offset: 0x000AFA70
		public bool TryParseEnum(Type enumType, string str, out object obj)
		{
			if (str == null)
			{
				obj = null;
				return false;
			}
			Type type = enumType;
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				type = Enumerable.First<Type>(type.GetGenericArguments());
			}
			if (!type.IsEnum)
			{
				obj = null;
				return false;
			}
			Func<EnumValueAttribute, bool> <>9__0;
			foreach (MemberInfo memberInfo in type.GetMembers(BindingFlags.Static | BindingFlags.Public))
			{
				IEnumerable<EnumValueAttribute> enumerable = Enumerable.Cast<EnumValueAttribute>(memberInfo.GetCustomAttributes(typeof(EnumValueAttribute), true));
				Func<EnumValueAttribute, bool> func;
				if ((func = <>9__0) == null)
				{
					func = (<>9__0 = ((EnumValueAttribute enumValue) => str.Equals(enumValue.Value)));
				}
				if (Enumerable.Any<EnumValueAttribute>(enumerable, func))
				{
					obj = Enum.Parse(type, memberInfo.Name, true);
					return true;
				}
			}
			obj = null;
			return false;
		}
	}
}
