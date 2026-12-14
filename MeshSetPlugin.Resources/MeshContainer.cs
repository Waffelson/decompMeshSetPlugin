using System.Collections.Generic;
using System.IO;
using FrostySdk.IO;

namespace MeshSetPlugin.Resources;

internal class MeshContainer
{
	public class RelocPtr
	{
		public string Type;

		public long Offset;

		public object Data;

		public long DataOffset;

		public RelocPtr(string type, object data)
		{
			Type = type;
			Data = data;
		}
	}

	public class RelocArray : RelocPtr
	{
		public int Count;

		public RelocArray(string type, int count, object arrayData)
			: base(type, arrayData)
		{
			Count = count;
		}
	}

	private List<RelocPtr> relocPtrs = new List<RelocPtr>();

	private Dictionary<RelocPtr, string> strings = new Dictionary<RelocPtr, string>();

	public void AddString(object obj, string data, bool ignoreNull = false)
	{
		RelocPtr relocPtr = new RelocPtr("STR", obj);
		relocPtrs.Add(relocPtr);
		strings.Add(relocPtr, data + (ignoreNull ? "" : "\0"));
	}

	public void AddRelocPtr(string type, object obj)
	{
		relocPtrs.Add(new RelocPtr(type, obj));
	}

	public void WriteRelocPtr(string type, object obj, NativeWriter writer)
	{
		RelocPtr relocPtr = FindRelocPtr(type, obj);
		relocPtr.Offset = writer.Position;
		((BinaryWriter)(object)writer).Write(16045690984833335023uL);
	}

	public void AddRelocArray(string type, int count, object arrayObj)
	{
		relocPtrs.Add(new RelocArray(type, count, arrayObj));
	}

	public void WriteRelocArray(string type, object arrayObj, NativeWriter writer)
	{
		RelocArray relocArray = FindRelocPtr(type, arrayObj) as RelocArray;
		relocArray.Offset = writer.Position + 4;
		((BinaryWriter)(object)writer).Write(relocArray.Count);
		((BinaryWriter)(object)writer).Write(16045690984833335023uL);
	}

	public void AddOffset(string type, object data, NativeWriter writer)
	{
		RelocPtr relocPtr = FindRelocPtr(type, data);
		if (relocPtr != null)
		{
			relocPtr.DataOffset = writer.Position;
		}
	}

	public void WriteStrings(NativeWriter writer)
	{
		foreach (RelocPtr key in strings.Keys)
		{
			key.DataOffset = writer.Position;
			writer.WriteFixedSizedString(strings[key], strings[key].Length);
		}
	}

	public void FixupRelocPtrs(NativeWriter writer)
	{
		foreach (RelocPtr relocPtr in relocPtrs)
		{
			writer.Position = relocPtr.Offset;
			((BinaryWriter)(object)writer).Write(relocPtr.DataOffset);
		}
	}

	public void WriteRelocTable(NativeWriter writer)
	{
		writer.Position = writer.Length;
		foreach (RelocPtr relocPtr in relocPtrs)
		{
			((BinaryWriter)(object)writer).Write((uint)relocPtr.Offset);
		}
	}

	private RelocPtr FindRelocPtr(string type, object obj)
	{
		foreach (RelocPtr relocPtr in relocPtrs)
		{
			if (relocPtr.Type == type && relocPtr.Data.Equals(obj))
			{
				return relocPtr;
			}
		}
		return null;
	}
}
