using System.Collections.Generic;
using UnityEngine;

// Original, low-poly procedural showroom. No third-party vehicle meshes or logos.
public class GarageShowroom : MonoBehaviour
{
    [System.Serializable] public class VehicleSpec
    {
        public string name, category;
        public float topSpeed, power, weight, grip;
        public Color paint;
        public VehicleSpec(string n,string c,float s,float p,float w,float g,Color col)
        { name=n; category=c; topSpeed=s; power=p; weight=w; grip=g; paint=col; }
    }

    readonly List<VehicleSpec> specs = new List<VehicleSpec>();
    readonly List<Transform> wheelVisuals = new List<Transform>();
    Transform previewRoot, frontSteer;
    Camera showroomCamera;
    int selected, colourIndex;
    float spin, zoom=8.5f, yaw, pitch=8f, steer;
    bool dragging;
    Vector2 lastPointer;
    GUIStyle titleStyle, infoStyle, buttonStyle;
    readonly Color[] paints = {
        new Color(.12f,.34f,.22f), new Color(.08f,.28f,.72f),
        new Color(.72f,.08f,.06f), new Color(.88f,.88f,.84f),
        new Color(.08f,.08f,.09f), new Color(.82f,.43f,.06f)
    };

    void Start()
    {
        Application.targetFrameRate=60;
        specs.Add(new VehicleSpec("THAR-STYLE 4x4","Indian off-road SUV",155,130,1850,92,paints[0]));
        specs.Add(new VehicleSpec("CITY COMMUTER","Indian commuter bike",105,11,125,78,paints[4]));
        specs.Add(new VehicleSpec("TRACK SPORT","Sports motorcycle",185,32,175,84,paints[2]));
        specs.Add(new VehicleSpec("HIMALAYAN TOURER","Adventure motorcycle",145,25,205,90,paints[5]));
        BuildShowroom();
        BuildVehicle(0);
    }

    void BuildShowroom()
    {
        showroomCamera=Camera.main;
        if(showroomCamera==null){GameObject c=new GameObject("Showroom Camera");showroomCamera=c.AddComponent<Camera>();c.tag="MainCamera";}
        showroomCamera.fieldOfView=42;
        RenderSettings.ambientLight=new Color(.58f,.60f,.65f);
        GameObject key=new GameObject("Showroom Key Light");
        Light l=key.AddComponent<Light>();l.type=LightType.Directional;l.intensity=1.25f;
        key.transform.rotation=Quaternion.Euler(42,-28,0);
        Make("Showroom Floor",PrimitiveType.Cube,new Vector3(0,-.18f,0),new Vector3(18,.25f,14),new Color(.12f,.14f,.17f),null);
        Make("Display Plinth",PrimitiveType.Cylinder,new Vector3(0,.02f,0),new Vector3(3.8f,.16f,2.4f),new Color(.28f,.31f,.35f),null);
        Make("Rear Wall",PrimitiveType.Cube,new Vector3(0,3.1f,5.5f),new Vector3(18,6,.25f),new Color(.075f,.09f,.12f),null);
        for(int i=-4;i<=4;i++)Make("Wall Light",PrimitiveType.Cube,new Vector3(i*1.7f,5.2f,5.32f),new Vector3(.08f,2.2f,.08f),new Color(.2f,.65f,.9f),null);
        UpdateCamera();
    }

    void UpdateCamera()
    {
        if(!showroomCamera)return;
        Quaternion orbit=Quaternion.Euler(pitch,yaw,0);
        Vector3 target=new Vector3(0,1.05f,0);
        showroomCamera.transform.position=target+orbit*new Vector3(0,0,-zoom);
        showroomCamera.transform.LookAt(target);
    }

    void BuildVehicle(int index)
    {
        if(previewRoot)Destroy(previewRoot.gameObject);
        wheelVisuals.Clear();frontSteer=null;
        selected=Mathf.Clamp(index,0,specs.Count-1);
        colourIndex=System.Array.IndexOf(paints,specs[selected].paint);
        if(colourIndex<0)colourIndex=0;
        previewRoot=new GameObject("Vehicle Preview - "+specs[selected].name).transform;
        previewRoot.position=new Vector3(0,.18f,0);
        if(selected==0)BuildSUV(specs[selected]);
        else BuildBike(specs[selected],selected==2,selected==3);
    }

