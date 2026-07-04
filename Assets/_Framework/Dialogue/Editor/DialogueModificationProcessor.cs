using System.IO;
using UnityEditor;

namespace Framework.Dialogue.Editor
{
    /// <summary>
    /// <see cref="AssetModificationProcessor"/> that keeps a <see cref="Dialogue"/> asset's
    /// <see cref="UnityEngine.ScriptableObject"/> <c>.name</c> in sync with its filename when the asset is
    /// renamed within its folder. Ported from RPG-master's GameDev.tv <c>DialogueModificationProcessor</c>.
    /// <para>
    /// Modernized only by relocation into the dedicated <c>Framework.Dialogue.Editor</c> assembly and its
    /// <c>Framework.Dialogue.Editor</c> namespace; the move-detection logic is unchanged.
    /// </para>
    /// </summary>
    public class DialogueModificationProcessor : AssetModificationProcessor
    {
        private static AssetMoveResult OnWillMoveAsset(string sourcePath, string destinationPath)
        {
            Dialogue dialogue = AssetDatabase.LoadMainAssetAtPath(sourcePath) as Dialogue;
            if (dialogue == null)
            {
                return AssetMoveResult.DidNotMove;
            }

            // Only re-sync the display name on an in-folder rename, not a genuine move to another folder.
            if (Path.GetDirectoryName(sourcePath) != Path.GetDirectoryName(destinationPath))
            {
                return AssetMoveResult.DidNotMove;
            }

            dialogue.name = Path.GetFileNameWithoutExtension(destinationPath);
            return AssetMoveResult.DidNotMove;
        }
    }
}
