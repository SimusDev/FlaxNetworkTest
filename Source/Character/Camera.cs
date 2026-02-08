using FlaxEngine;
using FlaxEngine.Networking;

namespace Character;


[RequireActor(typeof(CharacterController))]
public class Camera : Script
{
    [Serialize, ShowInEditor] private FlaxEngine.Camera _cameraActor;
    [Serialize, ShowInEditor] private float _minPitch = -80f;
    [Serialize, ShowInEditor] private float _maxPitch = 80f;
    [Serialize, ShowInEditor] private float _mouseSensitivity = 20f;
    private CharacterController _character;
    private Playable _playable;

    private float _pitch = 0f;

    public override void OnStart()
    {
        _character = Actor.As<CharacterController>();
    }

    public bool IsLocal()
    {
        if (_playable != null)
        {
            return _playable.IsLocal();
        }

        return false;
    }

    public override void OnUpdate()
    {
        if (!IsLocal())
        {
            return;
        }

        float mouseX = Input.GetAxis("Mouse X") * (-_mouseSensitivity) * Time.DeltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * (-_mouseSensitivity) * Time.DeltaTime;

        _pitch -= mouseY;
        _pitch = Mathf.Clamp(_pitch, _minPitch, _maxPitch);

        if (_cameraActor != null)
        {
            float pitchRad = _pitch * Mathf.DegreesToRadians;
            var localRot = _cameraActor.LocalOrientation;
            localRot.X = pitchRad;
            _cameraActor.LocalOrientation = localRot;
        }

        float yawRad = -mouseX * Mathf.DegreesToRadians;
        var yawRotation = Quaternion.RotationY(yawRad);
        Actor.Transform = new Transform(Actor.Position, yawRotation * Actor.Orientation, Actor.Scale);

    }

    public override void OnEnable()
    {
        _playable = Actor.GetScript<Playable>();

        if (!IsLocal()) return;
        Screen.CursorLock = CursorLockMode.Locked;
        Screen.CursorVisible = false;
    }

    public override void OnDisable()
    {
        if (!IsLocal()) return;
        Screen.CursorLock = CursorLockMode.None;
        Screen.CursorVisible = true;
    }



}