    void BuildSUV(VehicleSpec v)
    {
        Color p=v.paint,g=new Color(.12f,.22f,.27f),t=new Color(.055f,.06f,.065f);
        Part("Chassis",new Vector3(0,.63f,0),new Vector3(3.45f,.38f,1.35f),t);
        Part("Main body",new Vector3(0,1.02f,0),new Vector3(3.35f,.72f,1.42f),p);
        Part("Bonnet",new Vector3(1.08f,1.38f,0),new Vector3(1.08f,.22f,1.38f),p);
        Part("Rear body",new Vector3(-1.18f,1.42f,0),new Vector3(.95f,.72f,1.38f),p);
        Part("Roof",new Vector3(-.05f,2.18f,0),new Vector3(2.15f,.2f,1.32f),p);
        Part("Front windscreen",new Vector3(.55f,1.83f,0),new Vector3(.08f,.65f,1.22f),g,new Vector3(0,0,-18));
        Part("Rear glass",new Vector3(-.93f,1.83f,0),new Vector3(.08f,.58f,1.18f),g,new Vector3(0,0,15));
        foreach(float z in new float[]{-.69f,.69f})
        {
            Part("Front side glass",new Vector3(.25f,1.87f,z),new Vector3(.88f,.48f,.035f),g);
            Part("Rear side glass",new Vector3(-.67f,1.87f,z),new Vector3(.58f,.48f,.035f),g);
            Part("Door",new Vector3(-.15f,1.15f,z),new Vector3(1.08f,.53f,.045f),p);
            Part("Door handle",new Vector3(-.2f,1.42f,z*1.045f),new Vector3(.2f,.045f,.035f),t);
            Part("Side mirror",new Vector3(.55f,1.58f,z*.91f),new Vector3(.22f,.12f,.18f),t);
            Part("Side step",new Vector3(-.05f,.72f,z*1.13f),new Vector3(1.45f,.1f,.18f),t);
            Part("Wheel arch trim front",new Vector3(.98f,.83f,z*1.02f),new Vector3(.9f,.16f,.09f),t);
            Part("Wheel arch trim rear",new Vector3(-1.05f,.83f,z*1.02f),new Vector3(.9f,.16f,.09f),t);
        }
        Part("Front bumper",new Vector3(1.82f,.75f,0),new Vector3(.22f,.28f,1.55f),t);
        Part("Rear bumper",new Vector3(-1.82f,.75f,0),new Vector3(.22f,.28f,1.55f),t);
        Part("Front grille",new Vector3(1.79f,1.15f,0),new Vector3(.035f,.35f,.58f),t);
        for(int i=-2;i<=2;i++)Part("Grille slat",new Vector3(1.815f,1.04f+i*.07f,0),new Vector3(.025f,.018f,.55f),new Color(.48f,.5f,.52f));
        for(int z=-1;z<=1;z+=2)
        {
            Part("Headlight",new Vector3(1.79f,1.27f,z*.51f),new Vector3(.08f,.2f,.32f),new Color(.9f,.92f,.75f));
            Part("Front indicator",new Vector3(1.8f,1.04f,z*.62f),new Vector3(.07f,.1f,.16f),new Color(1f,.48f,.04f));
            Part("Tail lamp",new Vector3(-1.8f,1.22f,z*.53f),new Vector3(.07f,.28f,.2f),new Color(.8f,.025f,.02f));
            Part("Rear indicator",new Vector3(-1.81f,1.02f,z*.61f),new Vector3(.06f,.1f,.13f),new Color(1f,.42f,.02f));
            // Roof rails and roll cage bars.
            Part("Roof rail",new Vector3(-.05f,2.34f,z*.53f),new Vector3(2.2f,.07f,.07f),t);
            Part("Roll cage front pillar",new Vector3(.66f,1.95f,z*.57f),new Vector3(.07f,.78f,.07f),t,new Vector3(0,0,-18));
            Part("Roll cage rear pillar",new Vector3(-.83f,1.95f,z*.57f),new Vector3(.07f,.78f,.07f),t,new Vector3(0,0,15));
        }
        // Simple visible cabin interior through the glass.
        Part("Dashboard",new Vector3(.48f,1.48f,0),new Vector3(.22f,.12f,1.12f),t);
        Part("Dashboard display",new Vector3(.58f,1.55f,0),new Vector3(.035f,.08f,.24f),new Color(.12f,.55f,.62f));
        Part("Front seat driver",new Vector3(-.05f,1.48f,-.36f),new Vector3(.42f,.58f,.38f),new Color(.09f,.1f,.11f));
        Part("Front seat passenger",new Vector3(-.05f,1.48f,.36f),new Vector3(.42f,.58f,.38f),new Color(.09f,.1f,.11f));
        Part("Rear bench seat",new Vector3(-.83f,1.36f,0),new Vector3(.42f,.3f,.92f),new Color(.1f,.11f,.12f));
        Part("Steering wheel",new Vector3(.36f,1.58f,-.39f),new Vector3(.07f,.07f,.34f),t,new Vector3(0,0,20),PrimitiveType.Cylinder);
        Part("Spare tyre",new Vector3(-1.91f,1.55f,0),new Vector3(.22f,.72f,.72f),t,new Vector3(0,0,90),PrimitiveType.Cylinder);
        for(int x=-1;x<=1;x+=2)for(int z=-1;z<=1;z+=2)AddWheel(new Vector3(x*1.12f,.62f,z*.76f),.39f,.25f,true);
    }

