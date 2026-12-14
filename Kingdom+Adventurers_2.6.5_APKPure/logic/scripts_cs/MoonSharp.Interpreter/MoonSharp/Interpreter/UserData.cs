using System;
using System.Collections.Generic;
using MoonSharp.Interpreter.Interop;
using MoonSharp.Interpreter.Interop.BasicDescriptors;
using MoonSharp.Interpreter.Interop.RegistrationPolicies;

namespace MoonSharp.Interpreter;

public class UserData : RefIdObject
{
	public object Object { get; private set; }

	public IUserDataDescriptor Descriptor { get; private set; }

	public static IRegistrationPolicy RegistrationPolicy
	{
		set
		{
		}
	}

	public static InteropAccessMode DefaultAccessMode
	{
		get
		{
			return InteropAccessMode.Reflection;
		}
		set
		{
		}
	}

	private UserData()
	{
	}

	static UserData()
	{
	}

	public static IUserDataDescriptor RegisterType<T>(InteropAccessMode accessMode = InteropAccessMode.Default, string friendlyName = null)
	{
		return null;
	}

	public static IUserDataDescriptor RegisterType(Type type, InteropAccessMode accessMode = InteropAccessMode.Default, string friendlyName = null)
	{
		return null;
	}

	public static bool IsTypeRegistered(Type t)
	{
		return false;
	}

	public static DynValue Create(object o, IUserDataDescriptor descr)
	{
		return null;
	}

	public static DynValue Create(object o)
	{
		return null;
	}

	public static DynValue CreateStatic(IUserDataDescriptor descr)
	{
		return null;
	}

	public static DynValue CreateStatic(Type t)
	{
		return null;
	}

	public static void RegisterExtensionType(Type type, InteropAccessMode mode = InteropAccessMode.Default)
	{
	}

	public static List<IOverloadableMemberDescriptor> GetExtensionMethodsByNameAndType(string name, Type extendedType)
	{
		return null;
	}

	public static int GetExtensionMethodsChangeVersion()
	{
		return 0;
	}

	public static IUserDataDescriptor GetDescriptorForType(Type type, bool searchInterfaces)
	{
		return null;
	}

	public static IUserDataDescriptor GetDescriptorForObject(object o)
	{
		return null;
	}
}
