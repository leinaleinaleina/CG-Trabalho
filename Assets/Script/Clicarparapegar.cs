using UnityEngine;

public class Clicarparapegar : MonoBehaviour
{
    [Header("Configurações")]
    public Camera playerCamera;
    public Transform pontoDeSegurar;
    public string tagDoObjeto = "Interativel"; 
    public float larguraDaMira = 0.4f;

    private GameObject objetoSegurado;
    private Rigidbody rbObjeto;

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.E) && objetoSegurado == null)
        {
            TentarPegar();
        }

        if (Input.GetKeyUp(KeyCode.E) && objetoSegurado != null)
        {
            SoltarObjeto();
        }
    }

    void LateUpdate()
    {
        if (objetoSegurado != null && pontoDeSegurar != null)
        {
            objetoSegurado.transform.position = pontoDeSegurar.position;
            objetoSegurado.transform.rotation = pontoDeSegurar.rotation;
        }
    }

    void TentarPegar()
    {
        if (playerCamera == null) playerCamera = Camera.main;

        RaycastHit[] hitsCentro = Physics.RaycastAll(playerCamera.transform.position, playerCamera.transform.forward, Mathf.Infinity);
        foreach (RaycastHit hit in hitsCentro)
        {
            if (hit.collider.CompareTag(tagDoObjeto))
            {
                Segurar(hit.collider.gameObject);
                return;
            }
        }

        RaycastHit[] hitsLargos = Physics.SphereCastAll(playerCamera.transform.position, larguraDaMira, playerCamera.transform.forward, Mathf.Infinity);
        foreach (RaycastHit hit in hitsLargos)
        {
            if (hit.collider.CompareTag(tagDoObjeto))
            {
                Segurar(hit.collider.gameObject);
                return;
            }
        }
    }

    void Segurar(GameObject obj)
    {
        rbObjeto = obj.GetComponentInParent<Rigidbody>();

        if (rbObjeto != null)
        {
            objetoSegurado = rbObjeto.gameObject;
            rbObjeto.isKinematic = true;
            rbObjeto.detectCollisions = false;
        }
        else
        {
            objetoSegurado = obj;
        }
    }

    void SoltarObjeto()
    {
        if (rbObjeto != null)
        {
            rbObjeto.isKinematic = false;
            rbObjeto.detectCollisions = true;
        }

        objetoSegurado = null;
        rbObjeto = null;
    }
}