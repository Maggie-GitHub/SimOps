using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using SimOps;

public sealed class SimOpsDemo : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float missionDuration = 60f;

    private readonly Vector3 spawn = new Vector3(-5f, 0f, -3f);
    private readonly Vector3 keyPosition = new Vector3(-4f, 0.5f, 2.5f);
    private readonly Vector3 exitPosition = new Vector3(5.5f, 0.05f, 3.5f);
    private MissionState mission;
    private CharacterController player;
    private GameObject key;
    private string message;

    private void Start()
    {
        Cube("Floor", new Vector3(0,-0.25f,0), new Vector3(16,0.5f,12), new Color(.45f,.48f,.52f));
        Cube("North Wall", new Vector3(0,0.75f,6), new Vector3(16,1.5f,.3f), Color.gray);
        Cube("South Wall", new Vector3(0,0.75f,-6), new Vector3(16,1.5f,.3f), Color.gray);
        Cube("West Wall", new Vector3(-8,0.75f,0), new Vector3(.3f,1.5f,12), Color.gray);
        Cube("East Wall", new Vector3(8,0.75f,0), new Vector3(.3f,1.5f,12), Color.gray);
        Cube("Obstacle", new Vector3(0,.75f,0), new Vector3(1.5f,1.5f,6), new Color(.25f,.3f,.36f));
        key = Cube("Key", keyPosition, Vector3.one * .65f, Color.yellow, false);
        Cube("Exit", exitPosition, new Vector3(2,.1f,2), Color.green, false);

        GameObject body = new GameObject("Player");
        body.transform.SetParent(transform);
        player = body.AddComponent<CharacterController>();
        player.height = 2f;
        player.radius = .4f;
        player.center = Vector3.up;
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        visual.name = "Player Visual";
        visual.transform.SetParent(body.transform, false);
        visual.transform.localPosition = Vector3.up;
        visual.transform.localScale = new Vector3(.8f,1f,.8f);
        visual.GetComponent<Collider>().enabled = false;
        Paint(visual, new Color(.15f,.5f,1f));

        Camera camera = Camera.main;
        if (camera == null)
        {
            GameObject obj = new GameObject("Main Camera");
            obj.tag = "MainCamera";
            camera = obj.AddComponent<Camera>();
        }
        camera.transform.position = new Vector3(0,15,-11);
        camera.transform.LookAt(Vector3.zero);
        camera.orthographic = true;
        camera.orthographicSize = 9f;
        if (FindFirstObjectByType<Light>() == null)
        {
            Light light = new GameObject("Directional Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(50,-30,0);
        }
        ResetMission();
    }

    private void Update()
    {
        if (mission == null) return;
        Vector2 movement = Vector2.zero;
        bool reset = false;
#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            movement.x = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1 : 0)
                       - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1 : 0);
            movement.y = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1 : 0)
                       - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1 : 0);
            reset = keyboard.rKey.wasPressedThisFrame;
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        movement.x = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0)
                   - (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
        movement.y = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1 : 0)
                   - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0);
        reset = Input.GetKeyDown(KeyCode.R);
#endif
        if (reset) { ResetMission(); return; }
        if (mission.Status != MissionStatus.Running) return;
        mission.Tick(Time.deltaTime);
        if (mission.Status == MissionStatus.Failed)
        {
            message = "Time expired. Press R to restart.";
            Debug.LogWarning("[SimOps] Mission failed: timeout");
            return;
        }
        Vector3 direction = Vector3.ClampMagnitude(new Vector3(movement.x,0,movement.y),1f);
        player.SimpleMove(direction * moveSpeed);
        Vector3 position = player.transform.position;
        if (!mission.HasKey && FlatDistance(position, keyPosition) < .85f)
        {
            mission.CollectKey();
            key.SetActive(false);
            message = "Key collected. Reach the green exit.";
            Debug.Log("[SimOps] Key collected");
        }
        if (FlatDistance(position, exitPosition) < .9f)
        {
            if (mission.TryExit())
            {
                message = "Mission complete! Press R to replay.";
                Debug.Log("[SimOps] Mission succeeded");
            }
            else message = "Exit locked. Collect the yellow key first.";
        }
    }

    private void ResetMission()
    {
        mission = new MissionState(missionDuration);
        player.enabled = false;
        player.transform.position = spawn + Vector3.up * .05f;
        player.enabled = true;
        key.SetActive(true);
        message = "Collect the yellow key, then reach the green exit.";
        Debug.Log("[SimOps] Mission reset");
    }

    private void OnGUI()
    {
        if (mission == null) return;
        GUILayout.BeginArea(new Rect(12,12,Mathf.Min(Screen.width-24,490),120), GUI.skin.box);
        GUILayout.Label($"SIMOPS | {mission.Status} | {mission.RemainingSeconds:F1}s | Key: {(mission.HasKey ? "YES" : "NO")}");
        GUILayout.Label(message);
        GUILayout.Label("WASD / Arrow keys: move | R: reset");
        GUILayout.EndArea();
    }

    private GameObject Cube(string objectName, Vector3 position, Vector3 scale, Color color, bool solid = true)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = objectName;
        obj.transform.SetParent(transform);
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Collider>().enabled = solid;
        Paint(obj,color);
        return obj;
    }

    private static void Paint(GameObject obj, Color color) => obj.GetComponent<Renderer>().material.color = color;
    private static float FlatDistance(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x,a.z), new Vector2(b.x,b.z));
}
