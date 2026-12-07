# Named saves and custom background music — 5 November 2026

Campaign archives: explicit Save name label, framed single-line name field (60 characters), visible caret and selection, Enter submits Save campaign. Existing normal-campaign naming backend, checksums and Ironman restrictions retained. Named archive roundtrip tested with The Emperor's Test Council.

Settings > Soundtrack: Open soundtrack folder, Refresh tracks, custom playlist toggle and Next track. MP3/WAV/OGG top-level files in Application.persistentDataPath/Soundtrack, sorted by filename and repeated. Folder is created on demand and opened with the OS file browser. Music volume/mute remain Settings-owned; effects remain independently controlled. Built-in music resumes when custom playback is disabled. Unsupported files are ignored; decode errors show a message and back off for ten seconds. Files are loaded one at a time and replaced clips released. User preferences persist, campaign RNG untouched.

Verification: standalone runtime compile passed; latest DLL installed in private IonianPreview only. 58 combined exported-player assertions passed (50 desk assertions plus 8 preference/save/audio assertions). Tested named-save roundtrip, case-insensitive extension filtering, actual WAV decoding/playback, music mute and effects-setting preservation. Soundtrack screenshot reviewed at 1280x720. MP3/OGG decoder paths use Unity's platform audio loader but were not independently exercised with sample tracks. Open-folder OS action not invoked during automated checks. No public release or Git push claimed.

Build owner: include SaveMenu.cs, SoundtrackLibrary.cs, Settings.cs, CouncilMusic.cs, UI/AudioSettingsUI.cs. PalaceFigureCapture.cs includes isolated development checks. Settings selects an AudioSingleton music source or the legacy scene object Audio with playOnAwake, avoiding arbitrary effect players.

## Built-in campaign score

The music catalogue lives in `Assets/Resources/Audio/Music/Score.json`. Main and conflict are ordered playlists. Enter each recording's filename without the extension and place it alongside the catalogue. Keep The Last Ison first in main. It opens the campaign and returns in rotation after The Unbroken Tread. The Walls Answer belongs to conflict. A single-track list repeats. The scene's opening theme is adopted at its current position when possible.

Call `CouncilMusic.Conflict(visibleBattleObject)` when presenting a committed fight. Use a scene object that closes or becomes inactive when the engagement ends. Register the replacement panel when redrawing a battle. The director continues the same recording through successive exchanges and returns to the next main track after the last battle surface closes. Ordinary council navigation, reviewing fleet orders and inspecting enemy forces use main. Fade between tracks over 1.5 seconds using real time. Audio selection must never draw campaign randomness.

Call `CouncilMusic.Silence(seconds)` once at the dramatic beat. Wall and naval aftermath use 2.5 seconds, and a campaign ending uses six. Music fades down and resumes after the pause. Repainting an ordinary screen should never renew a pause. Player-selected custom music takes precedence over built-in cues and pauses.

Effects have stable IDs and Resources-relative paths in the effects list. Use `CouncilMusic.PlayEffect(id)` for a one-shot or pass the interaction's own AudioSource when its lifetime should follow the object. Discovery sounds demonstrate the latter. Keep SFX under the effects controls. Check the focus of the scene before adding a musical accent to a routine button.

For a new cue, record its title, source file, creator or supplier and commercial-use evidence in the asset sources. In a player, check track end, battle entry and exit, repeated panel redraw, a dramatic pause, music mute, effects mute and switching back from the custom library. Audition loudness and loop seams through headphones before a release.

The intrigue playlist opens with A Thousand Daggers in the Night. Cue it for the spy operations desk, mission reviews, the intelligence preparation, the assassin encounter, and Shaherezade’s intercepted letter and reveal. Her arrival and ordinary intelligence reports use the council score. Battle music takes priority over intrigue.
