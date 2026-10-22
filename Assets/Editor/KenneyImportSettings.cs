using System.Linq;
using UnityEditor;

/// <summary>
/// Import rules for the CC0 Kenney packs in Assets/ThirdParty/Kenney.
/// Characters keep their animation takes (idle, walk, sprint, sit loop); every other model is static scenery with a collider.
/// </summary>
class KenneyImportSettings : AssetPostprocessor
{
    const string Root = "Assets/ThirdParty/Kenney/";
    static readonly string[] LoopingClips = { "idle", "walk", "sprint", "sit", "static", "holding-both", "holding-left", "holding-right" };

    static bool IsCharacter(string path) => path.Contains("/MiniCharacters/") && System.IO.Path.GetFileName(path).StartsWith("character-");

    void OnPreprocessModel()
    {
        if (!assetPath.StartsWith(Root)) return;
        var importer = (ModelImporter)assetImporter;
        importer.importCameras = false;
        importer.importLights = false;
        importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;

        if (IsCharacter(assetPath))
        {
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.importAnimation = true;
            importer.addCollider = false;
        }
        else
        {
            importer.animationType = ModelImporterAnimationType.None;
            importer.importAnimation = false;
            importer.addCollider = true;
        }
    }

    void OnPreprocessAnimation()
    {
        if (!assetPath.StartsWith(Root) || !IsCharacter(assetPath)) return;
        var importer = (ModelImporter)assetImporter;
        importer.clipAnimations = importer.defaultClipAnimations.Select(clip =>
        {
            clip.loopTime = LoopingClips.Contains(clip.name);
            return clip;
        }).ToArray();
    }
}
