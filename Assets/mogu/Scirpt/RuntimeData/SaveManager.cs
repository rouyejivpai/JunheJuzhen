using System.Collections.Generic;
using System.IO;
using Tools.Core;
using UnityEngine;

namespace Tools.Runtime.Gameplay
{
    [System.Serializable]
    public class SaveData
    {
        public bool PLAYING;
        public bool isteached;
        public float currentStore;
        public float maxStoreBase;
        public int level;
        public List<string> team = new List<string>();
        public List<string> initteam = new List<string>();
    }

    [System.Serializable]
    public class SettingsData
    {
        public float bgVolume = 1f;
        public float sfxVolume = 1f;
        public float mainVolume = 1f;
    }

    public class SaveManager : MonoBehaviour
    {
        [Tooltip("如果未指定，会自动在 Awake 中尝试获取服务或组件")]
        public RuntimeData runtimeData;

        private string SavePath => Path.Combine(Application.persistentDataPath, "savedata.json");
        private string SettingsPath => Path.Combine(Application.persistentDataPath, "settings.json");

        private void Awake()
        {
            Services.Register(this);
            if (runtimeData == null)
            {
                runtimeData = GetComponent<RuntimeData>();
            }
        }

        private void Start()
        {
            LoadGame();
            LoadSettings();
        }

        private void OnApplicationQuit()
        {
            SaveGame();
            SaveSettings();
        }

        [ContextMenu("Save Game")]
        public void SaveGame()
        {
            if (runtimeData == null)
            {
                Debug.LogError("RuntimeData is missing, cannot save.");
                return;
            }

            SaveData data = new SaveData
            {
                PLAYING = runtimeData.PLAYING,
                isteached = runtimeData.isteached,
                currentStore = runtimeData.currentStore,
                maxStoreBase = runtimeData.MaxStore.BaseValue,
                level = runtimeData.level,
                team = new List<string>(runtimeData.team),
                initteam = new List<string>(runtimeData.initteam)
            };

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
            Debug.Log($"[SaveManager] Game saved successfully to: {SavePath}");
        }

        [ContextMenu("Load Game")]
        public void LoadGame()
        {
            if (runtimeData == null)
            {
                Debug.LogError("RuntimeData is missing, cannot load.");
                return;
            }

            if (!File.Exists(SavePath))
            {
                Debug.LogWarning("[SaveManager] No save file found.");
                return;
            }

            string json = File.ReadAllText(SavePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            runtimeData.PLAYING = data.PLAYING;
            runtimeData.isteached = data.isteached;
            runtimeData.currentStore = data.currentStore;
            runtimeData.MaxStore.BaseValue = data.maxStoreBase;
            runtimeData.level = data.level;
            
            runtimeData.team.Clear();
            if (data.team != null) runtimeData.team.AddRange(data.team);

            runtimeData.initteam.Clear();
            if (data.initteam != null) runtimeData.initteam.AddRange(data.initteam);

            Debug.Log("[SaveManager] Game loaded successfully.");
        }

        [ContextMenu("Save Settings")]
        public void SaveSettings()
        {
            var audioManager = Services.Get<AudioManager>();
            if (audioManager == null) return;

            SettingsData data = new SettingsData
            {
                bgVolume = audioManager.GetBGMVolume(),
                sfxVolume = audioManager.GetSFXVolume(),
                mainVolume = audioManager.GetMainVolume()
            };

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SettingsPath, json);
            Debug.Log($"[SaveManager] Settings saved successfully to: {SettingsPath}");
        }

        [ContextMenu("Load Settings")]
        public void LoadSettings()
        {
            if (!File.Exists(SettingsPath))
            {
                Debug.LogWarning("[SaveManager] No settings save file found.");
                return;
            }

            string json = File.ReadAllText(SettingsPath);
            SettingsData data = JsonUtility.FromJson<SettingsData>(json);

            var audioManager = Services.Get<AudioManager>();
            if (audioManager != null)
            {
                audioManager.SetBGMVolume(data.bgVolume);
                audioManager.SetSFXVolume(data.sfxVolume);
                audioManager.SetMainVolume(data.mainVolume);
            }
            Debug.Log("[SaveManager] Settings loaded successfully.");
        }

        [ContextMenu("Delete Save")]
        public void DeleteSave()
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
                Debug.Log("[SaveManager] Save file deleted.");
            }
        }
    }
}
