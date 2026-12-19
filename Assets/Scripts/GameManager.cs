using System.Collections;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] TextMeshProUGUI avisoText;
    [SerializeField] GameObject painelMenuInicial;
    [SerializeField] MonoBehaviour playerController;
    [SerializeField] AudioClip collectSound;
    [SerializeField] AudioSource audioPlayer;
    [SerializeField] int tempoLimite = 60;
    [SerializeField] float atrasoFadeFinal = 20.0f;

    public static int garrafasRecolhidas = 0;
    public static bool jogoTerminado = false;
    private int totalGarrafas = 10;

    void Start()
    {
        garrafasRecolhidas = 0;
        jogoTerminado = false;
        UpdateScoreText();

        if (avisoText != null)
        {
            avisoText.text = "";
        }

        if (painelMenuInicial != null)
        {
            painelMenuInicial.SetActive(true);
            Time.timeScale = 0f;
            if (playerController != null) playerController.enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Time.timeScale = 1f;
        }

        StartCoroutine(ContagemTempoCoroutine());
    }

    public void IniciarJogo()
    {
        if (painelMenuInicial != null)
        {
            painelMenuInicial.SetActive(false);
        }

        Time.timeScale = 1f;
        if (playerController != null) playerController.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SairJogo()
    {
        Application.Quit();
        Debug.Log("Saiu do jogo!");
    }

    public void AddScore(int amount)
    {
        if (jogoTerminado) return;

        garrafasRecolhidas = garrafasRecolhidas + amount;
        UpdateScoreText();
        PlayCollectSound();

        if (garrafasRecolhidas >= totalGarrafas && avisoText != null)
        {
            avisoText.text = "Todas as garrafas recolhidas! Vai até ao painel da saída e clica na Tecla E.";
            StartCoroutine(PiscarAvisoCoroutine());
        }
    }

    public void PlayCollectSound()
    {
        if (audioPlayer != null && collectSound != null)
        {
            audioPlayer.PlayOneShot(collectSound);
        }
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Garrafas: " + garrafasRecolhidas + " / " + totalGarrafas;
        }
    }

    IEnumerator ContagemTempoCoroutine()
    {
        int tempoRestante = tempoLimite;

        while (tempoRestante > 0 && !jogoTerminado)
        {
            if (timerText != null)
            {
                timerText.text = "Tempo: " + tempoRestante + "s";
            }

            yield return new WaitForSeconds(1.0f);
            tempoRestante--;
        }

        if (!jogoTerminado)
        {
            jogoTerminado = true;
            if (timerText != null) timerText.text = "Tempo: 0s";
            if (avisoText != null)
            {
                avisoText.enabled = true;
                avisoText.text = "Acabou o Tempo! Ficaste preso no nível.";
            }

            StartCoroutine(SequenciaFimNivelCoroutine());
        }
    }

    IEnumerator PiscarAvisoCoroutine()
    {
        while (!jogoTerminado)
        {
            avisoText.enabled = true;
            yield return new WaitForSeconds(0.6f);
            avisoText.enabled = false;
            yield return new WaitForSeconds(0.6f);
        }
        avisoText.enabled = true;
    }

    public void ConcluirNivel()
    {
        if (!jogoTerminado)
        {
            jogoTerminado = true;
            if (avisoText != null)
            {
                avisoText.enabled = true;
                avisoText.text = "Nível Concluído!";
            }
            StartCoroutine(SequenciaFimNivelCoroutine());
        }
    }

    IEnumerator SequenciaFimNivelCoroutine()
    {
        yield return new WaitForSeconds(atrasoFadeFinal);

        FadeManager fade = FindObjectOfType<FadeManager>();
        if (fade != null)
        {
            fade.StartFadeOut();
        }
    }
}