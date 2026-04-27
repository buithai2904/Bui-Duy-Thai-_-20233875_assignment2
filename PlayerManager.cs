using UnityEngine;

public class PlayerManager : CharacterManager
{
    [Header("Player")]
    [SerializeField] PlayerLocomotionManager _playerLocomotionManager;

    public override void Awake()
    {
        base.Awake();
        if (_playerLocomotionManager == null)
            _playerLocomotionManager = GetComponent<PlayerLocomotionManager>();
    }

    public void HandleMoveInput(float x, float y)
    {
        _playerLocomotionManager.SetMoveInput(x, y);
    }
}