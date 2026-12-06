using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] AudioMixer mixer;
    [SerializeField] Slider musicSlider, sfxSlider;

    const string MusicKey = "MusicVol", SfxKey = "SfxVol", LocaleKey = "Locale";

    IEnumerator Start()
    {
        musicSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(MusicKey, 0.8f));
        sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(SfxKey, 0.8f));
        SetVolume(MusicKey, musicSlider.value);
        SetVolume(SfxKey, sfxSlider.value);
        musicSlider.onValueChanged.AddListener(v => SetVolume(MusicKey, v));
        sfxSlider.onValueChanged.AddListener(v => SetVolume(SfxKey, v));

        yield return LocalizationSettings.InitializationOperation;
        var locales = LocalizationSettings.AvailableLocales.Locales;
        int saved = PlayerPrefs.GetInt(LocaleKey, -1);
        if (saved >= 0 && saved < locales.Count)
            LocalizationSettings.SelectedLocale = locales[saved];
    }

    void SetVolume(string key, float value)
    {
        mixer.SetFloat(key, Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f);
        PlayerPrefs.SetFloat(key, value);
    }

    public void ToggleLanguage()
    {
        var locales = LocalizationSettings.AvailableLocales.Locales;
        int next = (locales.IndexOf(LocalizationSettings.SelectedLocale) + 1) % locales.Count;
        LocalizationSettings.SelectedLocale = locales[next];
        PlayerPrefs.SetInt(LocaleKey, next);
    }
}