using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Media;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Records the walkthrough videos. Each zone has a list of camera shots that follow a smooth curve.
/// Mewgi > Record Walkthrough (Open Scene): enters Play mode, renders every frame at 1920x1080 and saves an MP4 in <project>/Submission.
public static class MewgiWalkthrough
{
    const int W = 1920, H = 1080, Fps = 30;
    const string Key = "MewgiRecording";

    class Shot
    {
        public string name; public float seconds, fov; public Vector3[] pos, look;
        public Shot(string n, float s, float f, Vector3[] p, Vector3[] l) { name = n; seconds = s; fov = f; pos = p; look = l; }
    }

    static Vector3 V(float x, float y, float z) { return new Vector3(x, y, z); }
    static Vector3[] P(params Vector3[] p) { return p; }

    static List<Shot> Shots(bool green)
    {
        if (green) return new List<Shot> {
            new Shot("Overview", 9, 38, P(V(-34,30,46), V(-14,27,50), V(8,21,44), V(18,14,32)), P(V(-2,0,0), V(-1,1,-1), V(1,1,-2), V(3,2,-5))),
            new Shot("Arrival", 11, 55, P(V(0.3f,4.2f,23), V(-0.6f,3.6f,15), V(-2.4f,3.4f,8.5f), V(-1.6f,3.5f,3.4f), V(2.4f,3.8f,0.2f)), P(V(0.9f,1.6f,3), V(1.2f,1.5f,2), V(1.8f,1.6f,0), V(3.6f,3.2f,-8), V(4.5f,5,-13))),
            new Shot("Portal", 9, 50, P(V(2.4f,3.6f,0.2f), V(4.2f,4.6f,-3.4f), V(4.5f,5.6f,-6.4f), V(3.2f,6,-7.6f)), P(V(4.5f,5,-13), V(4.5f,5.4f,-13.5f), V(4.5f,5.6f,-13.5f), V(4.6f,5.6f,-13.5f))),
            new Shot("Waterfall", 8, 50, P(V(1.5f,5.5f,6.5f), V(-2.5f,5,5), V(-5.5f,4.4f,3), V(-7,4,1.2f)), P(V(-8,3,-6), V(-8.5f,3,-7), V(-9,3.2f,-8), V(-9.5f,3.4f,-8))),
            new Shot("Arena", 10, 52, P(V(-3,5,9.5f), V(-9.5f,4.6f,6.8f), V(-13,5,10), V(-15.5f,6,16.5f)), P(V(-14,1.4f,6.5f), V(-20,1.5f,9.5f), V(-21,1.4f,11.5f), V(-20.6f,1.2f,11))),
            new Shot("Gate", 7, 48, P(V(7.5f,4.6f,6.5f), V(11.5f,4,4.8f), V(15,3.6f,3)), P(V(19,2.6f,2), V(20,3,2), V(24,3,2))),
            new Shot("Top view", 8, 40, P(V(-1.5f,34,1), V(-1.5f,50,0.9f), V(-1.5f,58,0.8f)), P(V(-1.5f,0,0), V(-1.5f,0,0), V(-1.5f,0,0)))
        };
        return new List<Shot> {
            new Shot("Overview", 9, 38, P(V(34,30,46), V(14,27,50), V(-8,21,44), V(-18,14,32)), P(V(2,0,0), V(1,1,-1), V(-1,1,-2), V(-2,2,-5))),
            new Shot("Arrival", 11, 55, P(V(-0.3f,4.2f,23), V(0.5f,3.6f,15), V(2.2f,3.4f,8), V(1.8f,3.5f,2.8f), V(-0.2f,3.8f,-1)), P(V(-0.6f,1.6f,2.4f), V(-0.8f,1.5f,1.6f), V(-1.4f,1.6f,0), V(-0.6f,2.6f,-8), V(-0.3f,3.6f,-13))),
            new Shot("Broken portal", 9, 50, P(V(3.4f,4,-1.5f), V(1.6f,3.4f,-4), V(-1.6f,3.2f,-4.8f), V(-3.6f,3.8f,-4.2f)), P(V(-0.3f,3.8f,-13), V(-0.3f,3.8f,-13), V(-0.3f,4,-13), V(-0.3f,4,-13))),
            new Shot("Oasis", 8, 50, P(V(0.5f,6,8.5f), V(3.2f,5,6.5f), V(5.5f,4.2f,4), V(7,3.8f,2)), P(V(10,0.8f,-3), V(10.5f,0.8f,-3.4f), V(11,1,-4), V(11.5f,1.4f,-5))),
            new Shot("Ruin", 8, 48, P(V(-3.5f,4.6f,9.5f), V(-5,4,13), V(-9,4.2f,17), V(-12.5f,5,17.5f)), P(V(-10,1.8f,9.9f), V(-10.3f,1.8f,9.9f), V(-10.3f,1.7f,9.9f), V(-10.3f,1.6f,9.6f))),
            new Shot("Arena", 9, 52, P(V(5,5,9.5f), V(10,4.6f,7), V(13,5,10), V(15.5f,6,16.2f)), P(V(16,1.4f,8), V(20,1.5f,9.5f), V(21,1.4f,11), V(20.6f,1.2f,10.6f))),
            new Shot("Gate", 7, 48, P(V(-7.5f,4.6f,5.4f), V(-11.5f,4,4), V(-15,3.6f,2.4f)), P(V(-19,2.6f,1.4f), V(-20,3,1.4f), V(-24,3,1.4f))),
            new Shot("Top view", 8, 40, P(V(1.5f,34,1), V(1.5f,50,0.9f), V(1.5f,58,0.8f)), P(V(1.5f,0,0), V(1.5f,0,0), V(1.5f,0,0)))
        };
    }

