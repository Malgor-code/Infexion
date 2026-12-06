using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerZombie : MonoBehaviour
{
    [SerializeField] float speed = 6f;
    [SerializeField] float dashSpeed = 18f;
    [SerializeField] float dashTime = 0.2f;
    [SerializeField] float dashCooldown = 1.5f;
    [SerializeField] float turnSpeed = 140f; 

    Rigidbody rb;
    Vector3 move;
    Vector3 facing;
    float turn;
    bool canDash = true;

    public bool IsDashing { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        facing = transform.forward;
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        Vector2 v = ctx.ReadValue<Vector2>();
        move = new Vector3(v.x, 0f, v.y);
    }
    public void OnLook(InputAction.CallbackContext ctx)
    {
        float x = ctx.ReadValue<Vector2>().x;
        turn = Mathf.Abs(x) > 0.15f ? x : 0f;
    }

    public void OnDash(InputAction.CallbackContext ctx)
    {
        if (ctx.performed && canDash && !GameManager.Paused)
            StartCoroutine(Dash());
    }

    IEnumerator Dash()
    {
        canDash = false;
        IsDashing = true;
        GameManager.RaiseDash();
        yield return GameManager.Wait(dashTime);
        IsDashing = false;
        yield return GameManager.Wait(dashCooldown);
        canDash = true;
    }

    void FixedUpdate()
    {
        if (GameManager.Paused)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }

        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turn * turnSpeed * Time.fixedDeltaTime, 0f));
        Vector3 world = rb.rotation * move;
        if (!IsDashing && world.sqrMagnitude > 0.01f) facing = world.normalized;
        Vector3 dir = IsDashing ? facing : world;
        Vector3 v = dir * (IsDashing ? dashSpeed : speed);
        v.y = rb.linearVelocity.y;
        rb.linearVelocity = v;
    }

    void OnCollisionStay(Collision c)
    {
        if (c.collider.TryGetComponent(out Host host))
            host.Infect();
        else if (!IsDashing && c.collider.TryGetComponent(out Hunter _))
            GameManager.GameOver();
    }
}