    void BuildBike(VehicleSpec v,bool sport,bool adventure)
    {
        Color p=v.paint,m=new Color(.12f,.13f,.14f),r=new Color(.025f,.027f,.03f);
        float wr=adventure?.47f:.39f;
        Part("Main frame",new Vector3(0,.92f,0),new Vector3(1.15f,.16f,.2f),m);
        Part("Engine block",new Vector3(-.05f,.73f,0),new Vector3(.48f,.48f,.42f),new Color(.32f,.34f,.36f));
        Part("Fuel tank",new Vector3(.28f,1.22f,0),new Vector3(sport?.72f:.58f,.38f,.42f),p);
        Part("Seat",new Vector3(-.48f,1.28f,0),new Vector3(.72f,.15f,.38f),r);
        Part("Rear mudguard",new Vector3(-.82f,1.18f,0),new Vector3(.58f,.09f,.38f),p);
        frontSteer=new GameObject("Steering Fork Assembly").transform;frontSteer.SetParent(previewRoot,false);frontSteer.localPosition=new Vector3(.83f,.95f,0);
        PartOn(frontSteer,"Fork left",new Vector3(0,0,-.13f),new Vector3(.1f,.86f,.08f),m,new Vector3(0,0,-18));
        PartOn(frontSteer,"Fork right",new Vector3(0,0,.13f),new Vector3(.1f,.86f,.08f),m,new Vector3(0,0,-18));
        Part("Handlebar",new Vector3(.76f,1.48f,0),new Vector3(.55f,.07f,.1f),m);
        Part("Headlamp",new Vector3(.96f,1.38f,0),new Vector3(.18f,.22f,.24f),new Color(.9f,.9f,.72f));
        Part("Front indicator left",new Vector3(.94f,1.28f,-.23f),new Vector3(.13f,.07f,.08f),new Color(1f,.45f,.02f));
        Part("Front indicator right",new Vector3(.94f,1.28f,.23f),new Vector3(.13f,.07f,.08f),new Color(1f,.45f,.02f));
        Part("Front fender",new Vector3(1.02f,1.05f,0),new Vector3(.55f,.08f,.4f),p);
        Part("Exhaust pipe",new Vector3(-.38f,.65f,.27f),new Vector3(.72f,.12f,.12f),m);
        Part("Exhaust tip",new Vector3(-.78f,.65f,.27f),new Vector3(.12f,.14f,.14f),new Color(.42f,.44f,.46f),null,PrimitiveType.Cylinder);
        // Chain, sprockets and swing arm are visual low-poly details.
        Part("Swing arm",new Vector3(-.43f,.68f,.12f),new Vector3(.78f,.08f,.08f),m);
        Part("Drive chain",new Vector3(-.38f,.57f,.19f),new Vector3(.78f,.035f,.035f),new Color(.48f,.48f,.5f));
        Part("Rear sprocket",new Vector3(-.82f,.39f,.2f),new Vector3(.12f,.12f,.04f),new Color(.55f,.56f,.58f),null,PrimitiveType.Cylinder);
        AddWheel(new Vector3(-.82f,wr,0),wr,.12f,false);
        AddWheel(new Vector3(1.02f,wr,0),wr,.12f,false);
        if(adventure)
        {
            Part("Tall touring windshield",new Vector3(.86f,1.72f,0),new Vector3(.08f,.48f,.36f),new Color(.25f,.34f,.38f),new Vector3(0,0,-12));
            Part("Luggage rack",new Vector3(-.83f,1.48f,0),new Vector3(.45f,.08f,.4f),m);
            Part("Hand guards",new Vector3(.76f,1.48f,.34f),new Vector3(.22f,.08f,.08f),p);
        }
        if(sport)
        {
            Part("Left sports fairing",new Vector3(.55f,1.15f,-.27f),new Vector3(.48f,.52f,.13f),p,new Vector3(0,0,-12));
            Part("Right sports fairing",new Vector3(.55f,1.15f,.27f),new Vector3(.48f,.52f,.13f),p,new Vector3(0,0,-12));
            Part("Tail cowl",new Vector3(-.72f,1.48f,0),new Vector3(.45f,.2f,.34f),p);
            Part("Lower belly pan",new Vector3(.05f,.57f,0),new Vector3(.58f,.12f,.36f),p);
        }
    }

