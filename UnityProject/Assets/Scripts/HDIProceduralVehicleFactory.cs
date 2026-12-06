using System;
using System.Collections.Generic;
using UnityEngine;

// Original procedural game meshes. These are stylized model kits, not OEM CAD replicas
// and contain no manufacturer emblems, third-party textures, or extracted game assets.
public static class HDIProceduralVehicleFactory
{
    static readonly Dictionary<string, Material> MaterialCache = new Dictionary<string, Material>();
    static readonly Color Rubber = new Color(.025f,.028f,.032f);
    static readonly Color Glass = new Color(.075f,.19f,.24f);
    static readonly Color Metal = new Color(.48f,.52f,.56f);
    static readonly Color DarkMetal = new Color(.09f,.11f,.13f);
    static readonly Color Seat = new Color(.055f,.06f,.065f);

    public static void Build(Transform root, string vehicleName, bool bike, string style, Color paint)
    {
        if (root == null) throw new ArgumentNullException("root");
        if (bike) BuildBike(root, vehicleName, style, paint);
        else BuildCar(root, vehicleName, style, paint);
    }

    static void BuildCar(Transform root, string vehicleName, string style, Color paint)
    {
        bool scorpio = vehicleName.IndexOf("Scorpio", StringComparison.OrdinalIgnoreCase) >= 0;
        bool bolero = vehicleName.IndexOf("Bolero", StringComparison.OrdinalIgnoreCase) >= 0;
        bool thar = vehicleName.IndexOf("Thar", StringComparison.OrdinalIgnoreCase) >= 0;
        bool suv = style == "SUV" || style == "Utility";
        bool sedan = style == "Sedan";
        bool coupe = style == "Coupe";
        float bodyLength = scorpio ? 2.72f : (bolero ? 2.62f : (thar ? 2.42f : 2.52f));
        float bodyHeight = suv ? (scorpio ? .63f : .58f) : (sedan ? .40f : .45f);
        float roofY = suv ? 1.04f : (sedan ? .78f : .86f);

        Part(root,"Underbody",PrimitiveType.Cube,new Vector3(-.02f,-.20f,0),new Vector3(bodyLength,.30f,.82f),DarkMetal);
        Part(root,"Main body shell",PrimitiveType.Cube,new Vector3(-.02f,.02f,0),new Vector3(bodyLength,.43f,.88f),paint);
        Part(root,"Front bonnet",PrimitiveType.Cube,new Vector3(.83f,.28f,0),new Vector3(.72f,.17f,.86f),paint);
        Part(root,"Bonnet centre crease",PrimitiveType.Cube,new Vector3(.84f,.37f,0),new Vector3(.63f,.018f,.025f),Shade(paint,.72f));
        Part(root,"Rear body",PrimitiveType.Cube,new Vector3(-.91f,.28f,0),new Vector3(.66f,.48f,.86f),paint);

        float cabinLength = suv ? (scorpio ? 1.55f : 1.30f) : (sedan ? 1.38f : 1.25f);
        Part(root,"Cabin roof",PrimitiveType.Cube,new Vector3(-.12f,roofY,0),new Vector3(cabinLength,.12f,.78f),Shade(paint,1.08f));
        Part(root,"Front windscreen",PrimitiveType.Cube,new Vector3(.49f,.57f,0),new Vector3(.075f,.48f,.75f),Glass,new Vector3(0,0,-19));
        Part(root,"Rear windscreen",PrimitiveType.Cube,new Vector3(-.79f,.55f,0),new Vector3(.07f,.43f,.72f),Glass,new Vector3(0,0,15));

        float sideZ = .451f;
        Part(root,"Near front side window",PrimitiveType.Cube,new Vector3(.20f,.62f,sideZ),new Vector3(.72f,.30f,.025f),Glass);
        Part(root,"Near rear side window",PrimitiveType.Cube,new Vector3(-.55f,.62f,sideZ),new Vector3(.57f,.30f,.025f),Glass);
        Part(root,"Far front side window",PrimitiveType.Cube,new Vector3(.20f,.62f,-sideZ),new Vector3(.72f,.30f,.025f),Glass);
        Part(root,"Far rear side window",PrimitiveType.Cube,new Vector3(-.55f,.62f,-sideZ),new Vector3(.57f,.30f,.025f),Glass);
        Part(root,"Near window B pillar",PrimitiveType.Cube,new Vector3(-.20f,.62f,sideZ+.018f),new Vector3(.045f,.36f,.04f),DarkMetal);
        Part(root,"Far window B pillar",PrimitiveType.Cube,new Vector3(-.20f,.62f,-sideZ-.018f),new Vector3(.045f,.36f,.04f),DarkMetal);

        foreach (float z in new float[] { -.465f,.465f })
        {
            Part(root,"Door lower panel",PrimitiveType.Cube,new Vector3(-.17f,.05f,z),new Vector3(.98f,.24f,.035f),Shade(paint,.92f));
            Part(root,"Front door handle",PrimitiveType.Cube,new Vector3(.08f,.22f,z*1.035f),new Vector3(.16f,.035f,.025f),Metal);
            Part(root,"Rear door handle",PrimitiveType.Cube,new Vector3(-.52f,.22f,z*1.035f),new Vector3(.16f,.035f,.025f),Metal);
            Part(root,"Side protective strip",PrimitiveType.Cube,new Vector3(-.16f,.00f,z*1.04f),new Vector3(.90f,.045f,.025f),DarkMetal);
            Part(root,"Side mirror housing",PrimitiveType.Cube,new Vector3(.49f,.47f,z*1.13f),new Vector3(.20f,.12f,.13f),DarkMetal);
            Part(root,"Side step",PrimitiveType.Cube,new Vector3(-.10f,-.25f,z*1.10f),new Vector3(1.25f,.075f,.11f),Metal);
        }

        Part(root,"Front bumper",PrimitiveType.Cube,new Vector3(1.29f,-.13f,0),new Vector3(.18f,.24f,1.00f),DarkMetal);
        Part(root,"Rear bumper",PrimitiveType.Cube,new Vector3(-1.32f,-.13f,0),new Vector3(.18f,.22f,.98f),DarkMetal);
        Part(root,"Front grille surround",PrimitiveType.Cube,new Vector3(1.245f,.13f,0),new Vector3(.055f,.23f,.45f),DarkMetal);
        for (int i=-2;i<=2;i++)
            Part(root,"Grille vertical slat",PrimitiveType.Cube,new Vector3(1.28f,.13f,i*.078f),new Vector3(.025f,.18f,.022f),Metal);
        foreach (float z in new float[] { -.34f,.34f })
        {
            Part(root,"LED headlamp",PrimitiveType.Cube,new Vector3(1.245f,.30f,z),new Vector3(.07f,.15f,.22f),new Color(.88f,.93f,1f),null,true);
            Part(root,"Front indicator",PrimitiveType.Cube,new Vector3(1.25f,.09f,z*1.38f),new Vector3(.055f,.08f,.10f),new Color(1f,.48f,.04f),null,true);
            Part(root,"Rear tail lamp",PrimitiveType.Cube,new Vector3(-1.30f,.28f,z),new Vector3(.065f,.24f,.16f),new Color(.85f,.025f,.02f),null,true);
            Part(root,"Rear reflector",PrimitiveType.Cube,new Vector3(-1.31f,.04f,z),new Vector3(.045f,.08f,.14f),new Color(1f,.24f,.04f),null,true);
        }

        // Cabin details visible through the tinted glass.
        Part(root,"Dashboard",PrimitiveType.Cube,new Vector3(.43f,.39f,0),new Vector3(.22f,.10f,.68f),DarkMetal);
        Part(root,"Instrument display",PrimitiveType.Cube,new Vector3(.51f,.45f,-.20f),new Vector3(.025f,.065f,.18f),new Color(.12f,.72f,.80f),null,true);
        Part(root,"Front seat cushion",PrimitiveType.Cube,new Vector3(.02f,.29f,-.23f),new Vector3(.34f,.12f,.28f),Seat);
        Part(root,"Front seat back",PrimitiveType.Cube,new Vector3(-.10f,.46f,-.23f),new Vector3(.14f,.32f,.28f),Seat);
        Part(root,"Passenger seat cushion",PrimitiveType.Cube,new Vector3(.02f,.29f,.23f),new Vector3(.34f,.12f,.28f),Seat);
        Part(root,"Passenger seat back",PrimitiveType.Cube,new Vector3(-.10f,.46f,.23f),new Vector3(.14f,.32f,.28f),Seat);
        Part(root,"Rear bench",PrimitiveType.Cube,new Vector3(-.62f,.29f,0),new Vector3(.28f,.13f,.64f),Seat);
        Part(root,"Steering column",PrimitiveType.Cylinder,new Vector3(.36f,.42f,-.30f),new Vector3(.035f,.23f,.035f),Metal,new Vector3(0,0,72));
        Part(root,"Steering wheel",PrimitiveType.Cylinder,new Vector3(.30f,.49f,-.30f),new Vector3(.20f,.035f,.20f),DarkMetal,new Vector3(90,0,0));

        if (suv)
        {
            Part(root,"Roof rack base",PrimitiveType.Cube,new Vector3(-.12f,roofY+.09f,0),new Vector3(1.18f,.055f,.72f),DarkMetal);
            foreach (float z in new float[] { -.30f,.30f })
                Part(root,"Roof rail",PrimitiveType.Cube,new Vector3(-.12f,roofY+.15f,z),new Vector3(1.25f,.055f,.055f),Metal);
            Part(root,"Wheel arch front trim",PrimitiveType.Cube,new Vector3(.78f,-.05f,.48f),new Vector3(.68f,.11f,.07f),DarkMetal);
            Part(root,"Wheel arch rear trim",PrimitiveType.Cube,new Vector3(-.78f,-.05f,.48f),new Vector3(.68f,.11f,.07f),DarkMetal);
            Part(root,"Rear mounted spare tyre",PrimitiveType.Cylinder,new Vector3(-1.48f,.22f,0),new Vector3(.37f,.16f,.37f),Rubber,new Vector3(0,0,90));
            Part(root,"Rear spare wheel hub",PrimitiveType.Cylinder,new Vector3(-1.49f,.22f,0),new Vector3(.18f,.18f,.18f),Metal,new Vector3(0,0,90));
        }

        if (thar)
        {
            Part(root,"Offroad front bull bar",PrimitiveType.Cube,new Vector3(1.36f,-.02f,0),new Vector3(.10f,.45f,1.02f),Metal);
            Part(root,"Offroad snorkel",PrimitiveType.Cylinder,new Vector3(.98f,.62f,.43f),new Vector3(.055f,.65f,.055f),DarkMetal,new Vector3(0,0,-8));
            Part(root,"Bonnet latch",PrimitiveType.Cube,new Vector3(.68f,.40f,.44f),new Vector3(.10f,.035f,.03f),Metal);
        }
        else if (scorpio)
        {
            Part(root,"Third-row quarter glass",PrimitiveType.Cube,new Vector3(-.99f,.63f,.451f),new Vector3(.27f,.29f,.025f),Glass);
            Part(root,"Tall rear hatch",PrimitiveType.Cube,new Vector3(-1.23f,.29f,0),new Vector3(.06f,.50f,.75f),Shade(paint,.94f));
            Part(root,"Side step end cap",PrimitiveType.Cube,new Vector3(.42f,-.22f,.54f),new Vector3(.18f,.08f,.06f),Metal);
        }
        else if (bolero)
        {
            Part(root,"Utility cargo bed",PrimitiveType.Cube,new Vector3(-.93f,.25f,0),new Vector3(.63f,.16f,.76f),Shade(paint,.90f));
            foreach (float z in new float[] { -.35f,.35f })
                Part(root,"Cargo bed side rail",PrimitiveType.Cube,new Vector3(-.95f,.42f,z),new Vector3(.66f,.08f,.05f),Metal);
            Part(root,"Flat utility roof lip",PrimitiveType.Cube,new Vector3(-.16f,roofY+.12f,0),new Vector3(1.38f,.045f,.73f),DarkMetal);
        }
        else if (sedan || coupe)
        {
            Part(root,"Rear deck lid",PrimitiveType.Cube,new Vector3(-1.13f,.22f,0),new Vector3(.36f,.12f,.82f),paint);
            Part(root,"Lower front splitter",PrimitiveType.Cube,new Vector3(1.23f,-.25f,0),new Vector3(.30f,.045f,1.0f),DarkMetal);
            Part(root,"Rear diffuser",PrimitiveType.Cube,new Vector3(-1.30f,-.24f,0),new Vector3(.20f,.06f,.82f),DarkMetal);
            if (coupe) Part(root,"Rear spoiler",PrimitiveType.Cube,new Vector3(-1.13f,.43f,0),new Vector3(.36f,.045f,.78f),DarkMetal);
        }
    }

