using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;

public class LocalizeDropdown : MonoBehaviour {
    public TableReference tableReference;
    private Dropdown Dropdown => GetComponent<Dropdown>();
    private Dropdown.OptionData[] _initialOptions;
    private IDictionary<string, string> _initialToLocalized = new Dictionary<string, string>();

    private void Start() {
        _initialOptions = Dropdown.options.ToArray();
        UpdateDropdownOptions();
    }

    private void UpdateDropdownOptions(Locale locale = null) {
        var previouslySelected = GetSelectedOption();
        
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
        
        SetSelectedOption(previouslySelected);

        // Dropdown.onValueChanged.AddListener(UpdateSelectedOptionIndex);
        // Dropdown.onValueChanged.RemoveListener(UpdateSelectedOptionIndex);
    }

    public string GetSelectedOption() {
        var selectedString = Dropdown.options[Dropdown.value].text;
        var initialString = _initialToLocalized.SingleOrDefault(kv => kv.Value == selectedString).Key;
        return initialString ?? selectedString; // if no value was found, probably the initial key is selected
    }
    
    public void SetSelectedOption(string initialOption) {
        var localizedString = _initialToLocalized[initialOption];
        Dropdown.value = Dropdown.options.Select((o, i) => (o, i)).Single(oi => oi.o.text == localizedString).i;
    }

    private void OnEnable() {
        LocalizationSettings.SelectedLocaleChanged += UpdateDropdownOptions;
    }

    private void OnDisable() {
        LocalizationSettings.SelectedLocaleChanged -= UpdateDropdownOptions;
    }

    private void OnDestroy() {
        LocalizationSettings.SelectedLocaleChanged -= UpdateDropdownOptions;
    }
}