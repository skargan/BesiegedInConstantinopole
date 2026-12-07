using System;
using System.Collections.Generic;
using UnityEngine;

// Persistent presentation state. Combat panels own their score for their visible lifetime.
public sealed class CouncilMusic : MonoBehaviour
{
    [Serializable] class Effect { public string id, path; }
    [Serializable] class Catalogue { public string[] main, conflict, intrigue; public string finale; public Effect[] effects; }
    const int FinaleGroup = 3;
    readonly List<GameObject> finales = new List<GameObject>();
    const float Fade = 1.5f;
    static CouncilMusic instance;
    readonly List<GameObject> encounters = new List<GameObject>();
    readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    readonly List<GameObject> intrigues = new List<GameObject>();
    readonly int[] next = new int[3];
    Catalogue catalogue;
    AudioSource current, tail, effects;
    int group = -1;
    float blend, tailLevel, quietUntil;
    bool held;

    void Awake()
    {
        instance = this;
        catalogue = JsonUtility.FromJson<Catalogue>(Resources.Load<TextAsset>("Audio/Music/Score").text);
        tail = gameObject.AddComponent<AudioSource>();
        effects = gameObject.AddComponent<AudioSource>();
        tail.playOnAwake = effects.playOnAwake = false;
    }

    public static void Conflict(GameObject owner)
    {
        if (instance != null && owner != null && !instance.encounters.Contains(owner))
            instance.encounters.Add(owner);
    }

    public static void Intrigue(GameObject owner, bool active = true)
    {
        if (instance == null || owner == null) return;
        if (!active) instance.intrigues.Remove(owner);
        else if (!instance.intrigues.Contains(owner)) instance.intrigues.Add(owner);
    }

    public static void Silence(float seconds)
    {
        if (instance != null)
            instance.quietUntil = Mathf.Max(instance.quietUntil, Time.unscaledTime + seconds);
    }

    public static void Finale(GameObject owner)
    {
        if (instance != null && owner != null && !instance.finales.Contains(owner))
            instance.finales.Add(owner);
    }

    AudioClip Clip(string path)
    {
        if (!clips.TryGetValue(path, out var clip))
        {
            clip = Resources.Load<AudioClip>(path);
            clips[path] = clip;
            if (clip == null) Debug.LogWarning("Missing score clip " + path);
        }
        return clip;
    }

    public static void PlayEffect(string id, AudioSource localSource = null)
    {
        if (instance == null || !Settings.Instance.SfxEnabled) return;
        var entry = Array.Find(instance.catalogue.effects, e => e.id == id);
        if (entry == null) return;
        var clip = instance.Clip(entry.path);
        if (clip == null) return;
        if (localSource == null) { instance.effects.PlayOneShot(clip); return; }
        localSource.volume = Settings.Instance.MasterVolume * Settings.Instance.SfxVolume;
        localSource.clip = clip;
        localSource.Play();
    }

    void ChangeTrack(int target)
    {
        string title = catalogue.finale;
        if (target != FinaleGroup)
        {
            var list = target == 0 ? catalogue.main : target == 1 ? catalogue.conflict : catalogue.intrigue;
            if (list.Length == 0) return;
            title = list[next[target]];
            next[target] = (next[target] + 1) % list.Length;
        }
        var clip = Clip("Audio/Music/" + title);
        if (clip == null) return;
        // Adopt the scene's opening theme at its existing playback position.
        if (group == -1 && current.isPlaying && current.clip == clip)
        {
            blend = 1;
        }
        else
        {
            tail.Stop();
            if (current.isPlaying && current.clip != null)
            {
                tail.clip = current.clip;
                tail.timeSamples = current.timeSamples;
                tailLevel = blend;
                tail.Play();
            }
            current.clip = clip;
            current.volume = 0;
            current.Play();
            blend = 0;
        }
        current.loop = false;
        group = target;
    }

    void LateUpdate()
    {
        var settings = Settings.Instance;
        effects.mute = !settings.SfxEnabled;
        effects.volume = settings.MasterVolume * settings.SfxVolume;
        if (SoundtrackLibrary.Enabled && SoundtrackLibrary.Instance.Count > 0)
        {
            if (group >= 0 && current != null) current.volume = settings.MasterVolume * settings.MusicVolume;
            tail.Stop();
            group = -1;
            held = false;
            return;
        }
        if (settings.audioSource == null) return;
        if (current != settings.audioSource)
        {
            current = settings.audioSource;
            tail.Stop();
            next[0] = 0;
            group = -1;
            blend = 1;
            held = false;
        }
        encounters.RemoveAll(obj => obj == null || !obj.activeInHierarchy);
        intrigues.RemoveAll(obj => obj == null || !obj.activeInHierarchy);
        finales.RemoveAll(obj => obj == null || !obj.activeInHierarchy);
        int target = encounters.Count > 0 ? 1 : intrigues.Count > 0 && catalogue.intrigue?.Length > 0 ? 2 : 0;
        float volume = settings.MasterVolume * settings.MusicVolume;
        if (finales.Count > 0) target = FinaleGroup;
        current.mute = tail.mute = !settings.MusicEnabled;
        if (Time.unscaledTime < quietUntil)
        {
            tail.Stop();
            blend = Mathf.MoveTowards(blend, 0, Time.unscaledDeltaTime / .5f);
            current.volume = volume * blend;
            if (blend == 0 && current.isPlaying) { current.Pause(); held = true; }
            return;
        }
        if (held) { current.UnPause(); held = false; }
        bool advance = target != FinaleGroup && (!current.isPlaying || (current.clip != null && current.clip.length - current.time <= Fade && blend >= 1));
        if (target != group || advance)
            ChangeTrack(target);
        blend = Mathf.MoveTowards(blend, 1, Time.unscaledDeltaTime / Fade);
        current.volume = volume * blend;
        tail.volume = volume * tailLevel * (1 - blend);
        if (blend >= 1 && tail.isPlaying) tail.Stop();
    }
}
