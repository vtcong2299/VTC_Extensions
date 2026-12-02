using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Vtcong.Utils
{
	public class GameHelper
	{
		/// <summary>Xáo trộn ngay trên list truyền vào (Fisher-Yates) và trả về chính list đó.</summary>
		public static List<string> MixStringList(List<string> strList)
		{
			return MixElementList(strList);
		}

		public static List<string> MixTwoListString(List<string> prefix, List<string> suffixes)
		{
			List<string> listOutput = new List<string>();
			int count = Mathf.Min(prefix.Count, suffixes.Count);
			prefix = MixStringList(prefix);
			suffixes = MixStringList(suffixes);
			for (int i = 0; i < count; i++)
			{
				listOutput.Add(prefix[i] + " " + suffixes[i]);
			}

			return listOutput;
		}

		public static float Remap(float _value, float _from1, float _to1, float _from2, float _to2)
		{
			return _from2 + (_value - _from1) * (_to2 - _from2) / (_to1 - _from1);
		}

		public static string TrimEnd(string source, string value)
		{
			if (string.IsNullOrEmpty(value) || !source.EndsWith(value, System.StringComparison.Ordinal))
				return source;

			return source.Substring(0, source.Length - value.Length);
		}

		#region Json conver

		/// <summary>Xáo trộn ngay trên list truyền vào (Fisher-Yates) và trả về chính list đó.</summary>
		public static List<T> MixElementList<T>(List<T> param)
		{
			for (int i = param.Count - 1; i > 0; i--)
			{
				int index = Random.Range(0, i + 1);
				(param[i], param[index]) = (param[index], param[i]);
			}

			return param;
		}

		public static List<T> FromJson<T>(string json)
		{
			if (string.IsNullOrEmpty(json))
				return new List<T>();
			Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(json);
			return wrapper?.Items ?? new List<T>();
		}

		public static string ToJson<T>(List<T> array)
		{
			Wrapper<T> wrapper = new Wrapper<T>();
			wrapper.Items = array;
			return JsonUtility.ToJson(wrapper);
		}

		public static string ToJson<T>(List<T> array, bool prettyPrint)
		{
			Wrapper<T> wrapper = new Wrapper<T>();
			wrapper.Items = array;
			return JsonUtility.ToJson(wrapper, prettyPrint);
		}

		[System.Serializable]
		private class Wrapper<T>
		{
			public List<T> Items;
		}

		#endregion
	}

//listItemTrans = contentItemReward.Cast<Transform>().Select(t => t.gameObject).ToList();
}