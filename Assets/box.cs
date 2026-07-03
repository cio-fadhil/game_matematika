using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Quiz Manager untuk soal penjumlahan dasar.
/// Pasang script ini pada sebuah GameObject kosong (misal "QuizManager")
/// lalu hubungkan referensi UI di Inspector.
/// </summary>
public class AdditionalQuizManager : MonoBehaviour
{
    [Header("Referensi UI")]
    public Text questionText;          // Teks untuk menampilkan soal
    public Button[] answerButtons;     // 4 tombol jawaban
    public Text scoreText;             // Teks untuk menampilkan skor
    public Text feedbackText;          // Teks untuk feedback benar/salah
    public GameObject quizPanel;       // Panel quiz (opsional, untuk disembunyikan saat selesai)
    public GameObject resultPanel;     // Panel hasil akhir (opsional)
    public Text finalScoreText;        // Teks skor akhir di resultPanel

    [Header("Pengaturan Soal")]
    public int totalQuestions = 10;    // Jumlah soal per sesi
    public int minNumber = 1;          // Angka minimum
    public int maxNumber = 20;         // Angka maksimum
    public float delayNextQuestion = 1.2f; // Jeda sebelum soal berikutnya

    private int currentQuestionIndex = 0;
    private int score = 0;
    private int correctAnswer;
    private bool isAnswering = true;

    void Start()
    {
        score = 0;
        currentQuestionIndex = 0;
        UpdateScoreText();

        if (resultPanel != null) resultPanel.SetActive(false);
        if (quizPanel != null) quizPanel.SetActive(true);

        GenerateQuestion();
    }

    /// <summary>
    /// Membuat soal penjumlahan baru beserta 4 pilihan jawaban acak.
    /// </summary>
    void GenerateQuestion()
    {
        isAnswering = true;
        feedbackText.text = "";

        int a = Random.Range(minNumber, maxNumber + 1);
        int b = Random.Range(minNumber, maxNumber + 1);
        correctAnswer = a + b;

        questionText.text = $"{a} + {b} = ?";

        // Buat daftar 4 pilihan jawaban, salah satunya benar
        List<int> options = new List<int> { correctAnswer };
        while (options.Count < answerButtons.Length)
        {
            // Buat jawaban salah yang masih masuk akal (dekat dengan jawaban benar)
            int wrongOffset = Random.Range(-10, 11);
            int wrongAnswer = correctAnswer + wrongOffset;

            if (wrongAnswer < 0) continue;
            if (wrongOffset == 0) continue; // jangan sama dengan jawaban benar
            if (options.Contains(wrongAnswer)) continue;

            options.Add(wrongAnswer);
        }

        // Acak urutan pilihan
        ShuffleList(options);

        // Pasang teks & listener ke tiap tombol
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int answerValue = options[i];
            Text btnText = answerButtons[i].GetComponentInChildren<Text>();
            btnText.text = answerValue.ToString();

            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => CheckAnswer(answerValue));

            // Reset warna tombol
            var colors = answerButtons[i].colors;
            colors.normalColor = Color.white;
            answerButtons[i].colors = colors;
        }
    }

    /// <summary>
    /// Dipanggil saat pemain menekan salah satu tombol jawaban.
    /// </summary>
    void CheckAnswer(int selectedAnswer)
    {
        if (!isAnswering) return; // Cegah klik ganda
        isAnswering = false;

        if (selectedAnswer == correctAnswer)
        {
            score++;
            feedbackText.text = "Benar! 🎉";
            feedbackText.color = Color.green;
        }
        else
        {
            feedbackText.text = $"Salah! Jawaban: {correctAnswer}";
            feedbackText.color = Color.red;
        }

        UpdateScoreText();
        currentQuestionIndex++;

        StartCoroutine(NextQuestionAfterDelay());
    }

    IEnumerator NextQuestionAfterDelay()
    {
        yield return new WaitForSeconds(delayNextQuestion);

        if (currentQuestionIndex >= totalQuestions)
        {
            EndQuiz();
        }
        else
        {
            GenerateQuestion();
        }
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = $"Skor: {score} / {totalQuestions}";
    }

    void EndQuiz()
    {
        if (quizPanel != null) quizPanel.SetActive(false);
        if (resultPanel != null) resultPanel.SetActive(true);
        if (finalScoreText != null)
            finalScoreText.text = $"Quiz Selesai!\nSkor Akhir: {score} / {totalQuestions}";
    }

    /// <summary>
    /// Restart quiz dari awal (bisa dipanggil dari tombol "Main Lagi").
    /// </summary>
    public void RestartQuiz()
    {
        Start();
    }

    void ShuffleList(List<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}