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
            _ambienceSource.clip = CreateAmbientDroneClip("AMB_CosmicSpace", 6.0f);
            _ambienceSource.Play();
        }

        private void Update()
        {
            if (Input.GetKeyDown(toggleAmbienceKey) && _ambienceSource != null)
            {
                _ambienceMuted = !_ambienceMuted;
                _ambienceSource.mute = _ambienceMuted;
            }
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

        private static AudioClip CreateAmbientDroneClip(string name, float duration)
        {
            const int sampleRate = 22050;
            int samples = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[samples];

            // Loop-aligned low cosmic fifth/octave harmonics
            float baseHz = 73.42f; // D2
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / sampleRate;
                float swell = 0.72f + 0.28f * Mathf.Sin(2f * Mathf.PI * (t / duration));
                float d2 = Mathf.Sin(2f * Mathf.PI * baseHz * t) * 0.45f;
                float a2 = Mathf.Sin(2f * Mathf.PI * (baseHz * 1.5f) * t) * 0.25f;
                float d3 = Mathf.Sin(2f * Mathf.PI * (baseHz * 2.0f) * t) * 0.15f;
                data[i] = (d2 + a2 + d3) * swell * 0.4f;
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
