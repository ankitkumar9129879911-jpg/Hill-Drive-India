using System.Collections.Generic;
using UnityEngine;

// Hill Drive India: original side-view 3D driving vertical slice.
// Vehicle meshes are original procedural low-poly blockouts, not production/manufacturer models.
public class HillDriveGame : MonoBehaviour
{
    enum VehicleStyle { SUV, Utility, Coupe, Sedan, CommuterBike, SportBike, AdventureBike, CruiserBike }
    enum PickupType { Coin, Fuel, Boost, Magnet, Shield }

    struct VehicleProfile
    {
        public string name;
        public int coinPrice;
        public bool bike;
        public float mass, torque, wheelRadius, grip;
        public Color paint;
        public VehicleStyle style;

        public VehicleProfile(string n, int price, bool isBike, float m, float t, float radius, float g, Color c, VehicleStyle s)
        {
            name = n; coinPrice = price; bike = isBike; mass = m; torque = t;
            wheelRadius = radius; grip = g; paint = c; style = s;
        }
    }

    struct Biome
    {
        public string name;
        public Color sky, ground, road, distant;
        public float amplitude, frequency;

        public Biome(string n, Color s, Color g, Color r, Color d, float a, float f)
        {
            name = n; sky = s; ground = g; road = r; distant = d;
            amplitude = a; frequency = f;
        }
    }

    class Pickup
    {
        public Transform visual;
        public PickupType type;
        public int amount;
        public float spin;
    }

    const string UnlockPrefix = "HDI_VEHICLE_UNLOCK_";
    const string EngineKey = "HDI_ENGINE_LEVEL";
    const string SuspensionKey = "HDI_SUSPENSION_LEVEL";
    const string FuelKey = "HDI_FUEL_LEVEL";
    const string BestKey = "HDI_BEST_DISTANCE";
    const int TerrainSegments = 1450;
    const float TerrainStep = .7f;
    const float RoadHalfWidth = 1.8f;

    readonly float[] terrainRows = { -5.2f, -RoadHalfWidth, RoadHalfWidth, 5.2f };
    readonly List<Pickup> pickups = new List<Pickup>();
    readonly Dictionary<Color, Material> materials = new Dictionary<Color, Material>();

    VehicleProfile[] vehicles;
    Biome[] maps;
    Rigidbody body;
    WheelCollider rearWheel, frontWheel;
    Transform rearWheelVisual, frontWheelVisual, vehicleVisual, worldRoot;
    Camera gameCamera;
    AudioSource engineAudio, effectsAudio;
    AudioClip engineClip, pickupClip;

    int vehicleIndex, mapIndex, collectedCoins, engineLevel, suspensionLevel, fuelLevel, garageTab;
    float throttle, touchThrottle, distance, bestDistance, fuel, maxFuel = 100f;
    float boostTimer, magnetTimer, shieldTimer, cameraZoom = 6.2f;
    bool garageOpen, upgradesOpen, soundEnabled = true;
    Vector3 startPosition;
    Quaternion startRotation = Quaternion.identity;
    Vector2 listScroll;
    string statusMessage = "Thar-style 4x4 unlocked";

    GUIStyle hudStyle, smallStyle, buttonStyle, titleStyle;

