using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMove3D : MonoBehaviour
{
    public float speed = 6f;
    public bool locked;
    public Vector2 CurrentInput { get; private set; }

    CharacterController cc;
    Vector2 keyInput;
    Vector2 joyInput;

    void Awake() { cc = GetComponent<CharacterController>(); }

    void Update()
    {
        var k = Keyboard.current;
        keyInput = Vector2.zero;
        if (k != null)
        {
            keyInput = new Vector2(
                (k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0),
                (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0));
            keyInput = Vector2.ClampMagnitude(keyInput, 1f);
        }

        Vector2 input = keyInput.sqrMagnitude > 0.01f ? keyInput : joyInput;
        CurrentInput = input;
        if (locked) return;

        Vector3 move = new Vector3(input.x, 0f, input.y) * speed;
        move.y = -2f;
        cc.Move(move * Time.deltaTime);

        if (input.sqrMagnitude > 0.01f)
        {
            Quaternion look = Quaternion.LookRotation(new Vector3(input.x, 0f, input.y));
            transform.rotation = Quaternion.Slerp(transform.rotation, look, 15f * Time.deltaTime);
        }
    }

    public void SetInput(Vector2 v) { joyInput = v; }
}