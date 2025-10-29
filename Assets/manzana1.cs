using UnityEngine;

public class manzana1 : MonoBehaviour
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