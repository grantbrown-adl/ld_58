using System.IO;
using UnityEditor;
using UnityEngine;

// Scene Refs: https://github.com/KyleBanks/scene-ref-attribute

public static class Setup {
    [MenuItem("Tools/Setup/Create Default Folders")]
    public static void CreateDefaultFolders() {
        Folders.CreateDefault("_Project", "Animation", "Art", "Materials", "Prefabs", "ScriptableObjects", "Scripts", "Settings", "Sound");
        AssetDatabase.Refresh();
    }

    static class Folders {
        public static void CreateDefault(string root, params string[] folders) {
            string filepath = Path.Combine(Application.dataPath, root);

            foreach (string folder in folders) {
                string path = Path.Combine(filepath, folder);
                if (Directory.Exists(path)) {
                    continue;
                }

                Directory.CreateDirectory(path);
            }
        }
    }
}