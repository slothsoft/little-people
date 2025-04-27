using UnityEngine;
using Button = UnityEngine.UI.Button;

public class SwitchEnablementOnClick : MonoBehaviour {
    public GameObject currentlyActive;
    public GameObject currentlyInactive;
    
    void Start() {
        var button = GetComponent<Button>();
        button.onClick.AddListener(Switch);
    }
    
    private void Switch()
    {
        currentlyActive.SetActive(false);
        currentlyInactive.SetActive(true);
    }
}
