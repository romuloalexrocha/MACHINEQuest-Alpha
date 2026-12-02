using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BotoesGiroUI : MonoBehaviour
{
    [Header("Botões Dedicados ao Giro do Redutor")]
    [SerializeField] private Button botaoGirarEsquerda;
    [SerializeField] private Button botaoGirarDireita;

    [Header("Indicador de Visão na Tela")]
    [SerializeField] private TextMeshProUGUI textoVisaoAtual;

    private ControladorVistasRedutor cvr;

    private void Start()
    {
        cvr = FindFirstObjectByType<ControladorVistasRedutor>(FindObjectsInactive.Include);

        if (botaoGirarEsquerda != null)
        {
            botaoGirarEsquerda.onClick.AddListener(ClicarEsquerda);
        }

        if (botaoGirarDireita != null)
        {
            botaoGirarDireita.onClick.AddListener(ClicarDireita);
        }

        AtualizarTextoVisao();
        DefinirVisibilidadeSetas(true);
    }

    public void DefinirVisibilidadeSetas(bool visivel)
    {
        if (botaoGirarEsquerda != null)
            botaoGirarEsquerda.gameObject.SetActive(visivel);

        if (botaoGirarDireita != null)
            botaoGirarDireita.gameObject.SetActive(visivel);

        if (textoVisaoAtual != null)
            textoVisaoAtual.gameObject.SetActive(visivel);
    }

    private void ClicarEsquerda()
    {
        if (cvr == null)
            cvr = FindFirstObjectByType<ControladorVistasRedutor>(FindObjectsInactive.Include);

        if (cvr != null)
        {
            cvr.GirarEsquerda();
            AtualizarTextoVisao();
        }
    }

    private void ClicarDireita()
    {
        if (cvr == null)
            cvr = FindFirstObjectByType<ControladorVistasRedutor>(FindObjectsInactive.Include);

        if (cvr != null)
        {
            cvr.GirarDireita();
            AtualizarTextoVisao();
        }
    }

    private void AtualizarTextoVisao()
    {
        if (textoVisaoAtual == null) return;

        if (cvr == null)
            cvr = FindFirstObjectByType<ControladorVistasRedutor>(FindObjectsInactive.Include);

        if (cvr != null)
        {
            string nomeVista = cvr.ObterNomeVistaAtual();
            if (!string.IsNullOrEmpty(nomeVista))
            {
                textoVisaoAtual.text = "Visão " + nomeVista.ToUpper();
            }
        }
    }
}
