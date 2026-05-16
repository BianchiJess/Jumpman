using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    [Header("Movimentação")]
    private Rigidbody rb; //Física
    public float jumpForce = 7f; //força do pulo
    public bool isGrounded = true; //Se o personagem tocou o chão

    [UnitHeaderInspectable("Animações")]
    private Animator playerAnim;

    [Header("Physics")]
    public float gravityModifier = 1f;

    [Header("Particulas")]
    public ParticleSystem explosionParticle;
    public ParticleSystem particleLeft;
    public ParticleSystem particleRight;

    [Header("Audio")]
    public AudioSource _audioSource;
    public List<AudioClip> _sounds;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
    }

    private void FixedUpdate()
    {
        rb.AddForce(Vector3.down * (gravityModifier - 1) * Physics.gravity.magnitude, ForceMode.Acceleration);
    }

    private void OnJump(InputValue value)
    {
        if (isGrounded && value.isPressed && !SpawnManager.Instance.IsGameOver)
        {
            _audioSource.PlayOneShot(_sounds[0]);
            particleLeft.Stop(); //pulou, parou
            particleRight.Stop(); //pulou, parou

            playerAnim.SetTrigger("Jump_trig");

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            isGrounded = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") && !SpawnManager.Instance.IsGameOver)
        {
            particleLeft.Play(); //tocou o chão, começou
            particleRight.Play(); //tocou o chão, começou
            isGrounded = true;
        }
        if (collision.gameObject.CompareTag("Obstaculo"))
        {
            _audioSource.PlayOneShot(_sounds[1]);
            explosionParticle.Play();
            particleLeft.Stop();
            particleRight.Stop();
            SpawnManager.Instance.IsGameOver = true;
            Destroy(collision.gameObject);
            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);
        }
    }
}
