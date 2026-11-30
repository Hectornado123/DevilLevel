using UnityEngine;
using UnityEngine.SceneManagement;

public class Sierra : MonoBehaviour
{
    public string nivel = "HAG_Etapa01";
    public float speed;

   
    void Update()
    {
        transform.Rotate(0, 0, speed * Time.deltaTime); 
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            
            SceneManager.LoadScene(nivel);
        }
    }
}
