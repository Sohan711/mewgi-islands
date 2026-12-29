using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Editor helpers for the submission.
/// Mewgi > Capture Screenshots: saves one 2560x1440 PNG per camera and zone in <project>/Submission.
/// Mewgi > Log Render Stats: writes the Game view batch and triangle counts to the Console.
public static class MewgiCapture
{
    /// <project>/Submission/<section>/Zone 0x ..., created when missing
    public static string OutputFolder(string section, bool green)
    {
        var dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Submission", "Vedant Gurjar \u2013 3D Unity Artist Test", section.Replace(" - ", " \u2013 "), green ? "Zone 01 - Green Island" : "Zone 02 - Desert Island");
        Directory.CreateDirectory(dir);
        return dir;
    }

    [MenuItem("Mewgi/Capture Screenshots")]
    public static void Capture()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        int count = 0;
        foreach (var zone in new[] { "Zone02_DesertIsland", "Zone01_GreenIsland" })
        {
            EditorSceneManager.OpenScene("Assets/Mewgi/Scenes/" + zone + ".unity");
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) ps.Simulate(8, true, true);
            var dir = OutputFolder("01 - Environment Screenshots", zone.StartsWith("Zone01"));
            int index = 0;
            var root = GameObject.Find("Cameras");
            foreach (var cam in root.GetComponentsInChildren<Camera>(true))
            {
                var rt = new RenderTexture(2560, 1440, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 };
                bool was = cam.enabled;
                cam.enabled = true;
                // Render in HDR first, or the bloom is lost
                var hdr = new RenderTexture(2560, 1440, 24, RenderTextureFormat.DefaultHDR, RenderTextureReadWrite.Linear) { antiAliasing = 4 };
                cam.targetTexture = hdr;
                cam.Render();
                Graphics.Blit(hdr, rt);
                RenderTexture.active = rt;
                var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                tex.Apply();
                File.WriteAllBytes(Path.Combine(dir, (++index).ToString("00") + " " + cam.name.Replace("Cam_", "") + ".png"), tex.EncodeToPNG());
                cam.targetTexture = null;
                RenderTexture.active = null;
                cam.enabled = was;
                Object.DestroyImmediate(hdr);
                Object.DestroyImmediate(rt);
                Object.DestroyImmediate(tex);
                count++;
            }
        }
        // Reload so the temporary camera changes never reach the saved scene
        EditorSceneManager.OpenScene("Assets/Mewgi/Scenes/Zone01_GreenIsland.unity");
        Debug.Log("Mewgi: saved " + count + " screenshots");
    }

    [MenuItem("Mewgi/Log Render Stats")]
    public static void Stats()
    {
        Debug.Log("Mewgi stats: " + EditorSceneManager.GetActiveScene().name + (Application.isPlaying ? " (playing)" : " (edit mode)")
            + " | batches " + UnityStats.batches + " | set-pass calls " + UnityStats.setPassCalls
            + " | triangles " + UnityStats.triangles + " | shadow casters " + UnityStats.shadowCasters);
    }
}
