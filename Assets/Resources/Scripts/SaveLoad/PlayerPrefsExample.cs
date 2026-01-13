using UnityEngine;

public class PlayerPrefsExample : MonoBehaviour
{
    public void SaveData()
    {
        PlayerPrefs.SetString("KeybindJump", "Space");
    }

    public void LoadData()
    {
        if (PlayerPrefs.HasKey("KeybindJump"))
        {
            // Update input manager to set the saved keybinding for jump.
        }
        else
        {
            Debug.Log("Keybind is set to Default.");
        }
    }

    public void ClearData()
    {
        PlayerPrefs.DeleteKey("KeybindJump");
        PlayerPrefs.DeleteAll();
    }
}
