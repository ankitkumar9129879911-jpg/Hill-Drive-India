using UnityEngine;

// Hill Drive India: procedural 3D side-view prototype.
// Uses WheelColliders for suspension/grip. Vehicle geometry is original placeholder art.
public class HillDriveGame : MonoBehaviour
{
    Rigidbody carBody;
    WheelCollider rearCollider, frontCollider;
    Transform rearVisual, frontVisual, vehicleVisual;
    Camera gameCamera;
    float throttle, touchThrottle, distance;
    Vector3 startPosition;
    Quaternion startRotation;
    GUIStyle hudStyle, buttonStyle, titleStyle;
    int vehicleIndex;
    bool showGarage;
    string garageMessage = "Starter vehicle unlocked";
    readonly int[] vehicleCoinCosts = { 0, 2500, 4000, 5500, 1200, 3200, 4800 };
    const string UnlockKeyPrefix = "HDI_VEHICLE_UNLOCK_";
    float cameraZoom = 6.2f;

    readonly string[] vehicleNames = {
        "Thar 4x4", "Scorpio SUV", "Sport Coupe", "Rally Sport",
        "Splendor Bike", "KTM Bike", "Adventure Bike"
    };
    readonly Color[] vehicleColors = {
        new Color(.12f,.42f,.78f), new Color(.16f,.19f,.22f),
        new Color(.12f,.12f,.14f), new Color(.68f,.08f,.06f),
        new Color(.08f,.08f,.08f), new Color(1f,.35f,.04f),
        new Color(.1f,.38f,.22f)
    };
    bool IsBike { get { return vehicleIndex >= 4; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bootstrap()
    {
        if (FindObjectOfType<HillDriveGame>() == null)
            new GameObject("HillDriveIndia").AddComponent<HillDriveGame>();
    }

    void Start()
    {
        Application.targetFrameRate = 60;
        BuildLighting();
        BuildTerrain();
        BuildVehiclePhysics();
        BuildCamera();
        startPosition = carBody.position;
        startRotation = carBody.rotation;
        hudStyle = new GUIStyle { fontSize = Mathf.Clamp(Screen.height / 38, 14, 24), normal = { textColor = Color.white } };
        buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = Mathf.Clamp(Screen.height / 42, 14, 22), fontStyle = FontStyle.Bold };
        titleStyle = new GUIStyle(hudStyle) { fontStyle = FontStyle.Bold, fontSize = Mathf.Clamp(Screen.height / 30, 17, 28) };
    }

    void BuildLighting()
    {
        var sun = new GameObject("Sun");
        var light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(45, -25, 0);
        RenderSettings.ambientLight = new Color(.58f, .6f, .66f);
    }

    void BuildTerrain()
    {
        const int segments = 520;
        const float step = .55f;
        var vertices = new Vector3[(segments + 1) * 2];
        var triangles = new int[segments * 6];
        for (int i = 0; i <= segments; i++)
        {
            float x = i * step - 8f;
            float y = TerrainHeight(x);
            vertices[i * 2] = new Vector3(x, y, 0);
            vertices[i * 2 + 1] = new Vector3(x, -20, 0);
            if (i < segments)
            {
                int t = i * 6, v = i * 2;
                triangles[t] = v; triangles[t + 1] = v + 2; triangles[t + 2] = v + 1;
                triangles[t + 3] = v + 1; triangles[t + 4] = v + 2; triangles[t + 5] = v + 3;
            }
        }
        var mesh = new Mesh { name = "ProceduralOffroadHills" };
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        var ground = new GameObject("Hilly Offroad Terrain");
        ground.AddComponent<MeshFilter>().sharedMesh = mesh;
        ground.AddComponent<MeshRenderer>().material = MakeMaterial(new Color(.22f, .46f, .22f));
        ground.AddComponent<MeshCollider>().sharedMesh = mesh;

        for (int i = 0; i < 24; i++)
        {
            var mountain = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            mountain.name = "Distant Mountain";
            mountain.transform.position = new Vector3(i * 12f - 6f, -1.8f + (i % 3) * .35f, 5f);
            mountain.transform.localScale = new Vector3(13f, 7f + (i % 4), 2f);
            mountain.GetComponent<Renderer>().material = MakeMaterial(new Color(.34f, .48f, .39f));
            Destroy(mountain.GetComponent<Collider>());
        }
    }

    float TerrainHeight(float x)
    {
        return -1.2f + Mathf.Sin(x * .22f) * 1.2f + Mathf.Sin(x * .61f) * .38f
             + Mathf.Sin(x * 1.7f) * .12f + Mathf.PerlinNoise((x + 100f) * .09f, .3f) * .7f;
    }

    void BuildVehiclePhysics()
    {
        var root = new GameObject("Player Vehicle Physics");
        root.transform.position = new Vector3(0, 1.25f, 0);
        carBody = root.AddComponent<Rigidbody>();
        carBody.mass = 850f;
        carBody.drag = .04f;
        carBody.angularDrag = 1.8f;
        carBody.interpolation = RigidbodyInterpolation.Interpolate;
        carBody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        carBody.centerOfMass = new Vector3(0, -.34f, 0);
        root.AddComponent<BoxCollider>().size = new Vector3(2.1f, .62f, .72f);

        vehicleVisual = new GameObject("Vehicle Model").transform;
        vehicleVisual.SetParent(root.transform, false);
        rearCollider = CreateWheelCollider("Rear Suspension", -.72f);
        frontCollider = CreateWheelCollider("Front Suspension", .72f);
        rearVisual = CreateWheelVisual("Rear Wheel");
        frontVisual = CreateWheelVisual("Front Wheel");
        BuildVehicleModel();
        ConfigureVehicle(0);
        // The starter SUV is always available. Other vehicles are bought with in-game coins.
        if (!PlayerPrefs.HasKey(UnlockKeyPrefix + "0"))
        {
            PlayerPrefs.SetInt(UnlockKeyPrefix + "0", 1);
            PlayerPrefs.Save();
        }
    }

    WheelCollider CreateWheelCollider(string objectName, float x)
    {
        var go = new GameObject(objectName);
        go.transform.SetParent(carBody.transform, false);
        go.transform.localPosition = new Vector3(x, -.35f, 0);
        // Rotate the standard WheelCollider so the vehicle drives along the screen's X axis.
        go.transform.localRotation = Quaternion.Euler(0, 90, 0);
        var wheel = go.AddComponent<WheelCollider>();
        wheel.radius = .42f;
        wheel.suspensionDistance = .28f;
        wheel.mass = 22f;
        wheel.wheelDampingRate = 1.4f;
        JointSpring spring = wheel.suspensionSpring;
        spring.spring = 30000f;
        spring.damper = 4200f;
        spring.targetPosition = .48f;
        wheel.suspensionSpring = spring;
        wheel.forceAppPointDistance = .12f;
        SetGrip(wheel, 1.65f, 1.9f);
        return wheel;
    }

    void SetGrip(WheelCollider wheel, float forwardGrip, float sideGrip)
    {
        WheelFrictionCurve forward = wheel.forwardFriction;
        forward.extremumSlip = .35f;
        forward.extremumValue = 1f;
        forward.asymptoteSlip = .8f;
        forward.asymptoteValue = .72f;
        forward.stiffness = forwardGrip;
        wheel.forwardFriction = forward;

        WheelFrictionCurve sideways = wheel.sidewaysFriction;
        sideways.extremumSlip = .22f;
        sideways.extremumValue = 1f;
        sideways.asymptoteSlip = .55f;
        sideways.asymptoteValue = .75f;
        sideways.stiffness = sideGrip;
        wheel.sidewaysFriction = sideways;
    }

    Transform CreateWheelVisual(string label)
    {
        var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        wheel.name = label;
        wheel.transform.SetParent(carBody.transform, false);
        wheel.transform.localScale = new Vector3(.82f, .22f, .82f);
        wheel.GetComponent<Renderer>().material = MakeMaterial(new Color(.055f,.055f,.06f));
        Destroy(wheel.GetComponent<Collider>());
        return wheel.transform;
    }

    void BuildVehicleModel()
    {
        for (int i = vehicleVisual.childCount - 1; i >= 0; i--)
            Destroy(vehicleVisual.GetChild(i).gameObject);

        Color paint = vehicleColors[vehicleIndex];
        bool bike = IsBike;
        if (bike)
        {
            AddPart("Fuel Tank", PrimitiveType.Sphere, new Vector3(0,.05f,0), new Vector3(.72f,.42f,.5f), paint);
            AddPart("Seat", PrimitiveType.Cube, new Vector3(-.18f,.34f,0), new Vector3(.78f,.13f,.42f), Color.black);
            AddPart("Engine", PrimitiveType.Cube, new Vector3(0,-.22f,0), new Vector3(.38f,.38f,.38f), new Color(.35f,.36f,.38f));
            AddPart("Front Fork", PrimitiveType.Cylinder, new Vector3(.56f,-.02f,0), new Vector3(.09f,.72f,.09f), new Color(.7f,.7f,.72f));
            AddPart("Handlebar", PrimitiveType.Cube, new Vector3(.66f,.42f,0), new Vector3(.4f,.07f,.12f), Color.black);
            AddPart("Rear Fender", PrimitiveType.Cube, new Vector3(-.57f,.17f,0), new Vector3(.42f,.08f,.46f), paint);
        }
        else
        {
            float length = vehicleIndex == 0 ? 2.15f : 2.35f;
            AddPart("Lower Chassis", PrimitiveType.Cube, new Vector3(0,-.08f,0), new Vector3(length,.48f,.72f), paint);
            AddPart("Cabin", PrimitiveType.Cube, new Vector3(-.08f,.39f,0), new Vector3(vehicleIndex == 0 ? 1.15f : 1.3f,.62f,.66f), paint);
            AddPart("Front Bonnet", PrimitiveType.Cube, new Vector3(.72f,.22f,0), new Vector3(.62f,.25f,.7f), paint);
            AddPart("Window Front", PrimitiveType.Cube, new Vector3(.22f,.43f,-.012f), new Vector3(.42f,.35f,.68f), new Color(.18f,.3f,.38f));
            AddPart("Window Rear", PrimitiveType.Cube, new Vector3(-.35f,.43f,-.012f), new Vector3(.42f,.35f,.68f), new Color(.18f,.3f,.38f));
            AddPart("Front Bumper", PrimitiveType.Cube, new Vector3(1.18f,-.12f,0), new Vector3(.16f,.18f,.8f), Color.gray);
            AddPart("Roof Rack", PrimitiveType.Cube, new Vector3(-.08f,.76f,0), new Vector3(1.12f,.07f,.78f), Color.black);
        }
    }

    void AddPart(string label, PrimitiveType shape, Vector3 position, Vector3 scale, Color color)
    {
        var part = GameObject.CreatePrimitive(shape);
        part.name = label;
        part.transform.SetParent(vehicleVisual, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().material = MakeMaterial(color);
        Destroy(part.GetComponent<Collider>());
    }

    bool IsVehicleUnlocked(int index)
    {
        return index == 0 || PlayerPrefs.GetInt(UnlockKeyPrefix + index, 0) == 1;
    }

    void BuyVehicleWithUnlimitedCoins(int index)
    {
        if (IsVehicleUnlocked(index))
        {
            ConfigureVehicle(index);
            garageMessage = vehicleNames[index] + " selected";
            return;
        }

        // Test economy: coin balance is intentionally unlimited, so no real payment is used.
        PlayerPrefs.SetInt(UnlockKeyPrefix + index, 1);
        PlayerPrefs.Save();
        ConfigureVehicle(index);
        garageMessage = vehicleNames[index] + " purchased with coins!";
    }

    void ConfigureVehicle(int index)
    {
        vehicleIndex = (index + vehicleNames.Length) % vehicleNames.Length;
        bool bike = IsBike;
        carBody.mass = bike ? 210f : (vehicleIndex == 0 ? 1050f : 1250f);
        carBody.centerOfMass = new Vector3(0, bike ? -.12f : -.36f, 0);
        rearCollider.mass = bike ? 12f : 26f;
        frontCollider.mass = bike ? 12f : 26f;
        float wheelRadius = bike ? .34f : (vehicleIndex == 0 ? .46f : .42f);
        rearCollider.radius = wheelRadius;
        frontCollider.radius = wheelRadius;
        float spacing = bike ? .78f : .82f;
        rearCollider.transform.localPosition = new Vector3(-spacing, bike ? -.28f : -.36f, 0);
        frontCollider.transform.localPosition = new Vector3(spacing, bike ? -.28f : -.36f, 0);
        rearCollider.suspensionDistance = bike ? .2f : .3f;
        frontCollider.suspensionDistance = bike ? .2f : .3f;
        SetGrip(rearCollider, bike ? 1.25f : 1.8f, bike ? 1.35f : 2.0f);
        SetGrip(frontCollider, bike ? 1.2f : 1.7f, bike ? 1.3f : 1.9f);
        BuildVehicleModel();
        carBody.velocity = Vector3.zero;
        carBody.angularVelocity = Vector3.zero;
        carBody.rotation = Quaternion.identity;
        SyncWheelVisuals();
    }

    void BuildCamera()
    {
        var go = new GameObject("Side View Camera");
        gameCamera = go.AddComponent<Camera>();
        gameCamera.orthographic = true;
        gameCamera.orthographicSize = cameraZoom;
        gameCamera.backgroundColor = new Color(.48f,.75f,.94f);
        gameCamera.clearFlags = CameraClearFlags.SolidColor;
        go.transform.position = new Vector3(0,5,-19);
        go.transform.rotation = Quaternion.LookRotation(new Vector3(0,-.18f,1));
        go.AddComponent<HillDriveCamera>().target = carBody.transform;
        go.tag = "MainCamera";
    }

    void Update()
    {
        if (carBody == null) return;
        float keyboard = 0;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) keyboard = 1;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) keyboard = -1;
        throttle = Mathf.Abs(keyboard) > .01f ? keyboard : touchThrottle;
        if (Input.GetKeyDown(KeyCode.R)) ResetCar();
        if (Input.GetKeyDown(KeyCode.G)) showGarage = !showGarage;
        distance = Mathf.Max(distance, Mathf.Max(0, carBody.position.x - startPosition.x));
        if (carBody.position.y < -12f) ResetCar();
    }

