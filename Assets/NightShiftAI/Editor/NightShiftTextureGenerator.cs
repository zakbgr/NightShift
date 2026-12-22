#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Generates simple procedural PNG textures for hospital surfaces and storytelling decals
/// so primitive geometry has realistic surface detail offline.
/// </summary>
public static class NightShiftTextureGenerator
{
    public const string TextureFolder = "Assets/NightShiftAI/Textures";

    public static void GenerateAll()
    {
        EnsureFolder(TextureFolder);

        CreateFloorTileTexture("tex_floor_tiles.png");
        CreateWallPlasterTexture("tex_wall_plaster.png");
        CreateWoodDoorTexture("tex_wood_door.png");
        CreateDarkMetalTexture("tex_metal_dark.png");
        CreatePatientFileTexture("tex_patient_file.png");
        CreateBloodStainTexture("tex_blood_stain.png");
        CreateDirtyWindowTexture("tex_dirty_window.png");
        CreateBedSheetTexture("tex_bed_sheet.png");
        CreateCeilingTileTexture("tex_ceiling_tile.png");
        CreateSpiritSealTexture("tex_spirit_seal.png");

        AssetDatabase.Refresh();
    }

    public static Texture2D LoadTexture(string fileName)
    {
        return AssetDatabase.LoadAssetAtPath<Texture2D>(TextureFolder + "/" + fileName);
    }

