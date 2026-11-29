using UnityEngine;
using Unity.XR.CoreUtils;

public class EstatuaInterativa : MonoBehaviour
{
    public GameObject canvasInfo;     // o Canvas filho da estátua
    public AudioSource narracao;      // AudioSource com a fala da estátua
    public float intervaloMinimo = 1f; // evita abrir e fechar no mesmo toque

    bool aberto = false;
    float ultimoToque = -10f;

    void Start()
    {
        // Se esquecer de arrastar no Inspector, procura sozinho nos filhos
        if (canvasInfo == null)
        {
            Canvas c = GetComponentInChildren<Canvas>(true);
            if (c != null) canvasInfo = c.gameObject;
        }
        if (narracao == null) narracao = GetComponent<AudioSource>();

        if (canvasInfo != null) canvasInfo.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<XROrigin>() == null) return;
        if (Time.time - ultimoToque < intervaloMinimo) return;
        ultimoToque = Time.time;

        aberto = !aberto;
        if (canvasInfo != null) canvasInfo.SetActive(aberto);

        if (narracao != null)
        {
            if (aberto) narracao.Play();
            else narracao.Stop();
        }
    }
}