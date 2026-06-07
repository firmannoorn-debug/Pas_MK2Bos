using UnityEngine;

public class Trampoline : MonoBehaviour
{
    [Header("Kekuatan Pantulan")]
    public float bounceForce = 15f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Cek apakah yang kena adalah player
        if (collision.gameObject.CompareTag("Player"))
        {
            // Ambil Rigidbody player
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();

            // Reset velocity biar pantulan stabil
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

            // Tambahkan gaya ke atas
            rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);

            Debug.Log("BOING!");
        }
    }
}