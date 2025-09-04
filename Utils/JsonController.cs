using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Logger = Utils.Logging.Logger;

namespace Utils
{
    public static class JsonController
    {
        public static string BaseFolder { get; private set; } = Application.persistentDataPath;
        
        /// <summary>
        /// Call this at startup (e.g. in Awake or before any Json calls):
        /// JsonController.InitializeConfigFolder( Environment.GetEnvironmentVariable("CONFIG_PATH") );
        /// </summary>
        public static void InitializeConfigFolder(string? overridePath)
        {
            if (!string.IsNullOrWhiteSpace(overridePath))
                BaseFolder = overridePath;
        
            if (!Directory.Exists(BaseFolder))
                Directory.CreateDirectory(BaseFolder);

            Logger.Instance.LogInfo($"JsonController: Using BaseFolder = {BaseFolder}");
        }
        
        private static string Resolve(string fileName)
            => Path.Combine(BaseFolder, fileName);
        
        public static void WriteToJson<T>(T data, string fileName)
        {
            if (data == null)
            {
                Logger.Instance.LogError("[Json] Cannot serialize null data.");
                return;
            }

            try
            {
                var full = Resolve(fileName);
                var jsonString = JsonConvert.SerializeObject(data, Formatting.Indented);
                Logger.Instance.LogInfo($"[Json] Writing {fileName}: {jsonString}");
                File.WriteAllText(full, jsonString);
                Logger.Instance.LogInfo($"[Json] Wrote file: {full}");
            }
            catch (Exception e)
            {
                Logger.Instance.LogError($"[Json] Write Exception: {e}");
                throw;
            }
        }

        public static T? LoadFromJson<T>(string fileName)
        {
            var full = Resolve(fileName);
            if (!File.Exists(full))
            {
                Logger.Instance.LogWarning($"[Json] File not found: {full}");
                return default;
            }

            try
            {
                var jsonString = File.ReadAllText(full);
                Logger.Instance.LogInfo($"[Json] Loading {fileName}: {jsonString}");

                // if T is an array or List<>, but the JSON root is an object,
                // try to unwrap the first array property:
                var targetType = typeof(T);
                JToken root = JToken.Parse(jsonString);
                if ((targetType.IsArray || 
                     (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(List<>)))
                    && root.Type == JTokenType.Object)
                {
                    var obj = (JObject)root;
                    foreach (var prop in obj.Properties())
                    {
                        if (prop.Value.Type == JTokenType.Array)
                        {
                            jsonString = prop.Value.ToString(Formatting.None);
                            Logger.Instance.LogInfo($"[Json] Unwrapped array from property '{prop.Name}'");
                            break;
                        }
                    }
                }

                return JsonConvert.DeserializeObject<T>(jsonString);
            }
            catch (Exception e)
            {
                Logger.Instance.LogError($"[Json] Load Exception: {e}");
                throw;
            }
        }

        public static bool CheckFileExists(string path)
        {
            return File.Exists(path);
        }
    }
}