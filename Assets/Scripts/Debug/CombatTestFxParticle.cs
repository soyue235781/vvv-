using System;
using System.Collections.Generic;
using UnityEngine;

public enum CombatFeedbackSound
{
    Attack,
    Hit,
    ParryStart,
    ParrySuccess,
    Dash,
    Damage,
    Shock,
    EnemyAttack
}

public sealed class CombatTestFxParticle : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Vector3 velocity;
    private Vector3 startScale;
    private Vector3 endScale;
    private float angularVelocity;
    private float lifetime;
    private float elapsed;
    private Color startColor;

    public void Initialize(Vector3 velocity, float angularVelocity, float lifetime, Vector3 startScale, Vector3 endScale)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        this.velocity = velocity;
        this.angularVelocity = angularVelocity;
        this.lifetime = Mathf.Max(0.02f, lifetime);
        this.startScale = startScale;
        this.endScale = endScale;
        transform.localScale = startScale;
        startColor = spriteRenderer != null ? spriteRenderer.color : Color.white;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / lifetime);

        transform.position += velocity * Time.deltaTime;
        transform.Rotate(0f, 0f, angularVelocity * Time.deltaTime);
        transform.localScale = Vector3.Lerp(startScale, endScale, progress);

        if (spriteRenderer != null)
        {
            Color color = startColor;
            color.a *= 1f - progress;
            spriteRenderer.color = color;
        }

        if (elapsed >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}

public static class CombatFeedbackUtility
{
    private const int SampleRate = 22050;
    private static readonly Dictionary<CombatFeedbackSound, AudioClip> Clips = new Dictionary<CombatFeedbackSound, AudioClip>();

    public static void Play(AudioSource source, CombatFeedbackSound sound, float volume = 1f)
    {
        if (source == null)
        {
            return;
        }

        AudioClip clip = GetOrCreateClip(sound);
        if (clip != null)
        {
            source.PlayOneShot(clip, Mathf.Clamp01(volume));
        }
    }

    public static void SpawnBurst(
        Sprite sprite,
        Vector3 position,
        Color color,
        int count,
        float speed,
        float lifetime,
        int sortingOrder = 20)
    {
        if (sprite == null)
        {
            return;
        }

        for (int i = 0; i < count; i++)
        {
            float angle = (360f / Mathf.Max(1, count)) * i + UnityEngine.Random.Range(-14f, 14f);
            Vector3 direction = Quaternion.Euler(0f, 0f, angle) * Vector3.right;
            float particleSpeed = speed * UnityEngine.Random.Range(0.65f, 1.15f);

            GameObject particle = new GameObject("CombatFxParticle");
            particle.transform.position = position;
            SpriteRenderer renderer = particle.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;

            CombatTestFxParticle fx = particle.AddComponent<CombatTestFxParticle>();
            float size = UnityEngine.Random.Range(0.07f, 0.14f);
            fx.Initialize(
                direction * particleSpeed,
                UnityEngine.Random.Range(-420f, 420f),
                lifetime * UnityEngine.Random.Range(0.75f, 1.2f),
                Vector3.one * size,
                Vector3.one * size * 0.25f);
        }
    }

    public static void SpawnSlash(Sprite sprite, Vector3 position, Color color, float direction, float angle)
    {
        if (sprite == null)
        {
            return;
        }

        GameObject slash = new GameObject("CombatSlashFx");
        slash.transform.position = position;
        slash.transform.rotation = Quaternion.Euler(0f, 0f, direction >= 0f ? angle : 180f - angle);

        SpriteRenderer renderer = slash.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = 18;

        CombatTestFxParticle fx = slash.AddComponent<CombatTestFxParticle>();
        fx.Initialize(
            new Vector3(direction * 0.7f, 0f, 0f),
            direction * 160f,
            0.16f,
            new Vector3(1.35f, 0.1f, 1f),
            new Vector3(1.8f, 0.025f, 1f));
    }

    private static AudioClip GetOrCreateClip(CombatFeedbackSound sound)
    {
        if (Clips.TryGetValue(sound, out AudioClip clip) && clip != null)
        {
            return clip;
        }

        clip = sound switch
        {
            CombatFeedbackSound.Attack => CreateClip("Attack", 0.12f, 310f, 95f, 0.5f, 0.18f),
            CombatFeedbackSound.Hit => CreateClip("Hit", 0.09f, 130f, 48f, 0.65f, 0.75f),
            CombatFeedbackSound.ParryStart => CreateClip("ParryStart", 0.13f, 720f, 430f, 0.42f, 0.05f),
            CombatFeedbackSound.ParrySuccess => CreateClip("ParrySuccess", 0.2f, 850f, 1350f, 0.5f, 0.08f),
            CombatFeedbackSound.Dash => CreateClip("Dash", 0.14f, 210f, 75f, 0.42f, 0.35f),
            CombatFeedbackSound.Damage => CreateClip("Damage", 0.16f, 160f, 65f, 0.52f, 0.45f),
            CombatFeedbackSound.Shock => CreateClip("Shock", 0.22f, 480f, 1150f, 0.38f, 0.28f),
            CombatFeedbackSound.EnemyAttack => CreateClip("EnemyAttack", 0.15f, 190f, 62f, 0.48f, 0.32f),
            _ => null
        };

        Clips[sound] = clip;
        return clip;
    }

    private static AudioClip CreateClip(
        string name,
        float duration,
        float startFrequency,
        float endFrequency,
        float volume,
        float noiseAmount)
    {
        int sampleCount = Mathf.CeilToInt(duration * SampleRate);
        float[] samples = new float[sampleCount];
        double phase = 0d;
        System.Random random = new System.Random(name.GetHashCode());

        for (int i = 0; i < sampleCount; i++)
        {
            float progress = i / (float)sampleCount;
            float frequency = Mathf.Lerp(startFrequency, endFrequency, progress);
            phase += frequency / SampleRate;

            float envelope = Mathf.Pow(1f - progress, 2f);
            float tone = Mathf.Sin((float)(phase * Math.PI * 2d));
            float noise = (float)(random.NextDouble() * 2d - 1d);
            samples[i] = (tone * (1f - noiseAmount) + noise * noiseAmount) * volume * envelope;
        }

        AudioClip clip = AudioClip.Create($"CombatTest_{name}", sampleCount, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
