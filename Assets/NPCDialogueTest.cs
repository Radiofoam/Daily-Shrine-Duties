using UnityEngine;
using UnityEngine.InputSystem;
using Yarn.Unity;

public class NPCDialogueTest : MonoBehaviour
{
    [SerializeField] private PlayerInput m_playerInput;
    private PlayerMovement m_playerMovement;

    [SerializeField] DialogueRunner dialogueRunner;

    private void Start()
    {
        m_playerMovement = m_playerInput.gameObject.GetComponent<PlayerMovement>();

        dialogueRunner.onDialogueComplete.AddListener(OnDialogueComplete);
    }

    public void OnDialogueStart()
    {
        dialogueRunner.StartDialogue("meet_rabbit");

        m_playerMovement.canMove = false;
        m_playerInput.SwitchCurrentActionMap("Dialogue");
    }
    public void OnDialogueComplete()
    {
        m_playerMovement.canMove = true;
        m_playerInput.SwitchCurrentActionMap("Base");
    }
}
