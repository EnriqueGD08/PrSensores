using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class SensorTests : InputTestFixture
{
    Accelerometer acc; CharacterSensorController ctl; Animator anim;

    IEnumerator Load()
    {
        yield return SceneManager.LoadSceneAsync("Personaje");
        yield return null;
        ctl = Object.FindFirstObjectByType<CharacterSensorController>();
        anim = ctl.GetComponentInChildren<Animator>();
        acc = InputSystem.AddDevice<Accelerometer>();
        InputSystem.EnableDevice(acc);
        ctl.useGps = false;
        yield return null;
    }

    bool In(string state) => anim.GetCurrentAnimatorStateInfo(0).IsName(state) || anim.GetNextAnimatorStateInfo(0).IsName(state);
    IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
    IEnumerator Secs(float s) { float t = Time.time + s; while (Time.time < t) yield return null; }

    [UnityTest] public IEnumerator Plano_DentroZonaMuerta_EsIdle_YNoSeMueve()
    { yield return Load();
        var p = ctl.transform.position;
        Set(acc.acceleration, new Vector3(0.05f, 0, 0.05f)); yield return Secs(0.5f);
        Assert.AreEqual(0f, (ctl.transform.position - p).magnitude, 0.001f);
        Assert.IsTrue(In("Idle"));
    }
    [UnityTest] public IEnumerator Z_Negativo_AvanzaYRunForward()
    { yield return Load();
        var p = ctl.transform.position;
        Set(acc.acceleration, new Vector3(0, 0, -0.8f)); yield return Secs(0.6f);
        Assert.Greater(Vector3.Dot(ctl.transform.position - p, ctl.transform.forward), 0.5f);
        Assert.IsTrue(In("RunForward"));
    }
    [UnityTest] public IEnumerator Z_Positivo_RetrocedeYRunBackward()
    { yield return Load();
        var p = ctl.transform.position;
        Set(acc.acceleration, new Vector3(0, 0, 0.8f)); yield return Secs(0.6f);
        Assert.Less(Vector3.Dot(ctl.transform.position - p, ctl.transform.forward), -0.5f);
        Assert.IsTrue(In("RunBackward"));
    }
    [UnityTest] public IEnumerator X_Positivo_DerechaSinGirar()
    { yield return Load();
        var p = ctl.transform.position; var rot = ctl.transform.rotation;
        Set(acc.acceleration, new Vector3(0.8f, 0, 0)); yield return Secs(0.6f);
        Assert.Greater(Vector3.Dot(ctl.transform.position - p, ctl.transform.right), 0.5f);
        Assert.IsTrue(In("RunRight"));
        Assert.Less(Quaternion.Angle(rot, ctl.transform.rotation), 1f);
    }
    [UnityTest] public IEnumerator Diagonal_AdelanteIzquierda()
    { yield return Load();
        Set(acc.acceleration, new Vector3(-0.8f, 0, -0.8f)); yield return Secs(0.6f);
        Assert.IsTrue(In("RunForwardLeft"));
    }
    [UnityTest] public IEnumerator Diagonal_AdelanteDerecha()
    { yield return Load();
        Set(acc.acceleration, new Vector3(0.8f, 0, -0.8f)); yield return Secs(0.6f);
        Assert.IsTrue(In("RunForwardRight"));
    }
    [UnityTest] public IEnumerator Toque_ActivaAttack()
    { yield return Load();
        var m = InputSystem.AddDevice<Mouse>();
        yield return Frames(3);
        Press(m.leftButton); yield return Frames(2); Release(m.leftButton);
        yield return Secs(0.2f);
        Assert.IsTrue(In("Attack"));
    }
    [UnityTest] public IEnumerator PicoVertical_ActivaJump()
    { yield return Load();
        Set(acc.acceleration, new Vector3(0, -1f, 0)); yield return Secs(0.3f);
        Set(acc.acceleration, new Vector3(0, 2.5f, 0)); yield return Frames(2);
        Set(acc.acceleration, new Vector3(0, -1f, 0)); yield return Secs(0.2f);
        Assert.IsTrue(In("Jump"));
    }
    [UnityTest] public IEnumerator FueraDeRango_IgnoraAcelerometro_Idle_YTrasXSegundosDeath_YVuelveAIdle()
    { yield return Load();
        ctl.useGps = true; ctl.simulateGps = true; ctl.secondsToDeath = 1f;
        ctl.simLat = (ctl.minLat + ctl.maxLat) / 2; ctl.simLon = (ctl.minLon + ctl.maxLon) / 2;
        yield return Frames(2);
        ctl.simLat = ctl.maxLat + 0.01; // fuera
        var p = ctl.transform.position;
        Set(acc.acceleration, new Vector3(0, 0, -0.9f)); yield return Secs(0.4f);
        Assert.AreEqual(0f, (ctl.transform.position - p).magnitude, 0.001f, "fuera de rango no se mueve");
        Assert.IsTrue(In("Idle"));
        yield return Secs(1.5f);
        Assert.IsTrue(In("Death"), "Death tras X segundos fuera");
        ctl.simLat = (ctl.minLat + ctl.maxLat) / 2; // vuelve
        Set(acc.acceleration, Vector3.zero); yield return Secs(1f);
        Assert.IsTrue(In("Idle"), "al volver al rango, Idle");
    }
}
