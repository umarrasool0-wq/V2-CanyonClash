using UnityEngine;
using UnityEngine.UI;

namespace CrowdCannon
{
    /// <summary>
    /// The enemy base at the end of the track. Every unit that reaches it deals damage and is used up.
    /// At 0 HP it blows apart and the level is won.
    /// </summary>
    public class EnemyTower : MonoBehaviour
    {
        [Tooltip("Tower HP: the number on its plate. Round 1 = 500, round 2 = 600, the boss = 1000.")]
        public int maxHp = 2000;
        [Tooltip("Units closer than this to the tower's centre hit it.")]
        public float radius = 1.4f;
        [Tooltip("Coins shown when the tower is destroyed.")]
        public int reward = 300;

        [Header("Enemy fire")]
        [Tooltip("The tower fires enemy units down the track.")]
        public bool sendEnemies = true;
        [Tooltip("Seconds after the first touch before it starts firing.")]
        public float firstShot = 1f;
        [Tooltip("Enemies the tower fires per second when the round starts.")]
        public float shotsPerSecond = 2f;
        [Tooltip("Fire rate added every second, so the pressure builds.")]
        public float rampPerSecond = 0.1f;
        [Tooltip("Most enemies per second the tower ramps up to.")]
        public float maxShotsPerSecond = 5f;
        [Tooltip("How wide its shots land across the track.")]
        public float spread = 2.6f;
        [Tooltip("Height enemy units hop out of the tower from.")]
        public float launchHeight = 2.4f;

        [Header("Enemy squads")]
        [Tooltip("On top of the steady fire, the tower sends a tight clump of enemies every few seconds. 0 turns squads off.")]
        public int squadSize = 12;
        [Tooltip("Enemies added to each squad after the last.")]
        public int squadGrowth = 2;
        [Tooltip("Seconds after the first touch before the first squad.")]
        public float squadFirst = 3f;
        [Tooltip("Seconds between enemy squads (a tight group down one lane).")]
        public float squadEvery = 5f;
        [Tooltip("Enemies per second while a squad pours out.")]
        public float squadRate = 16f;

        [Header("Brutes (big enemies, V2)")]
        [Tooltip("Seconds after the first touch before the first Brute. Below 0: no Brutes.")]
        public float bruteFirst = -1f;
        [Tooltip("Seconds between Brutes.")]
        public float bruteEvery = 7f;
        [Tooltip("Hit points of each Brute (player mobs it can absorb).")]
        public int bruteHp = 40;

        [Header("Visual (set up by the scene builder)")]
        public Transform visual;
        public Text hpText;
        public RectTransform hpFill;
        public GameObject hpRoot;
        public Transform[] debris;
        public Transform blast;
        [Tooltip("Flash white for a moment when hit.")]
        public Renderer[] flashRenderers;
        [Tooltip("Optional giant boss model animated on this tower (last round).")]
        public Boss boss;

        public int Hp { get; private set; }
        public bool Destroyed { get; private set; }
        public Vector2 Position { get { return new Vector2(transform.position.x, transform.position.z); } }

        float shake;
        float spawnPulse;
        float hitFlash;
        float platePunch;
        Vector3 plateHome = Vector3.one;
        bool plateCached;
        MaterialPropertyBlock block;
        float lastFlash = -1f;
        float blastT = -1f;
        float debrisT = -1f;
        Vector3[] debrisHome;
        Quaternion[] debrisHomeRot;
        Vector3[] debrisVel;
        Vector3[] debrisSpin;

        public void ResetTower()
        {
            Hp = maxHp;
            Destroyed = false;
            shake = 0f;
            spawnPulse = 0f;
            blastT = -1f;
            debrisT = -1f;
            if (visual != null)
            {
                visual.gameObject.SetActive(true);
                visual.localPosition = Vector3.zero;
                visual.localScale = Vector3.one;
            }
            if (hpRoot != null)
            {
                if (!plateCached) { plateHome = hpRoot.transform.localScale; plateCached = true; }
                hpRoot.SetActive(true);
                hpRoot.transform.localScale = plateHome;
            }
            hitFlash = 0f;
            platePunch = 0f;
            ApplyFlash();
            if (boss != null) boss.ResetBoss();
            if (blast != null) blast.gameObject.SetActive(false);
            CacheDebris();
            for (int i = 0; debris != null && i < debris.Length; i++)
            {
                debris[i].gameObject.SetActive(false);
                debris[i].localPosition = debrisHome[i];
                debris[i].localRotation = debrisHomeRot[i];
            }
            UpdateLabel();
        }

        /// <summary>Plays the tower's "firing" stretch.</summary>
        public void OnShotFired()
        {
            spawnPulse = 1f;
        }

        /// <summary>Where wave units appear: just in front of the tower.</summary>
        public Vector2 SpawnPoint { get { return new Vector2(transform.position.x, transform.position.z - radius - 0.9f); } }

        public void Damage(int amount)
        {
            if (Destroyed) return;
            Hp = Mathf.Max(0, Hp - amount);
            shake = Mathf.Min(1f, shake + 0.35f);
            hitFlash = Mathf.Min(1f, hitFlash + 0.5f);
            platePunch = 1f;
            UpdateLabel();
            if (Hp == 0) Explode();
        }

        Vector3 plateLocal;
        bool plateLocalCached;

