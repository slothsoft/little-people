using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;

/// <summary>
/// This script uses the option texts as key to translate the dropdown into
/// different locales. 
/// </summary>
public class LocalizeDropdown : MonoBehaviour {
    public TableReference tableReference;
    private Dropdown Dropdown => GetComponent<Dropdown>();
    private Dropdown.OptionData[] _initialOptions;
    private readonly IDictionary<string, string> _initialToLocalized = new Dictionary<string, string>();

    private void Start() {
        _initialOptions = Dropdown.options.ToArray();
        InitDropdownOptions();
        SetSelectedOption(OptionLanguageChange.GetInitialLocale());
        GetComponentInChildren<Text>().text = Dropdown.options[Dropdown.value].text;
    }

    private void InitDropdownOptions(Locale locale = null) {
        Dropdown.options.Clear();
        _initialToLocalized.Clear();
        var localizedOptions = new List<string>();
        
        foreach (var initialOption in _initialOptions) {
            var text = initialOption.text;
            var localizedString = LocalizationSettings.StringDatabase.GetLocalizedString(tableReference, initialOption.text, locale);
            localizedString = string.IsNullOrEmpty(localizedString) ? text : localizedString;
            localizedOptions.Add(localizedString);
            _initialToLocalized.Add(text, localizedString);
        }
        
        Dropdown.options.AddRange(localizedOptions.OrderBy(o => o).Select(o => new Dropdown.OptionData(o)));
    }

    public string GetSelectedOption() {
        var selectedString = Dropdown.options[Dropdown.value].text;
        var initialString = _initialToLocalized.SingleOrDefault(kv => kv.Value == selectedString).Key;
        // if no value was found, probably the initial key is selected
        return string.IsNullOrEmpty(initialString) ? selectedString : initialString; 
    }
    
    public void SetSelectedOption(string initialOption) {
        if (_initialToLocalized.Count == 0) return;
        var localizedString = _initialToLocalized[initialOption];
        Dropdown.value = Dropdown.options.Select((o, i) => (o, i)).Single(oi => oi.o.text == localizedString).i;
    }

    private void OnEnable() {
        LocalizationSettings.SelectedLocaleChanged += UpdateDropdownOptions;
    }
    
    private void UpdateDropdownOptions(Locale locale) {
        var previouslySelected = GetSelectedOption();
        InitDropdownOptions(locale);
        SetSelectedOption(previouslySelected);
    }

    private void OnDisable() {
        LocalizationSettings.SelectedLocaleChanged -= UpdateDropdownOptions;
    }

    private void OnDestroy() {
        LocalizationSettings.SelectedLocaleChanged -= UpdateDropdownOptions;
    }
}