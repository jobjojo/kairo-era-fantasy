using System.Collections.Generic;

namespace MoonSharp.Interpreter.DataStructs;

internal class MultiDictionary<K, V>
{
	private Dictionary<K, List<V>> m_Map;

	private V[] m_DefaultRet;

	public MultiDictionary()
	{
	}

	public MultiDictionary(IEqualityComparer<K> eqComparer)
	{
	}

	public bool Add(K key, V value)
	{
		return false;
	}

	public IEnumerable<V> Find(K key)
	{
		return null;
	}

	public void Remove(K key)
	{
	}

	public bool RemoveValue(K key, V value)
	{
		return false;
	}
}
