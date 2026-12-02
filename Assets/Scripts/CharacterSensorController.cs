using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Personaje controlado por brujula, acelerometro, GPS y toques.</summary>
[RequireComponent(typeof(Animator))]
public class CharacterSensorController : MonoBehaviour
{
    [Header("Movimiento")]
    public float maxSpeed = 4f;
    public float deadZone = 0.1f;
    public float turnSpeed = 3f;

    [Header("Rango GPS valido")]
    // Zona de grabacion: caja de ~120 m centrada en 28.48444, -16.32780 (medido con el GPS del movil).
    public double minLat = 28.48384, maxLat = 28.48504;
    public double minLon = -16.32840, maxLon = -16.32720;
    public float secondsToDeath = 5f;
    [Tooltip("Desactivar para probar en PC sin GPS")]
    public bool useGps = true;
    [Tooltip("Pruebas: usa simLat/simLon en lugar del GPS real")]
    public bool simulateGps; public double simLat, simLon;

    [Header("Salto")]
    public float jumpThreshold = 1.8f; // |a_y - media| en g
    public float jumpCooldown = 1f;

    Animator anim;
    float outsideTime, lastJump = -10f, gravityY = -1f;
    bool dead, oneShotPlaying;
    int outsideState; // 0 dentro, 1 fuera

    void Start()
    {
        anim = GetComponent<Animator>();
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        if (Accelerometer.current != null) InputSystem.EnableDevice(Accelerometer.current);
        Input.location.Start(1f, 1f);
        Input.compass.enabled = true;
    }

    bool InRange()
    {
        if (!useGps) return true;
        if (simulateGps) return simLat >= minLat && simLat <= maxLat && simLon >= minLon && simLon <= maxLon;
        if (Input.location.status != LocationServiceStatus.Running) return true; // sin fix: no bloquear
        var l = Input.location.lastData;
        return l.latitude >= minLat && l.latitude <= maxLat && l.longitude >= minLon && l.longitude <= maxLon;
    }

    void Update()
    {
        // --- Orientacion: mirar siempre al norte (suave) ---
        if (Input.compass.enabled)
        {
            var target = Quaternion.Euler(0, -Input.compass.trueHeading, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        // --- Rango GPS ---
        bool inRange = InRange();
        if (!inRange)
        {
            outsideTime += Time.deltaTime;
            if (!dead && outsideTime > secondsToDeath) { dead = true; anim.SetBool("Dead", true); anim.SetTrigger("Death"); }
            SetMove(0, 0);
            return;
        }
        if (dead) { dead = false; anim.SetBool("Dead", false); anim.Play("Idle"); }
        outsideTime = 0;

        // --- Acelerometro ---
        Vector3 a = Accelerometer.current != null ? Accelerometer.current.acceleration.ReadValue() : Vector3.zero;
        // En landscape izquierda el eje x del sensor (corto) se corresponde con avance; se invierte z segun enunciado
        float fwd = -a.z, side = a.x;
        if (Mathf.Abs(fwd) < deadZone) fwd = 0;
        if (Mathf.Abs(side) < deadZone) side = 0;
        fwd = Mathf.Clamp(fwd, -1f, 1f); side = Mathf.Clamp(side, -1f, 1f);
        // PC de prueba: teclado
        if (Keyboard.current != null && Accelerometer.current == null)
        {
            fwd = (Keyboard.current.wKey.isPressed ? 1 : 0) - (Keyboard.current.sKey.isPressed ? 1 : 0);
            side = (Keyboard.current.dKey.isPressed ? 1 : 0) - (Keyboard.current.aKey.isPressed ? 1 : 0);
        }
        transform.position += (transform.forward * fwd + transform.right * side) * maxSpeed * Time.deltaTime;
        SetMove(fwd, side);

        // --- Salto: pico brusco en eje vertical ---
        gravityY = Mathf.Lerp(gravityY, a.y, 0.05f);
        bool spike = Mathf.Abs(a.y - gravityY) > jumpThreshold;
        bool kbJump = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        if ((spike || kbJump) && Time.time - lastJump > jumpCooldown) { lastJump = Time.time; anim.SetTrigger("Jump"); }

        // --- Ataque: toque ---
        bool touched = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
        bool click = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        if (touched || click) anim.SetTrigger("Attack");
    }

    void SetMove(float fwd, float side)
    {
        anim.SetFloat("Forward", fwd);
        anim.SetFloat("Side", side);
        anim.SetBool("Moving", fwd != 0 || side != 0);
    }
}
