#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Generates offline procedural WAV sound effects for Night Shift AI
/// so the project has complete audio without external asset dependencies.
/// </summary>
public static class NightShiftAudioGenerator
{
    public const string AudioFolder = "Assets/NightShiftAI/Audio";
    private const int SampleRate = 22050;

    public static void GenerateAll()
    {
        EnsureFolder(AudioFolder);

        CreateWav("ambient_hospital.wav", 6.0f, GenerateAmbient);
        CreateWav("footstep.wav", 0.16f, GenerateFootstep);
        CreateWav("distant_footsteps.wav", 1.80f, GenerateDistantFootsteps);
        CreateWav("electric_buzz.wav", 3.0f, GenerateElectricBuzz);
        CreateWav("flashlight_click.wav", 0.08f, GenerateClick);
        CreateWav("door_creak.wav", 0.65f, GenerateDoorCreak);
        CreateWav("paper_pickup.wav", 0.30f, GeneratePaperPickup);
        CreateWav("exit_locked.wav", 0.32f, GenerateExitLocked);
        CreateWav("exit_unlock.wav", 0.70f, GenerateExitUnlock);
        CreateWav("horror_sting.wav", 1.80f, GenerateHorrorSting);
        CreateWav("ghost_whisper.wav", 2.00f, GenerateGhostWhisper);
        CreateWav("ghost_breathing.wav", 2.20f, GenerateGhostBreathing);
        CreateWav("heartbeat.wav", 0.55f, GenerateHeartbeat);
        CreateWav("jumpscare.wav", 1.10f, GenerateJumpscare);
        CreateWav("spirit_seal.wav", 1.10f, GenerateSpiritSeal);
        CreateWav("ui_click.wav", 0.06f, GenerateUiClick);

        AssetDatabase.Refresh();
    }

