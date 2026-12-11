using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Batchmode entry points for the offline Arabic Android build.
/// Prepare: creates dynamic TMP font assets from the bundled Tajawal
/// (OFL) Arabic font and registers them as fallbacks for the original
/// Nunito font assets and the TMP default font, so Arabic presentation
/// glyphs render everywhere without changing the original design.
/// Build: configures Android player settings (offline, no internet
/// permission) and builds the APK to the path passed after -apkPath.
/// </summary>
public static class BuildAndroid
{
    private const string ArabicDir = "Assets/Data/Sprites/Font/Arabic";

    public static void PrepareArabicFonts()
    {
        TMP_FontAsset regular = CreateFontAsset("Tajawal-Regular");
        TMP_FontAsset bold = CreateFontAsset("Tajawal-ExtraBold");
        if (regular == null || bold == null)
        {
            throw new Exception("Failed to create Tajawal TMP font assets.");
        }

        // Original Nunito assets: Arabic glyphs fall back to Tajawal.
        AddFallback("Assets/Data/Sprites/Font/Regular/Nunito-Regular SDF.asset", regular);
        AddFallback("Assets/Data/Sprites/Font/Black/Nunito-Black SDF.asset", bold);

        // TMP default font (runtime-created texts) fallback.
        TMP_Settings settings = TMP_Settings.instance;
        if (settings != null)
        {
            if (!settings.fallbackFontAssets.Contains(bold))
            {
                settings.fallbackFontAssets.Add(bold);
            }
            if (!settings.fallbackFontAssets.Contains(regular))
            {
                settings.fallbackFontAssets.Add(regular);
            }
            EditorUtility.SetDirty(settings);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[BuildAndroid] Arabic fonts prepared.");
    }

    private static TMP_FontAsset CreateFontAsset(string fontName)
    {
        string assetPath = $"{ArabicDir}/{fontName} SDF.asset";
        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
        if (existing != null)
        {
            return existing;
        }

        Font font = AssetDatabase.LoadAssetAtPath<Font>($"{ArabicDir}/{fontName}.ttf");
        if (font == null)
        {
            Debug.LogError($"[BuildAndroid] Font not found: {fontName}.ttf");
            return null;
        }

        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(font);
        fontAsset.name = $"{fontName} SDF";
        fontAsset.atlasPopulationMode = AtlasPopulationMode.Dynamic;
        AssetDatabase.CreateAsset(fontAsset, assetPath);

        // Atlas texture + material are sub-assets of the font asset.
        if (fontAsset.atlasTextures != null)
        {
            foreach (Texture2D atlas in fontAsset.atlasTextures)
            {
                if (atlas != null && string.IsNullOrEmpty(AssetDatabase.GetAssetPath(atlas)))
                {
                    AssetDatabase.AddObjectToAsset(atlas, fontAsset);
                }
            }
        }
        if (fontAsset.material != null && string.IsNullOrEmpty(AssetDatabase.GetAssetPath(fontAsset.material)))
        {
            AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
        }

        EditorUtility.SetDirty(fontAsset);
        AssetDatabase.SaveAssets();
        return fontAsset;
    }

    private static void AddFallback(string fontAssetPath, TMP_FontAsset fallback)
    {
        var fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontAssetPath);
        if (fontAsset == null)
        {
            Debug.LogWarning($"[BuildAndroid] Font asset not found: {fontAssetPath}");
            return;
        }
        if (fontAsset.fallbackFontAssetTable == null)
        {
            fontAsset.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset>();
        }
        if (!fontAsset.fallbackFontAssetTable.Contains(fallback))
        {
            fontAsset.fallbackFontAssetTable.Add(fallback);
            EditorUtility.SetDirty(fontAsset);
        }
    }

    public static void BuildApk()
    {
        PrepareArabicFonts();

        string apkPath = GetArg("-apkPath") ?? "CozyClicker-AR-offline.apk";
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(apkPath)));

        PlayerSettings.companyName = "ByteGames";
        PlayerSettings.productName = "CozyClicker AR";
        PlayerSettings.bundleVersion = "1.0";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.cozyclicker.ar.offline");
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
        PlayerSettings.Android.forceInternetPermission = false;
        PlayerSettings.Android.forceSDCardPermission = false;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;

        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Data/Scenes/SampleScene.unity" },
            locationPathName = apkPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        Debug.Log($"[BuildAndroid] Result: {summary.result}, size: {summary.totalSize}, errors: {summary.totalErrors}, warnings: {summary.totalWarnings}, output: {summary.outputPath}");
        if (summary.result != BuildResult.Succeeded)
        {
            throw new Exception($"Android build failed: {summary.result}");
        }
    }

    private static string GetArg(string name)
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (args[i] == name)
            {
                return args[i + 1];
            }
        }
        return null;
    }
}
