using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRGrabInteractable))]
public class ItemMercado : MonoBehaviour
{
    public AudioClip somMoeda; // opcional: som de compra

    XRGrabInteractable grab;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        grab.selectEntered.AddListener(AoPegar);
    }

    void OnDestroy()
    {
        grab.selectEntered.RemoveListener(AoPegar);
    }

    void AoPegar(SelectEnterEventArgs args)
    {
        bool comprou = MissaoManager.Instancia.TentarComprar();
        StartCoroutine(Processar(comprou));
    }

    // Espera um frame para não mexer na seleção dentro do próprio evento de pegar
    IEnumerator Processar(bool comprou)
    {
        yield return null;

        if (comprou)
        {
            if (somMoeda != null)
                AudioSource.PlayClipAtPoint(somMoeda, transform.position);
            gameObject.SetActive(false); // "foi para a bolsa"
        }
        else
        {
            // Sem dinheiro (ou etapa errada): solta o item da mão
            grab.interactionManager.CancelInteractableSelection((IXRSelectInteractable)grab);
        }
    }
}