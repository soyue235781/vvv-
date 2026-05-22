using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    [Header("Axes")]
    [SerializeField] private string horizontalAxis = "Horizontal";

    [Header("Keys")]
    [SerializeField] private KeyCode jumpKey = KeyCode.Space;
    [SerializeField] private KeyCode attackKey = KeyCode.J;
    [SerializeField] private KeyCode dashKey = KeyCode.LeftShift;
    [SerializeField] private KeyCode parryKey = KeyCode.K;

    public float Horizontal { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool AttackPressed { get; private set; }
    public bool DashPressed { get; private set; }
    public bool ParryPressed { get; private set; }

    private void Update()
    {
        Horizontal = Input.GetAxisRaw(horizontalAxis);
        JumpPressed = Input.GetKeyDown(jumpKey);
        AttackPressed = Input.GetKeyDown(attackKey);
        DashPressed = Input.GetKeyDown(dashKey);
        ParryPressed = Input.GetKeyDown(parryKey);
    }
}
