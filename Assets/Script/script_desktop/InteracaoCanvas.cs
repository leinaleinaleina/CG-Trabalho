using UnityEngine;

public class InteracaoFalas : MonoBehaviour
{
    [Header("Configurações")]
    public Camera playerCamera;
    public float distanciaInteracao = 5f;
    public float larguraDaMira = 0.3f;

    [Header("Arraste os CANVAS aqui (Não as estátuas)")]
    public GameObject canvasGato;
    public GameObject canvasFarao;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0))
        {
            TentarInteragir();
        }
    }

    void TentarInteragir()
    {
        if (playerCamera == null) playerCamera = Camera.main;

        RaycastHit hit;
        
        if (Physics.SphereCast(playerCamera.transform.position, larguraDaMira, playerCamera.transform.forward, out hit, distanciaInteracao))
        {
            if (hit.collider.CompareTag("Gato"))
            {
                if (canvasGato != null) 
                    canvasGato.SetActive(!canvasGato.activeSelf);
                
                if (canvasFarao != null) 
                    canvasFarao.SetActive(false);
            }
            else if (hit.collider.CompareTag("Farao"))
            {
                if (canvasFarao != null) 
                    canvasFarao.SetActive(!canvasFarao.activeSelf);
                
                if (canvasGato != null) 
                    canvasGato.SetActive(false);
            }
        }
    }
}