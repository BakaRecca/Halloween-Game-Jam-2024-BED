using System.IO;
using UnityEditor;
using UnityEngine;

namespace Baka.Utilities.Editor
{
    public static class Setup
    {
        [MenuItem("Tools/Setup/Create Default Folders")] 
        public static void CreateDefaultFolders()
        {
            Folders.CreateDefault("_Project", "Animation", "Art", "Materials", "Prefabs", "ScriptableObjects",
                                  "Scripts", "Settings");
            AssetDatabase.Refresh();
        }

        #region Import Assets

        [MenuItem("Tools/Setup/Import My Favorite Assets")]
        public static void ImportMyFavoriteAssets()
        {
            // Assets.ImportAsset("DOTween HOTween v2.unitypackage", "Demigiant/ScriptingAnimation");
        }
        
        [MenuItem("Tools/Setup/Import Assets/Editor Console Pro")]
        public static void ImportAssetEditorConsolePro()
        {
            Assets.ImportAsset("Editor Console Pro.unitypackage", "FlyingWorm/Editor ExtensionsSystem");
        }
        
        [MenuItem("Tools/Setup/Import Assets/Odin Inspector and Serializer")]
        public static void ImportAssetEditorOdinInspectorAndSerializer()
        {
            Assets.ImportAsset("Odin Inspector and Serializer.unitypackage", "Sirenix/Editor ExtensionsSystem");
        }
        
        [MenuItem("Tools/Setup/Import Assets/TexturePacker Importer")]
        public static void ImportAssetTexturePackerImporter()
        {
            Assets.ImportAsset("TexturePacker Importer.unitypackage", "CodeAndWeb GmbH/Editor Extensions2D Sprite Management");
        }
        
        [MenuItem("Tools/Setup/Import Assets/Font Setter-Packer")]
        public static void ImportAssetFontSetter()
        {
            Assets.ImportAsset("Font Setter-Packer.unitypackage", "hpjohn/Editor ExtensionsDesign");
        }
        
        [MenuItem("Tools/Setup/Import Assets/DOTween")]
        public static void ImportAssetDOTween()
        {
            Assets.ImportAsset("DOTween HOTween v2.unitypackage", "Demigiant/Editor ExtensionsAnimation");
        }
        
        [MenuItem("Tools/Setup/Import Assets/Super Tilemap Editor")]
        public static void ImportAssetSuperTilemapEditor()
        {
            Assets.ImportAsset("Super Tilemap Editor.unitypackage", "Creative Spore/Editor ExtensionsDesign");
        }
        
        [MenuItem("Tools/Setup/Import Assets/Replace Selected")]
        public static void ImportAssetReplaceSelected()
        {
            Assets.ImportAsset("Replace Selected.unitypackage", "Staggart Creations/Editor ExtensionsUtilities");
        }
        
        [MenuItem("Tools/Setup/Import Assets/Selection History")]
        public static void ImportAssetSelectionHistory()
        {
            Assets.ImportAsset("Selection History.unitypackage", "Staggart Creations/Editor ExtensionsUtilities");
        }
        
        [MenuItem("Tools/Setup/Import Assets/Screenshot Utility")]
        public static void ImportAssetScreenshotUtility()
        {
            Assets.ImportAsset("Screenshot Utility.unitypackage", "Staggart Creations/Editor ExtensionsUtilities");
        }
        
        [MenuItem("Tools/Setup/Import Assets/Bézier Path Creator")]
        public static void ImportAssetBzierPathCreator()
        {
            Assets.ImportAsset("Bzier Path Creator.unitypackage", "Sebastian Lague/Editor ExtensionsSystem");
        }

        #endregion

        private static class Folders
        {
            public static void CreateDefault(string root, params string[] folders)
            {
                var fullPath = Path.Combine(Application.dataPath, root);

                foreach (var folder in folders)
                {
                    var path = Path.Combine(fullPath, folder);
                    
                    if (!Directory.Exists(path))
                        Directory.CreateDirectory(path);
                }
            }
        }

        public static class Assets
        {
            public static void ImportAsset(string asset, string subfolder, string folder = "/Users/Recca/Library/Unity/Asset Store-5.x")
            {
                AssetDatabase.ImportPackage(Path.Combine(folder, subfolder, asset), false);
            }
        }
    }
}
