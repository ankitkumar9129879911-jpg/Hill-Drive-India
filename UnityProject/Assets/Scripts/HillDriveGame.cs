using UnityEngine;

// Hill Drive India - 3D side-view prototype.
// Creates a playable test scene at runtime; no third-party assets required.
public class HillDriveGame : MonoBehaviour
{
    Rigidbody carBody;
    HingeJoint rearJoint, frontJoint;
    float throttle;
    float distance;
    Vector3 startPosition;
    GUIStyle hudStyle;
    bool paused;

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
        hudStyle = new GUIStyle { fontSize = 24, normal = { textColor = Color.white } };
    }

    void BuildLighting()
    {
        var lightObject = new GameObject("Sun");
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        lightObject.transform.rotation = Quaternion.Euler(45, -25, 0);
        RenderSettings.ambientLight = new Color(.55f, .58f, .65f);
    }

    void BuildTerrain()
    {
        int segments = 220;
        float step = .55f;
        var vertices = new Vector3[(segments + 1) * 2];
        var triangles = new int[segments * 6];
        for (int i = 0; i <= segments; i++)
        {
            float x = i * step - 8f;
            float y = TerrainHeight(x);
            vertices[i * 2] = new Vector3(x, y, 0);
            vertices[i * 2 + 1] = new Vector3(x, -18, 0);
            if (i < segments)
            {
                int t = i * 6, v = i * 2;
                triangles[t] = v; triangles[t + 1] = v + 2; triangles[t + 2] = v + 1;
                triangles[t + 3] = v + 1; triangles[t + 4] = v + 2; triangles[t + 5] = v + 3;
            }
        }
        var mesh = new Mesh { name = "ProceduralHillTerrain" };
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        var ground = new GameObject("Hilly Ground");
        ground.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = ground.AddComponent<MeshRenderer>();
        renderer.material = MakeMaterial(new Color(.22f, .48f, .24f));
        ground.AddComponent<MeshCollider>().sharedMesh = mesh;
    }

    float TerrainHeight(float x)
    {
        return -1.2f + Mathf.Sin(x * .22f) * 1.2f + Mathf.Sin(x * .61f) * .38f
               + Mathf.PerlinNoise((x + 100f) * .09f, .3f) * .7f;
    }

    void BuildCar()
    {
        var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Indian 4x4 Test Vehicle";
        body.transform.position = new Vector3(0, 1.25f, 0);
        body.transform.localScale = new Vector3(2.25f, .72f, .72f);
        body.GetComponent<Renderer>().material = MakeMaterial(new Color(.12f, .42f, .78f));
        carBody = body.AddComponent<Rigidbody>();
        carBody.mass = 850;
        carBody.centerOfMass = new Vector3(0, -.25f, 0);
        carBody.interpolation = RigidbodyInterpolation.Interpolate;
        carBody.collisionDetectionMode = CollisionDetectionMode.Continuous;

        rearJoint = CreateWheel(new Vector3(-.72f, .68f, 0), body.transform);
        frontJoint = CreateWheel(new Vector3(.72f, .68f, 0), body.transform);
    }

    HingeJoint CreateWheel(Vector3 position, Transform body)
    {
        var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        wheel.name = "All Terrain Wheel";
        wheel.transform.position = position;
        wheel.transform.rotation = Quaternion.Euler(90, 0, 0);
        wheel.transform.localScale = new Vector3(.82f, .22f, .82f);
        wheel.GetComponent<Renderer>().material = MakeMaterial(new Color(.08f, .08f, .09f));
        var rb = wheel.AddComponent<Rigidbody>();
        rb.mass = 22;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        var joint = wheel.AddComponent<HingeJoint>();
        joint.connectedBody = carBody;
        joint.autoConfigureConnectedAnchor = false;
        joint.anchor = Vector3.zero;
        joint.connectedAnchor = body.InverseTransformPoint(position);
        joint.axis = Vector3.forward;
        joint.useMotor = true;
        joint.motor = new JointMotor { force = 1800, targetVelocity = 0, freeSpin = false };
        return joint;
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
        cameraObject.transform.rotation = Quaternion.LookRotation(new Vector3(0, -0.18f, 1));
        cameraObject.AddComponent<HillDriveCamera>().target = carBody.transform;
        cameraObject.tag = "MainCamera";
    }

    Material MakeMaterial(Color color)
    {
        var shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        var material = new Material(shader);
        material.color = color;
        return material;
    }

    void Update()
    {
        if (carBody == null) return;
        throttle = 0;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) throttle = 1;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) throttle = -1;
        if (Input.GetKeyDown(KeyCode.R)) ResetCar();
        distance = Mathf.Max(distance, Mathf.Max(0, carBody.position.x - startPosition.x));
    }

    void FixedUpdate()
    {
        if (carBody == null) return;
        SetMotor(rearJoint, -throttle * 420);
        SetMotor(frontJoint, -throttle * 420);
        if (Mathf.Abs(throttle) > .01f)
            carBody.AddTorque(Vector3.forward * -throttle * 1100f, ForceMode.Force);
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
        GUI.Label(new Rect(18, 14, 420, 38), "HILL DRIVE INDIA  |  3D TEST", hudStyle);
        GUI.Label(new Rect(18, 48, 320, 32), "Distance: " + distance.ToString("0") + " m", hudStyle);
        GUI.Label(new Rect(18, 82, 460, 32), "Test coins: UNLIMITED   Diamonds: UNLIMITED", hudStyle);
        if (GUI.Button(new Rect(18, Screen.height - 82, 125, 58), "BRAKE / LEFT")) throttle = -1;
        if (GUI.Button(new Rect(Screen.width - 143, Screen.height - 82, 125, 58), "DRIVE / RIGHT")) throttle = 1;
        if (GUI.Button(new Rect(Screen.width - 143, 18, 125, 48), "RESET (R)")) ResetCar();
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