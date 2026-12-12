using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;

public class Settings : MonoBehaviour
{
    public AudioSource audioSource;
    [Range(0, 1)] public float MasterVolume = 0.7f;
    [Range(0, 1)] public float MusicVolume = 0.7f;
    [Range(0, 1)] public float SfxVolume = 0.7f;
    private static Settings instance;
    public static Settings Instance { get { if(instance==null) new GameObject("Audio settings").AddComponent<Settings>(); return instance; } }
    public bool SfxEnabled { get; private set; } = true;
    public void SetSfxEnabled(bool enabled) { SfxEnabled=enabled;PlayerPrefs.SetInt("Besieged.SfxEnabled",enabled?1:0);PlayerPrefs.Save(); }
    public bool MusicEnabled { get; private set; } = true;
    public void SetMusicEnabled(bool enabled) {MusicEnabled=enabled;PlayerPrefs.SetInt("Besieged.MusicEnabled",enabled?1:0);PlayerPrefs.Save();ApplyVolume();}
    public void SetMusicVolume(float volume) {MusicVolume=Mathf.Clamp01(volume);PlayerPrefs.SetFloat("Besieged.MusicVolume",MusicVolume);PlayerPrefs.Save();ApplyVolume();}

    int desktopWidth,desktopHeight;
    Coroutine displayChange;
    public void SetFullscreen(bool enabled)
    {
        PlayerPrefs.SetInt("Besieged.Fullscreen",enabled?1:0);PlayerPrefs.Save();
        if(desktopWidth<=0){desktopWidth=Mathf.Max(Screen.currentResolution.width,Display.main.systemWidth);desktopHeight=Mathf.Max(Screen.currentResolution.height,Display.main.systemHeight);}
        if(displayChange!=null)StopCoroutine(displayChange);displayChange=StartCoroutine(ApplyDisplay(enabled));
    }

    System.Collections.IEnumerator ApplyDisplay(bool enabled){
        int w=desktopWidth>0?desktopWidth:1920,h=desktopHeight>0?desktopHeight:1080;
        Screen.SetResolution(enabled?w:Mathf.Min(1600,Mathf.RoundToInt(w*.85f)),enabled?h:Mathf.Min(900,Mathf.RoundToInt(h*.85f)),enabled?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
        yield return null;yield return null;
        Canvas.ForceUpdateCanvases();AudioSettingsUI.RefreshDisplay();displayChange=null;
    }
    void Update(){if(Input.GetKeyDown(KeyCode.F11)||(Input.GetKeyDown(KeyCode.Return)&&(Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt))))SetFullscreen(!Screen.fullScreen);}
    private void OnValidate() { ApplyVolume(); }
    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        desktopWidth=Mathf.Max(Screen.currentResolution.width,Display.main.systemWidth);desktopHeight=Mathf.Max(Screen.currentResolution.height,Display.main.systemHeight);
        SfxEnabled=PlayerPrefs.GetInt("Besieged.SfxEnabled",1)!=0;
        MusicEnabled=PlayerPrefs.GetInt("Besieged.MusicEnabled",1)!=0;
        MusicVolume=PlayerPrefs.GetFloat("Besieged.MusicVolume",MusicVolume);
        // Explicit capture/window arguments take precedence over saved display preferences.
        var args=System.Environment.GetCommandLineArgs();
        if(!args.Contains("-besieged-capture")&&!args.Contains("-screen-fullscreen")&&!args.Contains("-screen-width")&&!args.Contains("-screen-height"))
            displayChange=StartCoroutine(InitialDisplay());
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += ConnectSettings;
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        ApplyVolume();
        var soundtrack=SoundtrackLibrary.Instance;
        gameObject.AddComponent<CouncilMusic>();
    }
    System.Collections.IEnumerator InitialDisplay()
    {
        // Let the native window initialise before selecting its render resolution.
        // Mode alone can stretch a remembered low-resolution backbuffer to desktop size.
        yield return null;
        yield return ApplyDisplay(PlayerPrefs.GetInt("Besieged.Fullscreen",1)==1);
    }
    private void OnDestroy() { SceneManager.sceneLoaded -= ConnectSettings; }
    private void ConnectSettings(Scene scene, LoadSceneMode mode)
    {
        // The menu and campaign share the persistent score, including custom tracks.
        // Silence the old campaign-only player before it can double the opening theme.
        foreach (var source in FindObjectsOfType<AudioSource>())
        {
            if (source == audioSource || source.gameObject.scene != scene) continue;
            if (source.GetComponent<AudioSingleton>() == null &&
                !(source.gameObject.name == "Audio" && source.playOnAwake)) continue;
            source.playOnAwake = false;
            source.Stop();
            source.enabled = false;
        }
        ApplyVolume();
    }
    private void ApplyVolume()
    {
        if (audioSource != null) {audioSource.volume = MasterVolume * MusicVolume;audioSource.mute=!MusicEnabled;}
    }
}
