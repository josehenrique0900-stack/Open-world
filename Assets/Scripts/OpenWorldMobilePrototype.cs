using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// OPEN WORLD - Mobile Prototype
// Small sunny Brazilian town + one touch-controlled sedan.
// Unity 2022.3 LTS or newer. Built-in primitives; no external assets required.

public class OpenWorldMobilePrototype : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoStartPrototype()
    {
        if (FindObjectOfType<OpenWorldMobilePrototype>() != null) return;
        var root = new GameObject("OPEN WORLD - Prototype Runtime");
        root.AddComponent<OpenWorldMobilePrototype>();
    }

    public int blocks = 3;
    public float blockSize = 32f;
    public float roadWidth = 9f;

    Rigidbody carBody;
    Transform car;
    Camera followCamera;
    float throttle;
    float steering;
    bool brake;
    float speed;
    Text speedText;

    void Start()
    {
        Random.InitState(27);
        SetupLighting();
        BuildTown();
        BuildCar();
        SetupCamera();
        BuildMobileUI();
    }

    void FixedUpdate()
    {
        if (carBody == null) return;

        float forwardSpeed = Vector3.Dot(carBody.velocity, car.forward);
        float engineForce = throttle * 7200f;
        carBody.AddForce(car.forward * engineForce, ForceMode.Force);

        float steerScale = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 3f);
        float direction = forwardSpeed >= 0 ? 1f : -1f;
        carBody.AddTorque(Vector3.up * steering * 1900f * steerScale * direction, ForceMode.Force);

        if (brake)
            carBody.AddForce(-carBody.velocity * 7.5f, ForceMode.Force);
        else
            carBody.AddForce(-carBody.velocity * 1.1f, ForceMode.Force);

        if (carBody.velocity.magnitude > 27f)
            carBody.velocity = carBody.velocity.normalized * 27f;
    }

    void Update()
    {
        if (carBody == null) return;
        speed = carBody.velocity.magnitude * 3.6f;
        if (speedText != null) speedText.text = Mathf.RoundToInt(speed) + " km/h";
        UpdateCamera();
    }

    void SetupLighting()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.72f, .73f, .76f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.70f, .82f, .91f);
        RenderSettings.fogDensity = .0028f;

        GameObject sun = new GameObject("Sunny Brazilian Daylight");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        sun.transform.rotation = Quaternion.Euler(48, -32, 0);
    }

    void BuildTown()
    {
        float span = blocks * blockSize;
        Cube("Terrain", new Vector3(0,-.7f,0), new Vector3(145,1,145), new Color(.27f,.43f,.25f), true);

        for (int i = 0; i <= blocks; i++)
        {
            float p = -span/2f + i*blockSize;
            Cube("Asphalt Avenue", new Vector3(p,-.05f,0), new Vector3(roadWidth,.12f,span+roadWidth), new Color(.17f,.18f,.19f), true);
            Cube("Asphalt Street", new Vector3(0,-.05f,p), new Vector3(span+roadWidth,.12f,roadWidth), new Color(.17f,.18f,.19f), true);
            Cube("Yellow Lane", new Vector3(p,.02f,0), new Vector3(.12f,.02f,span), new Color(.9f,.77f,.28f), false);
            Cube("Yellow Lane", new Vector3(0,.02f,p), new Vector3(span,.02f,.12f), new Color(.9f,.77f,.28f), false);
        }

        Color[] facades = {
            new Color(.83f,.72f,.56f), new Color(.75f,.80f,.72f),
            new Color(.68f,.76f,.83f), new Color(.86f,.78f,.67f),
            new Color(.78f,.67f,.59f)
        };

        for (int x=0; x<blocks; x++)
        for (int z=0; z<blocks; z++)
        {
            float cx = -span/2f + (x+.5f)*blockSize;
            float cz = -span/2f + (z+.5f)*blockSize;
            for (int n=0; n<4; n++)
            {
                float ox = (n%2==0 ? -8f : 8f);
                float oz = (n<2 ? -8f : 8f);
                float h = Random.Range(4.5f,8f);
                Vector3 pos = new Vector3(cx+ox,h/2f,cz+oz);
                Cube("Brazilian House / Store", pos, new Vector3(8.5f,h,8.5f), facades[Random.Range(0,facades.Length)], true);
                Cube("Roof", pos+Vector3.up*(h/2f+.16f), new Vector3(8.8f,.32f,8.8f), new Color(.36f,.25f,.20f), true);
                Cube("Front Door", new Vector3(pos.x,1.05f,pos.z-4.3f), new Vector3(1.2f,2.1f,.12f), new Color(.25f,.15f,.09f), false);
            }
        }

        // Small public square and gas-station-like canopy.
        Cube("Town Square", new Vector3(0,.04f,0), new Vector3(12,.18f,12), new Color(.57f,.59f,.50f), true);
        Cube("Square Fountain", new Vector3(0,.55f,0), new Vector3(2.8f,.9f,2.8f), new Color(.46f,.61f,.67f), true);
        Cube("Fountain Water", new Vector3(0,1.03f,0), new Vector3(2.3f,.06f,2.3f), new Color(.15f,.52f,.72f), false);

        Cube("Fuel Station Canopy", new Vector3(43,4,0), new Vector3(13,.6f,10), new Color(.88f,.82f,.67f), true);
        for(int i=0;i<3;i++)
            Cube("Fuel Pump", new Vector3(39+i*4,1.1f,0), new Vector3(.8f,2.2f,.8f), new Color(.85f,.85f,.82f), true);
    }

    void BuildCar()
    {
        GameObject root = new GameObject("Player Sedan");
        car = root.transform;
        car.position = new Vector3(-2f,.85f,-13f);

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Blue Sedan Body";
        body.transform.SetParent(car);
        body.transform.localPosition = new Vector3(0,.12f,0);
        body.transform.localScale = new Vector3(2f,.72f,4.15f);
        body.GetComponent<Renderer>().material.color = new Color(.08f,.25f,.62f);
        body.GetComponent<Collider>().enabled = false;

        GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.transform.SetParent(car);
        cabin.transform.localPosition = new Vector3(0,.72f,-.15f);
        cabin.transform.localScale = new Vector3(1.62f,.68f,2.1f);
        cabin.GetComponent<Renderer>().material.color = new Color(.18f,.30f,.37f);
        cabin.GetComponent<Collider>().enabled = false;

        for(int side=-1; side<=1; side+=2)
        for(int axle=-1; axle<=1; axle+=2)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.transform.SetParent(car);
            wheel.transform.localPosition = new Vector3(side*1.02f,-.25f,axle*1.35f);
            wheel.transform.localRotation = Quaternion.Euler(0,0,90);
            wheel.transform.localScale = new Vector3(.72f,.22f,.72f);
            wheel.GetComponent<Renderer>().material.color = new Color(.045f,.045f,.045f);
            wheel.GetComponent<Collider>().enabled = false;
        }

        carBody = root.AddComponent<Rigidbody>();
        carBody.mass = 1300f;
        carBody.drag = .12f;
        carBody.angularDrag = 2f;
        carBody.centerOfMass = new Vector3(0,-.48f,0);
        BoxCollider collider = root.AddComponent<BoxCollider>();
        collider.size = new Vector3(2f,1.35f,4.15f);
    }

    void SetupCamera()
    {
        GameObject go = new GameObject("Third Person Follow Camera");
        followCamera = go.AddComponent<Camera>();
        go.tag = "MainCamera";
        followCamera.fieldOfView = 66f;
        followCamera.transform.position = car.position - car.forward*8f + Vector3.up*4f;
    }

    void UpdateCamera()
    {
        Vector3 target = car.position + Vector3.up*1.1f;
        Vector3 desired = car.position - car.forward*7.8f + Vector3.up*3.2f;
        followCamera.transform.position = Vector3.Lerp(followCamera.transform.position, desired, Time.deltaTime*4.5f);
        followCamera.transform.rotation = Quaternion.Slerp(followCamera.transform.rotation,
            Quaternion.LookRotation(target-followCamera.transform.position), Time.deltaTime*5f);
    }

    void BuildMobileUI()
    {
        GameObject canvasObject = new GameObject("Mobile Controls");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject eventObject = new GameObject("EventSystem");
        eventObject.AddComponent<EventSystem>();
        eventObject.AddComponent<StandaloneInputModule>();

        speedText = MakeText(canvas.transform, "0 km/h", new Vector2(.5f,.92f), new Vector2(240,60), 28);

        MakeHoldButton(canvas.transform, "◀", new Vector2(.12f,.17f), new Vector2(115,105),
            () => steering=-1f, () => steering=0f);
        MakeHoldButton(canvas.transform, "▶", new Vector2(.27f,.17f), new Vector2(115,105),
            () => steering=1f, () => steering=0f);
        MakeHoldButton(canvas.transform, "ACELERAR", new Vector2(.84f,.20f), new Vector2(175,100),
            () => throttle=1f, () => throttle=0f);
        MakeHoldButton(canvas.transform, "FREIO", new Vector2(.84f,.08f), new Vector2(175,75),
            () => brake=true, () => brake=false);
        MakeHoldButton(canvas.transform, "RÉ", new Vector2(.66f,.09f), new Vector2(125,75),
            () => throttle=-.55f, () => throttle=0f);
    }

    Text MakeText(Transform parent, string value, Vector2 anchor, Vector2 size, int fontSize)
    {
        GameObject obj = new GameObject("HUD Text");
        obj.transform.SetParent(parent,false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin=rt.anchorMax=anchor; rt.anchoredPosition=Vector2.zero; rt.sizeDelta=size;
        Text text = obj.AddComponent<Text>();
        text.text=value; text.font=Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize=fontSize; text.alignment=TextAnchor.MiddleCenter; text.color=Color.white;
        return text;
    }

    void MakeHoldButton(Transform parent, string label, Vector2 anchor, Vector2 size, System.Action down, System.Action up)
    {
        GameObject obj = new GameObject(label);
        obj.transform.SetParent(parent,false);
        RectTransform rt=obj.AddComponent<RectTransform>();
        rt.anchorMin=rt.anchorMax=anchor; rt.anchoredPosition=Vector2.zero; rt.sizeDelta=size;
        Image image=obj.AddComponent<Image>(); image.color=new Color(.05f,.08f,.12f,.72f);
        Button button=obj.AddComponent<Button>();
        Text txt=MakeText(obj.transform,label, new Vector2(.5f,.5f), size, 22);
        txt.color=Color.white;
        HoldButton hold=obj.AddComponent<HoldButton>();
        hold.onDown=down; hold.onUp=up;
    }

    GameObject Cube(string objectName, Vector3 position, Vector3 scale, Color color, bool withCollider)
    {
        GameObject g=GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name=objectName; g.transform.position=position; g.transform.localScale=scale;
        g.GetComponent<Renderer>().material.color=color;
        if(!withCollider) Destroy(g.GetComponent<Collider>());
        return g;
    }
}

public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public System.Action onDown;
    public System.Action onUp;
    public void OnPointerDown(PointerEventData eventData) { onDown?.Invoke(); }
    public void OnPointerUp(PointerEventData eventData) { onUp?.Invoke(); }
    public void OnPointerExit(PointerEventData eventData) { onUp?.Invoke(); }
}