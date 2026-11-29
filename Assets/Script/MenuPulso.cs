using UnityEngine;
using UnityEngine.InputSystem;

public class MenuPulso : MonoBehaviour
{
    public GameObject painel; // o Canvas do menu

    InputAction botaoMenu;

    void OnEnable()
    {
        botaoMenu = new InputAction("AbrirMenu", InputActionType.Button);
        botaoMenu.AddBinding("<XRController>{LeftHand}/primaryButton"); // botão X no Quest
        botaoMenu.AddBinding("<Keyboard>/f1");                          // atalho para testar no PC
        botaoMenu.performed += Alternar;
        botaoMenu.Enable();
    }

    void OnDisable()
    {
        botaoMenu.performed -= Alternar;
        botaoMenu.Disable();
        botaoMenu.Dispose();
    }

    void Start()
    {
        if (painel != null) painel.SetActive(false);
    }

    void Alternar(InputAction.CallbackContext ctx)
    {
        if (painel != null) painel.SetActive(!painel.activeSelf);
    }
}