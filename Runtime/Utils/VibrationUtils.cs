using UnityEngine;

namespace Vtcong.Utils
{
    // có gọi Handheld.Vibrate nên Unity tự thêm quyền VIBRATE vào AndroidManifest khi build
    public static class VibrationUtils
    {
        private const int DefaultAmplitude = -1;

        public static AndroidJavaClass unityPlayer;
        public static AndroidJavaObject currentActivity;
        public static AndroidJavaObject vibrator;

        // chỉ dùng trên Android, các nền tảng khác báo "không dùng tới"
#pragma warning disable 0169, 0414, 0649
        private static bool initialized;
        private static int sdkInt;
#pragma warning restore 0169, 0414, 0649

        /// <summary>Rung kiểu mặc định của máy (khoảng 0,4 giây).</summary>
        public static void Vibrate()
        {
#if (UNITY_ANDROID || UNITY_IOS) && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }

        /// <summary>Rung trong <paramref name="milliseconds"/> ms (Android). iOS không chỉnh được thời lượng nên rung mặc định.</summary>
        public static void Vibrate(long milliseconds)
        {
#if UNITY_IOS && !UNITY_EDITOR
            Handheld.Vibrate();
#else
            if (!TryGetVibrator()) return;
            if (sdkInt >= 26)
            {
                using var effectClass = new AndroidJavaClass("android.os.VibrationEffect");
                using var effect = effectClass.CallStatic<AndroidJavaObject>("createOneShot", milliseconds, DefaultAmplitude);
                vibrator.Call("vibrate", effect);
            }
            else
            {
                vibrator.Call("vibrate", milliseconds);
            }
#endif
        }

        /// <summary>Rung theo mẫu [chờ, rung, chờ, rung...] ms; <paramref name="repeat"/> = -1 là không lặp (Android).</summary>
        public static void Vibrate(long[] pattern, int repeat)
        {
#if UNITY_IOS && !UNITY_EDITOR
            Handheld.Vibrate();
#else
            if (pattern == null || pattern.Length == 0 || !TryGetVibrator()) return;
            if (sdkInt >= 26)
            {
                using var effectClass = new AndroidJavaClass("android.os.VibrationEffect");
                using var effect = effectClass.CallStatic<AndroidJavaObject>("createWaveform", pattern, repeat);
                vibrator.Call("vibrate", effect);
            }
            else
            {
                vibrator.Call("vibrate", pattern, repeat);
            }
#endif
        }

        public static bool HasVibrator()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return true;
#else
            return TryGetVibrator() && vibrator.Call<bool>("hasVibrator");
#endif
        }

        public static void Cancel()
        {
            if (TryGetVibrator()) vibrator.Call("cancel");
        }

        private static bool TryGetVibrator()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (initialized) return vibrator != null;
            initialized = true;
            try
            {
                using (var version = new AndroidJavaClass("android.os.Build$VERSION")) sdkInt = version.GetStatic<int>("SDK_INT");
                unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[VibrationUtils] Không lấy được Vibrator: {e.Message}");
                vibrator = null;
            }
            return vibrator != null;
#else
            return false;
#endif
        }
    }
}