    void FixedUpdate()
    {
        if (carBody == null) return;
        float torque = IsBike ? 420f : (vehicleIndex == 0 ? 850f : 700f);
        float motor = throttle * torque;
        rearCollider.motorTorque = motor;
        frontCollider.motorTorque = IsBike ? 0f : motor * .72f;
        rearCollider.brakeTorque = Mathf.Abs(throttle) < .01f ? 20f : 0f;
        frontCollider.brakeTorque = Mathf.Abs(throttle) < .01f ? 12f : 0f;

        // Gentle roll stabilisation for a controllable side-view game.
        float roll = carBody.rotation.eulerAngles.z;
        if (roll > 180f) roll -= 360f;
        carBody.AddTorque(Vector3.forward * -roll * (IsBike ? 95f : 145f), ForceMode.Force);
        if (IsBike)
            carBody.AddTorque(Vector3.forward * -carBody.angularVelocity.z * 28f, ForceMode.Force);
        SyncWheelVisuals();
    }

    void SyncWheelVisuals()
    {
        SyncWheel(rearCollider, rearVisual);
        SyncWheel(frontCollider, frontVisual);
    }

    void SyncWheel(WheelCollider collider, Transform visual)
    {
        if (collider == null || visual == null) return;
        Vector3 position;
        Quaternion rotation;
        collider.GetWorldPose(out position, out rotation);
        visual.position = position;
        visual.rotation = rotation * Quaternion.Euler(90,0,0);
    }