    static void BuildBike(Transform root, string vehicleName, string style, Color paint)
    {
        bool sport = style == "SportBike" || vehicleName.IndexOf("KTM",StringComparison.OrdinalIgnoreCase) >= 0;
        bool adventure = style == "AdventureBike" || vehicleName.IndexOf("Adventure",StringComparison.OrdinalIgnoreCase) >= 0;
        bool cruiser = style == "CruiserBike";
        bool commuter = style == "CommuterBike";
        Color engine = new Color(.26f,.29f,.32f);

        Part(root,"Main tubular frame",PrimitiveType.Cube,new Vector3(-.02f,-.02f,0),new Vector3(1.08f,.09f,.12f),Metal);
        Part(root,"Lower frame rail",PrimitiveType.Cube,new Vector3(-.18f,-.20f,0),new Vector3(.75f,.07f,.10f),DarkMetal,new Vector3(0,0,-18));
        Part(root,"Engine crankcase",PrimitiveType.Cube,new Vector3(-.04f,-.17f,0),new Vector3(.42f,.38f,.34f),engine);
        Part(root,"Engine cooling fins",PrimitiveType.Cube,new Vector3(-.04f,-.12f,.19f),new Vector3(.34f,.035f,.025f),Metal);
        Part(root,"Fuel tank",PrimitiveType.Sphere,new Vector3(.16f,.26f,0),new Vector3(sport?.67f:.58f,.37f,.40f),paint);
        Part(root,"Tank side panel near",PrimitiveType.Cube,new Vector3(.12f,.20f,.215f),new Vector3(.34f,.18f,.035f),Shade(paint,.78f));
        Part(root,"Tank side panel far",PrimitiveType.Cube,new Vector3(.12f,.20f,-.215f),new Vector3(.34f,.18f,.035f),Shade(paint,.78f));
        Part(root,"Seat",PrimitiveType.Cube,new Vector3(-.48f,.34f,0),new Vector3(.74f,.14f,.35f),Seat);
        Part(root,"Rear seat cowl",PrimitiveType.Cube,new Vector3(-.80f,.40f,0),new Vector3(.32f,.15f,.32f),sport?paint:Seat);
        Part(root,"Swing arm",PrimitiveType.Cube,new Vector3(-.43f,-.28f,0),new Vector3(.76f,.07f,.09f),Metal,new Vector3(0,0,-10));
        Part(root,"Drive chain",PrimitiveType.Cylinder,new Vector3(-.40f,-.33f,.19f),new Vector3(.12f,.025f,.12f),Metal,new Vector3(90,0,0));
        Part(root,"Rear sprocket",PrimitiveType.Cylinder,new Vector3(-.80f,-.48f,.20f),new Vector3(.15f,.025f,.15f),Metal,new Vector3(90,0,0));
        Part(root,"Exhaust pipe",PrimitiveType.Cylinder,new Vector3(-.42f,-.20f,.27f),new Vector3(.07f,.50f,.07f),Metal,new Vector3(0,0,78));
        Part(root,"Exhaust silencer",PrimitiveType.Cylinder,new Vector3(-.77f,-.10f,.28f),new Vector3(.10f,.30f,.10f),DarkMetal,new Vector3(0,0,78));
        Part(root,"Front fork near",PrimitiveType.Cylinder,new Vector3(.70f,-.06f,.13f),new Vector3(.045f,.78f,.045f),Metal,new Vector3(0,0,-16));
        Part(root,"Front fork far",PrimitiveType.Cylinder,new Vector3(.70f,-.06f,-.13f),new Vector3(.045f,.78f,.045f),Metal,new Vector3(0,0,-16));
        Part(root,"Handlebar",PrimitiveType.Cube,new Vector3(.68f,.48f,0),new Vector3(.52f,.055f,.34f),DarkMetal);
        Part(root,"Left mirror stem",PrimitiveType.Cylinder,new Vector3(.62f,.62f,-.20f),new Vector3(.018f,.22f,.018f),Metal,new Vector3(0,0,-22));
        Part(root,"Right mirror stem",PrimitiveType.Cylinder,new Vector3(.62f,.62f,.20f),new Vector3(.018f,.22f,.018f),Metal,new Vector3(0,0,-22));
        Part(root,"Left mirror",PrimitiveType.Sphere,new Vector3(.55f,.73f,-.24f),new Vector3(.11f,.06f,.08f),Metal);
        Part(root,"Right mirror",PrimitiveType.Sphere,new Vector3(.55f,.73f,.24f),new Vector3(.11f,.06f,.08f),Metal);
        Part(root,"Headlight shell",PrimitiveType.Sphere,new Vector3(.86f,.38f,0),new Vector3(.20f,.20f,.26f),new Color(.87f,.91f,1f),null,true);
        Part(root,"Front fender",PrimitiveType.Cube,new Vector3(.92f,.12f,0),new Vector3(.52f,.065f,.38f),paint);
        Part(root,"Rear mudguard",PrimitiveType.Cube,new Vector3(-.92f,.20f,0),new Vector3(.48f,.065f,.36f),paint);
        Part(root,"Rear tail lamp",PrimitiveType.Cube,new Vector3(-1.10f,.28f,0),new Vector3(.08f,.10f,.22f),new Color(.9f,.025f,.02f),null,true);
        Part(root,"Front brake disc",PrimitiveType.Cylinder,new Vector3(.78f,-.50f,.17f),new Vector3(.25f,.025f,.25f),Metal,new Vector3(90,0,0));
        Part(root,"Rear brake disc",PrimitiveType.Cylinder,new Vector3(-.80f,-.48f,.17f),new Vector3(.17f,.025f,.17f),Metal,new Vector3(90,0,0));

        if (commuter)
        {
            Part(root,"Commuter side cover",PrimitiveType.Cube,new Vector3(-.34f,.05f,.21f),new Vector3(.38f,.20f,.055f),paint);
            Part(root,"Commuter chain guard",PrimitiveType.Cube,new Vector3(-.53f,-.30f,.22f),new Vector3(.72f,.055f,.045f),DarkMetal);
            Part(root,"Commuter leg shield",PrimitiveType.Cube,new Vector3(.30f,.04f,.22f),new Vector3(.22f,.28f,.055f),Shade(paint,.90f));
        }
        if (sport)
        {
            Part(root,"Sport front fairing",PrimitiveType.Cube,new Vector3(.55f,.18f,0),new Vector3(.52f,.45f,.48f),paint,new Vector3(0,0,-12));
            Part(root,"Sport lower belly pan",PrimitiveType.Cube,new Vector3(.04f,-.30f,0),new Vector3(.56f,.12f,.40f),Shade(paint,.82f));
            Part(root,"Sport windscreen",PrimitiveType.Cube,new Vector3(.77f,.65f,0),new Vector3(.07f,.30f,.31f),Glass,new Vector3(0,0,-15));
            Part(root,"Sport tail fairing",PrimitiveType.Cube,new Vector3(-.72f,.50f,0),new Vector3(.45f,.19f,.36f),paint);
        }
        if (adventure)
        {
            Part(root,"Adventure tall windscreen",PrimitiveType.Cube,new Vector3(.78f,.70f,0),new Vector3(.07f,.48f,.34f),Glass,new Vector3(0,0,-12));
            Part(root,"Adventure beak",PrimitiveType.Cube,new Vector3(.95f,.20f,0),new Vector3(.42f,.10f,.48f),paint,new Vector3(0,0,-8));
            Part(root,"Left hand guard",PrimitiveType.Cube,new Vector3(.70f,.49f,-.28f),new Vector3(.25f,.07f,.08f),paint);
            Part(root,"Right hand guard",PrimitiveType.Cube,new Vector3(.70f,.49f,.28f),new Vector3(.25f,.07f,.08f),paint);
            Part(root,"Rear luggage box",PrimitiveType.Cube,new Vector3(-.93f,.58f,0),new Vector3(.38f,.28f,.46f),DarkMetal);
            Part(root,"Side pannier near",PrimitiveType.Cube,new Vector3(-.72f,.10f,.31f),new Vector3(.40f,.34f,.17f),DarkMetal);
            Part(root,"Side pannier far",PrimitiveType.Cube,new Vector3(-.72f,.10f,-.31f),new Vector3(.40f,.34f,.17f),DarkMetal);
        }
        if (cruiser)
        {
            Part(root,"Cruiser low tank",PrimitiveType.Sphere,new Vector3(.10f,.20f,0),new Vector3(.60f,.31f,.42f),paint);
            Part(root,"Cruiser wide handlebar",PrimitiveType.Cube,new Vector3(.67f,.60f,0),new Vector3(.66f,.055f,.36f),Metal);
            Part(root,"Cruiser side cover",PrimitiveType.Cube,new Vector3(-.36f,.02f,.22f),new Vector3(.33f,.22f,.06f),paint);
            Part(root,"Cruiser rear fender",PrimitiveType.Cube,new Vector3(-.90f,.29f,0),new Vector3(.56f,.08f,.42f),paint);
        }
    }

