using UnityEngine;

public static class CreationHelper
{
	public static T SpawnScriptInstance<T>(Transform anchor) where T : Component
	{
		GameObject gameObject = new GameObject(typeof(T).ToString());
		gameObject.transform.parent = anchor;
		return gameObject.AddComponent<T>();
	}

	public static T Spawn<T>(string prefabPath, string name = "", Transform parent = null, bool keepPosition = false) where T : Component
	{
		GameObject obj = Spawn(prefabPath, name, parent, keepPosition);
		return GetComponentFrom<T>(obj);
	}

	public static T Spawn<T>(Object prefab, string name = "", Transform parent = null, bool keepPosition = false) where T : Component
	{
		GameObject obj = Spawn(prefab, name, parent, keepPosition);
		return GetComponentFrom<T>(obj);
	}

	private static T GetComponentFrom<T>(GameObject obj) where T : Component
	{
		T val = ((!obj) ? ((T)null) : obj.GetComponent<T>());
		if (!val)
		{
			LogError(obj.name, "Couldnt find component of type " + typeof(T).ToString());
		}
		return val;
	}

	public static GameObject Spawn(string prefabPath, string name = "", Transform parent = null, bool keepPosition = false)
	{
		if (string.IsNullOrEmpty(prefabPath))
		{
			LogError(name, "Prefab path is empty");
			return null;
		}
		Object @object = Resources.Load(prefabPath);
		if (!@object)
		{
			LogError(name, "No prefab at path: " + prefabPath);
			return null;
		}
		return Spawn(@object, name, parent, keepPosition);
	}

	public static GameObject Spawn(Object prefab, string name = "", Transform parent = null, bool keepPosition = false)
	{
		if (!prefab)
		{
			LogError(name, "Prefab is null");
			return null;
		}
		GameObject gameObject = Object.Instantiate(prefab) as GameObject;
		if ((bool)parent)
		{
			gameObject.transform.SetParent(parent, keepPosition);
		}
		if (!string.IsNullOrEmpty(name))
		{
			gameObject.name = name;
		}
		return gameObject;
	}

	private static void LogError(string name, string body)
	{
	}
}
