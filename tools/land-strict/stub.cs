using System; using System.Collections.Generic; using System.Reflection;
namespace UnityEngine {
  [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class TooltipAttribute : Attribute { public TooltipAttribute(string s) { } }
  [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class HeaderAttribute : Attribute { public HeaderAttribute(string s) { } }
  [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class SpaceAttribute : Attribute { public SpaceAttribute() { } public SpaceAttribute(float f) { } }
  [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class TextAreaAttribute : Attribute { public TextAreaAttribute() { } public TextAreaAttribute(int a, int b) { } }
  public class RangeAttribute : Attribute { public RangeAttribute(float a, float b) { } } public class MinAttribute : Attribute { public MinAttribute(float a) { } }
  public class SerializeField : Attribute { } public class HideInInspector : Attribute { }
  public class CreateAssetMenuAttribute : Attribute { public string menuName, fileName; public int order; }
  public class Object { public string name; } public class ScriptableObject : Object { public static T CreateInstance<T>() where T : new() => new T(); } public class Material : Object { } public class Texture2D : Object { } public class GameObject : Object { } public class Mesh : Object { }
  public static class Time { static readonly System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); public static float realtimeSinceStartup => (float)w.Elapsed.TotalSeconds; }
  public static class Debug { public static void Log(object o) => Console.WriteLine(o); public static void LogWarning(object o) => Console.WriteLine("WARN " + o); public static void LogError(object o) => Console.WriteLine("ERR " + o); public static void LogException(Exception e) => Console.WriteLine("EXC " + e); }
  public static class JsonUtility { static object held; public static string ToJson(object o) { held = o; return ""; } public static T FromJson<T>(string s) => (T)held; public static void FromJsonOverwrite(string j, object o) { foreach (var kv in j.Split(';')) { var p = kv.Split('='); if (p[0] == "giant") { var q = Array.ConvertAll(p[1].Split(','), v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)); ((GE.Survival.Terrain.ValleyNetSettings)o).giants.Add(new GE.Survival.Terrain.ValleyNetSettings.Giant { x = q[0], z = q[1], heightM = q[2], radiusM = q[3] }); continue; } var f = o.GetType().GetField(p[0]); f.SetValue(o, Convert.ChangeType(p[1], f.FieldType, System.Globalization.CultureInfo.InvariantCulture)); } } }
}
namespace GE.Survival.Core { public class LookSettings { } }
namespace GE.Survival.Terrain { public static class TerrainOne { public static readonly float[] Scales = { 0.75f, 1f, 0.5f }; public static readonly float[] ScaleKeepFloorM = { 0f, 0f, 0f }; } }