    bool IsBike { get { return vehicles[vehicleIndex].bike; } }
    Biome ActiveMap { get { return maps[mapIndex]; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bootstrap()
    {
        if (FindObjectOfType<HillDriveGame>() == null)
            new GameObject("HillDriveIndia").AddComponent<HillDriveGame>();
    }

    void Start()
    {
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        Physics.defaultSolverIterations = 8;
        Physics.defaultSolverVelocityIterations = 2;
        BuildCatalog();
        LoadProgress();
        BuildLighting();
        BuildVehiclePhysics();
        BuildCamera();
        BuildWorld();
        BuildAudio();

        startPosition = new Vector3(0f, TerrainHeight(0f) + 1.45f, 0f);
        body.position = startPosition;
        body.rotation = startRotation;
        fuel = maxFuel;
        bestDistance = PlayerPrefs.GetFloat(BestKey, 0f);
        CreateGuiStyles();
    }

    void BuildCatalog()
    {
        vehicles = new VehicleProfile[]
        {
            new VehicleProfile("Thar-style 4x4", 0, false, 1120, 950, .47f, 1.85f, new Color(.12f,.42f,.78f), VehicleStyle.SUV),
            new VehicleProfile("Scorpio-style SUV", 2500, false, 1420, 1050, .46f, 1.80f, new Color(.12f,.16f,.20f), VehicleStyle.SUV),
            new VehicleProfile("Bolero Utility", 2200, false, 1280, 820, .45f, 1.75f, new Color(.78f,.78f,.72f), VehicleStyle.Utility),
            new VehicleProfile("Classic Off-road Jeep", 1800, false, 980, 880, .44f, 1.70f, new Color(.24f,.40f,.22f), VehicleStyle.Utility),
            new VehicleProfile("City Hatchback", 1600, false, 920, 720, .37f, 1.55f, new Color(.16f,.62f,.55f), VehicleStyle.Coupe),
            new VehicleProfile("BMW-inspired GT", 5200, false, 1360, 1200, .40f, 1.90f, new Color(.12f,.22f,.65f), VehicleStyle.Coupe),
            new VehicleProfile("Mercedes-inspired Sedan", 5600, false, 1510, 1100, .40f, 1.95f, new Color(.70f,.72f,.74f), VehicleStyle.Sedan),
            new VehicleProfile("Audi-inspired Sportback", 5400, false, 1390, 1180, .40f, 1.92f, new Color(.55f,.08f,.07f), VehicleStyle.Coupe),
            new VehicleProfile("Rally Sport", 4200, false, 1080, 1120, .43f, 2.00f, new Color(.72f,.12f,.08f), VehicleStyle.Coupe),
            new VehicleProfile("Splendor-style Commuter", 1200, true, 155, 430, .32f, 1.25f, new Color(.08f,.08f,.09f), VehicleStyle.CommuterBike),
            new VehicleProfile("KTM-inspired Street Bike", 3200, true, 188, 600, .34f, 1.35f, new Color(1f,.35f,.04f), VehicleStyle.SportBike),
            new VehicleProfile("Himalayan Adventure Bike", 3800, true, 220, 560, .37f, 1.48f, new Color(.12f,.40f,.22f), VehicleStyle.AdventureBike),
            new VehicleProfile("Street Naked Bike", 3000, true, 180, 580, .34f, 1.38f, new Color(.12f,.28f,.62f), VehicleStyle.SportBike),
            new VehicleProfile("Classic Cruiser", 3600, true, 245, 520, .38f, 1.42f, new Color(.26f,.20f,.16f), VehicleStyle.CruiserBike),
            new VehicleProfile("Touring Adventure", 4600, true, 235, 620, .38f, 1.55f, new Color(.78f,.54f,.12f), VehicleStyle.AdventureBike)
        };

        maps = new Biome[]
        {
            new Biome("Indian Village", new Color(.48f,.76f,.94f), new Color(.28f,.48f,.22f), new Color(.48f,.36f,.23f), new Color(.35f,.52f,.40f), 1.35f,.22f),
            new Biome("Himalayan Pass", new Color(.56f,.70f,.82f), new Color(.30f,.39f,.32f), new Color(.42f,.42f,.39f), new Color(.72f,.77f,.80f), 2.25f,.16f),
            new Biome("Rajasthan Desert", new Color(.92f,.69f,.43f), new Color(.69f,.48f,.25f), new Color(.60f,.39f,.24f), new Color(.75f,.55f,.36f), 1.05f,.13f),
            new Biome("Coastal Highway", new Color(.38f,.72f,.88f), new Color(.25f,.48f,.36f), new Color(.28f,.30f,.31f), new Color(.34f,.60f,.60f), .75f,.20f)
        };
    }

    void LoadProgress()
    {
        engineLevel = Mathf.Clamp(PlayerPrefs.GetInt(EngineKey, 0), 0, 5);
        suspensionLevel = Mathf.Clamp(PlayerPrefs.GetInt(SuspensionKey, 0), 0, 5);
        fuelLevel = Mathf.Clamp(PlayerPrefs.GetInt(FuelKey, 0), 0, 5);
        maxFuel = 100f + fuelLevel * 20f;

        if (PlayerPrefs.GetInt(UnlockPrefix + "0", 0) == 0)
        {
            PlayerPrefs.SetInt(UnlockPrefix + "0", 1);
            PlayerPrefs.Save();
        }
    }

    void CreateGuiStyles()
    {
        hudStyle = new GUIStyle(GUI.skin.label);
        hudStyle.fontSize = Mathf.Clamp(Screen.height / 42, 13, 22);
        hudStyle.normal.textColor = Color.white;

        smallStyle = new GUIStyle(hudStyle);
        smallStyle.fontSize = Mathf.Clamp(Screen.height / 53, 11, 16);

        titleStyle = new GUIStyle(hudStyle);
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.fontSize = Mathf.Clamp(Screen.height / 30, 17, 27);

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = Mathf.Clamp(Screen.height / 48, 12, 19);
        buttonStyle.fontStyle = FontStyle.Bold;
    }

    void BuildLighting()
    {
        GameObject sun = new GameObject("HDI Directional Light");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        sun.transform.rotation = Quaternion.Euler(48f, -28f, 0f);
        RenderSettings.ambientLight = new Color(.58f,.60f,.64f);
    }

    void BuildWorld()
    {
        if (worldRoot != null) Destroy(worldRoot.gameObject);
        pickups.Clear();
        worldRoot = new GameObject("HDI World - " + ActiveMap.name).transform;

        int rows = terrainRows.Length;
        Vector3[] vertices = new Vector3[(TerrainSegments + 1) * rows];
        int[] groundTriangles = new int[TerrainSegments * 2 * 6];
        int[] roadTriangles = new int[TerrainSegments * 6];
        int[] collisionTriangles = new int[TerrainSegments * (rows - 1) * 6];

        for (int i = 0; i <= TerrainSegments; i++)
        {
            float x = i * TerrainStep - 8f;
            float y = TerrainHeight(x);
            for (int j = 0; j < rows; j++)
                vertices[i * rows + j] = new Vector3(x, y, terrainRows[j]);
        }

        int groundIndex = 0;
        int roadIndex = 0;
        int collisionIndex = 0;
        for (int i = 0; i < TerrainSegments; i++)
        {
            for (int row = 0; row < rows - 1; row++)
            {
                int a = i * rows + row;
                int b = (i + 1) * rows + row;
                int c = i * rows + row + 1;
                int d = (i + 1) * rows + row + 1;

                int[] target = row == 1 ? roadTriangles : groundTriangles;
                int index = row == 1 ? roadIndex : groundIndex;
                target[index] = a; target[index + 1] = c; target[index + 2] = b;
                target[index + 3] = b; target[index + 4] = c; target[index + 5] = d;
                collisionTriangles[collisionIndex++] = a;
                collisionTriangles[collisionIndex++] = c;
                collisionTriangles[collisionIndex++] = b;
                collisionTriangles[collisionIndex++] = b;
                collisionTriangles[collisionIndex++] = c;
                collisionTriangles[collisionIndex++] = d;

                if (row == 1) roadIndex += 6;
                else groundIndex += 6;
            }
        }

        Mesh mesh = new Mesh();
        mesh.name = "HDI Procedural Hilly Road";
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = vertices;
        mesh.subMeshCount = 2;
        mesh.SetTriangles(groundTriangles, 0);
        mesh.SetTriangles(roadTriangles, 1);
        mesh.RecalculateNormals();

        GameObject terrain = new GameObject("Hills, Shoulders and Road");
        terrain.transform.SetParent(worldRoot, false);
        terrain.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer renderer = terrain.AddComponent<MeshRenderer>();
        renderer.sharedMaterials = new Material[] { GetMaterial(ActiveMap.ground), GetMaterial(ActiveMap.road) };
        // Keep collision as a single-submesh mesh so every shoulder and the road are included.
        Mesh collisionMesh = new Mesh();
        collisionMesh.name = "HDI Road Collision Mesh";
        collisionMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        collisionMesh.vertices = vertices;
        collisionMesh.triangles = collisionTriangles;
        collisionMesh.RecalculateNormals();
        terrain.AddComponent<MeshCollider>().sharedMesh = collisionMesh;

        BuildBackdrop();
        BuildPickups();
        if (gameCamera != null) gameCamera.backgroundColor = ActiveMap.sky;
    }

    void BuildBackdrop()
    {
        for (int i = 0; i < 14; i++)
        {
            GameObject hill = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hill.name = "Distant Low-poly Mountain";
            hill.transform.SetParent(worldRoot, false);
            float x = i * 78f - 18f;
            hill.transform.position = new Vector3(x, TerrainHeight(x) + 8f + (i % 3), 7f);
            hill.transform.localScale = new Vector3(32f + (i % 4) * 6f, 13f + (i % 4) * 3f, 3f);
            hill.GetComponent<Renderer>().sharedMaterial = GetMaterial(ActiveMap.distant);
            Collider col = hill.GetComponent<Collider>();
            if (col != null) Destroy(col);
        }
    }

    void BuildPickups()
    {
        float end = TerrainSegments * TerrainStep - 25f;
        for (float x = 22f; x < end; x += 18f) AddPickup(PickupType.Coin, x, 10);
        for (float x = 76f; x < end; x += 110f) AddPickup(PickupType.Fuel, x, 1);

        int powerIndex = 0;
        for (float x = 125f; x < end; x += 155f)
        {
            AddPickup((PickupType)(2 + powerIndex % 3), x, 1);
            powerIndex++;
        }
    }

    void AddPickup(PickupType type, float x, int amount)
    {
        PrimitiveType shape = type == PickupType.Coin ? PrimitiveType.Cylinder : PrimitiveType.Sphere;
        GameObject item = GameObject.CreatePrimitive(shape);
        item.name = "Pickup - " + type;
        item.transform.SetParent(worldRoot, false);
        item.transform.position = new Vector3(x, TerrainHeight(x) + (type == PickupType.Coin ? 1.05f : 1.2f), 0f);
        item.transform.localScale = type == PickupType.Coin ? new Vector3(.42f,.10f,.42f) : Vector3.one * .52f;

        Color color;
        switch (type)
        {
            case PickupType.Coin: color = new Color(1f,.72f,.12f); break;
            case PickupType.Fuel: color = new Color(.12f,.75f,.95f); break;
            case PickupType.Boost: color = new Color(1f,.25f,.10f); break;
            case PickupType.Magnet: color = new Color(.72f,.25f,.90f); break;
            default: color = new Color(.25f,.90f,.55f); break;
        }
        item.GetComponent<Renderer>().sharedMaterial = GetMaterial(color);
        Collider col = item.GetComponent<Collider>();
        if (col != null) Destroy(col);

        pickups.Add(new Pickup { visual = item.transform, type = type, amount = amount, spin = Random.Range(0f,360f) });
    }

    float TerrainHeight(float x)
    {
        Biome map = ActiveMap;
        float broad = Mathf.Sin(x * map.frequency) * map.amplitude;
        float medium = Mathf.Sin(x * map.frequency * 2.8f + 1.3f) * map.amplitude * .28f;
        float rough = Mathf.Sin(x * 1.65f) * .12f;
        float noise = (Mathf.PerlinNoise((x + 100f) * .075f, mapIndex + .2f) - .5f) * .65f;
        return -1.15f + broad + medium + rough + noise;
    }

    Material GetMaterial(Color color)
    {
        Material found;
        if (materials.TryGetValue(color, out found)) return found;

        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        Material created = new Material(shader);
        created.color = color;
        materials[color] = created;
        return created;
    }

    void BuildVehiclePhysics()
    {
        GameObject root = new GameObject("Player Vehicle Physics");
        root.transform.position = new Vector3(0f, 1.4f, 0f);
        body = root.AddComponent<Rigidbody>();
        body.mass = 1120f;
        body.drag = .04f;
        body.angularDrag = 1.8f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.centerOfMass = new Vector3(0f,-.36f,0f);
        root.AddComponent<BoxCollider>().size = new Vector3(2.1f,.62f,.85f);

        vehicleVisual = new GameObject("Vehicle Model").transform;
        vehicleVisual.SetParent(root.transform, false);
        rearWheel = CreateWheelCollider("Rear Wheel Suspension", -.78f);
        frontWheel = CreateWheelCollider("Front Wheel Suspension", .78f);
        rearWheelVisual = CreateWheelVisual("Rear Wheel Visual");
        frontWheelVisual = CreateWheelVisual("Front Wheel Visual");
        ConfigureVehicle(0);
    }

    WheelCollider CreateWheelCollider(string label, float x)
    {
        GameObject go = new GameObject(label);
        go.transform.SetParent(body.transform, false);
        go.transform.localPosition = new Vector3(x,-.36f,0f);
        go.transform.localRotation = Quaternion.Euler(0f,90f,0f);

        WheelCollider wheel = go.AddComponent<WheelCollider>();
        wheel.radius = .47f;
        wheel.suspensionDistance = .30f;
        wheel.mass = 24f;
        wheel.wheelDampingRate = 1.5f;
        wheel.forceAppPointDistance = .12f;
        ApplySuspension(wheel);
        ApplyGrip(wheel,1.8f,1.9f);
        return wheel;
    }

    void ApplySuspension(WheelCollider wheel)
    {
        JointSpring spring = wheel.suspensionSpring;
        spring.spring = 30000f * (1f + suspensionLevel * .12f);
        spring.damper = 4200f * (1f + suspensionLevel * .10f);
        spring.targetPosition = .48f;
        wheel.suspensionSpring = spring;
        wheel.suspensionDistance = Mathf.Clamp(.28f + suspensionLevel * .025f,.28f,.40f);
    }

    void ApplyGrip(WheelCollider wheel, float forwardGrip, float sidewaysGrip)
    {
        WheelFrictionCurve forward = wheel.forwardFriction;
        forward.extremumSlip = .35f; forward.extremumValue = 1f;
        forward.asymptoteSlip = .8f; forward.asymptoteValue = .72f;
        forward.stiffness = forwardGrip; wheel.forwardFriction = forward;

        WheelFrictionCurve side = wheel.sidewaysFriction;
        side.extremumSlip = .22f; side.extremumValue = 1f;
        side.asymptoteSlip = .55f; side.asymptoteValue = .75f;
        side.stiffness = sidewaysGrip; wheel.sidewaysFriction = side;
    }

    Transform CreateWheelVisual(string label)
    {
        GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        wheel.name = label;
        wheel.transform.SetParent(body.transform, false);
        wheel.transform.localScale = new Vector3(.94f,.18f,.94f);
        wheel.GetComponent<Renderer>().sharedMaterial = GetMaterial(new Color(.045f,.045f,.05f));
        Collider col = wheel.GetComponent<Collider>();
        if (col != null) Destroy(col);
        return wheel.transform;
    }

    void ConfigureVehicle(int index)
    {
        vehicleIndex = Mathf.Clamp(index,0,vehicles.Length-1);
        VehicleProfile vehicle = vehicles[vehicleIndex];
        body.mass = vehicle.mass;
        body.centerOfMass = new Vector3(0f,vehicle.bike ? -.12f : -.36f,0f);

        float spacing = vehicle.bike ? .78f : .82f;
        float wheelY = vehicle.bike ? -.27f : -.36f;
        rearWheel.transform.localPosition = new Vector3(-spacing,wheelY,0f);
        frontWheel.transform.localPosition = new Vector3(spacing,wheelY,0f);
        rearWheel.radius = vehicle.wheelRadius;
        frontWheel.radius = vehicle.wheelRadius;
        rearWheel.mass = vehicle.bike ? 12f : 26f;
        frontWheel.mass = vehicle.bike ? 12f : 26f;
        ApplySuspension(rearWheel);
        ApplySuspension(frontWheel);
        ApplyGrip(rearWheel,vehicle.grip,vehicle.grip * 1.04f);
        ApplyGrip(frontWheel,vehicle.grip * .96f,vehicle.grip);

        rearWheelVisual.localScale = new Vector3(vehicle.wheelRadius*2f,.18f,vehicle.wheelRadius*2f);
        frontWheelVisual.localScale = new Vector3(vehicle.wheelRadius*2f,.18f,vehicle.wheelRadius*2f);
        BuildVehicleModel();
        body.velocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.rotation = Quaternion.identity;
        SyncWheelVisuals();
    }

    void BuildVehicleModel()
    {
        for (int i = vehicleVisual.childCount - 1; i >= 0; i--)
            Destroy(vehicleVisual.GetChild(i).gameObject);

        VehicleProfile v = vehicles[vehicleIndex];
        Color glass = new Color(.12f,.25f,.32f);
        Color metal = new Color(.58f,.61f,.64f);

        if (v.bike)
        {
            AddPart("Motorcycle Frame",PrimitiveType.Cube,new Vector3(0f,-.10f,0f),new Vector3(1.05f,.16f,.20f),metal);
            AddPart("Fuel Tank",PrimitiveType.Sphere,new Vector3(.05f,.16f,0f),new Vector3(.70f,.42f,.42f),v.paint);
            AddPart("Seat",PrimitiveType.Cube,new Vector3(-.30f,.38f,0f),new Vector3(.72f,.13f,.37f),Color.black);
            AddPart("Engine Block",PrimitiveType.Cube,new Vector3(-.03f,-.22f,0f),new Vector3(.40f,.38f,.32f),new Color(.28f,.30f,.32f));
            AddPart("Exhaust",PrimitiveType.Cylinder,new Vector3(-.36f,-.18f,.22f),new Vector3(.07f,.62f,.07f),metal,new Vector3(0f,0f,75f));
            AddPart("Front Fork",PrimitiveType.Cylinder,new Vector3(.57f,-.02f,0f),new Vector3(.055f,.72f,.055f),metal,new Vector3(0f,0f,-14f));
            AddPart("Handlebar",PrimitiveType.Cube,new Vector3(.63f,.48f,0f),new Vector3(.45f,.06f,.32f),Color.black);
            AddPart("Front Fender",PrimitiveType.Cube,new Vector3(.75f,.22f,0f),new Vector3(.48f,.07f,.40f),v.paint);

            if (v.style == VehicleStyle.AdventureBike)
            {
                AddPart("Adventure Windscreen",PrimitiveType.Cube,new Vector3(.76f,.55f,0f),new Vector3(.08f,.42f,.36f),glass,new Vector3(0f,0f,-12f));
                AddPart("Hand Guard Left",PrimitiveType.Cube,new Vector3(.65f,.48f,-.25f),new Vector3(.26f,.08f,.08f),v.paint);
                AddPart("Hand Guard Right",PrimitiveType.Cube,new Vector3(.65f,.48f,.25f),new Vector3(.26f,.08f,.08f),v.paint);
            }
            else if (v.style == VehicleStyle.SportBike)
                AddPart("Sport Fairing",PrimitiveType.Cube,new Vector3(.48f,.13f,0f),new Vector3(.48f,.42f,.46f),v.paint);
            else if (v.style == VehicleStyle.CruiserBike)
            {
                AddPart("Cruiser Side Cover",PrimitiveType.Cube,new Vector3(-.18f,-.03f,.20f),new Vector3(.30f,.25f,.10f),v.paint);
                AddPart("Wide Handlebar",PrimitiveType.Cube,new Vector3(.60f,.56f,0f),new Vector3(.60f,.05f,.34f),metal);
            }
            AddPart("Rear Mudguard",PrimitiveType.Cube,new Vector3(-.64f,.17f,0f),new Vector3(.40f,.08f,.38f),v.paint);
        }
        else
        {
            bool suv = v.style == VehicleStyle.SUV || v.style == VehicleStyle.Utility;
            float bodyLength = suv ? 2.30f : 2.45f;
            float cabinHeight = v.style == VehicleStyle.Sedan ? .48f : (suv ? .68f : .52f);
            AddPart("Main Chassis",PrimitiveType.Cube,new Vector3(0f,-.08f,0f),new Vector3(bodyLength,.44f,.78f),v.paint);
            AddPart("Front Bonnet",PrimitiveType.Cube,new Vector3(.78f,.18f,0f),new Vector3(.66f,.22f,.76f),v.paint);
            AddPart("Cabin",PrimitiveType.Cube,new Vector3(-.10f,.34f,0f),new Vector3(suv ? 1.20f : 1.35f,cabinHeight,.70f),v.paint);
            AddPart("Front Windshield",PrimitiveType.Cube,new Vector3(.34f,.42f,-.005f),new Vector3(.09f,.43f,.68f),glass,new Vector3(0f,0f,-16f));
            AddPart("Rear Window",PrimitiveType.Cube,new Vector3(-.53f,.40f,-.005f),new Vector3(.08f,.40f,.67f),glass,new Vector3(0f,0f,12f));
            AddPart("Side Window",PrimitiveType.Cube,new Vector3(-.10f,.43f,.357f),new Vector3(.62f,.32f,.018f),glass);
            AddPart("Front Door Handle",PrimitiveType.Cube,new Vector3(.02f,.10f,.405f),new Vector3(.16f,.035f,.025f),metal);
            AddPart("Rear Door Handle",PrimitiveType.Cube,new Vector3(-.43f,.10f,.405f),new Vector3(.16f,.035f,.025f),metal);
            AddPart("Front Bumper",PrimitiveType.Cube,new Vector3(1.20f,-.16f,0f),new Vector3(.18f,.18f,.88f),metal);
            AddPart("Rear Bumper",PrimitiveType.Cube,new Vector3(-1.18f,-.16f,0f),new Vector3(.16f,.18f,.84f),metal);
            AddPart("Front Grille",PrimitiveType.Cube,new Vector3(1.18f,.02f,0f),new Vector3(.035f,.18f,.38f),Color.black);
            AddPart("Headlamp Left",PrimitiveType.Cube,new Vector3(1.13f,.16f,-.27f),new Vector3(.05f,.14f,.18f),new Color(1f,.88f,.55f));
            AddPart("Headlamp Right",PrimitiveType.Cube,new Vector3(1.13f,.16f,.27f),new Vector3(.05f,.14f,.18f),new Color(1f,.88f,.55f));
            AddPart("Side Mirror",PrimitiveType.Cube,new Vector3(.35f,.39f,.48f),new Vector3(.18f,.08f,.12f),Color.black);

            if (suv)
            {
                AddPart("Roof Rack",PrimitiveType.Cube,new Vector3(-.10f,.73f,0f),new Vector3(1.18f,.07f,.78f),Color.black);
                AddPart("Rear Spare Tyre",PrimitiveType.Cylinder,new Vector3(-1.30f,.12f,0f),new Vector3(.42f,.16f,.42f),Color.black,new Vector3(0f,0f,90f));
                AddPart("Front Wheel Arch",PrimitiveType.Cube,new Vector3(.76f,-.01f,.40f),new Vector3(.76f,.10f,.08f),Color.black);
                AddPart("Rear Wheel Arch",PrimitiveType.Cube,new Vector3(-.76f,-.01f,.40f),new Vector3(.76f,.10f,.08f),Color.black);
            }
            else
            {
                AddPart("Rear Deck",PrimitiveType.Cube,new Vector3(-.88f,.16f,0f),new Vector3(.46f,.20f,.70f),v.paint);
                AddPart("Rear Lamp",PrimitiveType.Cube,new Vector3(-1.20f,.02f,.25f),new Vector3(.05f,.16f,.18f),new Color(.8f,.06f,.05f));
            }
        }
    }

    void AddPart(string label, PrimitiveType shape, Vector3 position, Vector3 scale, Color color, Vector3? euler = null)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        part.name = label;
        part.transform.SetParent(vehicleVisual,false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        if (euler.HasValue) part.transform.localRotation = Quaternion.Euler(euler.Value);
        part.GetComponent<Renderer>().sharedMaterial = GetMaterial(color);
        Collider col = part.GetComponent<Collider>();
        if (col != null) Destroy(col);
    }

    bool IsUnlocked(int index)
    {
        return index == 0 || PlayerPrefs.GetInt(UnlockPrefix + index,0) == 1;
    }

    void BuyOrSelectVehicle(int index)
    {
        if (index < 0 || index >= vehicles.Length) return;
        if (!IsUnlocked(index))
        {
            // Development economy: unlimited test coins let the player unlock a priced vehicle.
            // There are no real-money payments and no payment SDK.
            PlayerPrefs.SetInt(UnlockPrefix + index,1);
            PlayerPrefs.Save();
            statusMessage = vehicles[index].name + " unlocked using test coins!";
        }
        else statusMessage = vehicles[index].name + " selected";

        ConfigureVehicle(index);
        garageOpen = false;
    }

    void Upgrade(int type)
    {
        if (type == 0 && engineLevel < 5)
        {
            engineLevel++;
            PlayerPrefs.SetInt(EngineKey,engineLevel);
            statusMessage = "Engine upgraded to level " + engineLevel;
        }
        else if (type == 1 && suspensionLevel < 5)
        {
            suspensionLevel++;
            PlayerPrefs.SetInt(SuspensionKey,suspensionLevel);
            ApplySuspension(rearWheel);
            ApplySuspension(frontWheel);
            statusMessage = "Suspension upgraded to level " + suspensionLevel;
        }
        else if (type == 2 && fuelLevel < 5)
        {
            fuelLevel++;
            maxFuel = 100f + fuelLevel * 20f;
            fuel = maxFuel;
            PlayerPrefs.SetInt(FuelKey,fuelLevel);
            statusMessage = "Fuel tank upgraded to level " + fuelLevel;
        }
        else statusMessage = "Upgrade is already at maximum level.";

        PlayerPrefs.Save();
    }

    void BuildCamera()
    {
        GameObject cameraObject = new GameObject("HDI Side Camera");
        gameCamera = cameraObject.AddComponent<Camera>();
        gameCamera.orthographic = true;
        gameCamera.orthographicSize = cameraZoom;
        gameCamera.backgroundColor = ActiveMap.sky;
        gameCamera.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.transform.position = new Vector3(0f,5f,-19f);
        cameraObject.transform.rotation = Quaternion.LookRotation(new Vector3(0f,-.18f,1f));
        cameraObject.AddComponent<HillDriveCamera>().target = body.transform;
        cameraObject.tag = "MainCamera";
    }

    void BuildAudio()
    {
        GameObject audioRoot = new GameObject("HDI Audio");
        engineAudio = audioRoot.AddComponent<AudioSource>();
        effectsAudio = audioRoot.AddComponent<AudioSource>();
        engineAudio.loop = true;
        engineAudio.playOnAwake = false;
        engineAudio.volume = .10f;
        effectsAudio.volume = .30f;
        engineClip = CreateToneClip("HDI Engine Tone",110f,.7f);
        pickupClip = CreateToneClip("HDI Pickup Tone",660f,.12f);
        engineAudio.clip = engineClip;
        if (soundEnabled) engineAudio.Play();
    }

    AudioClip CreateToneClip(string clipName, float frequency, float seconds)
    {
        const int sampleRate = 22050;
        int count = Mathf.Max(128,Mathf.RoundToInt(sampleRate * seconds));
        float[] samples = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / sampleRate;
            samples[i] = (Mathf.Sin(2f * Mathf.PI * frequency * t) +
                          .25f * Mathf.Sin(2f * Mathf.PI * frequency * 2f * t)) * .12f;
        }
        AudioClip clip = AudioClip.Create(clipName,count,1,sampleRate,false);
        clip.SetData(samples,0);
        return clip;
    }

    void Update()
    {
        if (body == null) return;

        float keyboard = 0f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) keyboard += 1f;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) keyboard -= 1f;
        throttle = Mathf.Abs(keyboard) > .01f ? keyboard : touchThrottle;