    void AddWheel(Vector3 pos,float radius,float width,bool alloy)
    {
        GameObject w=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        w.name="Low-poly tyre";w.transform.SetParent(previewRoot,false);w.transform.localPosition=pos;
        w.transform.localScale=new Vector3(width,radius,radius);w.transform.localRotation=Quaternion.Euler(0,0,90);
        w.GetComponent<Renderer>().material.color=new Color(.025f,.027f,.03f);
        wheelVisuals.Add(w.transform);
        GameObject hub=GameObject.CreatePrimitive(PrimitiveType.Cylinder);hub.name=alloy?"Alloy rim":"Wheel hub";
        hub.transform.SetParent(w.transform,false);hub.transform.localPosition=Vector3.zero;
        hub.transform.localScale=new Vector3(1.04f,.48f,.48f);
        hub.GetComponent<Renderer>().material.color=new Color(.55f,.57f,.6f);
        Destroy(hub.GetComponent<Collider>());
        if(alloy)for(int i=0;i<5;i++)
        {
            GameObject spoke=GameObject.CreatePrimitive(PrimitiveType.Cube);spoke.name="Alloy spoke";
            spoke.transform.SetParent(w.transform,false);spoke.transform.localPosition=new Vector3(0,0,.12f);
            spoke.transform.localScale=new Vector3(.035f,.42f,.035f);
            spoke.transform.localRotation=Quaternion.Euler(0,0,i*72);
            spoke.GetComponent<Renderer>().material.color=new Color(.7f,.72f,.75f);Destroy(spoke.GetComponent<Collider>());
        }
    }

    void Part(string n,Vector3 p,Vector3 s,Color c,Vector3? e=null,PrimitiveType type=PrimitiveType.Cube)
    {
        GameObject o=GameObject.CreatePrimitive(type);o.name=n;o.transform.SetParent(previewRoot,false);
        o.transform.localPosition=p;o.transform.localScale=s;if(e.HasValue)o.transform.localRotation=Quaternion.Euler(e.Value);
        o.GetComponent<Renderer>().material.color=c;Collider col=o.GetComponent<Collider>();if(col)Destroy(col);
    }
    void PartOn(Transform parent,string n,Vector3 p,Vector3 s,Color c,Vector3 e)
    {
        GameObject o=GameObject.CreatePrimitive(PrimitiveType.Cube);o.name=n;o.transform.SetParent(parent,false);
        o.transform.localPosition=p;o.transform.localScale=s;o.transform.localRotation=Quaternion.Euler(e);
        o.GetComponent<Renderer>().material.color=c;Destroy(o.GetComponent<Collider>());
    }
    GameObject Make(string n,PrimitiveType type,Vector3 p,Vector3 s,Color c,Transform parent)
    {
        GameObject o=GameObject.CreatePrimitive(type);o.name=n;o.transform.position=p;o.transform.localScale=s;
        if(parent)o.transform.SetParent(parent,true);o.GetComponent<Renderer>().material.color=c;
        Collider col=o.GetComponent<Collider>();if(col)Destroy(col);return o;
    }

