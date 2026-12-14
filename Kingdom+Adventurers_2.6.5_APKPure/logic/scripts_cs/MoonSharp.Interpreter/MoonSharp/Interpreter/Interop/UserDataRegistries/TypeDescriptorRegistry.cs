using System;
using System.Collections.Generic;
using MoonSharp.Interpreter.Interop.RegistrationPolicies;

namespace MoonSharp.Interpreter.Interop.UserDataRegistries;

internal static class TypeDescriptorRegistry
{
	private static object s_Lock;

	private static Dictionary<Type, IUserDataDescriptor> s_TypeRegistry;

	private static Dictionary<Type, IUserDataDescriptor> s_TypeRegistryHistory;

	private static InteropAccessMode s_DefaultAccessMode;

	internal static InteropAccessMode DefaultAccessMode
	{
		get
		{
			return InteropAccessMode.Reflection;
		}
		set
		{
		}
	}

	internal static IRegistrationPolicy RegistrationPolicy { get; set; }

	internal static bool IsTypeRegistered(Type type)
	{
		return false;
	}

	internal static IUserDataDescriptor RegisterType_Impl(Type type, InteropAccessMode accessMode, string friendlyName, IUserDataDescriptor descriptor)
	{
		return null;
	}

	private static IUserDataDescriptor PerformRegistration(Type type, IUserDataDescriptor newDescriptor, IUserDataDescriptor oldDescriptor)
	{
		return null;
	}

	internal static InteropAccessMode ResolveDefaultAccessModeForType(InteropAccessMode accessMode, Type type)
	{
		return InteropAccessMode.Reflection;
	}

	internal static IUserDataDescriptor GetDescriptorForType(Type type, bool searchInterfaces)
	{
		return null;
	}

	public static bool IsTypeBlacklisted(Type t)
	{
		return false;
	}
}
