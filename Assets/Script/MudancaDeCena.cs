using UnityEngine;
using UnityEngine.SceneManagement;

public class MudancaDeCena : MonoBehaviour
{
    [Header("Configurações da Cena")]
    [Tooltip("Nome exato da cena para onde o jogador vai ser teleportado")]
    public string nomeDaProximaCena;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (!string.IsNullOrEmpty(nomeDaProximaCena))
            {
                SceneManager.LoadScene(nomeDaProximaCena);
            }
            else
            {
                Debug.LogWarning("O nome da próxima cena não foi definido no Inspector da pirâmide!");
            }
        }
    }
}