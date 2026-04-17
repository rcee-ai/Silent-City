using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;

[InitializeOnLoad]
public class AutoSceneSaver
{
   private static bool sceneDirty = false;
    private static double lastSaveTime;
    private static float saveInterval = 120f; // fallback safety

    static AutoSceneSaver()
    {
        EditorApplication.update += Update;

        EditorSceneManager.sceneOpened += (_, __) => sceneDirty = true;

        // replaced non-existent event:
        // EditorSceneManager.sceneChangedInEditMode += _ => sceneDirty = true;
        // use editor application events to detect changes in the editor
        EditorApplication.hierarchyChanged += () => sceneDirty = true;
        EditorApplication.projectChanged += () => sceneDirty = true;

        EditorSceneManager.sceneSaving += (_, __) => sceneDirty = false;
    }

    static void Update()
    {
        if (EditorApplication.isPlaying) return;

        // fallback timer (just in case changes aren't detected)
        if (EditorApplication.timeSinceStartup - lastSaveTime < saveInterval)
            return;

        if (sceneDirty)
        {
            SaveScene();
        }
    }

    static void SaveScene()
    {
        var scene = SceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(scene.path))
            return;

        string dir = Path.GetDirectoryName(scene.path);
        string name = Path.GetFileNameWithoutExtension(scene.path);

        string backupFolder = dir + "/AutoBackups/";

        if (!Directory.Exists(backupFolder))
            Directory.CreateDirectory(backupFolder);

        // Save current scene first (safe write)
        EditorSceneManager.SaveScene(scene);

        // Create backup copy
        string timestamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string backupPath = backupFolder + name + "_" + timestamp + ".unity";

        FileUtil.CopyFileOrDirectory(scene.path, backupPath);

        Debug.Log("AutoSave created: " + backupPath);

        lastSaveTime = EditorApplication.timeSinceStartup;
        sceneDirty = false;

        CleanOldBackups(backupFolder);
    }

    static void CleanOldBackups(string folder)
    {
        var files = new DirectoryInfo(folder).GetFiles("*.unity");

        if (files.Length <= 5) return;

        System.Array.Sort(files, (a, b) => a.CreationTime.CompareTo(b.CreationTime));

        for (int i = 0; i < files.Length - 5; i++)
        {
            files[i].Delete();
        }
    }

    // -------------------------
    // MANUAL SAVE (HOTKEY)
    // Ctrl + Shift + S
    // -------------------------
    [MenuItem("Tools/Force Save Scene %#S")]
    public static void ForceSave()
    {
        var scene = SceneManager.GetActiveScene();

        if (!string.IsNullOrEmpty(scene.path))
        {
            EditorSceneManager.SaveScene(scene);
            Debug.Log("Manual Save Triggered");
        }
    }

    // -------------------------
    // QUICK RESTORE MENU
    // -------------------------
    [MenuItem("Tools/Open Auto Backups Folder")]
    public static void OpenBackupFolder()
    {
        var scene = SceneManager.GetActiveScene();

        if (string.IsNullOrEmpty(scene.path))
            return;

        string dir = Path.GetDirectoryName(scene.path);
        string backupFolder = dir + "/AutoBackups/";

        if (!Directory.Exists(backupFolder))
        {
            Debug.LogWarning("No backup folder found.");
            return;
        }

        EditorUtility.RevealInFinder(backupFolder);
    }
}
