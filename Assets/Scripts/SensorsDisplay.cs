using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Habilita todos los sensores del InputSystem y muestra sus valores en la UI.</summary>
public class SensorsDisplay : MonoBehaviour
{
    public Text output;

    void OnEnable()
    {
        if (output)
        {
            output.verticalOverflow = VerticalWrapMode.Truncate;
            output.resizeTextForBestFit = true;
            output.resizeTextMinSize = 10;
            output.resizeTextMaxSize = 40;
        }
        foreach (var d in InputSystem.devices)
            if (IsSensor(d) && !d.enabled) InputSystem.EnableDevice(d);
        Input.location.Start();
        Input.compass.enabled = true;
    }

    void OnDisable()
    {
        foreach (var d in InputSystem.devices)
            if (IsSensor(d) && d.enabled) InputSystem.DisableDevice(d);
    }

    static bool IsSensor(InputDevice d) =>
        d is Accelerometer || d is UnityEngine.InputSystem.Gyroscope || d is GravitySensor || d is AttitudeSensor ||
        d is LinearAccelerationSensor || d is MagneticFieldSensor || d is LightSensor || d is PressureSensor ||
        d is ProximitySensor || d is HumiditySensor || d is AmbientTemperatureSensor || d is StepCounter;

    void Update()
    {
        var sb = new StringBuilder();
        Line(sb, "Accelerometer", Accelerometer.current, d => d.acceleration.ReadValue().ToString("F2"));
        Line(sb, "Gyroscope", UnityEngine.InputSystem.Gyroscope.current, d => d.angularVelocity.ReadValue().ToString("F2"));
        Line(sb, "GravitySensor", GravitySensor.current, d => d.gravity.ReadValue().ToString("F2"));
        Line(sb, "AttitudeSensor", AttitudeSensor.current, d => d.attitude.ReadValue().ToString("F2"));
        Line(sb, "LinearAcceleration", LinearAccelerationSensor.current, d => d.acceleration.ReadValue().ToString("F2"));
        Line(sb, "MagneticField (uT)", MagneticFieldSensor.current, d => d.magneticField.ReadValue().ToString("F1"));
        Line(sb, "Light (lux)", LightSensor.current, d => d.lightLevel.ReadValue().ToString("F1"));
        Line(sb, "Pressure (hPa)", PressureSensor.current, d => d.atmosphericPressure.ReadValue().ToString("F1"));
        Line(sb, "Proximity (cm)", ProximitySensor.current, d => d.distance.ReadValue().ToString("F1"));
        Line(sb, "Humidity (%)", HumiditySensor.current, d => d.relativeHumidity.ReadValue().ToString("F1"));
        Line(sb, "Temperature (C)", AmbientTemperatureSensor.current, d => d.ambientTemperature.ReadValue().ToString("F1"));
        Line(sb, "StepCounter", StepCounter.current, d => d.stepCounter.ReadValue().ToString());
        sb.AppendLine($"Compass trueHeading: {(Input.compass.enabled ? Input.compass.trueHeading.ToString("F1") : "n/d")}");
        if (Input.location.status == LocationServiceStatus.Running)
        {
            var l = Input.location.lastData;
            sb.AppendLine($"GPS: {l.latitude:F5}, {l.longitude:F5} (+-{l.horizontalAccuracy:F0} m)");
        }
        else sb.AppendLine($"GPS: {Input.location.status}");
        if (output) output.text = sb.ToString();
    }

    static void Line<T>(StringBuilder sb, string name, T dev, System.Func<T, string> read) where T : InputDevice
        => sb.AppendLine($"{name}: {(dev == null ? "no disponible" : read(dev))}");
}
