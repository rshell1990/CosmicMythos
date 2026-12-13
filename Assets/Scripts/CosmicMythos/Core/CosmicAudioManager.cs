using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Synthesizes retro chiptune/pixel-art SFX procedurally at runtime via AudioClip.Create
    /// so every shot, hit, pickup, door slam, bomb, and card cycle has crisp audio feedback
    /// without external audio file dependencies.
    /// </summary>
    public class CosmicAudioManager : MonoBehaviour
    {
        public static CosmicAudioManager Instance { get; private set; }

        [Range(0f, 1f)] public float masterVolume = 0.45f;
        [Range(0f, 0.4f)] public float ambienceVolume = 0.12f;
        public KeyCode toggleAmbienceKey = KeyCode.N;

        private AudioSource _sfxSource;
        private AudioSource _ambienceSource;
        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();
        private readonly Dictionary<GodAspect, AudioClip> _floorMusicClips = new Dictionary<GodAspect, AudioClip>();
        private AudioClip _bossMusicClip;
        private GodAspect _activeFloorGod = GodAspect.Life;
        private bool _isBossMusicActive;
        private float _musicFadeIn = 1f;
        private float _lastTearTime;
        private float _lastHitTime;
        private bool _ambienceMuted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
            _sfxSource.spatialBlend = 0f;

            _ambienceSource = gameObject.AddComponent<AudioSource>();
            _ambienceSource.loop = true;
            _ambienceSource.spatialBlend = 0f;
            _ambienceSource.volume = ambienceVolume;

            GenerateClips();
            GenerateMusicThemes();
            ApplyActiveMusicClip();
        }

        private void Update()
        {
            if (Input.GetKeyDown(toggleAmbienceKey) && _ambienceSource != null)
            {
                _ambienceMuted = !_ambienceMuted;
                _ambienceSource.mute = _ambienceMuted;
            }

            if (_ambienceSource != null && _musicFadeIn < 1f)
            {
                _musicFadeIn = Mathf.MoveTowards(_musicFadeIn, 1f, Time.unscaledDeltaTime * 1.4f);
                _ambienceSource.volume = ambienceVolume * (_isBossMusicActive ? 1.25f : 1f) * _musicFadeIn;
            }
        }

        public void SetFloorTheme(GodAspect god)
        {
            _activeFloorGod = god == GodAspect.None ? GodAspect.Life : god;
            _isBossMusicActive = false;
            ApplyActiveMusicClip();
        }

        public void SetBossMusicActive(bool active)
        {
            if (_isBossMusicActive == active) return;
            _isBossMusicActive = active;
            ApplyActiveMusicClip();
        }

        private void ApplyActiveMusicClip()
        {
            if (_ambienceSource == null) return;

            AudioClip target = _isBossMusicActive
                ? _bossMusicClip
                : (_floorMusicClips.TryGetValue(_activeFloorGod, out AudioClip floorClip) ? floorClip : _bossMusicClip);

            if (target == null || _ambienceSource.clip == target) return;

            _ambienceSource.clip = target;
            _musicFadeIn = 0.05f;
            _ambienceSource.volume = ambienceVolume * _musicFadeIn;
            _ambienceSource.Play();
        }

        private void GenerateClips()
        {
            _clips["tear"] = CreateSweepClip("SFX_Tear", 0.09f, 520f, 240f, false, 0.35f);
            _clips["hit"] = CreateSweepClip("SFX_Hit", 0.07f, 220f, 95f, true, 0.4f);
            _clips["death"] = CreateSweepClip("SFX_Death", 0.18f, 340f, 70f, true, 0.5f);
            _clips["pickup"] = CreateArpClip("SFX_Pickup", 0.16f, new[] { 523.25f, 659.25f, 783.99f }, 0.4f);
            _clips["soulfire"] = CreateArpClip("SFX_SoulFire", 0.22f, new[] { 440f, 554.37f, 659.25f, 880f }, 0.45f);
            _clips["dash"] = CreateSweepClip("SFX_Dash", 0.12f, 280f, 620f, true, 0.3f);
            _clips["card"] = CreateSweepClip("SFX_Card", 0.05f, 700f, 920f, false, 0.28f);
            _clips["door"] = CreateSweepClip("SFX_Door", 0.15f, 140f, 65f, true, 0.45f);
            _clips["explosion"] = CreateSweepClip("SFX_Explosion", 0.32f, 160f, 35f, true, 0.65f);
            _clips["boss"] = CreateSweepClip("SFX_BossRoar", 0.42f, 115f, 48f, true, 0.55f);
            _clips["victory"] = CreateArpClip("SFX_Victory", 0.42f, new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.5f);
        }

        public void PlayTear()
        {
            if (Time.unscaledTime - _lastTearTime < 0.045f) return;
            _lastTearTime = Time.unscaledTime;
            Play("tear", Random.Range(0.94f, 1.08f));
        }

        public void PlayHit()
        {
            if (Time.unscaledTime - _lastHitTime < 0.04f) return;
            _lastHitTime = Time.unscaledTime;
            Play("hit", Random.Range(0.92f, 1.1f));
        }

        public void PlayEnemyDeath() => Play("death", Random.Range(0.9f, 1.1f));
        public void PlayPickup() => Play("pickup", 1f);
        public void PlaySoulFire() => Play("soulfire", 1f);
        public void PlayDash() => Play("dash", Random.Range(0.95f, 1.05f));
        public void PlayCardCycle() => Play("card", Random.Range(0.96f, 1.04f));
        public void PlayDoor() => Play("door", 1f);
        public void PlayExplosion() => Play("explosion", 1f);
        public void PlayBossRoar() => Play("boss", 1f);
        public void PlayVictory() => Play("victory", 1f);

        private void Play(string key, float pitch)
        {
            if (_sfxSource == null || !_clips.TryGetValue(key, out AudioClip clip) || clip == null) return;
            _sfxSource.pitch = pitch;
            _sfxSource.PlayOneShot(clip, masterVolume);
        }

        private static AudioClip CreateSweepClip(string name, float duration, float startFreq, float endFreq, bool addNoise, float gain)
        {
            const int sampleRate = 22050;
            int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[samples];
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float freq = Mathf.Lerp(startFreq, endFreq, t);
                phase += (2f * Mathf.PI * freq) / sampleRate;
                float env = (1f - t) * (1f - t);
                float wave = Mathf.Sin(phase);
                if (addNoise) wave = Mathf.Lerp(wave, Random.Range(-1f, 1f), 0.35f);
                data[i] = wave * env * gain;
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateArpClip(string name, float duration, float[] notes, float gain)
        {
            const int sampleRate = 22050;
            int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[samples];
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                int noteIdx = Mathf.Min(notes.Length - 1, Mathf.FloorToInt(t * notes.Length));
                float freq = notes[noteIdx];
                phase += (2f * Mathf.PI * freq) / sampleRate;
                float env = 1f - t;
                data[i] = Mathf.Sin(phase) * env * gain;
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private void GenerateMusicThemes()
        {
            _floorMusicClips[GodAspect.Life] = CreateThemeLoopClip(
                "MUS_Life", 4.8f,
                new[] { 146.83f, 185.00f, 220.00f, 246.94f, 293.66f, 220.00f, 185.00f, 164.81f },
                bassHz: 73.42f, intensity: 0.28f, isBoss: false);

            _floorMusicClips[GodAspect.Death] = CreateThemeLoopClip(
                "MUS_Death", 5.6f,
                new[] { 146.83f, 174.61f, 220.00f, 233.08f, 220.00f, 174.61f, 164.81f, 146.83f },
                bassHz: 73.42f, intensity: 0.24f, isBoss: false);

            _floorMusicClips[GodAspect.Elements] = CreateThemeLoopClip(
                "MUS_Elements", 4.4f,
                new[] { 130.81f, 155.56f, 196.00f, 220.00f, 233.08f, 196.00f, 174.61f, 146.83f },
                bassHz: 65.41f, intensity: 0.34f, isBoss: false);

            _floorMusicClips[GodAspect.Fate] = CreateThemeLoopClip(
                "MUS_Fate", 4.0f,
                new[] { 164.81f, 174.61f, 207.65f, 246.94f, 329.63f, 246.94f, 207.65f, 174.61f },
                bassHz: 82.41f, intensity: 0.32f, isBoss: false);

            _floorMusicClips[GodAspect.Dreams] = CreateThemeLoopClip(
                "MUS_Dreams", 5.2f,
                new[] { 174.61f, 220.00f, 246.94f, 277.18f, 293.66f, 246.94f, 220.00f, 196.00f },
                bassHz: 87.31f, intensity: 0.26f, isBoss: false);

            _bossMusicClip = CreateThemeLoopClip(
                "MUS_BossGuardian", 3.2f,
                new[] { 146.83f, 174.61f, 207.65f, 220.00f, 293.66f, 261.63f, 207.65f, 174.61f },
                bassHz: 73.42f, intensity: 0.62f, isBoss: true);
        }

        private static AudioClip CreateThemeLoopClip(
            string name,
            float duration,
            float[] notes,
            float bassHz,
            float intensity,
            bool isBoss)
        {
            const int sampleRate = 22050;
            int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[samples];
            float arpPhase = 0f;
            float bassPhase = 0f;
            int stepCount = notes.Length;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float norm = (float)i / samples;
                float stepPos = norm * stepCount;
                int stepIdx = Mathf.Min(stepCount - 1, Mathf.FloorToInt(stepPos));
                float stepFrac = stepPos - stepIdx;

                float noteHz = notes[stepIdx];
                arpPhase += (2f * Mathf.PI * noteHz) / sampleRate;
                float pulseSpeed = isBoss ? 4f : 2f;
                float subFrac = (stepFrac * pulseSpeed) % 1f;
                float noteEnv = Mathf.Clamp01(subFrac * 14f) * Mathf.Exp(-subFrac * (isBoss ? 4.5f : 3.0f));
                float arpWave = Mathf.Sin(arpPhase);
                if (isBoss) arpWave = Mathf.Clamp(arpWave * 1.45f, -0.85f, 0.85f);

                bassPhase += (2f * Mathf.PI * bassHz) / sampleRate;
                float bassPulse = isBoss ? (0.55f + 0.45f * Mathf.Sin(2f * Mathf.PI * (norm * 16f))) : (0.72f + 0.28f * Mathf.Sin(2f * Mathf.PI * norm));
                float bassWave = Mathf.Sin(bassPhase) * 0.48f + Mathf.Sin(bassPhase * 1.5f) * 0.22f;

                data[i] = (bassWave * bassPulse + arpWave * noteEnv * intensity) * 0.42f;
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