        if (Input.GetKeyDown(KeyCode.R)) ResetCar(true);
        if (Input.GetKeyDown(KeyCode.G)) garageOpen = !garageOpen;
        if (Input.GetKeyDown(KeyCode.M)) ChangeMap((mapIndex + 1) % maps.Length);

        distance = Mathf.Max(distance,Mathf.Max(0f,body.position.x - startPosition.x));
        if (distance > bestDistance)
        {
            bestDistance = distance;
            PlayerPrefs.SetFloat(BestKey,bestDistance);
        }

        UpdatePickups();
        UpdateTimers();
        UpdateEngineAudio();

        if (body.position.y < -12f)
        {
            if (shieldTimer > 0f)
            {
                shieldTimer = 0f;
                statusMessage = "Shield saved your vehicle!";
                ResetCar(false);
            }
            else ResetCar(false);
        }
    }

    void FixedUpdate()
    {
        if (body == null) return;

        float input = fuel > 0f ? throttle : 0f;
        float torque = vehicles[vehicleIndex].torque * (1f + engineLevel * .12f);
        if (boostTimer > 0f) torque *= 1.65f;
        float motor = input * torque;

        rearWheel.motorTorque = motor;
        frontWheel.motorTorque = IsBike ? 0f : motor * .72f;
        rearWheel.brakeTorque = Mathf.Abs(input) < .01f ? 24f : 0f;
        frontWheel.brakeTorque = Mathf.Abs(input) < .01f ? 16f : 0f;

        if (Mathf.Abs(input) > .01f && fuel > 0f)
            fuel = Mathf.Max(0f,fuel - Time.fixedDeltaTime * (.20f + Mathf.Abs(input) * .65f));

        float roll = body.rotation.eulerAngles.z;
        if (roll > 180f) roll -= 360f;
        float stability = IsBike ? 90f : 140f;
        body.AddTorque(Vector3.forward * -roll * stability,ForceMode.Force);
        body.AddTorque(Vector3.forward * -body.angularVelocity.z * (IsBike ? 28f : 18f),ForceMode.Force);

        SyncWheelVisuals();
    }

    void UpdatePickups()
    {
        for (int i = pickups.Count - 1; i >= 0; i--)
        {
            Pickup p = pickups[i];
            if (p.visual == null)
            {
                pickups.RemoveAt(i);
                continue;
            }

            p.spin += Time.deltaTime * 120f;
            p.visual.Rotate(0f,0f,Time.deltaTime * 120f,Space.Self);

            if (magnetTimer > 0f && p.type == PickupType.Coin)
                p.visual.position = Vector3.MoveTowards(p.visual.position,body.position,Time.deltaTime * 5f);

            float collectRadius = p.type == PickupType.Coin && magnetTimer > 0f ? 1.3f : 1.0f;
            if ((body.position - p.visual.position).sqrMagnitude <= collectRadius * collectRadius)
            {
                CollectPickup(p);
                Destroy(p.visual.gameObject);
                pickups.RemoveAt(i);
            }
        }
    }

    void CollectPickup(Pickup p)
    {
        switch (p.type)
        {
            case PickupType.Coin:
                collectedCoins += p.amount;
                statusMessage = "Collected " + p.amount + " coins (test balance is unlimited)";
                break;
            case PickupType.Fuel:
                fuel = Mathf.Min(maxFuel,fuel + maxFuel * .40f);
                statusMessage = "Fuel refilled";
                break;
            case PickupType.Boost:
                boostTimer = 7f;
                statusMessage = "BOOST active";
                break;
            case PickupType.Magnet:
                magnetTimer = 10f;
                statusMessage = "COIN MAGNET active";
                break;
            case PickupType.Shield:
                shieldTimer = 12f;
                statusMessage = "SHIELD active";
                break;
        }

        if (soundEnabled && effectsAudio != null) effectsAudio.PlayOneShot(pickupClip);
    }

    void UpdateTimers()
    {
        boostTimer = Mathf.Max(0f,boostTimer - Time.deltaTime);
        magnetTimer = Mathf.Max(0f,magnetTimer - Time.deltaTime);
        shieldTimer = Mathf.Max(0f,shieldTimer - Time.deltaTime);
    }

    void UpdateEngineAudio()
    {
        if (engineAudio == null) return;
        float speed = body.velocity.magnitude;
        engineAudio.pitch = Mathf.Clamp(.75f + speed * .055f + Mathf.Abs(throttle) * .2f,.65f,1.65f);
        engineAudio.mute = !soundEnabled;
    }

    void ChangeMap(int index)
    {
        mapIndex = (index + maps.Length) % maps.Length;
        BuildWorld();
        startPosition = new Vector3(0f,TerrainHeight(0f) + 1.45f,0f);
        if (gameCamera != null) gameCamera.backgroundColor = ActiveMap.sky;
        ResetCar(true);
        distance = 0f;
        statusMessage = "Map changed: " + ActiveMap.name;
    }

    void ResetCar(bool refillFuel)
    {
        body.position = new Vector3(startPosition.x,startPosition.y + .35f,0f);
        body.rotation = startRotation;
        body.velocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        rearWheel.motorTorque = 0f;
        frontWheel.motorTorque = 0f;
        if (refillFuel) fuel = maxFuel;
        else fuel = Mathf.Max(fuel,maxFuel * .15f);
        distance = 0f;
    }

    void SyncWheelVisuals()
    {
        SyncWheel(rearWheel,rearWheelVisual);
        SyncWheel(frontWheel,frontWheelVisual);
    }

    void SyncWheel(WheelCollider wheel, Transform visual)
    {
        if (wheel == null || visual == null) return;
        Vector3 position;
        Quaternion rotation;
        wheel.GetWorldPose(out position,out rotation);
        visual.position = position;
        visual.rotation = rotation * Quaternion.Euler(90f,0f,0f);
    }

    void OnGUI()
    {
        if (hudStyle == null) CreateGuiStyles();

        float scale = Mathf.Clamp(Screen.height / 800f,.72f,1.2f);
        float pad = 12f * scale;
        GUI.Label(new Rect(pad,pad,420f*scale,28f*scale),"HILL DRIVE INDIA  |  3D",titleStyle);
        GUI.Label(new Rect(pad,pad+31f*scale,510f*scale,25f*scale),
            vehicles[vehicleIndex].name + "   •   " + distance.ToString("0") + " m",hudStyle);
        GUI.Label(new Rect(pad,pad+58f*scale,540f*scale,24f*scale),
            "Coins: ∞   Diamonds: ∞   Collected: " + collectedCoins,smallStyle);
        GUI.Label(new Rect(pad,pad+82f*scale,420f*scale,24f*scale),
            "Fuel: " + fuel.ToString("0") + "%   Map: " + ActiveMap.name,smallStyle);

        float buttonW = Mathf.Clamp(Screen.width * .22f,105f,170f);
        float buttonH = Mathf.Clamp(Screen.height * .095f,54f,82f);
        float bottom = Screen.height - buttonH - 16f*scale;
        touchThrottle = 0f;

        if (GUI.RepeatButton(new Rect(pad,bottom,buttonW,buttonH),"◀  REVERSE",buttonStyle)) touchThrottle = -1f;
        if (GUI.RepeatButton(new Rect(Screen.width-buttonW-pad,bottom,buttonW,buttonH),"DRIVE  ▶",buttonStyle)) touchThrottle = 1f;

        float rightX = Screen.width - 116f*scale - pad;
        if (GUI.Button(new Rect(rightX,pad,116f*scale,36f*scale),"RESET",buttonStyle)) ResetCar(true);
        if (GUI.Button(new Rect(rightX,pad+41f*scale,116f*scale,36f*scale),"GARAGE",buttonStyle)) garageOpen = !garageOpen;
        if (GUI.Button(new Rect(rightX,pad+82f*scale,116f*scale,36f*scale),soundEnabled ? "SOUND ON" : "SOUND OFF",buttonStyle))
        {
            soundEnabled = !soundEnabled;
            if (engineAudio != null) engineAudio.mute = !soundEnabled;
        }

        if (fuel <= .1f)
            GUI.Label(new Rect(Screen.width*.32f,Screen.height*.34f,Screen.width*.42f,38f),"OUT OF FUEL - collect a blue fuel pickup or RESET",titleStyle);

        if (boostTimer > 0f) GUI.Label(new Rect(Screen.width*.42f,20f,220f,24f),"BOOST " + boostTimer.ToString("0"),titleStyle);
        else if (magnetTimer > 0f) GUI.Label(new Rect(Screen.width*.42f,20f,220f,24f),"MAGNET " + magnetTimer.ToString("0"),titleStyle);
        else if (shieldTimer > 0f) GUI.Label(new Rect(Screen.width*.42f,20f,220f,24f),"SHIELD " + shieldTimer.ToString("0"),titleStyle);

        if (garageOpen) DrawGarage();
    }

    void DrawGarage()
    {
        float panelW = Mathf.Min(Screen.width - 24f,600f);
        float panelH = Mathf.Min(Screen.height - 30f,590f);
        float x = (Screen.width-panelW)*.5f;
        float y = (Screen.height-panelH)*.5f;
        GUI.Box(new Rect(x,y,panelW,panelH),"");
        GUI.Label(new Rect(x+14f,y+8f,panelW-28f,30f),"GARAGE  •  COINS AND DIAMONDS: UNLIMITED",titleStyle);

        float tabY = y + 43f;
        float tabW = (panelW-36f)/3f;
        if (GUI.Button(new Rect(x+10f,tabY,tabW,34f),"VEHICLES",buttonStyle)) garageTab = 0;
        if (GUI.Button(new Rect(x+18f+tabW,tabY,tabW,34f),"MAPS",buttonStyle)) garageTab = 1;
        if (GUI.Button(new Rect(x+26f+tabW*2f,tabY,tabW,34f),"UPGRADES",buttonStyle)) garageTab = 2;

        Rect view = new Rect(x+10f,y+85f,panelW-20f,panelH-142f);
        if (garageTab == 0) DrawVehicleList(view);
        else if (garageTab == 1) DrawMapList(view);
        else DrawUpgradeList(view);

        GUI.Label(new Rect(x+14f,y+panelH-50f,panelW-150f,24f),statusMessage,smallStyle);
        if (GUI.Button(new Rect(x+panelW-118f,y+panelH-48f,104f,34f),"CLOSE",buttonStyle)) garageOpen = false;
    }

    void DrawVehicleList(Rect view)
    {
        float rowHeight = 43f;
        Rect content = new Rect(0f,0f,view.width-22f,vehicles.Length*rowHeight);
        listScroll = GUI.BeginScrollView(view,listScroll,content);
        for (int i = 0; i < vehicles.Length; i++)
        {
            float rowY = i * rowHeight;
            string state = IsUnlocked(i) ? (i == vehicleIndex ? "   SELECTED" : "   OWNED")
                                         : "   BUY " + vehicles[i].coinPrice + " COINS";
            string label = vehicles[i].name + state;
            if (GUI.Button(new Rect(0f,rowY,content.width,38f),label,buttonStyle))
                BuyOrSelectVehicle(i);
        }
        GUI.EndScrollView();
    }

    void DrawMapList(Rect view)
    {
        float rowHeight = 54f;
        Rect content = new Rect(0f,0f,view.width-18f,maps.Length*rowHeight);
        GUI.BeginScrollView(view,listScroll,content);
        for (int i = 0; i < maps.Length; i++)
        {
            string label = maps[i].name + (i == mapIndex ? "   CURRENT" : "   PLAY");
            if (GUI.Button(new Rect(0f,i*rowHeight,content.width,46f),label,buttonStyle))
            {
                listScroll = Vector2.zero;
                ChangeMap(i);
            }
        }
        GUI.EndScrollView();
    }

    void DrawUpgradeList(Rect view)
    {
        float rowY = 8f;
        float rowHeight = 78f;
        DrawUpgradeButton(view.x,view.y+rowY,view.width,rowHeight,
            "ENGINE  •  Level " + engineLevel + "/5",
            "More drive torque | Price: " + (800 + engineLevel*650) + " coins",0);
        rowY += rowHeight + 8f;
        DrawUpgradeButton(view.x,view.y+rowY,view.width,rowHeight,
            "SUSPENSION  •  Level " + suspensionLevel + "/5",
            "Stronger springs and damping | Price: " + (900 + suspensionLevel*700) + " coins",1);
        rowY += rowHeight + 8f;
        DrawUpgradeButton(view.x,view.y+rowY,view.width,rowHeight,
            "FUEL TANK  •  Level " + fuelLevel + "/5",
            "Adds 20% fuel capacity per level | Price: " + (700 + fuelLevel*550) + " coins",2);
    }

    void DrawUpgradeButton(float x,float y,float width,float height,string heading,string detail,int type)
    {
        if (GUI.Button(new Rect(x,y,width,height),heading + "\n" + detail,buttonStyle))
            Upgrade(type);
    }
}

public class HillDriveCamera : MonoBehaviour
{
    public Transform target;
    Vector3 velocity;

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = new Vector3(target.position.x,target.position.y+4f,-19f);
        transform.position = Vector3.SmoothDamp(transform.position,desired,ref velocity,.18f);
    }
}
