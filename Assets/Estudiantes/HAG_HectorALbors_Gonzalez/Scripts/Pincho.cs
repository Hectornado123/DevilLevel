using UnityEngine;
using UnityEngine.SceneManagement;

public class Pincho : MonoBehaviour
{
    public AudioSource dsound;
    public GameObject explosion;
    public string nivel = "HAG_Etapa01";

    public PlayerController playercontroller;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            explosion.SetActive(true);
            playercontroller.enabled = false;
            dsound.Play();
            Invoke("CargarEscena", 0.25f);
           
           
        }
    }

    void CargarEscena() {
        SceneManager.LoadScene(nivel); 
    }


}
