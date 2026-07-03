using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour
{
    public float speed;

    [Header("Pengaturan Lompat")]
    public float jumpForce = 7f;           // seberapa tinggi lompatan
    public Transform groundCheck;          // titik kosong (empty object) di kaki karakter
    public float groundCheckRadius = 0.2f; // radius deteksi tanah
    public LayerMask groundLayer;          // layer yang dianggap "tanah"
    public int maxJumpCount = 2;           // jumlah maksimal lompatan (2 = double jump)

    Rigidbody2D body;
    SpriteRenderer sprite;
    Animator anim;
    bool isGrounded;
    int jumpCount;                         // berapa kali sudah lompat sejak terakhir di tanah

    // Start is called before the first frame update
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }


    void Update()
    {
       if (Input.GetKey(KeyCode.RightArrow)){
        body.velocity = new Vector2(speed,body.velocity.y);
        sprite.flipX = false;
        anim.SetBool("isWalking", true);
       } 
       else if (Input.GetKey(KeyCode.LeftArrow)){
        body.velocity = new Vector2(-speed,body.velocity.y);
        sprite.flipX = true;
        anim.SetBool("isWalking", true);
       }
       else {
        anim.SetBool("isWalking", false);
       }

       if (Input.GetKeyUp(KeyCode.RightArrow) || Input.GetKeyUp(KeyCode.LeftArrow)){
        body.velocity = new Vector2(0,body.velocity.y);
       }

       // --- Cek apakah karakter sedang menyentuh tanah ---
       isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

       // --- Reset jumlah lompatan saat karakter mendarat ---
       if (isGrounded && body.velocity.y <= 0){
        jumpCount = 0;
       }

       // --- Lompat saat tombol Space ditekan, selama belum melebihi batas maksimal ---
       if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumpCount){
        body.velocity = new Vector2(body.velocity.x, jumpForce);
        jumpCount++;
       }
    }

    // Menampilkan lingkaran ground check di Scene view (hanya untuk debug, tidak wajib)
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null){
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}