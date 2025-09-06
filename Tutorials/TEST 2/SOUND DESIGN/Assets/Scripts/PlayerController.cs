                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            using UnityEngine;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRB;
    private Animator playerAnim;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtparticle;
    public AudioClip jumpsound;
    public AudioClip crashsound;
    private AudioSource playerAudio;
    public float JumpForce;
    public float GravityModifier;
    public bool IsOnGround = true;
    public bool GameOver = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRB = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        Physics.gravity *= GravityModifier;
        playerAnim.applyRootMotion = false;
        playerAudio = GetComponent<AudioSource>();



    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && IsOnGround && !GameOver)
        {
            dirtparticle.Stop();
            playerAudio.PlayOneShot(jumpsound, 1.0f);
            playerRB.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
            IsOnGround = false;
            playerAnim.SetTrigger("Jump_trig");
            

        }

        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            dirtparticle.Play();
            IsOnGround = true;

        }else if (collision.gameObject.CompareTag("Obstacle"))
        {

            GameOver = true;
            Debug.Log("GAME OVER !!!");
            playerAudio.PlayOneShot(crashsound, 1.0f);
            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);
            explosionParticle.Play();
            dirtparticle.Stop();

        }
        
    }
}



