using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class UIButtonSoundAssigner : EditorWindow
{
    [MenuItem("Tools/Assign Button Sounds")]
    private static void AssignSounds()
    {
        Button[] buttons = FindObjectsByType<Button>();

        int count = 0;

        foreach (Button button in buttons)
        {
            if (button.TryGetComponent<ButtonSound>(out _))
                continue;

            Undo.AddComponent<ButtonSound>(button.gameObject);
            count++;
        }

        Debug.Log($"ButtonSound component added to {count} buttons.");
    }
}
