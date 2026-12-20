using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using TMPro;

public class GraphicsSettings : MonoBehaviour
{
    public TMP_Dropdown qualityDropdown;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        SceneManager.sceneLoaded += (scene, mode) => ApplyQuality(PlayerPrefs.GetInt("QualityLevel", 2));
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

        if (qualityIndex == 0) // Low — крупные ретро-пиксели на весь экран без чёрных полос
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
        else if (qualityIndex == 1) // Medium — средняя пиксельная чёткость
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
        else if (qualityIndex == 2) // High — максимальная чёткость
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















