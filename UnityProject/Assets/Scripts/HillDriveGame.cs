using UnityEngine;

// Original Hill Drive India 3D side-view prototype.
// Procedural scene and placeholder vehicles; replace with licensed/original art later.
public class HillDriveGame : MonoBehaviour
{
    Rigidbody carBody;
    HingeJoint rearJoint, frontJoint;
    Transform rearWheel, frontWheel;
    Renderer bodyRenderer;
    float throttle, touchThrottle, distance;
    Vector3 startPosition;
    GUIStyle hudStyle, buttonStyle;
    int vehicleIndex;
    bool showGarage;
    string[] vehicleNames = { "Mahindra Thar 4x4", "Scorpio-style SUV", "BMW-style Coupe", "Audi-style Sport", "Splendor-style Bike", "KTM-style Bike" };
    Color[] vehicleColors = { new Color(.12f,.42f,.78f), new Color(.18f,.2f,.23f), new Color(.12f,.12f,.14f), new Color(.65f,.08f,.08f), new Color(.1f,.1f,.1f), new Color(1f,.35f,.04f) };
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
        BuildCar();
        BuildCamera();
        startPosition = carBody.position;
        hudStyle = new GUIStyle { fontSize = 20, normal = { textColor = Color.white } };
        buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 17, fontStyle = FontStyle.Bold };
    }

    void BuildLighting()
    {
        var sun = new GameObject("Sun");
        var light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(45, -25, 0);
        RenderSettings.ambientLight = new Color(.55f, .58f, .65f);
    }

    void BuildTerrain()
    {
        const int segments = 420;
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
        var mesh = new Mesh { name = "ProceduralBumpyHills" };
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        var ground = new GameObject("Hilly Offroad Terrain");
        ground.AddComponent<MeshFilter>().sharedMesh = mesh;
        ground.AddComponent<MeshRenderer>().material = MakeMaterial(new Color(.22f, .48f, .24f));
        ground.AddComponent<MeshCollider>().sharedMesh = mesh;

        // Distant layered mountain silhouettes for depth.
        for (int i = 0; i < 18; i++)
        {
            var hill = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            hill.name = "Distant Mountain";
            hill.transform.position = new Vector3(i * 13f - 5f, -1.5f + (i % 3) * .4f, 5f);
            hill.transform.localScale = new Vector3(13f, 7f + (i % 4), 2f);
            hill.GetComponent<Renderer>().material = MakeMaterial(new Color(.34f, .48f, .38f));
            Destroy(hill.GetComponent<Collider>());
        }
    }

    float TerrainHeight(float x)
    {
        return -1.2f + Mathf.Sin(x * .22f) * 1.2f + Mathf.Sin(x * .61f) * .38f
             + Mathf.Sin(x * 1.7f) * .12f + Mathf.PerlinNoise((x + 100f) * .09f, .3f) * .7f;
    }

    void BuildCar()
    {
        var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Player Vehicle";
        body.transform.position = new Vector3(0, 1.35f, 0);
        bodyRenderer = body.GetComponent<Renderer>();
        carBody = body.AddComponent<Rigidbody>();
        carBody.mass = 850;
        carBody.centerOfMass = new Vector3(0, -.3f, 0);
        carBody.interpolation = RigidbodyInterpolation.Interpolate;
        carBody.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rearJoint = CreateWheel(new Vector3(-.72f, .68f, 0), out rearWheel);
        frontJoint = CreateWheel(new Vector3(.72f, .68f, 0), out frontWheel);
        ApplyVehicle(0);
    }

    HingeJoint CreateWheel(Vector3 localPosition, out Transform wheelTransform)
    {
        var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        wheel.name = "All-Terrain Wheel";
        wheel.transform.position = carBody.transform.TransformPoint(localPosition);
        wheel.transform.rotation = Quaternion.Euler(90, 0, 0);
        wheel.transform.localScale = new Vector3(.82f, .22f, .82f);
        wheel.GetComponent<Renderer>().material = MakeMaterial(new Color(.07f,.07f,.08f));
        var rb = wheel.AddComponent<Rigidbody>();
        rb.mass = 24;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        var joint = wheel.AddComponent<HingeJoint>();
        joint.connectedBody = carBody;
        joint.autoConfigureConnectedAnchor = false;
        joint.anchor = Vector3.zero;
        joint.connectedAnchor = localPosition;
        joint.axis = Vector3.forward;
        joint.useMotor = true;
        joint.motor = new JointMotor { force = 2400, targetVelocity = 0, freeSpin = false };
        wheelTransform = wheel.transform;
        return joint;
    }

    void ApplyVehicle(int index)
    {
        vehicleIndex = (index + vehicleNames.Length) % vehicleNames.Length;
        bool bike = IsBike;
        carBody.mass = bike ? 180 : (vehicleIndex == 0 ? 850 : 1050);
        carBody.centerOfMass = new Vector3(0, bike ? -.12f : -.3f, 0);
        carBody.transform.localScale = bike ? new Vector3(1.35f,.38f,.42f) : new Vector3(vehicleIndex == 2 || vehicleIndex == 3 ? 2.35f : 2.25f, bike ? .38f : .72f, .72f);
        bodyRenderer.material = MakeMaterial(vehicleColors[vehicleIndex]);
        float spacing = bike ? .78f : .72f;
        float radius = bike ? .46f : .41f;
        SetWheelAnchor(rearJoint, rearWheel, new Vector3(-spacing, .68f, 0), radius);
        SetWheelAnchor(frontJoint, frontWheel, new Vector3(spacing, .68f, 0), radius);
        carBody.velocity = Vector3.zero;
        carBody.angularVelocity = Vector3.zero;
    }

    void SetWheelAnchor(HingeJoint joint, Transform wheel, Vector3 anchor, float radius)
    {
        joint.connectedAnchor = anchor;
        wheel.position = carBody.transform.TransformPoint(anchor);
        wheel.localScale = new Vector3(radius * 2f, .22f, radius * 2f);
    }

    void BuildCamera()
    {
        var cameraObject = new GameObject("Side View Camera");
        var cam = cameraObject.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6.2f;
        cam.backgroundColor = new Color(.48f, .75f, .94f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.transform.position = new Vector3(0, 5, -19);
        cameraObject.transform.rotation = Quaternion.LookRotation(new Vector3(0, -.18f, 1));
        cameraObject.AddComponent<HillDriveCamera>().target = carBody.transform;
        cameraObject.tag = "MainCamera";
    }

    Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        var material = new Material(shader);
        material.color = color;
        return material;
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
        SetMotor(rearJoint, -throttle * (IsBike ? 520 : 420));
        SetMotor(frontJoint, -throttle * (IsBike ? 520 : 420));
        if (Mathf.Abs(throttle) > .01f)
            carBody.AddTorque(Vector3.forward * -throttle * (IsBike ? 520f : 850f), ForceMode.Force);
    }

    void SetMotor(HingeJoint joint, float speed)
    {
        if (joint == null) return;
        var motor = joint.motor;
        motor.targetVelocity = speed;
        joint.motor = motor;
    }

    void ResetCar()
    {
        carBody.position = new Vector3(startPosition.x, startPosition.y + 1.5f, 0);
        carBody.rotation = Quaternion.identity;
        carBody.velocity = Vector3.zero;
        carBody.angularVelocity = Vector3.zero;
    }

    void OnGUI()
    {
        GUI.Label(new Rect(16, 12, 440, 30), "HILL DRIVE INDIA  |  3D SIDE VIEW", hudStyle);
        GUI.Label(new Rect(16, 42, 300, 28), "Vehicle: " + vehicleNames[vehicleIndex], hudStyle);
        GUI.Label(new Rect(16, 72, 280, 28), "Distance: " + distance.ToString("0") + " m", hudStyle);
        GUI.Label(new Rect(16, 102, 450, 28), "Coins: UNLIMITED     Diamonds: UNLIMITED", hudStyle);

        // RepeatButton stays active while the player holds the screen button.
        touchThrottle = 0;
        if (GUI.RepeatButton(new Rect(18, Screen.height - 82, 140, 62), "REVERSE", buttonStyle)) touchThrottle = -1;
        if (GUI.RepeatButton(new Rect(Screen.width - 158, Screen.height - 82, 140, 62), "DRIVE", buttonStyle)) touchThrottle = 1;
        if (GUI.Button(new Rect(Screen.width - 128, 16, 110, 42), "RESET", buttonStyle)) ResetCar();
        if (GUI.Button(new Rect(Screen.width - 128, 64, 110, 42), "GARAGE", buttonStyle)) showGarage = !showGarage;

        if (showGarage)
        {
            GUI.Box(new Rect(Screen.width * .5f - 175, Screen.height * .5f - 145, 350, 290), "GARAGE — TEST VEHICLES");
            for (int i = 0; i < vehicleNames.Length; i++)
            {
                if (GUI.Button(new Rect(Screen.width * .5f - 155, Screen.height * .5f - 112 + i * 38, 310, 34),
                    vehicleNames[i] + (i == vehicleIndex ? "  ✓" : ""), buttonStyle))
                {
                    ApplyVehicle(i);
                    showGarage = false;
                }
            }
        }
    }
}

public class HillDriveCamera : MonoBehaviour
{
    public Transform target;
    void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = new Vector3(target.position.x, target.position.y + 4.2f, -19);
        transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * 4f);
    }
}