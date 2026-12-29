using System;
using System.Reflection;

namespace MPW
{
	internal static class ReflectionExtensions
	{
		#region Instance
		public static T GetPropertyValue<T>(this Type type, string name, object obj)
		{
			PropertyInfo propertyInfo = type.GetProperty(name, BindingFlags.Instance | BindingFlags.Public);
			if (propertyInfo == null)
			{
				throw new MissingMemberException(type.FullName, name);
			}
			object value;
			try
			{
				value = propertyInfo.GetValue(obj);
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to get property \'{name}\' value: {ex}");
			}

			try
			{
				return (T) value;
			}
			catch (Exception ex)
			{
				throw new InvalidCastException($"Failed to cast property \'{name}\' value to {typeof(T)}: {ex}");
			}
		}
		public static void SetPropertyValue(this Type type, string name, object obj, object value)
		{
			PropertyInfo propertyInfo = type.GetProperty(name, BindingFlags.Instance | BindingFlags.Public);
			if (propertyInfo == null)
			{
				throw new MissingMemberException(type.FullName, name);
			}

			try
			{
				propertyInfo.SetValue(obj, value);
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to set property \'{name}\' value ({value})", ex);
			}
		}

		public static T GetFieldValue<T>(this Type type, string name, object obj)
		{
			FieldInfo fieldInfo = type.GetField(name, BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null)
			{
				throw new MissingFieldException(type.FullName, name);
			}

			object value;
			try
			{
				value = fieldInfo.GetValue(obj);
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to get field \'{name}\' value: {ex}");
			}

			try
			{
				return (T)value;
			}
			catch (Exception ex)
			{
				throw new InvalidCastException($"Failed to cast field \'{name}\' value to {typeof(T)}: {ex}");
			}
		}
		public static void SetFieldValue(this Type type, string name, object obj, object value)
		{
			FieldInfo fieldInfo = type.GetField(name, BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null)
			{
				throw new MissingFieldException(type.FullName, name);
			}
			try
			{
				fieldInfo.SetValue(obj, value);
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to set field \'{name}\' value ({value})", ex);
			}
		}

		public static void InvokeMethod(this Type type, string name, object obj, params object[] args)
		{
			MethodInfo methodInfo = type.GetMethod(name, BindingFlags.Instance | BindingFlags.Public);
			if (methodInfo == null)
			{
				throw new MissingMethodException(type.FullName, name);
			}
			try
			{
				methodInfo.Invoke(obj, args);
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to invoke method \'{name}\': {ex}");
			}
		}
		public static T InvokeMethod<T>(this Type type, string name, object obj, params object[] args)
		{
			MethodInfo methodInfo = type.GetMethod(name, BindingFlags.Instance | BindingFlags.Public);
			if (methodInfo == null)
			{
				throw new MissingMethodException(type.FullName, name);
			}

			object value;
			try
			{
				value = methodInfo.Invoke(obj, args);
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to invoke method \'{name}\': {ex}");
			}

			try
			{
				return (T)value;
			}
			catch (Exception ex)
			{
				throw new InvalidCastException($"Failed to cast method \'{name}\' result to {typeof(T)}: {ex}");
			}
		}
		#endregion

		#region Static
		#endregion
	}
}