    private static void CreateFloorTileTexture(string fileName)
    {
        string path = TextureFolder + "/" + fileName;
        if (File.Exists(path)) return;

        int size = 256;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        int tile = 64;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool grout = (x % tile < 3) || (y % tile < 3);
                float n = Mathf.PerlinNoise(x * 0.08f, y * 0.08f) * 0.14f;
                float grime = Mathf.PerlinNoise(x * 0.03f + 11f, y * 0.03f + 7f) * 0.12f;
                bool alt = ((x / tile) + (y / tile)) % 2 == 0;
                float baseVal = alt ? 0.25f : 0.21f;
                if (grout) baseVal = 0.09f;
                float v = Mathf.Clamp01(baseVal + n - grime);
                tex.SetPixel(x, y, new Color(v * 0.92f, v * 0.95f, v, 1f));
            }
        }

        SavePng(tex, path);
    }

    private static void CreateWallPlasterTexture(string fileName)
    {
        string path = TextureFolder + "/" + fileName;
        if (File.Exists(path)) return;

        int size = 256;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float n1 = Mathf.PerlinNoise(x * 0.05f, y * 0.05f) * 0.14f;
                float n2 = Mathf.PerlinNoise(x * 0.18f + 3f, y * 0.18f + 5f) * 0.06f;
                float lowerStain = y < 48 ? (1f - y / 48f) * 0.14f : 0f;
                float v = Mathf.Clamp01(0.42f + n1 + n2 - lowerStain);
                tex.SetPixel(x, y, new Color(v * 0.92f, v * 0.96f, v * 0.90f, 1f));
            }
        }

        SavePng(tex, path);
    }

    private static void CreateWoodDoorTexture(string fileName)
    {
        string path = TextureFolder + "/" + fileName;
        if (File.Exists(path)) return;

        int size = 256;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float grain = Mathf.PerlinNoise(x * 0.22f, y * 0.03f) * 0.16f;
                bool border = x < 12 || x > size - 12 || y < 12 || y > size - 12;
                float baseVal = border ? 0.18f : 0.26f;
                float v = Mathf.Clamp01(baseVal + grain);
                tex.SetPixel(x, y, new Color(v * 1.05f, v * 0.78f, v * 0.56f, 1f));
            }
        }

        SavePng(tex, path);
    }

    private static void CreateDarkMetalTexture(string fileName)
    {
        string path = TextureFolder + "/" + fileName;
        if (File.Exists(path)) return;

        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float brush = Mathf.PerlinNoise(x * 0.35f, y * 0.05f) * 0.08f;
                float v = Mathf.Clamp01(0.14f + brush);
                tex.SetPixel(x, y, new Color(v * 0.92f, v * 0.96f, v * 1.04f, 1f));
            }
        }

        SavePng(tex, path);
    }

    private static void CreatePatientFileTexture(string fileName)
    {
        string path = TextureFolder + "/" + fileName;
        if (File.Exists(path)) return;

        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Color c = new Color(0.76f, 0.64f, 0.44f, 1f);
                if (y > 92 && y < 108 && x > 14 && x < 114)
                    c = new Color(0.65f, 0.16f, 0.14f, 1f);
                else if (y % 14 < 2 && y > 20 && y < 84 && x > 18 && x < 108)
                    c = new Color(0.25f, 0.25f, 0.25f, 1f);
                tex.SetPixel(x, y, c);
            }
        }

        SavePng(tex, path);
    }

    private static void CreateBloodStainTexture(string fileName)
    {
        string path = TextureFolder + "/" + fileName;
        if (File.Exists(path)) return;

        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Vector2 center = new Vector2(size * 0.5f, size * 0.5f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center) / (size * 0.45f);
                float n = Mathf.PerlinNoise(x * 0.09f + 2f, y * 0.09f + 9f);
                float mask = Mathf.Clamp01(1f - (d + (n - 0.5f) * 0.45f));
                float dark = Mathf.Lerp(0.18f, 0.38f, n);
                tex.SetPixel(x, y, mask > 0.22f
                    ? new Color(dark, 0.02f, 0.02f, 1f)
                    : new Color(0.18f, 0.19f, 0.20f, 1f));
            }
        }

        SavePng(tex, path);
    }

    private static void CreateDirtyWindowTexture(string fileName)
    {
        string path = TextureFolder + "/" + fileName;
        if (File.Exists(path)) return;

        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool frame = x < 8 || x > size - 8 || y < 8 || y > size - 8 || Mathf.Abs(x - size / 2) < 3;
                if (frame)
                {
                    tex.SetPixel(x, y, new Color(0.10f, 0.11f, 0.13f, 1f));
                    continue;
                }
                float streak = Mathf.PerlinNoise(x * 0.12f, y * 0.02f) * 0.14f;
                float grime = Mathf.PerlinNoise(x * 0.05f + 7f, y * 0.05f + 4f) * 0.12f;
                float v = Mathf.Clamp01(0.08f + streak + grime);
                tex.SetPixel(x, y, new Color(v * 0.8f, v * 0.95f, v * 1.15f, 1f));
            }
        }

        SavePng(tex, path);
    }

    private static void CreateBedSheetTexture(string fileName)
    {
        string path = TextureFolder + "/" + fileName;
        if (File.Exists(path)) return;

        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float stain = Mathf.PerlinNoise(x * 0.06f + 4f, y * 0.06f + 12f) * 0.18f;
                float v = Mathf.Clamp01(0.68f - stain);
                tex.SetPixel(x, y, new Color(v * 0.96f, v * 0.94f, v * 0.88f, 1f));
            }
        }

        SavePng(tex, path);
    }

    private static void CreateCeilingTileTexture(string fileName)
    {
        string path = TextureFolder + "/" + fileName;
        if (File.Exists(path)) return;

        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool grid = (x % 32 < 2) || (y % 32 < 2);
                float noise = Mathf.PerlinNoise(x * 0.15f, y * 0.15f) * 0.08f;
                float v = grid ? 0.08f : Mathf.Clamp01(0.20f + noise);
                tex.SetPixel(x, y, new Color(v, v * 1.02f, v * 1.04f, 1f));
            }
        }

        SavePng(tex, path);
    }

    private static void CreateSpiritSealTexture(string fileName)
    {
        string path = TextureFolder + "/" + fileName;
        if (File.Exists(path)) return;

        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Vector2 center = new Vector2(size * 0.5f, size * 0.5f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                bool outerRing = Mathf.Abs(dist - 46f) < 3.5f;
                bool innerRing = Mathf.Abs(dist - 24f) < 2.5f;
                bool cross = (Mathf.Abs(x - center.x) < 2.5f || Mathf.Abs(y - center.y) < 2.5f) && dist < 44f;

                Color c = (outerRing || innerRing || cross)
                    ? new Color(0.45f, 0.92f, 1.0f, 1f)
                    : new Color(0.14f, 0.18f, 0.22f, 1f);
                tex.SetPixel(x, y, c);
            }
        }

        SavePng(tex, path);
    }

    private static void SavePng(Texture2D tex, string path)
    {
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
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
