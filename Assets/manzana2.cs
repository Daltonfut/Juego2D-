using UnityEngine;

public class manzana2 : MonoBehaviour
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