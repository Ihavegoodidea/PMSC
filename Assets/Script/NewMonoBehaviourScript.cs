using UnityEngine;

public class CameraMover : MonoBehaviour
{
    [Header("Ustawienia ruchu")]
    [Tooltip("Wpisz docelowe współrzędne X, Y, Z")]
    public Vector3 docelowaPozycja;

    [Tooltip("Prędkość lotu kamery (im mniejsza liczba, tym wolniej)")]
    public float predkosc = 1.5f;

    [Tooltip("Zaznacz, jeśli kamera ma miękko zwalniać na końcu")]
    public bool plynneHamowanie = false;

    void Update()
    {
        if (plynneHamowanie)
        {
            transform.position = Vector3.Lerp(transform.position, docelowaPozycja, predkosc * Time.deltaTime);
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, docelowaPozycja, predkosc * Time.deltaTime);
        }

        // Zatrzymaj dokładnie w celu
        if (Vector3.Distance(transform.position, docelowaPozycja) < 0.01f)
        {
            transform.position = docelowaPozycja;
        }
    }
}
