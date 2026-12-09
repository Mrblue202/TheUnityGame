using UnityEngine;
using System.Collections;

public class ShotgunController : MonoBehaviour
{
    public float fireRate = 0.5f;
    public int maxAmmo = 6;
    public int currentAmmo;
    public float reloadTime = 1f;
    private bool isReloading = false;

    public int pelletCount = 6;
    public float spreadAngle = 20f;
    public float range = 10f;
    public LayerMask hitLayer;
    public string enemyTag = "Enemy";

    [Header("Bullet Tracer")]
    public Material tracerMaterial;
    public float tracerDuration = 0.06f;
    public float tracerStartWidth = 0.06f;
    public float tracerEndWidth = 0.01f;
    public Color tracerStartColor = Color.yellow;
    public Color tracerEndColor = new Color(1f, 0.8f, 0f, 0f);

    [Header("Particle Effects")]
    public GameObject enemyHitEffectPrefab;
    public GameObject wallHitEffectPrefab;
    public float effectLifetime = 2f;

    public float recoilForce = 5f;
    private Rigidbody2D rb;

    private float nextFireTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentAmmo = maxAmmo;
    }

    void Update()
    {
        if (isReloading) return;

        if (currentAmmo <= 0 || Input.GetKeyDown(KeyCode.R))
        {
            if (currentAmmo < maxAmmo)
            {
                StartCoroutine(Reload());
            }
            return;
        }

        if (Input.GetButtonDown("Fire1") && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        currentAmmo--;

        if (rb != null)
        {
            rb.AddForce(-transform.up * recoilForce, ForceMode2D.Impulse);
        }

        float angleStep = pelletCount > 1 ? spreadAngle / (pelletCount - 1) : 0f;
        float minAngle = -spreadAngle / 2f;
        Vector2 startPos = transform.position;

        for (int i = 0; i < pelletCount; i++)
        {
            float currentSpread = minAngle + (angleStep * i);
            Quaternion spreadRotation = Quaternion.Euler(0, 0, transform.eulerAngles.z + currentSpread);
            Vector2 shootDir = spreadRotation * Vector2.up;

            RaycastHit2D hit = Physics2D.Raycast(startPos, shootDir, range, hitLayer);
            Vector2 endPos = hit.collider != null ? hit.point : startPos + shootDir * range;

            StartCoroutine(SpawnTracer(startPos, endPos));

            if (hit.collider != null)
            {
                bool isEnemy = hit.collider.CompareTag(enemyTag);
                GameObject chosenEffect = isEnemy ? enemyHitEffectPrefab : wallHitEffectPrefab;

                SpawnHitEffect(chosenEffect, hit.point, hit.normal);

                if (isEnemy)
                {
                    Enemy enemy = hit.collider.GetComponentInParent<Enemy>();
                    if (enemy != null)
                    {
                        enemy.OnShot(shootDir, hit.point);
                    }
                    else
                    {
                        Destroy(hit.collider.gameObject);
                    }
                }
            }
        }
    }

    IEnumerator SpawnTracer(Vector2 startPos, Vector2 endPos)
    {
        GameObject tracerObj = new GameObject("BulletTracer");
        LineRenderer lr = tracerObj.AddComponent<LineRenderer>();

        lr.positionCount = 2;
        lr.SetPosition(0, new Vector3(startPos.x, startPos.y, 0f));
        lr.SetPosition(1, new Vector3(endPos.x, endPos.y, 0f));

        lr.useWorldSpace = true;
        lr.startWidth = tracerStartWidth;
        lr.endWidth = tracerEndWidth;
        lr.startColor = tracerStartColor;
        lr.endColor = tracerEndColor;
        lr.numCapVertices = 4;

        if (tracerMaterial != null)
        {
            lr.material = tracerMaterial;
        }
        else
        {
            lr.material = new Material(Shader.Find("Sprites/Default"));
        }

        yield return new WaitForSeconds(tracerDuration);
        Destroy(tracerObj);
    }

    void SpawnHitEffect(GameObject effectPrefab, Vector2 hitPoint, Vector2 hitNormal)
    {
        if (effectPrefab == null) return;

        Quaternion rotation = Quaternion.FromToRotation(Vector3.up, hitNormal);
        GameObject effectInstance = Instantiate(effectPrefab, hitPoint, rotation);

        ParticleSystem ps = effectInstance.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            ps.Play();
        }

        if (effectLifetime > 0f)
        {
            Destroy(effectInstance, effectLifetime);
        }
    }

    IEnumerator Reload()
    {
        isReloading = true;
        yield return new WaitForSeconds(reloadTime);
        currentAmmo = maxAmmo;
        isReloading = false;
    }
}