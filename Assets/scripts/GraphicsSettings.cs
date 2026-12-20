using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using TMPro;

public class GraphicsSettings : MonoBehaviour
{
    public TMP_Dropdown qualityDropdown;
    public Slider volumeSlider; // Ползунок громкости звука

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded += (scene, mode) =>
        {
            ApplyQuality(PlayerPrefs.GetInt("QualityLevel", 2));
            AudioListener.volume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        };
    }

    void OnEnable()
    {
        int savedQuality = PlayerPrefs.GetInt("QualityLevel", 2);
        if (qualityDropdown != null)
        {
            qualityDropdown.SetValueWithoutNotify(savedQuality);
            qualityDropdown.RefreshShownValue();
        }
        ApplyQuality(savedQuality);

        // Загружаем сохранённую громкость (по умолчанию 100%)
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        AudioListener.volume = savedVolume;
        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(savedVolume);
        }
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat("MasterVolume", volume);
        PlayerPrefs.Save();
    }

    public void SetQuality(int qualityIndex)
    {
        PlayerPrefs.SetInt("QualityLevel", qualityIndex);
        PlayerPrefs.Save();
        ApplyQuality(qualityIndex);
    }

    public static void ApplyQuality(int qualityIndex)
    {
        PixelPerfectCamera ppc = FindFirstObjectByType<PixelPerfectCamera>();

        if (qualityIndex == 0)
        {
            QualitySettings.SetQualityLevel(0);
            if (ppc != null)
            {
                ppc.enabled = true;
                ppc.upscaleRT = true;
                ppc.assetsPPU = 8;
                ppc.refResolutionX = 160;
                ppc.refResolutionY = 90;
                ppc.cropFrame = PixelPerfectCamera.CropFrame.None;
            }
        }
        else if (qualityIndex == 1)
        {
            QualitySettings.SetQualityLevel(2);
            if (ppc != null)
            {
                ppc.enabled = true;
                ppc.upscaleRT = true;
                ppc.assetsPPU = 16;
                ppc.refResolutionX = 320;
                ppc.refResolutionY = 180;
                ppc.cropFrame = PixelPerfectCamera.CropFrame.None;
            }
        }
        else if (qualityIndex == 2)
        {
            QualitySettings.SetQualityLevel(5);
            if (ppc != null)
            {
                ppc.enabled = false;
            }
        }
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }
}
















