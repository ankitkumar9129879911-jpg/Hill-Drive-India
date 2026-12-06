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
    AudioSource engineAudio, effectsAudio, ambienceAudio;
    AudioClip engineClip, pickupClip, impactClip;

    int vehicleIndex, mapIndex, collectedCoins, engineLevel, suspensionLevel, fuelLevel, garageTab;
    float throttle, touchThrottle, distance, bestDistance, fuel, maxFuel = 100f;
    float steeringInput, tiltInput, touchSteering, touchTilt, collisionCooldown;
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
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        Application.sleepTimeout = SleepTimeout.NeverSleep;
        Application.targetFrameRate = SystemInfo.processorCount <= 4 ? 30 : 60;
        QualitySettings.vSyncCount = 0;
        QualitySettings.antiAliasing = 0;
        QualitySettings.shadows = ShadowQuality.Disable;
        QualitySettings.shadowDistance = 22f;
        QualitySettings.pixelLightCount = 1;
        QualitySettings.lodBias = .75f;
        Physics.defaultSolverIterations = 8;
        Physics.defaultSolverVelocityIterations = 2;
        BuildCatalog();
        LoadProgress();
        BuildLighting();
        BuildVehiclePhysics();
        BuildCamera();
        BuildWorld();
        BuildAudio();

        startPosition = new Vector3(0f, TerrainHeight(0f) + 1.05f, 0f);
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
        BuildMapProps();
        BuildObstacles();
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

    void BuildMapProps()
    {
        // Small, low-poly biome props give each route a distinct silhouette.
        for (int i = 0; i < 9; i++)
        {
            float x = 34f + i * 112f;
            float y = TerrainHeight(x);
            if (mapIndex == 0) // Indian village
            {
                GameObject house = GameObject.CreatePrimitive(PrimitiveType.Cube);
                house.name = "Village House Prop";
                house.transform.SetParent(worldRoot, false);
                house.transform.position = new Vector3(x, y + 1.25f, 5.4f);
                house.transform.localScale = new Vector3(3.0f, 2.4f, 1.8f);
                house.GetComponent<Renderer>().sharedMaterial = GetMaterial(new Color(.72f,.52f,.32f));
                Collider houseCollider = house.GetComponent<Collider>();
                if (houseCollider != null) Destroy(houseCollider);

                GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
                roof.name = "Village House Roof";
                roof.transform.SetParent(worldRoot, false);
                roof.transform.position = new Vector3(x, y + 2.55f, 5.4f);
                roof.transform.localScale = new Vector3(3.25f,.22f,2.0f);
                roof.GetComponent<Renderer>().sharedMaterial = GetMaterial(new Color(.40f,.18f,.12f));
                Collider roofCollider = roof.GetComponent<Collider>();
                if (roofCollider != null) Destroy(roofCollider);
            }
            else if (mapIndex == 1) // Himalayan pass
            {
                GameObject rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                rock.name = "Himalayan Boulder Prop";
                rock.transform.SetParent(worldRoot, false);
                rock.transform.position = new Vector3(x, y + 3.8f, 6.5f);
                rock.transform.localScale = new Vector3(7f,5f,2.8f);
                rock.GetComponent<Renderer>().sharedMaterial = GetMaterial(new Color(.58f,.63f,.66f));
                Collider propCollider = rock.GetComponent<Collider>();
                if (propCollider != null) Destroy(propCollider);
            }
            else if (mapIndex == 2) // Rajasthan desert
            {
                GameObject cactus = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                cactus.name = "Desert Cactus Prop";
                cactus.transform.SetParent(worldRoot, false);
                cactus.transform.position = new Vector3(x, y + 1.4f, 5.1f);
                cactus.transform.localScale = new Vector3(.22f,1.4f,.22f);
                cactus.GetComponent<Renderer>().sharedMaterial = GetMaterial(new Color(.20f,.40f,.18f));
                Collider cactusCollider = cactus.GetComponent<Collider>();
                if (cactusCollider != null) Destroy(cactusCollider);

                GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                arm.name = "Desert Cactus Branch";
                arm.transform.SetParent(worldRoot, false);
                arm.transform.position = new Vector3(x + .35f,y + 1.7f,5.1f);
                arm.transform.localScale = new Vector3(.12f,.55f,.12f);
                arm.transform.rotation = Quaternion.Euler(0f,0f,90f);
                arm.GetComponent<Renderer>().sharedMaterial = GetMaterial(new Color(.20f,.40f,.18f));
                Collider armCollider = arm.GetComponent<Collider>();
                if (armCollider != null) Destroy(armCollider);
            }
            else // Coastal highway
            {
                GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Coastal Palm Trunk";
                trunk.transform.SetParent(worldRoot, false);
                trunk.transform.position = new Vector3(x,y + 2.3f,5.7f);
                trunk.transform.localScale = new Vector3(.18f,2.3f,.18f);
                trunk.transform.rotation = Quaternion.Euler(0f,0f,-7f);
                trunk.GetComponent<Renderer>().sharedMaterial = GetMaterial(new Color(.43f,.29f,.16f));
                Collider trunkCollider = trunk.GetComponent<Collider>();
                if (trunkCollider != null) Destroy(trunkCollider);

                GameObject crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name = "Coastal Palm Crown";
                crown.transform.SetParent(worldRoot, false);
                crown.transform.position = new Vector3(x,y + 4.7f,5.7f);
                crown.transform.localScale = new Vector3(1.5f,.55f,1.3f);
                crown.GetComponent<Renderer>().sharedMaterial = GetMaterial(new Color(.15f,.42f,.22f));
                Collider crownCollider = crown.GetComponent<Collider>();
                if (crownCollider != null) Destroy(crownCollider);
            }
        }
    }

    void BuildObstacles()
    {
        // Static, low-profile obstacles are spread across the route for collision testing.
        float[] positions = { 58f, 132f, 218f, 310f, 415f, 528f, 646f, 772f, 892f };
        for (int i = 0; i < positions.Length; i++)
        {
            float x = positions[i];
            float y = TerrainHeight(x);
            PrimitiveType type = i % 3 == 0 ? PrimitiveType.Cube :
                                 (i % 3 == 1 ? PrimitiveType.Sphere : PrimitiveType.Cylinder);
            GameObject obstacle = GameObject.CreatePrimitive(type);
            obstacle.name = "HDI Obstacle - " + (type == PrimitiveType.Cube ? "Ramp" :
                (type == PrimitiveType.Sphere ? "Rock" : "Log"));
            obstacle.transform.SetParent(worldRoot, false);
            obstacle.transform.position = new Vector3(x, y + .28f, 0f);

            if (type == PrimitiveType.Cube)
            {
                obstacle.transform.localScale = new Vector3(2.4f,.42f,3.4f);
                obstacle.transform.rotation = Quaternion.Euler(0f,0f,12f);
                obstacle.GetComponent<Renderer>().sharedMaterial = GetMaterial(new Color(.48f,.30f,.16f));
            }
            else if (type == PrimitiveType.Sphere)
            {
                obstacle.transform.position += new Vector3(0f,.16f,0f);
                obstacle.transform.localScale = new Vector3(.95f,.78f,2.8f);
                obstacle.GetComponent<Renderer>().sharedMaterial = GetMaterial(new Color(.38f,.40f,.39f));
            }
            else
            {
                obstacle.transform.localScale = new Vector3(.32f,1.45f,.32f);
                obstacle.transform.rotation = Quaternion.Euler(90f,0f,0f);
                obstacle.GetComponent<Renderer>().sharedMaterial = GetMaterial(new Color(.34f,.22f,.12f));
            }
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
        HDIProceduralVehicleFactory.AddWheelDetail(wheel.transform);
        return wheel.transform;
    }

    void ConfigureVehicle(int index)
    {
        vehicleIndex = Mathf.Clamp(index,0,vehicles.Length-1);
        VehicleProfile vehicle = vehicles[vehicleIndex];
        body.mass = vehicle.mass;
        body.centerOfMass = new Vector3(0f,vehicle.bike ? -.16f : -.36f,0f);
        BoxCollider bodyCollider = body.GetComponent<BoxCollider>();
        if (bodyCollider != null)
        {
            bodyCollider.size = vehicle.bike ? new Vector3(1.55f,.42f,.48f) : new Vector3(2.65f,.72f,.96f);
            bodyCollider.center = vehicle.bike ? new Vector3(-.05f,-.03f,0f) : new Vector3(-.02f,.02f,0f);
        }

        float spacing = vehicle.bike ? .78f : .82f;
        float wheelY = vehicle.bike ? -.50f : -.36f;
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
        steeringInput = 0f;
        tiltInput = 0f;
        SyncWheelVisuals();
    }

    void BuildVehicleModel()
    {
        for (int i = vehicleVisual.childCount - 1; i >= 0; i--)
            Destroy(vehicleVisual.GetChild(i).gameObject);

        VehicleProfile v = vehicles[vehicleIndex];
        HDIProceduralVehicleFactory.Build(vehicleVisual,v.name,v.bike,v.style.ToString(),v.paint);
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
        engineClip = CreateEngineClip();
        pickupClip = CreateToneClip("HDI Pickup Tone",660f,.12f);
        impactClip = CreateToneClip("HDI Obstacle Impact",82f,.20f);
        engineAudio.clip = engineClip;

        ambienceAudio = audioRoot.AddComponent<AudioSource>();
        ambienceAudio.loop = true;
        ambienceAudio.playOnAwake = false;
        ambienceAudio.volume = .035f;
        ambienceAudio.clip = CreateAmbienceClip();

        if (soundEnabled)
        {
            engineAudio.Play();
            ambienceAudio.Play();
        }
    }

    AudioClip CreateEngineClip()
    {
        const int sampleRate = 22050;
        const float seconds = 1.25f;
        int count = Mathf.RoundToInt(sampleRate * seconds);
        float[] samples = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / sampleRate;
            float phase = 2f * Mathf.PI * 92f * t;
            float engine = Mathf.Sin(phase) + .42f * Mathf.Sin(phase * 2f) +
                           .21f * Mathf.Sin(phase * 3f) + .10f * Mathf.Sin(phase * 5f);
            float pulse = .82f + .18f * Mathf.Sin(2f * Mathf.PI * 3.2f * t);
            samples[i] = engine * pulse * .075f;
        }
        AudioClip clip = AudioClip.Create("HDI Synth Engine Loop",count,1,sampleRate,false);
        clip.SetData(samples,0);
        return clip;
    }

    AudioClip CreateAmbienceClip()
    {
        const int sampleRate = 22050;
        const float seconds = 4f;
        int count = Mathf.RoundToInt(sampleRate * seconds);
        float[] samples = new float[count];
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / sampleRate;
            float wind = Mathf.Sin(2f * Mathf.PI * 55f * t) * .35f +
                         Mathf.Sin(2f * Mathf.PI * 73f * t) * .20f +
                         Mathf.Sin(2f * Mathf.PI * 91f * t) * .12f;
            float swell = .5f + .5f * Mathf.Sin(2f * Mathf.PI * .18f * t);
            samples[i] = wind * swell * .06f;
        }
        AudioClip clip = AudioClip.Create("HDI Procedural Road Ambience",count,1,sampleRate,false);
        clip.SetData(samples,0);
        return clip;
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

        float keyboardSteer = (Input.GetKey(KeyCode.E) ? 1f : 0f) -
                              (Input.GetKey(KeyCode.Q) ? 1f : 0f);
        steeringInput = Mathf.Abs(keyboardSteer) > .01f ? keyboardSteer : touchSteering;
        float keyboardTilt = (Input.GetKey(KeyCode.UpArrow) ? 1f : 0f) -
                             (Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);
        tiltInput = Mathf.Abs(keyboardTilt) > .01f ? keyboardTilt : touchTilt;
        collisionCooldown = Mathf.Max(0f,collisionCooldown - Time.deltaTime);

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
        frontWheel.steerAngle = steeringInput * (IsBike ? 18f : 12f);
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
        float stability = IsBike ? 165f : 230f;
        body.AddTorque(Vector3.forward * -roll * stability,ForceMode.Force);
        body.AddTorque(Vector3.forward * -body.angularVelocity.z * (IsBike ? 34f : 24f),ForceMode.Force);
        // Pitch control is the hill-climb equivalent of steering: lift or lower the nose.
        body.AddTorque(Vector3.forward * tiltInput * (IsBike ? 115f : 180f),ForceMode.Force);

        SyncWheelVisuals();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collisionCooldown > 0f || collision == null || collision.collider == null) return;
        if (collision.collider.gameObject.name.StartsWith("HDI Obstacle"))
        {
            collisionCooldown = .35f;
            statusMessage = "Obstacle hit - adjust your tilt and speed";
            if (soundEnabled && effectsAudio != null && impactClip != null)
                effectsAudio.PlayOneShot(impactClip);
        }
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
        engineAudio.pitch = Mathf.Clamp(.72f + speed * .045f + Mathf.Abs(throttle) * .30f,.65f,1.75f);
        engineAudio.volume = soundEnabled ? .08f + Mathf.Abs(throttle) * .10f : 0f;
        engineAudio.mute = !soundEnabled;
        if (ambienceAudio != null) ambienceAudio.mute = !soundEnabled;
    }

    void ChangeMap(int index)
    {
        mapIndex = (index + maps.Length) % maps.Length;
        BuildWorld();
        startPosition = new Vector3(0f,TerrainHeight(0f) + 1.05f,0f);
        if (gameCamera != null) gameCamera.backgroundColor = ActiveMap.sky;
        ResetCar(true);
        distance = 0f;
        statusMessage = "Map changed: " + ActiveMap.name;
    }

    void ResetCar(bool refillFuel)
    {
        body.position = new Vector3(startPosition.x,startPosition.y,0f);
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
        touchSteering = 0f;
        touchTilt = 0f;

        if (GUI.RepeatButton(new Rect(pad,bottom,buttonW,buttonH),"◀  REVERSE",buttonStyle)) touchThrottle = -1f;
        if (GUI.RepeatButton(new Rect(Screen.width-buttonW-pad,bottom,buttonW,buttonH),"DRIVE  ▶",buttonStyle)) touchThrottle = 1f;

        float miniW = Mathf.Clamp(Screen.width * .10f,64f,92f);
        float miniH = Mathf.Clamp(Screen.height * .10f,38f,54f);
        float centerX = Screen.width * .5f;
        float miniY = bottom - miniH - 7f;
        if (GUI.RepeatButton(new Rect(centerX-miniW-5f,miniY,miniW,miniH),"STEER ◀",smallStyle)) touchSteering = -1f;
        if (GUI.RepeatButton(new Rect(centerX+5f,miniY,miniW,miniH),"STEER ▶",smallStyle)) touchSteering = 1f;
        if (GUI.RepeatButton(new Rect(centerX-miniW-5f,miniY-miniH-5f,miniW,miniH),"NOSE UP",smallStyle)) touchTilt = 1f;
        if (GUI.RepeatButton(new Rect(centerX+5f,miniY-miniH-5f,miniW,miniH),"NOSE DOWN",smallStyle)) touchTilt = -1f;

        float rightX = Screen.width - 116f*scale - pad;
        if (GUI.Button(new Rect(rightX,pad,116f*scale,36f*scale),"RESET",buttonStyle)) ResetCar(true);
        if (GUI.Button(new Rect(rightX,pad+41f*scale,116f*scale,36f*scale),"GARAGE",buttonStyle)) garageOpen = !garageOpen;
        if (GUI.Button(new Rect(rightX,pad+82f*scale,116f*scale,36f*scale),soundEnabled ? "SOUND ON" : "SOUND OFF",buttonStyle))
        {
            soundEnabled = !soundEnabled;
            if (engineAudio != null) engineAudio.mute = !soundEnabled;
            if (ambienceAudio != null) ambienceAudio.mute = !soundEnabled;
        }

        if (fuel <= .1f)
            GUI.Label(new Rect(Screen.width*.32f,Screen.height*.34f,Screen.width*.42f,38f),"OUT OF FUEL - collect a blue fuel pickup or RESET",titleStyle);

        if (boostTimer > 0f) GUI.Label(new Rect(Screen.width*.42f,20f,220f,24f),"BOOST " + boostTimer.ToString("0"),titleStyle);
        else if (magnetTimer > 0f) GUI.Label(new Rect(Screen.width*.42f,20f,220f,24f),"MAGNET " + magnetTimer.ToString("0"),titleStyle);
        else if (shieldTimer > 0f) GUI.Label(new Rect(Screen.width*.42f,20f,220f,24f),"SHIELD " + shieldTimer.ToString("0"),titleStyle);

        GUI.Label(new Rect(pad,Screen.height-28f*scale,Screen.width*.55f,22f*scale),
            "W/S or NOSE buttons: pitch   •   Q/E or STEER buttons: steering",smallStyle);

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
