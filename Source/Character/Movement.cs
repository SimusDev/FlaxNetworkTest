using FlaxEngine;
using FlaxEngine.Networking;

namespace Character;

[RequireActor(typeof(CharacterController))]
public class Movement : Script
{
    public float WalkSpeed = 150.0f;
    public float RunSpeed = 225.0f;
    public float Gravity = 200.0f;

    public float JumpForce = 125.0f;
    private CharacterController _character;

    private float _yVelocity = 0.0f;

    private Playable _playable = null;

    public override void OnStart()
    {
        _character = Actor.As<CharacterController>();
    }

    public override void OnEnable()
    {
        _playable = Actor.GetScript<Playable>();

    }

    public bool IsLocal()
    {
        if (_playable != null) { return _playable.IsLocal(); } return false;
    }

    public override void OnFixedUpdate()
    {
        if (!IsLocal()) { return; }

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");     

        Vector3 move = Actor.Transform.Forward * vertical + Actor.Transform.Right * horizontal;
        if (move != Vector3.Zero)
        {
            _character.Move(move * WalkSpeed * Time.DeltaTime);
        }

        if (Input.GetAction("Jump"))
        {
            if (_character.IsGrounded)
            {
                _yVelocity = JumpForce;
            }
        }

        _yVelocity -= Gravity * Time.DeltaTime;
        _character.Move(new Vector3(0, _yVelocity, 0) * Time.DeltaTime);
    }
}

