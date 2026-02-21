using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace Tools.Runtime.Save
{
    /// <summary>
    /// 极简存档服务（JSON 文件）。
    /// 
    /// 设计目标：
    /// - GameJam 期间足够可靠：写入/读取/删除/是否存在。
    /// - 不引入第三方 JSON：直接使用 Unity 的 JsonUtility（限制：不支持 Dictionary，类型需 [Serializable]）。
    /// 
    /// 用法：
    /// - Services.Register(new SaveService());
    /// - Save("slot", data);
    /// - Load("slot", fallback);
    /// </summary>
    public sealed class SaveService
    {
        /// <summary>
        /// 存档目录。
        /// </summary>
        private readonly string _dir;

        /// <summary>
        /// 当保存成功时触发。
        /// </summary>
        public event Action<string> SaveCompleted;

        /// <summary>
        /// 当保存失败时触发。
        /// </summary>
        public event Action<string, Exception> SaveFailed;

        public SaveService(string folderName = "saves")
        {
            _dir = Path.Combine(Application.persistentDataPath, folderName);
            Directory.CreateDirectory(_dir);
        }

        public bool Has(string slotId)
        {
            if (string.IsNullOrWhiteSpace(slotId)) return false;
            return File.Exists(GetPath(slotId));
        }

        public void Delete(string slotId)
        {
            if (!Has(slotId)) return;
            File.Delete(GetPath(slotId));
        }

        public void Save<T>(string slotId, T data)
        {
            if (string.IsNullOrWhiteSpace(slotId)) throw new ArgumentException("slotId 不能为空", nameof(slotId));

            try
            {
                var json = JsonUtility.ToJson(data, true);
                File.WriteAllText(GetPath(slotId), json, Encoding.UTF8);
                SaveCompleted?.Invoke(slotId);
            }
            catch (Exception ex)
            {
                SaveFailed?.Invoke(slotId, ex);
                throw;
            }
        }

        public T Load<T>(string slotId, T fallback = default)
        {
            if (!Has(slotId)) return fallback;

            try
            {
                var json = File.ReadAllText(GetPath(slotId), Encoding.UTF8);
                return JsonUtility.FromJson<T>(json);
            }
            catch
            {
                return fallback;
            }
        }

        private string GetPath(string slotId)
        {
            // 关键步骤：做一个简单清洗，避免特殊字符。
            foreach (var c in Path.GetInvalidFileNameChars())
                slotId = slotId.Replace(c, '_');

            return Path.Combine(_dir, slotId + ".json");
        }
    }
}

