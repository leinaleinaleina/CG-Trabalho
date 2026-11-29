using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MissaoManager : MonoBehaviour
{
    public static MissaoManager Instancia;

    public enum Etapa { Mercado, Estatuas, Oferenda, Fim }

    [Header("Dinheiro e itens")]
    public int moedas = 10;
    public int precoItem = 2;
    public int totalItens = 5;

    [Header("Referências")]
    public TMP_Text textoMenu;        // texto do menu no pulso
    public GameObject camaraSecreta;  // começa escondida
    public AudioSource falaFarao;     // fala final
    public string cenaPrincipal = ""; // nome da cena para voltar no fim

    public Etapa etapaAtual = Etapa.Mercado;

    int itensComprados = 0;
    int itensOfertados = 0;
    const int totalEstatuas = 3;
    HashSet<GameObject> estatuasOuvidas = new HashSet<GameObject>();

    void Awake() { Instancia = this; }

    void Start()
    {
        if (camaraSecreta != null) camaraSecreta.SetActive(false);
        AtualizarMenu();
    }

    // Chamado pelos itens do mercado (passo 3)
    public bool TentarComprar()
    {
        if (etapaAtual != Etapa.Mercado || moedas < precoItem) return false;

        moedas -= precoItem;
        itensComprados++;
        if (itensComprados >= totalItens) etapaAtual = Etapa.Estatuas;

        AtualizarMenu();
        return true;
    }

    // Chamado pelas estátuas (passo 2)
    public void EstatuaOuvida(GameObject estatua)
    {
        if (etapaAtual != Etapa.Estatuas) return;

        estatuasOuvidas.Add(estatua); // HashSet: a mesma estátua não conta duas vezes
        if (estatuasOuvidas.Count >= totalEstatuas)
        {
            etapaAtual = Etapa.Oferenda;
            if (camaraSecreta != null) camaraSecreta.SetActive(true);
        }
        AtualizarMenu();
    }

    // Chamado pela mesa de oferendas (passo 4)
    public void ItemOfertado()
    {
        if (etapaAtual != Etapa.Oferenda) return;

        itensOfertados++;
        if (itensOfertados >= totalItens)
        {
            etapaAtual = Etapa.Fim;
            StartCoroutine(Finalizar());
        }
        AtualizarMenu();
    }

    IEnumerator Finalizar()
    {
        float espera = 2f;
        if (falaFarao != null && falaFarao.clip != null)
        {
            falaFarao.Play();
            espera = falaFarao.clip.length + 1f;
        }
        yield return new WaitForSeconds(espera);

        if (!string.IsNullOrEmpty(cenaPrincipal))
            SceneManager.LoadScene(cenaPrincipal);
    }

    void AtualizarMenu()
    {
        if (textoMenu == null) return;

        string objetivo = "";
        switch (etapaAtual)
        {
            case Etapa.Mercado:
                objetivo = $"Compre as oferendas no mercado\nItens: {itensComprados}/{totalItens}";
                break;
            case Etapa.Estatuas:
                objetivo = $"Entre na pirâmide e ouça as estátuas\nOuvidas: {estatuasOuvidas.Count}/{totalEstatuas}";
                break;
            case Etapa.Oferenda:
                objetivo = $"Leve as oferendas à câmara secreta\nOfertadas: {itensOfertados}/{totalItens}";
                break;
            case Etapa.Fim:
                objetivo = "O faraó recebeu sua oferenda...";
                break;
        }

        textoMenu.text = $"{moedas} moedas de cobre\n\n<b>Objetivo</b>\n{objetivo}";
    }
}