    void HandlePointer()
    {
        if(Input.touchCount==1)
        {
            Touch t=Input.GetTouch(0);
            if(t.phase==TouchPhase.Began){dragging=true;lastPointer=t.position;}
            else if(t.phase==TouchPhase.Moved&&dragging){Vector2 d=t.position-lastPointer;yaw+=d.x*.35f;pitch=Mathf.Clamp(pitch-d.y*.18f,-5f,35f);lastPointer=t.position;UpdateCamera();}
            else if(t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled)dragging=false;
        }
        else if(Input.touchCount>=2)
        {
            Touch a=Input.GetTouch(0),b=Input.GetTouch(1);
            Vector2 oldA=a.position-a.deltaPosition,oldB=b.position-b.deltaPosition;
            float oldDist=(oldA-oldB).magnitude,newDist=(a.position-b.position).magnitude;
            zoom=Mathf.Clamp(zoom-(newDist-oldDist)*.012f,5f,13f);UpdateCamera();dragging=false;
        }
        else
        {
            if(Input.GetMouseButtonDown(0)){dragging=true;lastPointer=Input.mousePosition;}
            if(Input.GetMouseButton(0)&&dragging){Vector2 d=(Vector2)Input.mousePosition-lastPointer;yaw+=d.x*.35f;pitch=Mathf.Clamp(pitch-d.y*.18f,-5f,35f);lastPointer=Input.mousePosition;UpdateCamera();}
            if(Input.GetMouseButtonUp(0))dragging=false;
            if(Input.mouseScrollDelta.y!=0){zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.45f,5f,13f);UpdateCamera();}
        }
    }

    void Update()
    {
        HandlePointer();
        spin+=Time.deltaTime*140f;
        foreach(Transform w in wheelVisuals)if(w)w.localRotation=Quaternion.Euler(0,0,90+spin);
        if(frontSteer)frontSteer.localRotation=Quaternion.Euler(0,steer,0);
    }

    void OnGUI()
    {
        if(titleStyle==null)
        {
            titleStyle=new GUIStyle(GUI.skin.label){fontSize=Mathf.Clamp(Screen.height/34,18,28),fontStyle=FontStyle.Bold,normal={textColor=Color.white}};
            infoStyle=new GUIStyle(GUI.skin.label){fontSize=Mathf.Clamp(Screen.height/55,13,19),normal={textColor=Color.white}};
            buttonStyle=new GUIStyle(GUI.skin.button){fontSize=Mathf.Clamp(Screen.height/58,13,19),fontStyle=FontStyle.Bold};
        }
        float scale=Mathf.Clamp(Screen.width/900f,.72f,1.15f),panelW=300*scale,panelH=210*scale;
        GUI.Box(new Rect(12,12,panelW,panelH),"");
        GUI.Label(new Rect(24,18,panelW-24,32*scale),"HILL DRIVE INDIA | GARAGE",titleStyle);
        VehicleSpec v=specs[selected];
        GUI.Label(new Rect(24,57*scale,panelW-30,24),v.name,infoStyle);
        GUI.Label(new Rect(24,82*scale,panelW-30,22),v.category,infoStyle);
        GUI.Label(new Rect(24,108*scale,panelW-30,22),"SPEED  "+v.topSpeed+" km/h",infoStyle);
        GUI.Label(new Rect(24,132*scale,panelW-30,22),"POWER  "+v.power+" hp",infoStyle);
        GUI.Label(new Rect(24,156*scale,panelW-30,22),"WEIGHT  "+v.weight+" kg   GRIP  "+v.grip,infoStyle);
        float bw=Mathf.Min(130*scale,(Screen.width-54)/2f),y=Screen.height-62*scale;
        if(GUI.Button(new Rect(12,y,bw,48*scale),"PREVIOUS",buttonStyle))BuildVehicle((selected+specs.Count-1)%specs.Count);
        if(GUI.Button(new Rect(20+bw,y,bw,48*scale),"NEXT",buttonStyle))BuildVehicle((selected+1)%specs.Count);
        float right=Screen.width-150*scale;
        if(GUI.Button(new Rect(right,14,138*scale,38*scale),"ZOOM +",buttonStyle)){zoom=Mathf.Clamp(zoom-.7f,5f,13f);UpdateCamera();}
        if(GUI.Button(new Rect(right,56,138*scale,38*scale),"ZOOM -",buttonStyle)){zoom=Mathf.Clamp(zoom+.7f,5f,13f);UpdateCamera();}
        if(GUI.Button(new Rect(right,98,138*scale,38*scale),"COLOUR",buttonStyle))
        {
            colourIndex=(colourIndex+1)%paints.Length;specs[selected].paint=paints[colourIndex];BuildVehicle(selected);
        }
        if(frontSteer)
        {
            if(GUI.Button(new Rect(right,140,66*scale,38*scale),"LEFT",buttonStyle))steer=Mathf.Clamp(steer-8,-35,35);
            if(GUI.Button(new Rect(right+72*scale,140,66*scale,38*scale),"RIGHT",buttonStyle))steer=Mathf.Clamp(steer+8,-35,35);
            if(GUI.Button(new Rect(right,182,138*scale,34*scale),"STRAIGHT",buttonStyle))steer=0;
        }
        GUI.Label(new Rect(Screen.width*.35f,Screen.height-32,Screen.width*.3f,24),"DRAG TO ROTATE  •  PINCH / ZOOM TO VIEW",infoStyle);
    }
}
