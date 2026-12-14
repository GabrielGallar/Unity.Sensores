using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ImprimirSensores : MonoBehaviour
{
    [Header("Sensores Input System")]
    public TMP_Text textoAcelerometro;
    public TMP_Text textoGiroscopio;
    public TMP_Text textoGravedad;
    public TMP_Text textoActitud;
    public TMP_Text textoAceleracionLineal;
    public TMP_Text textoCampoMagnetico;
    public TMP_Text textoLuz;
    public TMP_Text textoPresion;
    public TMP_Text textoProximidad;
    public TMP_Text textoHumedad;
    public TMP_Text textoTemperatura;
    public TMP_Text textoPasos;

    [Header("Brújula y GPS")]
    public TMP_Text textoBrujula;
    public TMP_Text textoGPS;

    private List<InputDevice> sensoresActivos =
        new List<InputDevice>();

    private float intervalo = 0.5f;
    private float tiempoAnterior;

    private Coroutine gpsCoroutine;

    // INICIALIZACION
    private void OnEnable()
    {
        HabilitarSensor(Accelerometer.current);
        HabilitarSensor(UnityEngine.InputSystem.Gyroscope.current);
        HabilitarSensor(GravitySensor.current);
        HabilitarSensor(AttitudeSensor.current);
        HabilitarSensor(LinearAccelerationSensor.current);
        HabilitarSensor(MagneticFieldSensor.current);
        HabilitarSensor(LightSensor.current);
        HabilitarSensor(PressureSensor.current);
        HabilitarSensor(ProximitySensor.current);
        HabilitarSensor(HumiditySensor.current);
        HabilitarSensor(AmbientTemperatureSensor.current);
        HabilitarSensor(StepCounter.current);

        // Activar brujula
        Input.compass.enabled = true;

        // Iniciar GPS
        gpsCoroutine = StartCoroutine(IniciarGPS());
    }

    private void HabilitarSensor(InputDevice sensor)
    {
        if (sensor != null)
        {
            InputSystem.EnableDevice(sensor);
            sensoresActivos.Add(sensor);
        }
    }

    // ACTUALIZACION DE LOS SENSORES
    private void Update()
    {
        if (Time.unscaledTime - tiempoAnterior < intervalo)
            return;

        tiempoAnterior = Time.unscaledTime;

        LeerAcelerometro();
        LeerGiroscopio();
        LeerGravedad();
        LeerActitud();
        LeerAceleracionLineal();
        LeerCampoMagnetico();
        LeerLuz();
        LeerPresion();
        LeerProximidad();
        LeerHumedad();
        LeerTemperatura();
        LeerPasos();

        LeerBrujula();
        LeerGPS();
    }

    // 1. ACELEROMETRO
    private void LeerAcelerometro()
    {
        if (Accelerometer.current != null && Accelerometer.current.enabled)
        {
            Vector3 v = Accelerometer.current.acceleration.ReadValue();
            textoAcelerometro.text = "ACELEROMETRO\n" + v.ToString("F2");
        }
        else textoAcelerometro.text = "ACELEROMETRO: No disponible";
    }

    // 2. GIROSCOPIO
    private void LeerGiroscopio()
    {
        if (UnityEngine.InputSystem.Gyroscope.current != null && UnityEngine.InputSystem.Gyroscope.current.enabled)
        {
            Vector3 v = UnityEngine.InputSystem.Gyroscope.current.angularVelocity.ReadValue();
            textoGiroscopio.text = "GIROSCOPIO\n" + v.ToString("F2");
        }
        else textoGiroscopio.text = "GIROSCOPIO: No disponible";
    }

    // 3. GRAVEDAD
    private void LeerGravedad()
    {
        if (GravitySensor.current != null && GravitySensor.current.enabled)
        {
            Vector3 v = GravitySensor.current.gravity.ReadValue();
            textoGravedad.text = "GRAVEDAD\n" + v.ToString("F2");
        }
        else textoGravedad.text = "GRAVEDAD: No disponible";
    }

    // 4. ACTITUD
    private void LeerActitud()
    {
        if (AttitudeSensor.current != null && AttitudeSensor.current.enabled)
        {
            Quaternion q = AttitudeSensor.current.attitude.ReadValue();
            textoActitud.text =
                "ORIENTACION\n" + q.eulerAngles.ToString("F2");
        }
        else textoActitud.text = "ACTITUD: No disponible";
    }

    // 5. ACELERACION LINEAL
    private void LeerAceleracionLineal()
    {
        if (LinearAccelerationSensor.current != null && LinearAccelerationSensor.current.enabled)
        {
            Vector3 v = LinearAccelerationSensor.current.acceleration.ReadValue();
            textoAceleracionLineal.text =
                "ACELERACION LINEAL\n" + v.ToString("F2");
        }
        else textoAceleracionLineal.text =
            "ACELERACION LINEAL: No disponible";
    }

    // 6. CAMPO MAGNETICO
    private void LeerCampoMagnetico()
    {
        if (MagneticFieldSensor.current != null && MagneticFieldSensor.current.enabled)
        {
            Vector3 v = MagneticFieldSensor.current.magneticField.ReadValue();
            textoCampoMagnetico.text =
                "CAMPO MAGNETICO\n" + v.ToString("F2");
        }
        else textoCampoMagnetico.text =
            "CAMPO MAGNETICO: No disponible";
    }

    // 7. LUZ
    private void LeerLuz()
    {
        if (LightSensor.current != null && LightSensor.current.enabled)
        {
            float v = LightSensor.current.lightLevel.ReadValue();
            textoLuz.text = "LUZ AMBIENTAL\n" + v.ToString("F2");
        }
        else textoLuz.text = "LUZ: No disponible";
    }

    // 8. PRESION
    private void LeerPresion()
    {
        if (PressureSensor.current != null && PressureSensor.current.enabled)
        {
            float v = PressureSensor.current.atmosphericPressure.ReadValue();
            textoPresion.text = "PRESION ATMOSFERICA\n" + v.ToString("F2");
        }
        else textoPresion.text = "PRESION: No disponible";
    }

    // 9. PROXIMIDAD
    private void LeerProximidad()
    {
        if (ProximitySensor.current != null && ProximitySensor.current.enabled)
        {
            float v = ProximitySensor.current.distance.ReadValue();
            textoProximidad.text = "PROXIMIDAD\n" + v.ToString("F2");
        }
        else textoProximidad.text = "PROXIMIDAD: No disponible";
    }

    // 10. HUMEDAD
    private void LeerHumedad()
    {
        if (HumiditySensor.current != null && HumiditySensor.current.enabled)
        {
            float v = HumiditySensor.current.relativeHumidity.ReadValue();
            textoHumedad.text = "HUMEDAD RELATIVA\n" + v.ToString("F2");
        }
        else textoHumedad.text = "HUMEDAD: No disponible";
    }

    // 11. TEMPERATURA
    private void LeerTemperatura()
    {
        if (AmbientTemperatureSensor.current != null && AmbientTemperatureSensor.current.enabled)
        {
            float v = AmbientTemperatureSensor.current.ambientTemperature.ReadValue();
            textoTemperatura.text = "TEMPERATURA AMBIENTAL\n" + v.ToString("F2");
        }
        else textoTemperatura.text = "TEMPERATURA: No disponible";
    }

    // 12. CONTADOR DE PASOS
    private void LeerPasos()
    {
        if (StepCounter.current != null && StepCounter.current.enabled)
        {
            int v = StepCounter.current.stepCounter.ReadValue();
            textoPasos.text = "CONTADOR DE PASOS\n" + v;
        }
        else textoPasos.text = "PASOS: No disponible";
    }

    // 13. BRUJULA
    private void LeerBrujula()
    {
        if (Input.compass.enabled)
        {
            float norteMagnetico = Input.compass.magneticHeading;
            float norteReal = Input.compass.trueHeading;
            float precision = Input.compass.headingAccuracy;

            textoBrujula.text =
                "BRUJULA\n" +
                "Norte magnetico: " + norteMagnetico.ToString("F2") + "°\n" +
                "Norte geografico: " + norteReal.ToString("F2") + "°\n" +
                "Precision: " + precision.ToString("F2") + "°";
        }
        else
        {
            textoBrujula.text = "BRUJULA: No disponible";
        }
    }

    // 14. GPS
    private IEnumerator IniciarGPS()
    {
        if (!Input.location.isEnabledByUser)
        {
            textoGPS.text =
                "GPS: Localizacion desactivada en el dispositivo.";
            yield break;
        }

        textoGPS.text = "GPS: Iniciando...";

        Input.location.Start(1f, 1f);

        int espera = 20;

        while (Input.location.status == LocationServiceStatus.Initializing &&
               espera > 0)
        {
            textoGPS.text = "GPS: Buscando satelites...";
            yield return new WaitForSeconds(1);
            espera--;
        }

        if (Input.location.status == LocationServiceStatus.Failed)
        {
            textoGPS.text = "GPS: No se pudo obtener la ubicacion.";
            yield break;
        }

        if (Input.location.status != LocationServiceStatus.Running)
        {
            textoGPS.text = "GPS: Tiempo de espera agotado.";
            yield break;
        }
    }

    private void LeerGPS()
    {
        if (Input.location.status == LocationServiceStatus.Running)
        {
            LocationInfo ubicacion = Input.location.lastData;

            textoGPS.text =
                "GPS\n" +
                "Latitud: " + ubicacion.latitude.ToString("F6") + "\n" +
                "Longitud: " + ubicacion.longitude.ToString("F6") + "\n" +
                "Altitud: " + ubicacion.altitude.ToString("F2") + " m\n" +
                "Precision horizontal: " +
                ubicacion.horizontalAccuracy.ToString("F2") + " m\n" +
                "Precision vertical: " +
                ubicacion.verticalAccuracy.ToString("F2") + " m";
        }
    }

    // CIERRE Y LIBERACION DE RECURSOS
    private void OnDisable()
    {
        foreach (InputDevice sensor in sensoresActivos)
        {
            if (sensor != null && sensor.enabled)
                InputSystem.DisableDevice(sensor);
        }

        sensoresActivos.Clear();

        Input.compass.enabled = false;

        if (gpsCoroutine != null)
        {
            StopCoroutine(gpsCoroutine);
            gpsCoroutine = null;
        }

        if (Input.location.status == LocationServiceStatus.Running || Input.location.status == LocationServiceStatus.Initializing)
        {
            Input.location.Stop();
        }
    }

}
