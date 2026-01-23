using UnityEngine;
using System.Collections;

public class GravityAbility2D : MonoBehaviour
{
    [Header("Ability")]
    public float abilityDuration = 3f;
    public float cooldownDuration = 30f;

    [Header("Jump")]
    public float jumpForce = 8f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private bool abilityUnlocked;
    private bool abilityActive = false;
    private bool onCooldown = false;
    private bool isGrounded;

    private Rigidbody2D rb;
    private float originalGravity;
    private Quaternion originalRotation;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        abilityUnlocked = PlayerPrefs.GetInt("GravityAbilityUnlocked", 0) == 1;
    }

    void Start()
    {
        originalGravity = rb.gravityScale;
        originalRotation = transform.rotation;
    }

    void Update()
    {
        CheckGround();

        if (abilityUnlocked && !abilityActive && !onCooldown && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(ActivateAbility());
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }
    }

    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

        float direction = abilityActive ? -1f : 1f;
        rb.AddForce(Vector2.up * jumpForce * direction, ForceMode2D.Impulse);
    }

    IEnumerator ActivateAbility()
    {
        abilityActive = true;
        onCooldown = true;

        rb.gravityScale = -originalGravity;
        transform.rotation = originalRotation * Quaternion.Euler(0f, 0f, 180f);

        yield return new WaitForSeconds(abilityDuration);

        rb.gravityScale = originalGravity;
        transform.rotation = originalRotation;

        abilityActive = false;

        yield return new WaitForSeconds(cooldownDuration);
        onCooldown = false;
    }

    public void UnlockAbility()
    {
        abilityUnlocked = true;
        PlayerPrefs.SetInt("GravityAbilityUnlocked", 1);
        PlayerPrefs.Save();
    }

    // Debug-Anzeige im Editor
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}

