using System.Collections.Generic;
using UnityEngine;

// Attach to an empty GameObject in a Unity 3D Core scene.
// Creates an original low-poly vehicle showroom entirely from Unity primitives.
public class GarageShowroom : MonoBehaviour
{
    [System.Serializable]
    public class VehicleSpec
    {
        public string name, category;
        public float topSpeed, power, weight, grip;
        public Color paint;
        public VehicleSpec(string n, string c, float s, float p, float w, float g, Color col)
        { name=n; category=c; topSpeed=s; power=p; weight=w; grip=g; paint=col; }
    }

    readonly List<VehicleSpec> specs = new List<VehicleSpec>();
    readonly List<Transform> wheelVisuals = new List<Transform>();
    Transform previewRoot, frontSteer;
    int selected;
    float spin, steer;
    GUIStyle titleStyle, infoStyle, buttonStyle;

    void Start()
    {
        specs.Add(new VehicleSpec("THAR-STYLE 4x4", "Indian off-road SUV", 155, 130, 1850, 92, new Color(.12f,.34f,.22f)));
        specs.Add(new VehicleSpec("CITY COMMUTER", "Indian commuter bike", 105, 11, 125, 78, new Color(.08f,.08f,.09f)));
        specs.Add(new VehicleSpec("TRACK SPORT", "Sports motorcycle", 185, 32, 175, 84, new Color(.78f,.08f,.06f)));
        specs.Add(new VehicleSpec("HIMALAYAN TOURER", "Adventure motorcycle", 145, 25, 205, 90, new Color(.78f,.48f,.12f)));
        BuildShowroom();
        BuildVehicle(0);
    }

    void BuildShowroom()
    {
        Camera cam = Camera.main;
        if (cam == null) { GameObject c = new GameObject("Showroom Camera"); cam=c.AddComponent<Camera>(); c.tag="MainCamera"; }
        cam.transform.position = new Vector3(0, 3.1f, -8.5f);
        cam.transform.LookAt(new Vector3(0, 1.1f, 0));
        cam.fieldOfView = 42;
        RenderSettings.ambientLight = new Color(.58f,.60f,.65f);
        GameObject key = new GameObject("Showroom Key Light");
        Light l = key.AddComponent<Light>(); l.type=LightType.Directional; l.intensity=1.25f;
        key.transform.rotation=Quaternion.Euler(42,-28,0);
        Make("Showroom Floor", PrimitiveType.Cube, new Vector3(0,-.18f,0), new Vector3(18,.25f,14), new Color(.12f,.14f,.17f), null);
        Make("Display Plinth", PrimitiveType.Cylinder, new Vector3(0,.02f,0), new Vector3(3.8f,.16f,2.4f), new Color(.28f,.31f,.35f), null);
        Make("Rear Wall", PrimitiveType.Cube, new Vector3(0,3.1f,5.5f), new Vector3(18,6,.25f), new Color(.075f,.09f,.12f), null);
        for(int i=-4;i<=4;i++) Make("Wall Light", PrimitiveType.Cube,new Vector3(i*1.7f,5.2f,5.32f),new Vector3(.08f,2.2f,.08f),new Color(.2f,.65f,.9f),null);
    }

    void BuildVehicle(int index)
    {
        if(previewRoot) Destroy(previewRoot.gameObject);
        wheelVisuals.Clear(); frontSteer=null;
        selected=Mathf.Clamp(index,0,specs.Count-1);
        previewRoot=new GameObject("Vehicle Preview - "+specs[selected].name).transform;
        previewRoot.position=new Vector3(0,.18f,0);
        previewRoot.localScale=Vector3.one;
        if(selected==0) BuildSUV(specs[selected]);
        else BuildBike(specs[selected], selected==2, selected==3);
    }

