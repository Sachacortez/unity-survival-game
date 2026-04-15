using UnityEngine;

public class GemPickup : MonoBehaviour
{
    public GameObject gemPrefab;
    public float rotateSpeed = 90f;
    public float bobSpeed = 2f;
    public float bobHeight = 0.2f;

    private Vector3 startPos;
    private ParticleSystem collectFX;

    void Start()
    {
        startPos = transform.position;

        GameObject fxObj = new GameObject("CollectFX");
        fxObj.transform.SetParent(transform);
        fxObj.transform.localPosition = Vector3.zero;
        collectFX = fxObj.AddComponent<ParticleSystem>();

        var main = collectFX.main;
        main.startColor = Color.yellow;
        main.startSize = 0.15f;
        main.startSpeed = 3f;
        main.startLifetime = 0.5f;
        main.maxParticles = 20;
        main.loop = false;
        main.playOnAwake = false;

        var emission = collectFX.emission;
        emission.rateOverTime = 0;
        var burst = new ParticleSystem.Burst(0f, 15);
        emission.SetBursts(new ParticleSystem.Burst[] { burst });

        var shape = collectFX.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.2f;
    }

    void Update()
    {
        transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);
        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            collectFX.transform.SetParent(null);
            collectFX.Play();
            Destroy(collectFX.gameObject, 1f);

            GameManager.Instance.CollectGem();

            Vector3 newPos = new Vector3(
                Random.Range(-20f, 20f),
                0.25f,
                Random.Range(-20f, 20f)
            );

            Instantiate(gameObject, newPos, Quaternion.identity);

            Destroy(gameObject);
        }
}
}