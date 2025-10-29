using UnityEngine;

public class manzana : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Puntos.instance.SumaPuntos(); 
            Destroy(gameObject);
        }
    }
}
