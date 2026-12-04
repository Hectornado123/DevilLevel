using UnityEngine;
using UnityEngine.SceneManagement;

public class EjemploTrigger : MonoBehaviour
{
    public AudioSource dsound;
    public string nivel = "HAG_Etapa02";
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) {
            dsound.Play();

            Invoke("CargarEscena", 0.50f);
        }
    }

    void CargarEscena()
    {
        SceneManager.LoadScene(nivel);
    }
}