    void ResetCar()
    {
        carBody.position = new Vector3(startPosition.x, startPosition.y + 1.2f, 0);
        carBody.rotation = startRotation;
        carBody.velocity = Vector3.zero;
        carBody.angularVelocity = Vector3.zero;
        rearCollider.motorTorque = 0;
        frontCollider.motorTorque = 0;
    }

    Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        var material = new Material(shader);
        material.color = color;
        return material;
    }

    void OnGUI()
    {
        float scale = Mathf.Clamp(Screen.height / 800f, .72f, 1.25f);
        float pad = 14f * scale;
        GUI.Label(new Rect(pad,pad,460*scale,30*scale), "HILL DRIVE INDIA  |  3D", titleStyle);
        GUI.Label(new Rect(pad,pad+32*scale,360*scale,26*scale), vehicleNames[vehicleIndex] + "   •   " + distance.ToString("0") + " m", hudStyle);
        GUI.Label(new Rect(pad,pad+60*scale,420*scale,26*scale), "Coins: ∞     Diamonds: ∞  (test mode)", hudStyle);

        float buttonW = Mathf.Clamp(Screen.width * .22f, 105f, 170f);
        float buttonH = Mathf.Clamp(Screen.height * .095f, 54f, 82f);
        float bottom = Screen.height - buttonH - 18f*scale;
        touchThrottle = 0;
        if (GUI.RepeatButton(new Rect(pad,bottom,buttonW,buttonH), "◀  REVERSE", buttonStyle)) touchThrottle = -1;
        if (GUI.RepeatButton(new Rect(Screen.width-buttonW-pad,bottom,buttonW,buttonH), "DRIVE  ▶", buttonStyle)) touchThrottle = 1;
        if (GUI.Button(new Rect(Screen.width-112*scale-pad,pad,112*scale,38*scale), "RESET", buttonStyle)) ResetCar();
        if (GUI.Button(new Rect(Screen.width-112*scale-pad,pad+44*scale,112*scale,38*scale), "GARAGE", buttonStyle)) showGarage = !showGarage;

        if (showGarage)
        {
            float panelW = Mathf.Min(Screen.width-30f, 390f);
            float panelH = Mathf.Min(Screen.height-40f, 440f);
            float x = (Screen.width-panelW)*.5f;
            float y = (Screen.height-panelH)*.5f;
            GUI.Box(new Rect(x,y,panelW,panelH), "");
            GUI.Label(new Rect(x+12,y+10,panelW-24,32), "GARAGE  •  COINS: UNLIMITED", titleStyle);
            for (int i=0;i<vehicleNames.Length;i++)
            {
                float rowY = y+50+i*43;
                string status = IsVehicleUnlocked(i)
                    ? (i==vehicleIndex ? "   ✓ SELECTED" : "   OWNED")
                    : "   BUY " + vehicleCoinCosts[i] + " COINS";
                if (GUI.Button(new Rect(x+14,rowY,panelW-28,37),
                    vehicleNames[i] + status, buttonStyle))
                {
                    BuyVehicleWithUnlimitedCoins(i);
                    if (IsVehicleUnlocked(i)) showGarage = false;
                }
            }
            GUI.Label(new Rect(x+14,y+panelH-72,panelW-28,22), garageMessage, hudStyle);
            if (GUI.Button(new Rect(x+14,y+panelH-44,panelW-28,34),"CLOSE",buttonStyle)) showGarage=false;
        }
    }
}

public class HillDriveCamera : MonoBehaviour
{
    public Transform target;
    Vector3 velocity;
    void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = new Vector3(target.position.x, target.position.y + 4.0f, -19f);
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, .18f);
    }
}