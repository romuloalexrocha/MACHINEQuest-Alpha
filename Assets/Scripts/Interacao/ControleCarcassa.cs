using UnityEngine;

public class ControleCarcassa : MonoBehaviour, IClicavel
{
    [Header("Configurações")]
    [SerializeField] private int totalParafusos = 12;

    [Header("Sprites da Carcaça (Vista Lateral)")]
    [SerializeField] private SpriteRenderer srCarcassa;
    [SerializeField] private Sprite spriteCarcassaFechada;
    [SerializeField] private Sprite spriteCarcassaAberta;

    [Header("Colisor da Carcaça Aberta (Base Inferior)")]
    [SerializeField] private BoxCollider2D colisorCarcassa;
    [SerializeField] private Vector2 tamanhoColisorAberto = new(2.5f, 1.0f);
    [SerializeField] private Vector2 offsetColisorAberto = new(0f, -0.5f);

    [Header("Referências da Cena")]
    [SerializeField] private GerenciadorDialogo gd;
    [SerializeField] private GerenciadorAudio ga;
    [SerializeField] private ControladorVistasRedutor cvr;

    [Header("Diálogos")]
    [SerializeField] private DialogoDados dialogoCarcassaAberta;
    [SerializeField] private DialogoDados dialogoCarcassaFechada;

    public bool carcassaAberta = false;
    private bool prontoParaFechar = false;
    private int parafusosRemovidos = 0;

    private Vector2 tamanhoColisorOriginal;
    private Vector2 offsetColisorOriginal;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BuscarReferencias();

        if (srCarcassa != null && spriteCarcassaFechada != null)
            srCarcassa.sprite = spriteCarcassaFechada;

        if (colisorCarcassa != null)
        {
            tamanhoColisorOriginal = colisorCarcassa.size;
            offsetColisorOriginal = colisorCarcassa.offset;
            colisorCarcassa.enabled = false;
        }
    }

    public void AoClicar()
    {
        if (!prontoParaFechar) return;

        // Lógica para fechar a carcassa
        carcassaAberta = false;
        prontoParaFechar = false;

        if (srCarcassa != null && spriteCarcassaFechada != null)
            srCarcassa.sprite = spriteCarcassaFechada;

        if (cvr != null && spriteCarcassaFechada != null)
            cvr.AtualizarSpriteVista("Lateral", spriteCarcassaFechada);

        if (colisorCarcassa != null)
        {
            colisorCarcassa.size = tamanhoColisorOriginal;
            colisorCarcassa.offset = offsetColisorOriginal;
            colisorCarcassa.enabled = false;
        }

        // Reexibe os sprites de todos os parafusos da carcaça sem reativar os colisores
        ParafusoCarcassa[] parafusos = GetComponentsInChildren<ParafusoCarcassa>(true);
        foreach (ParafusoCarcassa p in parafusos)
        {
            p.ReexibirParafusoFechado();
        }

        if (ga != null) ga.TocarSomAcerto();
        if (gd != null) gd.IniciarDialogo(dialogoCarcassaFechada);
        if (cvr != null) cvr.DefinirEstadoVista("Superior", false);

        // Libera a botoeira de teste operacional na bancada
        BotoeiraTeste botoeira = FindFirstObjectByType<BotoeiraTeste>(FindObjectsInactive.Include);
        if (botoeira != null)
            botoeira.LiberarBotoeira();
    }

    private void BuscarReferencias()
    {
        if (gd == null) gd = FindFirstObjectByType<GerenciadorDialogo>(FindObjectsInactive.Include);
        if (ga == null) ga = FindFirstObjectByType<GerenciadorAudio>(FindObjectsInactive.Include);
        if (cvr == null) cvr = FindFirstObjectByType<ControladorVistasRedutor>(FindObjectsInactive.Include);
        if (srCarcassa == null) srCarcassa = GetComponentInParent<SpriteRenderer>();
        if (colisorCarcassa == null) colisorCarcassa = GetComponent<BoxCollider2D>();
    }

    public void ParafusoRemovido()
    {
        parafusosRemovidos++;
        carcassaAberta = parafusosRemovidos >= totalParafusos;

        if (parafusosRemovidos >= totalParafusos)
        {
            // Troca temporariamente para o sprite do Redutor aberto
            if (srCarcassa != null && spriteCarcassaAberta != null)
                srCarcassa.sprite = spriteCarcassaAberta;

            if(cvr != null && spriteCarcassaAberta != null)
                cvr.AtualizarSpriteVista("Lateral", spriteCarcassaAberta);

            if (gd != null && ga != null && dialogoCarcassaAberta != null)
            {
                ga.TocarSomAcerto(); // Toca o som de sucesso
                gd.IniciarDialogo(dialogoCarcassaAberta); // Inicia o diálogo de sucesso
            }
            // Aqui você pode adicionar a lógica que deve ocorrer quando o parafuso é removido.
            // Por exemplo, você pode abrir a carcassa ou ativar algum outro objeto.
            if (cvr != null) cvr.DefinirEstadoVista("Superior", true);

            ControlePrancheta cp = FindFirstObjectByType<ControlePrancheta>(FindObjectsInactive.Include);
            if (cp != null) cp.LiberarPrancheta();

            // Desequipa automaticamente a Chave Allen da mão do jogador
            ControleInventario inv = FindFirstObjectByType<ControleInventario>(FindObjectsInactive.Include);
            if (inv != null)
            {
                inv.DesequiparItem();
            }

            Debug.Log("Todos os parafusos removidos! A carcaça pode ser aberta agora.");
        }
    }

    public void LiberarFechamento()
    {
        if (colisorCarcassa != null)
        {
            // Ajusta o colisor para cobrir apenas a metade inferior visível
            colisorCarcassa.size = tamanhoColisorAberto;
            colisorCarcassa.offset = offsetColisorAberto;
            colisorCarcassa.enabled = true;
        }

        prontoParaFechar = true;
    }
}
