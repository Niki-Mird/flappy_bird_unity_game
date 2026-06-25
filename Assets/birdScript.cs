using UnityEngine;
using UnityEngine.InputSystem;

public class birdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength = 10f;
    public LogicScript logic;
    public bool birdIsAlive = true;

    private InputAction flapAction;
    private bool flapQueued;

    void Awake()
    {
        if (myRigidbody == null)
            myRigidbody = GetComponent<Rigidbody2D>();

        // Space + click/tap (Pointer works for mouse + touchscreen)
        flapAction = new InputAction("Flap", InputActionType.Button);
        flapAction.AddBinding("<Keyboard>/space");
        flapAction.AddBinding("<Pointer>/press");
    }

    void OnEnable() => flapAction.Enable();
    void OnDisable() => flapAction.Disable();

    void Start()
    {
        var logicObj = GameObject.FindGameObjectWithTag("Logic");
        if (logicObj != null)
            logic = logicObj.GetComponent<LogicScript>();
        else
            Debug.LogError("No GameObject tagged 'Logic' found!");
    }

    void Update()
    {
        if (!birdIsAlive) return;

        if (flapAction.WasPressedThisFrame())
            flapQueued = true;
    }

    void FixedUpdate()
    {
        if (!birdIsAlive || !flapQueued) return;
        flapQueued = false;

        // Keep X velocity, set Y to flapStrength
        var v = myRigidbody.linearVelocity;
        v.y = flapStrength;
        myRigidbody.linearVelocity = v;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!birdIsAlive) return;

        if (logic != null) logic.gameOver();
        birdIsAlive = false;
    }
}
