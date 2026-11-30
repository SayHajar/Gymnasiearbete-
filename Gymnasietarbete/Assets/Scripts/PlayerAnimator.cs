using UnityEngine;

/// <summary>
/// Driver spelarens sprites (idle, gång, crouch, hopp) och vänder figuren åt rätt håll.
/// Ligger på ett eget objekt i scenen så att Player-prefaben inte behöver ändras.
/// </summary>
public class PlayerAnimator : MonoBehaviour
{
    [Header("Animationer")]
    public Sprite[] idle;
    public Sprite[] walk;
    public Sprite[] crouchIdle;
    public Sprite[] crouchWalk;
    public Sprite[] jump;
    public Sprite[] fall;

    [Header("Hastigheter (bilder per sekund)")]
    public float idleFps = 3f;
    public float walkFps = 10f;
    public float crouchWalkFps = 7f;

    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private PlayerMovement movement;
    private CrouchScript crouch;

    private Sprite[] currentFrames;
    private int frameIndex;
    private float frameTimer;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("[PlayerAnimator] Hittade ingen spelare i scenen.");
            enabled = false;
            return;
        }

        sr = player.GetComponent<SpriteRenderer>();
        rb = player.GetComponent<Rigidbody2D>();
        movement = player.GetComponent<PlayerMovement>();
        crouch = player.GetComponent<CrouchScript>();

        if (sr == null)
        {
            Debug.LogWarning("[PlayerAnimator] Spelaren saknar SpriteRenderer.");
            enabled = false;
            return;
        }

        // Allt detta gäller bara här (objektet finns bara i scen 0)
        if (movement != null) movement.enhancedMovement = true;
        if (crouch != null) crouch.enhancedCrouch = true;
        if (rb != null) rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        if (idle != null && idle.Length > 0)
            sr.sprite = idle[0];
    }

    private void Update()
    {
        if (sr == null) return;

        float vx = rb != null ? rb.linearVelocity.x : 0f;
        float vy = rb != null ? rb.linearVelocity.y : 0f;
        bool grounded = movement == null || movement.IsGrounded;
        bool crouching = crouch != null && crouch.isCrouching;
        bool moving = Mathf.Abs(vx) > 0.2f;

        if (!grounded)
        {
            Play(vy > 0.1f ? jump : fall, 1f);
        }
        else if (crouching)
        {
            Play(moving ? crouchWalk : crouchIdle, moving ? crouchWalkFps : idleFps);
        }
        else
        {
            Play(moving ? walk : idle, moving ? walkFps : idleFps);
        }

        if (Mathf.Abs(vx) > 0.2f)
        {
            sr.flipX = vx < 0f;
        }
    }

    private void Play(Sprite[] frames, float fps)
    {
        if (frames == null || frames.Length == 0) return;

        if (frames != currentFrames)
        {
            currentFrames = frames;
            frameIndex = 0;
            frameTimer = 0f;
            sr.sprite = frames[0];
            return;
        }

        if (frames.Length == 1) return;

        frameTimer += Time.deltaTime;
        float step = 1f / Mathf.Max(0.01f, fps);
        while (frameTimer >= step)
        {
            frameTimer -= step;
            frameIndex = (frameIndex + 1) % frames.Length;
            sr.sprite = frames[frameIndex];
        }
    }
}
