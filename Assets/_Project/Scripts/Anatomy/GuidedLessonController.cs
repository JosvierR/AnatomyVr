using System;
using System.Collections.Generic;
using AnatomyAR.Core;
using AnatomyAR.Data;
using UnityEngine;

namespace AnatomyAR.Anatomy
{
    /// <summary>
    /// Controls the step-by-step guided anatomy lesson flow.
    /// Drives highlighting, step progress, and mode transitions.
    /// </summary>
    public class GuidedLessonController : MonoBehaviour
    {
        public event Action<GuidedStepData, int, int> OnStepChanged;  // step, index, total
        public event Action                           OnLessonComplete;

        private List<GuidedStepData> _steps;
        private int                  _currentIndex = -1;
        private PartHighlighter      _highlighter;
        private bool                 _isActive;

        public int  CurrentStepIndex => _currentIndex;
        public int  TotalSteps       => _steps?.Count ?? 0;
        public bool IsActive         => _isActive;
        public bool IsFirstStep      => _currentIndex == 0;
        public bool IsLastStep       => _steps != null && _currentIndex == _steps.Count - 1;

        /// <summary>
        /// Initializes the lesson with steps and a reference to the highlighter.
        /// </summary>
        public void Initialize(List<GuidedStepData> steps, PartHighlighter highlighter)
        {
            _steps      = steps;
            _highlighter = highlighter;
            _currentIndex = -1;
            _isActive = false;
        }

        /// <summary>
        /// Starts the lesson from the first step.
        /// </summary>
        public void StartLesson()
        {
            if (_steps == null || _steps.Count == 0)
            {
                Debug.LogWarning("[GuidedLesson] No steps defined.");
                return;
            }

            _isActive = true;
            _currentIndex = 0;
            ApplyCurrentStep();
        }

        /// <summary>
        /// Advances to the next step.
        /// </summary>
        public void NextStep()
        {
            if (!_isActive || _steps == null) return;

            if (_currentIndex < _steps.Count - 1)
            {
                _currentIndex++;
                ApplyCurrentStep();
            }
            else
            {
                CompleteLesson();
            }
        }

        /// <summary>
        /// Goes back to the previous step.
        /// </summary>
        public void PreviousStep()
        {
            if (!_isActive || _steps == null) return;
            if (_currentIndex > 0)
            {
                _currentIndex--;
                ApplyCurrentStep();
            }
        }

        /// <summary>
        /// Replays the current step.
        /// </summary>
        public void ReplayStep()
        {
            if (!_isActive) return;
            ApplyCurrentStep();
        }

        /// <summary>
        /// Stops the lesson and clears highlights.
        /// </summary>
        public void StopLesson()
        {
            _isActive = false;
            _highlighter?.ClearHighlights();
        }

        private void ApplyCurrentStep()
        {
            if (_steps == null || _currentIndex < 0 || _currentIndex >= _steps.Count)
                return;

            GuidedStepData step = _steps[_currentIndex];

            if (step.targetPart != null && _highlighter != null)
            {
                _highlighter.HighlightPart(step.targetPart, step.highlightStyle, step.dimOtherParts);
            }

            OnStepChanged?.Invoke(step, _currentIndex, _steps.Count);
        }

        private void CompleteLesson()
        {
            _isActive = false;
            _highlighter?.ClearHighlights();

            int stepsCompleted = _steps?.Count ?? 0;
            SessionContext.Instance?.RecordGuidedStepsCompleted(stepsCompleted);

            OnLessonComplete?.Invoke();
        }
    }
}