    public static AudioClip LoadClip(string fileName)
    {
        return AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "/" + fileName);
    }

    private static float GenerateAmbient(float t, float duration, System.Random rng)
    {
        float drone = Mathf.Sin(2f * Mathf.PI * 55f * t) * 0.25f
                    + Mathf.Sin(2f * Mathf.PI * 82.5f * t) * 0.15f
                    + Mathf.Sin(2f * Mathf.PI * 110.5f * t) * 0.08f;
        float hum = ((float)rng.NextDouble() * 2f - 1f) * 0.03f;
        float pulse = 0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * (t / duration) * 2f);
        return Mathf.Clamp((drone * pulse + hum) * 0.45f, -1f, 1f);
    }

    private static float GenerateFootstep(float t, float duration, System.Random rng)
    {
        float env = Mathf.Exp(-t * 28f);
        float thump = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(130f, 55f, t / duration) * t) * 0.6f;
        float grit = ((float)rng.NextDouble() * 2f - 1f) * 0.35f;
        return Mathf.Clamp((thump + grit) * env, -1f, 1f);
    }

    private static float GenerateDistantFootsteps(float t, float duration, System.Random rng)
    {
        float step1 = Mathf.Exp(-Mathf.Abs(t - 0.15f) * 35f);
        float step2 = Mathf.Exp(-Mathf.Abs(t - 0.65f) * 35f) * 0.85f;
        float step3 = Mathf.Exp(-Mathf.Abs(t - 1.15f) * 35f) * 0.7f;
        float thump = Mathf.Sin(2f * Mathf.PI * 90f * t) * 0.55f + ((float)rng.NextDouble() * 2f - 1f) * 0.25f;
        return Mathf.Clamp(thump * (step1 + step2 + step3) * 0.75f, -1f, 1f);
    }

    private static float GenerateElectricBuzz(float t, float duration, System.Random rng)
    {
        float mains = Mathf.Sin(2f * Mathf.PI * 60f * t) * 0.25f
                    + Mathf.Sin(2f * Mathf.PI * 120f * t) * 0.18f
                    + Mathf.Sin(2f * Mathf.PI * 180f * t) * 0.10f;
        float crackle = ((float)rng.NextDouble() * 2f - 1f) * 0.04f;
        return Mathf.Clamp((mains + crackle) * 0.45f, -1f, 1f);
    }

    private static float GenerateClick(float t, float duration, System.Random rng)
    {
        float env = Mathf.Exp(-t * 85f);
        float snap = Mathf.Sin(2f * Mathf.PI * 1400f * t) * 0.5f
                   + ((float)rng.NextDouble() * 2f - 1f) * 0.5f;
        return Mathf.Clamp(snap * env * 0.8f, -1f, 1f);
    }

    private static float GenerateDoorCreak(float t, float duration, System.Random rng)
    {
        float p = t / duration;
        float env = Mathf.Sin(p * Mathf.PI);
        float freq = 180f + 70f * Mathf.Sin(p * Mathf.PI * 3.5f);
        float saw = (2f * ((t * freq) % 1f) - 1f) * 0.35f;
        float mod = 0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 22f * t);
        return Mathf.Clamp(saw * mod * env * 0.6f, -1f, 1f);
    }

    private static float GeneratePaperPickup(float t, float duration, System.Random rng)
    {
        float p = t / duration;
        float env = Mathf.Sin(p * Mathf.PI) * Mathf.Exp(-p * 2.5f);
        float noise = ((float)rng.NextDouble() * 2f - 1f) * 0.55f;
        float crisp = Mathf.Sin(2f * Mathf.PI * 950f * t) * 0.1f;
        return Mathf.Clamp((noise + crisp) * env, -1f, 1f);
    }

    private static float GenerateExitLocked(float t, float duration, System.Random rng)
    {
        float pulse1 = Mathf.Exp(-Mathf.Abs(t - 0.04f) * 60f);
        float pulse2 = Mathf.Exp(-Mathf.Abs(t - 0.16f) * 60f);
        float metal = Mathf.Sin(2f * Mathf.PI * 210f * t) * 0.5f
                    + Mathf.Sin(2f * Mathf.PI * 340f * t) * 0.3f;
        return Mathf.Clamp(metal * (pulse1 + pulse2) * 0.75f, -1f, 1f);
    }

    private static float GenerateExitUnlock(float t, float duration, System.Random rng)
    {
        float env = Mathf.Exp(-t * 4.5f);
        float chime = Mathf.Sin(2f * Mathf.PI * 523.25f * t) * 0.4f
                    + Mathf.Sin(2f * Mathf.PI * 659.25f * t) * 0.35f;
        return Mathf.Clamp(chime * env * 0.7f, -1f, 1f);
    }

    private static float GenerateHorrorSting(float t, float duration, System.Random rng)
    {
        float env = Mathf.Exp(-t * 1.8f) * Mathf.Min(1f, t * 18f);
        float dissonant = Mathf.Sin(2f * Mathf.PI * 92f * t) * 0.45f
                        + Mathf.Sin(2f * Mathf.PI * 98f * t) * 0.45f
                        + Mathf.Sin(2f * Mathf.PI * 138f * t) * 0.25f;
        return Mathf.Clamp(dissonant * env * 0.75f, -1f, 1f);
    }

    private static float GenerateGhostWhisper(float t, float duration, System.Random rng)
    {
        float p = t / duration;
        float env = Mathf.Sin(p * Mathf.PI);
        float breath = ((float)rng.NextDouble() * 2f - 1f) * 0.35f;
        float eerie = Mathf.Sin(2f * Mathf.PI * (240f + 35f * Mathf.Sin(t * 4f)) * t) * 0.25f;
        return Mathf.Clamp((breath + eerie) * env * 0.65f, -1f, 1f);
    }

    private static float GenerateGhostBreathing(float t, float duration, System.Random rng)
    {
        float p = t / duration;
        float cycle = Mathf.Sin(p * Mathf.PI * 2f);
        float env = Mathf.Abs(cycle);
        float rasp = ((float)rng.NextDouble() * 2f - 1f) * 0.32f;
        float tone = Mathf.Sin(2f * Mathf.PI * 135f * t) * 0.16f;
        return Mathf.Clamp((rasp + tone) * env * 0.6f, -1f, 1f);
    }

    private static float GenerateHeartbeat(float t, float duration, System.Random rng)
    {
        float lub = Mathf.Exp(-Mathf.Pow((t - 0.08f) / 0.035f, 2f));
        float dub = Mathf.Exp(-Mathf.Pow((t - 0.24f) / 0.04f, 2f)) * 0.75f;
        float tone = Mathf.Sin(2f * Mathf.PI * 58f * t);
        return Mathf.Clamp(tone * (lub + dub) * 0.85f, -1f, 1f);
    }

    private static float GenerateJumpscare(float t, float duration, System.Random rng)
    {
        float env = Mathf.Exp(-t * 2.4f);
        float screech = Mathf.Sin(2f * Mathf.PI * 440f * t) * 0.35f
                      + Mathf.Sin(2f * Mathf.PI * 466f * t) * 0.35f
                      + Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.45f
                      + ((float)rng.NextDouble() * 2f - 1f) * 0.4f;
        return Mathf.Clamp(screech * env * 0.9f, -1f, 1f);
    }

    private static float GenerateSpiritSeal(float t, float duration, System.Random rng)
    {
        float env = Mathf.Exp(-t * 3.2f) * Mathf.Min(1f, t * 40f);
        float bell = Mathf.Sin(2f * Mathf.PI * 587.33f * t) * 0.35f
                   + Mathf.Sin(2f * Mathf.PI * 880f * t) * 0.28f
                   + Mathf.Sin(2f * Mathf.PI * 1174.66f * t) * 0.18f;
        float whoosh = ((float)rng.NextDouble() * 2f - 1f) * 0.25f * Mathf.Exp(-t * 6f);
        return Mathf.Clamp((bell + whoosh) * env * 0.9f, -1f, 1f);
    }

    private static float GenerateUiClick(float t, float duration, System.Random rng)
    {
        float env = Mathf.Exp(-t * 95f);
        return Mathf.Clamp(Mathf.Sin(2f * Mathf.PI * 760f * t) * env * 0.6f, -1f, 1f);
    }

    private static void CreateWav(string fileName, float durationSeconds, Func<float, float, System.Random, float> sampler)
    {
        string path = AudioFolder + "/" + fileName;
        if (File.Exists(path)) return;

        int totalSamples = Mathf.CeilToInt(durationSeconds * SampleRate);
        System.Random rng = new System.Random(fileName.GetHashCode());

        using (FileStream fs = new FileStream(path, FileMode.Create))
        using (BinaryWriter bw = new BinaryWriter(fs))
        {
            int byteRate = SampleRate * 2;
            int dataSize = totalSamples * 2;

            bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            bw.Write(36 + dataSize);
            bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));

            bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
            bw.Write(16);
            bw.Write((short)1);
            bw.Write((short)1);
            bw.Write(SampleRate);
            bw.Write(byteRate);
            bw.Write((short)2);
            bw.Write((short)16);

            bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            bw.Write(dataSize);

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / SampleRate;
                float sample = Mathf.Clamp(sampler(t, durationSeconds, rng), -1f, 1f);
                short pcm = (short)(sample * short.MaxValue);
                bw.Write(pcm);
            }
        }
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string folder = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }
}
#endif
