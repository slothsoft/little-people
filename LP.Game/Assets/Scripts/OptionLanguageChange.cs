using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class OptionLanguageChange : MonoBehaviour
{
    private LocalizeDropdown _dropdown => GetComponent<LocalizeDropdown>();

    private void Start() {
        _dropdown.SetSelectedOption(GetInitialLocale());
    }

    public static string GetInitialLocale() {
        return PlayerPrefs.GetString(PlayerPrefsConstants.Language, LocalizationSettings.SelectedLocale.Identifier.Code);
    }

    public void OnChange() {
        var selectedOption = _dropdown.GetSelectedOption();
        PlayerPrefs.SetString(PlayerPrefsConstants.Language, selectedOption);
        LocalizationSettings.SelectedLocale = Locale.CreateLocale(new LocaleIdentifier(selectedOption));
    }

}