    void BuildSUV(VehicleSpec v)
    {
        Color paint=v.paint, glass=new Color(.12f,.22f,.27f), trim=new Color(.055f,.06f,.065f);
        Part("Lower chassis",new Vector3(0,.63f,0),new Vector3(3.45f,.38f,1.35f),trim);
        Part("Main body",new Vector3(0,1.02f,0),new Vector3(3.35f,.72f,1.42f),paint);
        Part("Bonnet",new Vector3(1.08f,1.38f,0),new Vector3(1.08f,.22f,1.38f),paint);
        Part("Rear body",new Vector3(-1.18f,1.42f,0),new Vector3(.95f,.72f,1.38f),paint);
        Part("Roof",new Vector3(-.05f,2.18f,0),new Vector3(2.15f,.2f,1.32f),paint);
        Part("Front windscreen",new Vector3(.55f,1.83f,0),new Vector3(.08f,.65f,1.22f),glass, new Vector3(0,0,-18));
        Part("Rear glass",new Vector3(-.93f,1.83f,0),new Vector3(.08f,.58f,1.18f),glass,new Vector3(0,0,15));
        foreach(float z in new float[]{-.69f,.69f}) {
            Part("Side window front",new Vector3(.25f,1.87f,z),new Vector3(.88f,.48f,.035f),glass);
            Part("Side window rear",new Vector3(-.67f,1.87f,z),new Vector3(.58f,.48f,.035f),glass);
            Part("Door panel",new Vector3(-.15f,1.15f,z),new Vector3(1.08f,.53f,.045f),paint);
            Part("Door handle",new Vector3(-.2f,1.42f,z*1.045f),new Vector3(.2f,.045f,.035f),trim);
            Part("Side step",new Vector3(-.05f,.72f,z*1.13f),new Vector3(1.45f,.1f,.18f),trim);
            Part("Wheel arch trim front",new Vector3(.98f,.83f,z*1.02f),new Vector3(.9f,.16f,.09f),trim);
            Part("Wheel arch trim rear",new Vector3(-1.05f,.83f,z*1.02f),new Vector3(.9f,.16f,.09f),trim);
        }
        Part("Front bumper",new Vector3(1.82f,.75f,0),new Vector3(.22f,.28f,1.55f),trim);
        Part("Rear bumper",new Vector3(-1.82f,.75f,0),new Vector3(.22f,.28f,1.55f),trim);
        Part("Front grille",new Vector3(1.79f,1.15f,0),new Vector3(.035f,.35f,.58f),trim);
        for(int i=-2;i<=2;i++) Part("Grille slat",new Vector3(1.815f,1.04f+i*.07f,0),new Vector3(.025f,.018f,.55f),new Color(.48f,.5f,.52f));
        for(int z=-1;z<=1;z+=2) {
            Part("Headlight",new Vector3(1.79f,1.27f,z*.51f),new Vector3(.08f,.2f,.32f),new Color(.85f,.9f,.72f));
            Part("Tail lamp",new Vector3(-1.8f,1.22f,z*.53f),new Vector3(.07f,.28f,.2f),new Color(.72f,.035f,.025f));
            Part("Mirror",new Vector3(.55f,1.58f,z*.82f),new Vector3(.22f,.12f,.18f),trim);
        }
        Part("Spare tyre",new Vector3(-1.91f,1.55f,0),new Vector3(.22f,.72f,.72f),trim,new Vector3(0,0,90),PrimitiveType.Cylinder);
        for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2) AddWheel(new Vector3(x*1.12f,.62f,z*.76f),.39f,.25f);
    }

    void BuildBike(VehicleSpec v, bool sport, bool adventure)
    {
        Color paint=v.paint, metal=new Color(.12f,.13f,.14f), rubber=new Color(.025f,.027f,.03f);
        float wheelR=adventure?.47f:.39f;
        Part("Bike frame",new Vector3(0,.92f,0),new Vector3(1.15f,.16f,.2f),metal);
        Part("Engine",new Vector3(-.05f,.73f,0),new Vector3(.48f,.48f,.42f),new Color(.32f,.34f,.36f));
        Part("Fuel tank",new Vector3(.28f,1.22f,0),new Vector3(sport?.72f:.58f,.38f,.42f),paint);
        Part("Seat",new Vector3(-.48f,1.28f,0),new Vector3(.72f,.15f,.38f),rubber);
        Part("Rear mudguard",new Vector3(-.82f,1.18f,0),new Vector3(.58f,.09f,.38f),paint);
        Part("Front fork",new Vector3(.83f,.95f,0),new Vector3(.1f,.86f,.1f),metal,new Vector3(0,0,-18));
        Part("Handlebar",new Vector3(.76f,1.48f,0),new Vector3(.55f,.07f,.1f),metal);
        Part("Headlamp",new Vector3(.96f,1.38f,0),new Vector3(.18f,.22f,.24f),new Color(.9f,.9f,.72f));
        Part("Front fender",new Vector3(1.02f,1.05f,0),new Vector3(.55f,.08f,.4f),paint);
        Part("Exhaust",new Vector3(-.38f,.65f,.27f),new Vector3(.72f,.12f,.12f),metal);
        AddWheel(new Vector3(-.82f,wheelR,0),wheelR,.12f);
        AddWheel(new Vector3(1.02f,wheelR,0),wheelR,.12f);
        if(adventure) { Part("Windscreen",new Vector3(.86f,1.72f,0),new Vector3(.08f,.48f,.36f),new Color(.25f,.34f,.38f),new Vector3(0,0,-12)); Part("Luggage rack",new Vector3(-.83f,1.48f,0),new Vector3(.45f,.08f,.4f),metal); }
        if(sport) { Part("Fairing",new Vector3(.55f,1.15f,0),new Vector3(.48f,.52f,.5f),paint,new Vector3(0,0,-12)); Part("Tail cowl",new Vector3(-.72f,1.48f,0),new Vector3(.45f,.2f,.34f),paint); }
    }

    void AddWheel(Vector3 pos,float radius,float width)
    {
        GameObject w=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        w.name="Animated tyre"; w.transform.SetParent(previewRoot,false); w.transform.localPosition=pos;
        w.transform.localScale=new Vector3(width,radius,radius);
        w.transform.localRotation=Quaternion.Euler(0,0,90);
        w.GetComponent<Renderer>().material.color=new Color(.025f,.027f,.03f);
        wheelVisuals.Add(w.transform);
        GameObject hub=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        hub.name="Wheel hub"; hub.transform.SetParent(w.transform,false); hub.transform.localPosition=new Vector3(0,0,0);
        hub.transform.localScale=new Vector3(1.04f,.48f,.48f);
        hub.GetComponent<Renderer>().material.color=new Color(.48f,.5f,.52f);
        Destroy(hub.GetComponent<Collider>());
    }

    void Part(string n,Vector3 p,Vector3 s,Color c,Vector3? euler=null,PrimitiveType type=PrimitiveType.Cube)
    {
        GameObject o=GameObject.CreatePrimitive(type); o.name=n; o.transform.SetParent(previewRoot,false);
        o.transform.localPosition=p; o.transform.localScale=s;
        if(euler.HasValue)o.transform.localRotation=Quaternion.Euler(euler.Value);
        o.GetComponent<Renderer>().material.color=c;
        Collider col=o.GetComponent<Collider>(); if(col)Destroy(col);
    }

    GameObject Make(string n,PrimitiveType type,Vector3 p,Vector3 s,Color c,Transform parent)
    {
        GameObject o=GameObject.CreatePrimitive(type); o.name=n; o.transform.position=p; o.transform.localScale=s;
        if(parent)o.transform.SetParent(parent,true);
        o.GetComponent<Renderer>().material.color=c;
        Collider col=o.GetComponent<Collider>(); if(col)Destroy(col);
        return o;
    }

    void Update()
    {
        if(previewRoot) previewRoot.Rotate(Vector3.up,18f*Time.deltaTime,Space.World);
        spin+=Time.deltaTime*140f;
        foreach(Transform w in wheelVisuals) if(w) w.localRotation=Quaternion.Euler(0,0,90+spin);
    }

    void OnGUI()
    {
        if(titleStyle==null) {
            titleStyle=new GUIStyle(GUI.skin.label){fontSize=26,fontStyle=FontStyle.Bold,normal={textColor=Color.white}};
            infoStyle=new GUIStyle(GUI.skin.label){fontSize=17,normal={textColor=Color.white}};
            buttonStyle=new GUIStyle(GUI.skin.button){fontSize=17,fontStyle=FontStyle.Bold};
        }
        GUI.Box(new Rect(16,14,340,220),"");
        GUI.Label(new Rect(32,24,300,36),"HILL DRIVE INDIA | GARAGE",titleStyle);
        VehicleSpec v=specs[selected];
        GUI.Label(new Rect(32,72,300,28),v.name,infoStyle);
        GUI.Label(new Rect(32,102,300,25),v.category,infoStyle);
        GUI.Label(new Rect(32,135,300,24),"TOP SPEED  "+v.topSpeed+" km/h",infoStyle);
        GUI.Label(new Rect(32,160,300,24),"POWER  "+v.power+" hp   WEIGHT  "+v.weight+" kg",infoStyle);
        GUI.Label(new Rect(32,185,300,24),"GRIP  "+v.grip+" / 100",infoStyle);
        float bw=Mathf.Min(150,(Screen.width-70)/2f);
        if(GUI.Button(new Rect(18,Screen.height-72,bw,52),"PREVIOUS",buttonStyle)) BuildVehicle((selected+specs.Count-1)%specs.Count);
        if(GUI.Button(new Rect(28+bw,Screen.height-72,bw,52),"NEXT",buttonStyle)) BuildVehicle((selected+1)%specs.Count);
        GUI.Label(new Rect(Screen.width-245,20,225,28),"DRAG-FREE AUTO PREVIEW",infoStyle);
        GUI.Label(new Rect(Screen.width-245,50,225,28),"Prototype showroom • v0.1",infoStyle);
    }
}
