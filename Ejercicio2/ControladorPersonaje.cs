using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControladorPersonaje : MonoBehaviour
{
    [Header("Referencias")]
    public Animator animator;

    [Header("Movimiento")]
    public float velocidad = 3f;
    public float sensibilidad = 3f;
    public float zonaMuerta = 0.1f;

    [Header("Brújula")]
    public float velocidadRotacion = 3f;

    [Header("GPS")]
    public float latitudMin = 28.0f;
    public float latitudMax = 29.0f;
    public float longitudMin = -17.0f;
    public float longitudMax = -16.0f;
    public float tiempoFuera = 5f;

    [Header("Salto")]
    public float umbralSalto = 2.5f;
    public float tiempoEntreSaltos = 1f;

    private float tiempoFueraRango = 0f;
    private float ultimoSalto = 0f;

    private bool fueraDeRango = false;
    private bool gpsIniciado = false;
    private bool muerto = false;

    private float heading = 0f;

    private Vector3 aceleracionAnterior;
    private void Start()
    {
        // Orientación horizontal izquierda
        Screen.orientation = ScreenOrientation.LandscapeLeft;

        // Activar acelerómetro
        if (Accelerometer.current != null)
        {
            InputSystem.EnableDevice(Accelerometer.current);
        }

        // Activar brújula
        Input.compass.enabled = true;

        // Iniciar GPS
        StartCoroutine(IniciarGPS());

        animator.SetFloat("InputX", 0f);
        animator.SetFloat("InputY", 0f);
    }

    private void Update()
    {
        if (muerto)
            return;

        LeerBrújula();

        // Si está fuera del rango GPS, no puede moverse
        if (fueraDeRango)
        {
            animator.SetFloat("InputX", 0f);
            animator.SetFloat("InputY", 0f);
            ComprobarTiempoFuera();
            return;
        }

        LeerAcelerometro();
        ComprobarAtaque();
        ComprobarSalto();
    }

    // ---------------------------------
    // BRÚJULA
    // ---------------------------------

    private void LeerBrújula()
    {
        if (!gpsIniciado)
            return;

        if (Input.compass.headingAccuracy < 0 || Input.compass.trueHeading < 0)
            return;

        heading = Input.compass.trueHeading;

        // Compensar la orientación geográfica del dispositivo
        Quaternion rotacionObjetivo = Quaternion.Euler(0f, -heading, 0f);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotacionObjetivo,
            velocidadRotacion * Time.deltaTime
        );
    }

    // ---------------------------------
    // ACELERÓMETRO
    // ---------------------------------

    private void LeerAcelerometro()
    {
        if (Accelerometer.current == null)
            return;

        Vector3 aceleracion = Accelerometer.current.acceleration.ReadValue();

        // Obtener inclinación
        float x = aceleracion.x * sensibilidad;
        float z = -aceleracion.z * sensibilidad;

        // Zona muerta
        if (Mathf.Abs(x) < zonaMuerta)
            x = 0f;

        if (Mathf.Abs(z) < zonaMuerta)
            z = 0f;

        // Limitar valores
        x = Mathf.Clamp(x, -1f, 1f);
        z = Mathf.Clamp(z, -1f, 1f);

        // Movimiento en el mundo
        Vector3 movimiento = new Vector3(x, 0f, z);

        transform.position += movimiento * velocidad * Time.deltaTime;

        // Enviar valores al Blend Tree
        animator.SetFloat("InputX", x);
        animator.SetFloat("InputY", z);
    }

    // GPS
    private IEnumerator IniciarGPS()
    {
        if (!Input.location.isEnabledByUser)
        {
            Debug.LogWarning("GPS desactivado por el usuario.");
            yield break;
        }

        Input.location.Start(1f, 1f);

        int espera = 20;

        while (Input.location.status == LocationServiceStatus.Initializing && espera > 0)
        {
            yield return new WaitForSeconds(1f);
            espera--;
        }

        if (Input.location.status != LocationServiceStatus.Running)
        {
            Debug.LogWarning("No se pudo iniciar el GPS.");
            yield break;
        }

        gpsIniciado = true;

        Debug.Log("GPS iniciado correctamente.");

        while (Input.location.status == LocationServiceStatus.Running)
        {
            ComprobarPosicionGPS();
            yield return new WaitForSeconds(1f);
        }
    }

    private void ComprobarPosicionGPS()
    {
        LocationInfo posicion = Input.location.lastData;

        bool dentroRango =
            posicion.latitude >= latitudMin
            && posicion.latitude <= latitudMax
            && posicion.longitude >= longitudMin
            && posicion.longitude <= longitudMax;

        if (!dentroRango)
        {
            if (!fueraDeRango)
            {
                tiempoFueraRango = 0f;
                fueraDeRango = true;
            }
        }
        else
        {
            fueraDeRango = false;
            tiempoFueraRango = 0f;

            if (!muerto)
            {
                animator.SetFloat("InputX", 0f);
                animator.SetFloat("InputY", 0f);
            }
        }
    }

    private void ComprobarTiempoFuera()
    {
        tiempoFueraRango += Time.deltaTime;

        if (tiempoFueraRango >= tiempoFuera)
        {
            muerto = true;
            animator.SetFloat("InputX", 0f);
            animator.SetFloat("InputY", 0f);
        }
    }

    // ATAQUE

    private void ComprobarAtaque()
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame
        )
        {
            animator.SetTrigger("Attack");
        }
    }

    // SALTO

    private void ComprobarSalto()
    {
        if (Accelerometer.current == null)
            return;

        Vector3 aceleracion = Accelerometer.current.acceleration.ReadValue();

        // Calcular el cambio brusco de aceleración vertical
        float cambioVertical = Mathf.Abs(aceleracion.y - aceleracionAnterior.y);

        // Detectar el golpe hacia arriba
        if (cambioVertical > umbralSalto && Time.time - ultimoSalto > tiempoEntreSaltos && !animator.GetBool("IsInAir"))
        {
            animator.SetBool("IsInAir", true);
            ultimoSalto = Time.time;
        }

        aceleracionAnterior = aceleracion;
    }

    // ---------------------------------
    // ANIMACIONES
    // ---------------------------------
    private void OnDestroy()
    {
        if (Accelerometer.current != null && Accelerometer.current.enabled)
        {
            InputSystem.DisableDevice(Accelerometer.current);
        }

        Input.compass.enabled = false;

        if (Input.location.status == LocationServiceStatus.Running || Input.location.status == LocationServiceStatus.Initializing)
        {
            Input.location.Stop();
        }
    }
}
