using System;
using System.IO;
using UnityEngine;

namespace FreeLife.Core
{
    [Serializable]
    public sealed class LocalSaveData
    {
        public int version = 1;
        public float cash = 250f;
        public int level = 1;
        public Vector3Data playerPosition = new Vector3Data(0f, 0f, 4f);
    }

    [Serializable]
    public struct Vector3Data
    {
        public float x;
        public float y;
        public float z;

        public Vector3Data(float xValue, float yValue, float zValue)
        {
            x = xValue;
            y = yValue;
            z = zValue;
        }

        public Vector3 ToVector3() => new Vector3(x, y, z);
    }

    public static class LocalSave
    {
        private const string FileName = "free-life-save.json";

        private static string SavePath => Path.Combine(Application.persistentDataPath, FileName);
        private static string BackupPath => SavePath + ".bak";
        private static string TempPath => SavePath + ".tmp";

        public static LocalSaveData Load()
        {
            LocalSaveData data;
            if (TryRead(SavePath, out data))
                return data;

            if (File.Exists(SavePath))
                Debug.LogWarning("Main save could not be read; trying its backup.");

            if (TryRead(BackupPath, out data))
            {
                Debug.LogWarning("Loaded the backup save file.");
                return data;
            }

            return new LocalSaveData();
        }

        public static void Save(LocalSaveData data)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            string directory = Path.GetDirectoryName(SavePath);
            if (string.IsNullOrEmpty(directory))
                throw new IOException("Unable to resolve the save directory.");

            Directory.CreateDirectory(directory);
            File.WriteAllText(TempPath, JsonUtility.ToJson(data, true));

            if (File.Exists(SavePath))
            {
                if (File.Exists(BackupPath))
                    File.Delete(BackupPath);
                File.Move(SavePath, BackupPath);
            }

            File.Move(TempPath, SavePath);
        }

        private static bool TryRead(string path, out LocalSaveData data)
        {
            data = null;
            if (!File.Exists(path))
                return false;

            try
            {
                data = JsonUtility.FromJson<LocalSaveData>(File.ReadAllText(path));
                return data != null && data.version == 1;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Could not read save file " + path + ": " + exception.Message);
                return false;
            }
        }
    }
}