    static Vector3 Curve(Vector3[] p, float t)
    {
        float f = Mathf.Clamp01(t) * (p.Length - 1);
        int i = Mathf.Min((int)f, p.Length - 2); f -= i;
        Vector3 b = p[i], c = p[i + 1], a = i > 0 ? p[i - 1] : 2 * b - c, d = i + 2 < p.Length ? p[i + 2] : 2 * c - b;
        return 0.5f * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - a - 3 * c + d) * f * f * f);
    }

    static void Pose(Camera cam, Shot s, float t)
    {
        t = Mathf.Lerp(t, Mathf.SmoothStep(0, 1, t), 0.6f);
        cam.fieldOfView = s.fov;
        cam.transform.position = Curve(s.pos, t);
        var dir = Curve(s.look, t) - cam.transform.position;
        // The view from above needs a different up direction
        cam.transform.rotation = Quaternion.LookRotation(dir, dir.normalized.y < -0.99f ? Vector3.back : Vector3.up);
    }

    static Camera NewCamera()
    {
        var src = GameObject.Find("Cameras").GetComponentsInChildren<Camera>(true)[0];
        var cam = Object.Instantiate(src);
        var ears = cam.GetComponent<AudioListener>(); if (ears) Object.DestroyImmediate(ears);
        cam.name = "Walkthrough Camera"; cam.enabled = false;
        return cam;
    }

    static void Render(Camera cam, RenderTexture hdr, RenderTexture rt, Texture2D tex)
    {
        cam.targetTexture = hdr; cam.Render(); cam.targetTexture = null;
        Graphics.Blit(hdr, rt);
        var old = RenderTexture.active; RenderTexture.active = rt;
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply();
        RenderTexture.active = old;
    }

    static bool IsGreen { get { return EditorSceneManager.GetActiveScene().name.StartsWith("Zone01"); } }

    /// One image with five frames of every shot, to check the camera paths without recording.
    public static string Preview(string path)
    {
        const int w = 384, h = 216, n = 5;
        var shots = Shots(IsGreen);
        var cam = NewCamera(); cam.aspect = 16f / 9;
        var hdr = new RenderTexture(w, h, 24, RenderTextureFormat.DefaultHDR, RenderTextureReadWrite.Linear) { antiAliasing = 4 };
        var rt = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var sheet = new Texture2D(w * n, h * shots.Count, TextureFormat.RGBA32, false);
        for (int s = 0; s < shots.Count; s++) for (int k = 0; k < n; k++)
        {
            Pose(cam, shots[s], k / (n - 1f)); Render(cam, hdr, rt, tex);
            sheet.SetPixels32(k * w, (shots.Count - 1 - s) * h, w, h, tex.GetPixels32());
        }
        File.WriteAllBytes(path, sheet.EncodeToJPG(88));
        Object.DestroyImmediate(cam.gameObject);
        return path;
    }

    [MenuItem("Mewgi/Record Walkthrough (Open Scene)")]
    public static void Record()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        SessionState.SetBool(Key, true);
        EditorApplication.isPlaying = true;
    }

    [InitializeOnLoadMethod]
    static void Hook()
    {
        EditorApplication.update -= Tick; EditorApplication.update += Tick;
        EditorApplication.playModeStateChanged -= Changed; EditorApplication.playModeStateChanged += Changed;
    }

    static MediaEncoder encoder; static Camera recCam; static RenderTexture recHdr, recRt; static Texture2D recTex;
    static List<Shot> list; static int shot, frame, lastFrame, total; static string file;

    static void Changed(PlayModeStateChange c)
    {
        if (c == PlayModeStateChange.ExitingPlayMode) Close();
    }

    static void Close()
    {
        if (encoder == null) return;
        encoder.Dispose(); encoder = null; Time.captureFramerate = 0;
        Debug.Log("Mewgi: saved " + total + " frames to " + file);
    }

    static void Tick()
    {
        if (!EditorApplication.isPlaying || !SessionState.GetBool(Key, false)) return;
        if (encoder == null)
        {
            // Let the scene settle for a few frames
            if (Time.frameCount < 5) return;
            Application.runInBackground = true;
            list = Shots(IsGreen); shot = frame = total = 0; lastFrame = -1;
            recCam = NewCamera(); recCam.aspect = 16f / 9;
            foreach (var c in Camera.allCameras) c.enabled = false;
            foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) { ps.Simulate(8, true, true); ps.Play(); }
            recHdr = new RenderTexture(W, H, 24, RenderTextureFormat.DefaultHDR, RenderTextureReadWrite.Linear) { antiAliasing = 4 };
            recRt = new RenderTexture(W, H, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            recTex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            var dir = MewgiCapture.OutputFolder("02 - Environment Walkthrough Videos", IsGreen);
            file = Path.Combine(dir, IsGreen ? "Zone 01 - Green Island Walkthrough.mp4" : "Zone 02 - Desert Island Walkthrough.mp4");
            var h264 = new H264EncoderAttributes { gopSize = 30, numConsecutiveBFrames = 2, profile = VideoEncodingProfile.H264High };
            encoder = new MediaEncoder(file, new VideoTrackEncoderAttributes(h264) { frameRate = new MediaRational(Fps), width = W, height = H, includeAlpha = false, targetBitRate = 16000000 });
            Time.captureFramerate = Fps;
            return;
        }
        if (Time.frameCount == lastFrame) return;
        lastFrame = Time.frameCount;
        int count = Mathf.RoundToInt(list[shot].seconds * Fps);
        Pose(recCam, list[shot], frame / (count - 1f));
        Render(recCam, recHdr, recRt, recTex);
        encoder.AddFrame(recTex); total++;
        if (++frame < count) return;
        frame = 0;
        if (++shot < list.Count) return;
        SessionState.SetBool(Key, false);
        Close();
        EditorApplication.isPlaying = false;
    }
}
