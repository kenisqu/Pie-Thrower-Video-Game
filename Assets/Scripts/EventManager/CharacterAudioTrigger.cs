using UnityEngine;

public class CharacterAudioTrigger : MonoBehaviour
{
    private void Start()
    {
        AudioManager.Instance.RegisterCharacter(transform);
    }

    public void TriggerFootstep()
    {
        AudioManager.Instance.PlayFootstep(transform);
    }

    public void TriggerJump()
    {
        AudioManager.Instance.PlayJump(transform);
    }
}