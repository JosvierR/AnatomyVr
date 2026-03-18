using System;
using System.Collections.Generic;
using AnatomyAR.Core;
using AnatomyAR.Data;
using UnityEngine;

namespace AnatomyAR.Quiz
{
    public enum QuizAnswerResult
    {
        Correct,
        Incorrect
    }

    public class QuizAnswerEventArgs : EventArgs
    {
        public QuizItemData Question      { get; }
        public AnatomyPartData TappedPart { get; }
        public QuizAnswerResult Result    { get; }

        public QuizAnswerEventArgs(QuizItemData question, AnatomyPartData tapped, QuizAnswerResult result)
        {
            Question   = question;
            TappedPart = tapped;
            Result     = result;
        }
    }

    /// <summary>
    /// Manages the quiz session: randomizes questions, evaluates answers, tracks score.
    /// </summary>
    public class QuizController : MonoBehaviour
    {
        public event Action<QuizItemData, int, int> OnQuestionPresented; // question, index, total
        public event Action<QuizAnswerEventArgs>    OnAnswerEvaluated;
        public event Action<int, int>               OnQuizComplete;      // score, total

        private List<QuizItemData>  _questions;
        private int                 _currentIndex;
        private int                 _score;
        private bool                _waitingForAnswer;
        private QuizItemData        _currentQuestion;

        public int CurrentIndex     => _currentIndex;
        public int TotalQuestions   => _questions?.Count ?? 0;
        public int Score            => _score;
        public bool IsActive        => _waitingForAnswer;

        /// <summary>
        /// Initializes the quiz with a shuffled subset of questions.
        /// </summary>
        public void Initialize(List<QuizItemData> questionPool, int questionCount)
        {
            _questions    = ShuffleAndTake(questionPool, questionCount);
            _currentIndex = -1;
            _score        = 0;
            _waitingForAnswer = false;
        }

        /// <summary>
        /// Starts or restarts the quiz from question 1.
        /// </summary>
        public void StartQuiz()
        {
            if (_questions == null || _questions.Count == 0)
            {
                Debug.LogWarning("[QuizController] No questions available.");
                return;
            }

            _currentIndex     = 0;
            _score            = 0;
            _waitingForAnswer = true;
            PresentCurrentQuestion();
        }

        /// <summary>
        /// Submits the user's answer (a tapped anatomical part).
        /// </summary>
        public void SubmitAnswer(AnatomyPartData tappedPart)
        {
            if (!_waitingForAnswer || _currentQuestion == null) return;

            bool isCorrect = tappedPart != null
                             && tappedPart.partId == _currentQuestion.correctPart?.partId;

            QuizAnswerResult result = isCorrect
                ? QuizAnswerResult.Correct
                : QuizAnswerResult.Incorrect;

            if (isCorrect) _score++;

            _waitingForAnswer = false;
            OnAnswerEvaluated?.Invoke(new QuizAnswerEventArgs(_currentQuestion, tappedPart, result));
        }

        /// <summary>
        /// Advances to the next question after feedback is shown.
        /// </summary>
        public void AdvanceToNextQuestion()
        {
            _currentIndex++;

            if (_currentIndex >= _questions.Count)
            {
                CompleteQuiz();
                return;
            }

            _waitingForAnswer = true;
            PresentCurrentQuestion();
        }

        private void PresentCurrentQuestion()
        {
            _currentQuestion = _questions[_currentIndex];
            OnQuestionPresented?.Invoke(_currentQuestion, _currentIndex, _questions.Count);
        }

        private void CompleteQuiz()
        {
            _waitingForAnswer = false;
            SessionContext.Instance?.RecordQuizResult(_score, _questions.Count);
            OnQuizComplete?.Invoke(_score, _questions.Count);
        }

        private static List<T> ShuffleAndTake<T>(List<T> source, int count)
        {
            List<T> pool = new List<T>(source);
            // Fisher-Yates shuffle
            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }

            count = Mathf.Clamp(count, 0, pool.Count);
            return pool.GetRange(0, count);
        }
    }
}
