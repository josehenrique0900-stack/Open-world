using UnityEngine;

// OPEN WORLD - Prototype 01
// Procedural Brazilian town blockout + third-person character + simple drivable car.
// Built for Unity 2022.3 LTS or newer. Uses Unity's built-in 3D primitives.

public class PrototypeBootstrap : MonoBehaviour
{
    public int blocks = 4;
    public float blockSize = 34f;
    public float roadWidth = 10f;

    private Transform player;
    private Transform car;
    private Camera cam;
    private Rigidbody carBody;
    private bool driving;
    private float carSteer;
    private float carThrottle;

    void Start()
    {
        BuildLighting();
        BuildTown();
        BuildCar();
        BuildPlayer();
        BuildCamera();
    }

    void Update()
    {
        if (player == null || car == null) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!driving && Vector3.Distance(player.position, car.position) < 3.5f)
            {
                driving = true;
                player.gameObject.SetActive(false);
            }
            else if (driving)
            {
                driving = false;
                player.gameObject.SetActive(true);
                player.position = car.position + car.right * 2.2f + Vector3.up * 0.2f;
            }
        }

        if (driving)
        {
            carThrottle = Input.GetAxis("Vertical");
            carSteer = Input.GetAxis("Horizontal");
        }
        else
        {
            MovePlayer();
        }

        UpdateCamera();
    }

    void FixedUpdate()
    {
        if (!driving || carBody == null) return;

        float speedFactor = Mathf.Clamp01(1f - carBody.velocity.magnitude / 34f);
        carBody.AddForce(car.forward * (carThrottle * 9500f * speedFactor), ForceMode.Force);
        carBody.AddTorque(Vector3.up * (carSteer * 2600f * Mathf.Clamp(carBody.velocity.magnitude / 5f, 0.25f, 1f)), ForceMode.Force);

        // Gentle rolling resistance and speed limit.
        carBody.AddForce(-carBody.velocity * 18f, ForceMode.Force);
        if (carBody.velocity.magnitude > 36f)
            carBody.velocity = carBody.velocity.normalized * 36f;
    }

    void BuildLighting()
    {
        RenderSettings ambientLight = default;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.68f, 0.70f, 0.73f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.72f, 0.82f, 0.90f);
        RenderSettings.fogDensity = 0.0025f;

        GameObject sun = new GameObject("Brazilian Noon Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
    }

    void BuildTown()
    {
        CreateCube("Ground", new Vector3(0, -0.6f, 0),
            new Vector3(190, 1, 190), new Color(0.25f, 0.43f, 0.24f), true);

        // Grid of roads and blocks.
        float span = blocks * blockSize;
        for (int i = 0; i <= blocks; i++)
        {
            float p = -span / 2f + i * blockSize;
            CreateCube("Road North-South", new Vector3(p, -0.03f, 0),
                new Vector3(roadWidth, 0.12f, span + roadWidth), new Color(0.16f, 0.17f, 0.18f), true);
            CreateCube("Road East-West", new Vector3(0, -0.02f, p),
                new Vector3(span + roadWidth, 0.12f, roadWidth), new Color(0.16f, 0.17f, 0.18f), true);
            CreateCube("Road Marking", new Vector3(p, 0.04f, 0),
                new Vector3(0.16f, 0.02f, span), new Color(0.88f, 0.82f, 0.56f), false);
            CreateCube("Road Marking", new Vector3(0, 0.04f, p),
                new Vector3(span, 0.02f, 0.16f), new Color(0.88f, 0.82f, 0.56f), false);
        }

        // Brazilian-style low-rise homes and small shops around each block.
        Color[] wallColors = {
            new Color(0.83f, 0.72f, 0.55f), new Color(0.78f, 0.80f, 0.72f),
            new Color(0.72f, 0.77f, 0.82f), new Color(0.85f, 0.78f, 0.68f),
            new Color(0.76f, 0.68f, 0.61f)
        };

        for (int x = 0; x < blocks; x++)
        for (int z = 0; z < blocks; z++)
        {
            float cx = -span / 2f + (x + 0.5f) * blockSize;
            float cz = -span / 2f + (z + 0.5f) * blockSize;

            for (int n = 0; n < 4; n++)
            {
                float ox = (n % 2 == 0 ? -8f : 8f);
                float oz = (n < 2 ? -8f : 8f);
                float h = Random.Range(5f, 9f);
                Color c = wallColors[Random.Range(0, wallColors.Length)];
                Vector3 pos = new Vector3(cx + ox, h / 2f, cz + oz);
                CreateCube("House / Shop", pos, new Vector3(9f, h, 9f), c, true);
                CreateCube("Flat Roof", pos + Vector3.up * (h / 2f + 0.18f),
                    new Vector3(9.4f, 0.35f, 9.4f), new Color(0.35f, 0.31f, 0.28f), true);
                CreateCube("Front Door", new Vector3(pos.x, 1.1f, pos.z - 4.56f),
                    new Vector3(1.3f, 2.2f, 0.12f), new Color(0.25f, 0.16f, 0.10f), false);
            }
        }

        // A little town square.
        CreateCube("Town Square", new Vector3(0, 0.08f, 0),
            new Vector3(13f, 0.2f, 13f), new Color(0.55f, 0.58f, 0.49f), true);
        CreateCube("Square Fountain Base", new Vector3(0, 0.55f, 0),
            new Vector3(3.2f, 0.9f, 3.2f), new Color(0.52f, 0.61f, 0.64f), true);
        CreateCube("Fountain Water", new Vector3(0, 1.03f, 0),
            new Vector3(2.7f, 0.08f, 2.7f), new Color(0.20f, 0.55f, 0.72f), false);
    }

    void BuildPlayer()
    {
        GameObject p = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        p.name = "Player - Third Person";
        p.transform.position = new Vector3(-5f, 1.1f, -13f);
        p.transform.localScale = new Vector3(0.85f, 1f, 0.85f);
        p.GetComponent<Renderer>().material.color = new Color(0.18f, 0.24f, 0.34f);
        p.AddComponent<PlayerMarker>();
        player = p.transform;
    }

    void BuildCar()
    {
        GameObject c = new GameObject("Starter Sedan");
        c.transform.position = new Vector3(-1f, 0.85f, -13f);
        car = c.transform;

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Car Body";
        body.transform.SetParent(car);
        body.transform.localPosition = new Vector3(0, 0.15f, 0);
        body.transform.localScale = new Vector3(2f, 0.75f, 4.1f);
        body.GetComponent<Renderer>().material.color = new Color(0.12f, 0.30f, 0.62f);

        GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.name = "Cabin";
        cabin.transform.SetParent(car);
        cabin.transform.localPosition = new Vector3(0, 0.75f, -0.15f);
        cabin.transform.localScale = new Vector3(1.65f, 0.7f, 2.05f);
        cabin.GetComponent<Renderer>().material.color = new Color(0.22f, 0.32f, 0.38f);

        for (int side = -1; side <= 1; side += 2)
        for (int axle = -1; axle <= 1; axle += 2)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Wheel";
            wheel.transform.SetParent(car);
            wheel.transform.localPosition = new Vector3(side * 1.02f, -0.25f, axle * 1.35f);
            wheel.transform.localRotation = Quaternion.Euler(0, 0, 90);
            wheel.transform.localScale = new Vector3(0.72f, 0.22f, 0.72f);
            wheel.GetComponent<Renderer>().material.color = new Color(0.06f, 0.06f, 0.06f);
        }

        carBody = c.AddComponent<Rigidbody>();
        carBody.mass = 1250f;
        carBody.drag = 0.15f;
        carBody.angularDrag = 1.8f;
        carBody.centerOfMass = new Vector3(0, -0.45f, 0);
        c.AddComponent<BoxCollider>().size = new Vector3(2f, 1.35f, 4.1f);
    }

    void BuildCamera()
    {
        GameObject cameraObject = new GameObject("Follow Camera");
        cam = cameraObject.AddComponent<Camera>();
        cameraObject.tag = "MainCamera";
        cam.fieldOfView = 68f;
        UpdateCamera();
    }

    void UpdateCamera()
    {
        if (cam == null) return;
        Transform target = driving ? car : player;
        if (target == null) return;

        Vector3 focus = target.position + Vector3.up * (driving ? 1.2f : 1.4f);
        Vector3 desired = target.position - target.forward * (driving ? 7.5f : 5.5f)
                          + Vector3.up * (driving ? 3.3f : 2.7f);
        cam.transform.position = Vector3.Lerp(cam.transform.position, desired, Time.deltaTime * 5f);
        cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation,
            Quaternion.LookRotation(focus - cam.transform.position), Time.deltaTime * 7f);
    }

    void MovePlayer()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(h, 0, v);
        if (move.sqrMagnitude > 1f) move.Normalize();

        if (move.sqrMagnitude > 0.01f)
        {
            player.rotation = Quaternion.Slerp(player.rotation,
                Quaternion.LookRotation(move), Time.deltaTime * 10f);
            player.position += move * 4.2f * Time.deltaTime;
        }
    }

    GameObject CreateCube(string objectName, Vector3 position, Vector3 scale, Color color, bool collider)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = objectName;
        g.transform.position = position;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().material.color = color;
        if (!collider) Destroy(g.GetComponent<Collider>());
        return g;
    }
}

// Keeps this starter prototype self-contained.
public class PlayerMarker : MonoBehaviour { }