        /// <summary>
        /// Moves the HP plate down when it would sit above the top of the screen (the giant boss on
        /// 16:9 phones, tablets and landscape), so its number always shows.
        /// </summary>
        public void KeepPlateOnScreen(Camera cam, float maxViewportY)
        {
            if (hpRoot == null || cam == null) return;
            Transform pt = hpRoot.transform;
            if (!plateLocalCached) { plateLocal = pt.localPosition; plateLocalCached = true; }
            pt.localPosition = plateLocal;
            Vector3 v = cam.WorldToViewportPoint(pt.position);
            // Brought 3 m toward the camera too, so the boss's head doesn't hide the plate once it is lower.
            if (v.z > 4f && v.y > maxViewportY) pt.position = cam.ViewportToWorldPoint(new Vector3(v.x, maxViewportY, v.z - 3f));
        }

        public void Tick(float dt)
        {
            if (hitFlash > 0f)
            {
                hitFlash = Mathf.Max(0f, hitFlash - dt * 7f);
                ApplyFlash();
            }
            if (platePunch > 0f && hpRoot != null && plateCached)
            {
                platePunch = Mathf.Max(0f, platePunch - dt * 6f);
                hpRoot.transform.localScale = plateHome * (1f + platePunch * 0.16f);
            }
            if (!Destroyed && visual != null)
            {
                shake = Mathf.Max(0f, shake - dt * 4f);
                float s = shake * 0.07f;
                visual.localPosition = new Vector3(Random.Range(-s, s), 0f, Random.Range(-s, s));
                spawnPulse = Mathf.Max(0f, spawnPulse - dt * 6f);
                float grow = Mathf.Sin(spawnPulse * Mathf.PI) * 0.07f;
                visual.localScale = new Vector3(1f + shake * 0.04f - grow * 0.4f, 1f - shake * 0.05f + grow, 1f + shake * 0.04f - grow * 0.4f);
            }

            if (blastT >= 0f && blast != null)
            {
                blastT += dt;
                float k = blastT / 0.35f;
                if (k >= 1f)
                {
                    blast.gameObject.SetActive(false);
                    blastT = -1f;
                }
                else
                {
                    float size = Mathf.Lerp(1f, 5f, Mathf.Sqrt(k)) * (1f - k * k);
                    blast.localScale = Vector3.one * size;
                }
            }

            if (debrisT >= 0f && debris != null)
            {
                debrisT += dt;
                bool done = debrisT > 1.8f;
                for (int i = 0; i < debris.Length; i++)
                {
                    Transform d = debris[i];
                    if (done)
                    {
                        d.gameObject.SetActive(false);
                        continue;
                    }
                    debrisVel[i].y -= 22f * dt;
                    Vector3 p = d.localPosition + debrisVel[i] * dt;
                    if (p.y < 0.15f)
                    {
                        p.y = 0.15f;
                        debrisVel[i].y *= -0.35f;
                        debrisVel[i].x *= 0.7f;
                        debrisVel[i].z *= 0.7f;
                    }
                    d.localPosition = p;
                    d.Rotate(debrisSpin[i] * dt, Space.Self);
                }
                if (done) debrisT = -1f;
            }
        }

        void Explode()
        {
            Destroyed = true;
            if (visual != null) visual.gameObject.SetActive(false);
            if (hpRoot != null) hpRoot.SetActive(false);
            if (blast != null)
            {
                blast.gameObject.SetActive(true);
                blast.localScale = Vector3.one;
                blastT = 0f;
            }
            CacheDebris();
            for (int i = 0; debris != null && i < debris.Length; i++)
            {
                debris[i].gameObject.SetActive(true);
                debris[i].localPosition = debrisHome[i];
                Vector3 outward = debrisHome[i];
                outward.y = 0f;
                if (outward.sqrMagnitude < 0.01f) outward = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
                outward = outward.normalized;
                debrisVel[i] = outward * Random.Range(3f, 7f) + Vector3.up * Random.Range(6f, 11f);
                debrisSpin[i] = new Vector3(Random.Range(-540f, 540f), Random.Range(-540f, 540f), Random.Range(-540f, 540f));
            }
            debrisT = 0f;
        }

        void ApplyFlash()
        {
            if (flashRenderers == null || flashRenderers.Length == 0) return;
            if (block == null) block = new MaterialPropertyBlock();
            float f = hitFlash * 0.55f;
            if (f <= 0.001f) f = 0f;
            // Never clear the block by passing null: Luna crashes on it. Black emission means "no flash".
            if (f == 0f && lastFlash == 0f) return;
            lastFlash = f;
            for (int i = 0; i < flashRenderers.Length; i++)
            {
                Renderer r = flashRenderers[i];
                if (r == null) continue;
                r.GetPropertyBlock(block);
                block.SetColor("_Emission", new Color(f, f * 0.95f, f * 0.9f, 1f));
                r.SetPropertyBlock(block);
            }
        }

        void CacheDebris()
        {
            if (debris == null) return;
            if (debrisHome != null && debrisHome.Length == debris.Length) return;
            debrisHome = new Vector3[debris.Length];
            debrisHomeRot = new Quaternion[debris.Length];
            debrisVel = new Vector3[debris.Length];
            debrisSpin = new Vector3[debris.Length];
            for (int i = 0; i < debris.Length; i++)
            {
                debrisHome[i] = debris[i].localPosition;
                debrisHomeRot[i] = debris[i].localRotation;
            }
        }

        void UpdateLabel()
        {
            if (hpText != null) hpText.text = FormatHp(Hp);
            if (hpFill != null)
            {
                float k = maxHp > 0 ? (float)Hp / maxHp : 0f;
                hpFill.anchorMax = new Vector2(k, 1f);
            }
        }

        /// <summary>Up to 9,999 shows in full; 12,345 shows as 12.3K.</summary>
        public static string FormatHp(int hp)
        {
            if (hp < 10000) return hp.ToString();
            int tenths = hp / 100;
            return (tenths / 10) + "." + (tenths % 10) + "K";
        }
    }
}
