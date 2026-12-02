using UnityEngine;
using UnityEngine.SceneManagement;

public class Sierra : MonoBehaviour
{
    public AudioSource dsound;
    public string nivel = "HAG_Etapa01";
    public float speed;
    public PlayerController playercontroller;
    public GameObject explosion;

    void Update()
    {
        transform.Rotate(0, 0, speed * Time.deltaTime); 
    }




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

    void CargarEscena()
    {
        SceneManager.LoadScene(nivel);
    }
}
