using System.Collections;
using System.Collections.Generic;

namespace MoonSharp.Interpreter.DataStructs;

internal class Slice<T> : IEnumerable<T>, IEnumerable, IList<T>, ICollection<T>
{
	private IList<T> m_SourceList;

	private int m_From;

	private int m_Length;

	private bool m_Reversed;

	public T this[int index]
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public int Count => 0;

	public bool IsReadOnly => false;

	public Slice(IList<T> list, int from, int length, bool reversed)
	{
	}

	private int CalcRealIndex(int index)
	{
		return 0;
	}

	public IEnumerator<T> GetEnumerator()
	{
		return null;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public int IndexOf(T item)
	{
		return 0;
	}

	public void Insert(int index, T item)
	{
	}

	public void RemoveAt(int index)
	{
	}

	public void Add(T item)
	{
	}

	public void Clear()
	{
	}

	public bool Contains(T item)
	{
		return false;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
	}

	public bool Remove(T item)
	{
		return false;
	}
}
