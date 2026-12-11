using UnityEngine;
using System.Collections;

public class ShotgunController : MonoBehaviour
{
    [Header("Aiming & Visuals")]
    public Camera mainCamera;
    public Transform visualTransform;
    public float aimAngleOffset = 0f;

    [Header("Weapon Stats")]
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

    [Header("Muzzle & Bullet Line")]
    public Transform muzzlePoint;
    public Color lineColor = Color.yellow;
    public float lineWidth = 0.05f;
    public float lineDuration = 0.06f;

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
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        currentAmmo = maxAmmo;
    }

    void Update()
    {
        AimAtMouse();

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

    void AimAtMouse()
    {
        if (mainCamera == null) return;

        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mouseWorldPos - transform.position;

        if (direction.sqrMagnitude < 0.0001f) return;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        if (visualTransform != null)
        {
            visualTransform.rotation = Quaternion.Euler(0f, 0f, angle + aimAngleOffset);
        }
    }

    void Shoot()
    {
        currentAmmo--;

        if (rb != null)
        {
            rb.AddForce(-transform.up * recoilForce, ForceMode2D.Impulse);
        }

        Vector3 startPos = muzzlePoint != null ? muzzlePoint.position : transform.position;
        float angleStep = pelletCount > 1 ? spreadAngle / (pelletCount - 1) : 0f;
        float minAngle = -spreadAngle / 2f;

        for (int i = 0; i < pelletCount; i++)
        {
            float currentSpread = minAngle + (angleStep * i);
            Quaternion spreadRotation = Quaternion.Euler(0f, 0f, transform.eulerAngles.z + currentSpread);
            Vector2 shootDir = spreadRotation * Vector2.up;

            RaycastHit2D hit = Physics2D.Raycast(startPos, shootDir, range, hitLayer);

            if (hit.collider != null)
            {
                DrawLine(startPos, hit.point);

                Enemy enemy = hit.collider.GetComponentInParent<Enemy>();
                bool isEnemy = enemy != null || hit.collider.CompareTag(enemyTag);
                GameObject chosenEffect = isEnemy ? enemyHitEffectPrefab : wallHitEffectPrefab;

                SpawnHitEffect(chosenEffect, hit.point, hit.normal);

                if (enemy != null)
                {
                    enemy.OnShot(shootDir, hit.point);
                }
                else if (isEnemy)
                {
                    Destroy(hit.collider.transform.root.gameObject);
                }
            }
            else
            {
                Vector3 endPos = startPos + (Vector3)(shootDir * range);
                DrawLine(startPos, endPos);
            }
        }
    }

    void DrawLine(Vector3 startPos, Vector3 endPos)
    {
        GameObject lineObj = new GameObject("BulletLine");
        LineRenderer lr = lineObj.AddComponent<LineRenderer>();

        lr.useWorldSpace = true;
        lr.positionCount = 2;
        lr.SetPosition(0, startPos);
        lr.SetPosition(1, endPos);

        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = lineColor;
        lr.endColor = lineColor;

        Destroy(lineObj, lineDuration);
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