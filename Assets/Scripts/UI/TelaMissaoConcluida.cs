using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class TelaMissaoConcluida : MonoBehaviour
{
    [Header("Painel Principal")]
    [SerializeField] private GameObject painelVisual;

    [Header("Textos da UI")]
    [SerializeField] private TextMeshProUGUI textoTempoFinal;
    [SerializeField] private TextMeshProUGUI textoClassificacaoEstrelas;
    [SerializeField] private TextMeshProUGUI textoFeedbackDesempenho;

    [Header("Estrelas Visuais (Opcional - Arraste 5 Imagens)")]
    [SerializeField] private Image[] iconesEstrelas;
    [SerializeField] private Color corEstrelaAtiva = new(1f, 0.84f, 0f); // Dourado
    [SerializeField] private Color corEstrelaInativa = new(0.3f, 0.3f, 0.3f, 0.5f); // Cinza

    [Header("Tempos Limite (em segundos)")]
    [SerializeField] private float limiteCincoEstrelas = 180f; // Menos de 3 min (180s)
    [SerializeField] private float limiteQuatroEstrelas = 300f; // Entre 3 e 5 min (300s)

    [Header("Referências")]
    [SerializeField] private GerenciadorAudio gerenciadorAudio;

    private float tempoDecorrido = 0f;
    private bool cronometroAtivo = true;

    private void Start()
    {
        if (painelVisual != null)
            painelVisual.SetActive(false);

        if (gerenciadorAudio == null)
            gerenciadorAudio = FindFirstObjectByType<GerenciadorAudio>(FindObjectsInactive.Include);

        tempoDecorrido = 0f;
        cronometroAtivo = true;
    }

    private void Update()
    {
        if (!cronometroAtivo) return;

        tempoDecorrido += Time.deltaTime;
    }

    public void ExibirConclusao()
    {
        cronometroAtivo = false;

        if (painelVisual != null)
            painelVisual.SetActive(true);

        if (gerenciadorAudio != null)
            gerenciadorAudio.TocarSomVitoria();

        // Calcula minutos e segundos
        int minutos = (int)(tempoDecorrido / 60f);
        int segundos = (int)(tempoDecorrido % 60f);

        if (textoTempoFinal != null)
            textoTempoFinal.text = "Tempo de Execução: " + minutos.ToString("00") + ":" + segundos.ToString("00");

        // Define estrelas e mensagem de feedback
        int estrelasObtidas = 3;
        string mensagemFeedback = "Manutenção concluída com segurança! Você já domina o procedimento — tente repetir a OS para melhorar seu tempo de reparo.";

        if (tempoDecorrido < limiteCincoEstrelas)
        {
            estrelasObtidas = 5;
            mensagemFeedback = "Excelente desempenho! Manutenção rápida, segura e dentro dos padrões técnicos.";
        }
        else if (tempoDecorrido <= limiteQuatroEstrelas)
        {
            estrelasObtidas = 4;
            mensagemFeedback = "Muito bom! Todos os procedimentos de segurança e montagem foram seguidos corretamente.";
        }

        if (textoClassificacaoEstrelas != null)
            textoClassificacaoEstrelas.text = estrelasObtidas + " / 5 ESTRELAS";

        if (textoFeedbackDesempenho != null)
            textoFeedbackDesempenho.text = mensagemFeedback;

        AtualizarIconesEstrelas(estrelasObtidas);
    }

    private void AtualizarIconesEstrelas(int quantidadeAtiva)
    {
        if (iconesEstrelas == null || iconesEstrelas.Length == 0) return;

        for (int i = 0; i < iconesEstrelas.Length; i++)
        {
            if (iconesEstrelas[i] != null)
            {
                iconesEstrelas[i].color = (i < quantidadeAtiva) ? corEstrelaAtiva : corEstrelaInativa;
            }
        }
    }

    public void ReiniciarOS()
    {
        SceneManager.LoadScene("Scene_Gameplay");
    }

    public void VoltarParaMenu()
    {
        SceneManager.LoadScene("Scene_Menu");
    }
}