    public static void AddWheelDetail(Transform wheel)
    {
        if (wheel == null) return;
        Part(wheel,"Rim face",PrimitiveType.Cylinder,Vector3.zero,new Vector3(.70f,.42f,.70f),new Color(.47f,.50f,.54f));
        Part(wheel,"Hub",PrimitiveType.Cylinder,Vector3.zero,new Vector3(.25f,.58f,.25f),Metal);
        for (int i=0;i<6;i++)
        {
            float angle=i*60f;
            GameObject spoke=Part(wheel,"Wheel spoke",PrimitiveType.Cube,
                new Vector3(Mathf.Sin(angle*Mathf.Deg2Rad)*.20f,.22f,Mathf.Cos(angle*Mathf.Deg2Rad)*.20f),
                new Vector3(.035f,.035f,.40f),Metal);
            spoke.transform.localRotation=Quaternion.Euler(0,angle,0);
        }
    }

    static GameObject Part(Transform parent,string name,PrimitiveType type,Vector3 pos,Vector3 scale,Color color,Vector3? euler=null,bool emissive=false)
    {
        GameObject item=GameObject.CreatePrimitive(type);
        item.name=name;
        item.transform.SetParent(parent,false);
        item.transform.localPosition=pos;
        item.transform.localScale=scale;
        if(euler.HasValue)item.transform.localRotation=Quaternion.Euler(euler.Value);
        item.GetComponent<Renderer>().sharedMaterial=GetMaterial(color,emissive);
        Collider col=item.GetComponent<Collider>();
        if(col!=null)UnityEngine.Object.Destroy(col);
        return item;
    }

    static Material GetMaterial(Color color,bool emissive=false)
    {
        string key=color.ToString()+(emissive?"|EMISSIVE":"|STANDARD");
        if(MaterialCache.TryGetValue(key,out Material cached))return cached;
        Shader shader=Shader.Find("Standard");
        if(shader==null)shader=Shader.Find("Universal Render Pipeline/Lit");
        if(shader==null)shader=Shader.Find("Sprites/Default");
        Material mat=new Material(shader);
        mat.color=color;
        if(emissive && mat.HasProperty("_EmissionColor"))
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor",color*1.25f);
        }
        MaterialCache[key]=mat;
        return mat;
    }

    static Color Shade(Color color,float factor)
    {
        return new Color(Mathf.Clamp01(color.r*factor),Mathf.Clamp01(color.g*factor),Mathf.Clamp01(color.b*factor),color.a);
    }
}
