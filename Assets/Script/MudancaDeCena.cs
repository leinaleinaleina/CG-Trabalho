using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.XR.CoreUtils;

public class MudancaDeCena : MonoBehaviour
{
    [Tooltip("Nome exato da cena a carregar (precisa estar no Build Settings)")]
    public string nomeDaCena;

    bool carregando = false;

    void OnTriggerEnter(Collider other)
    {
        if (carregando) return;

        // Só reage se quem encostou faz parte do XR Origin (corpo ou mãos)
        if (other.GetComponentInParent<XROrigin>() == null) return;

        carregando = true;
        SceneManager.LoadScene(nomeDaCena);
    }
}