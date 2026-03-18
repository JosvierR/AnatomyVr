using System;
using UnityEngine;

namespace AnatomyAR.Core
{
    /// <summary>
    /// Lightweight static event hub for AR scene communication.
    /// Bridges the AR assembly and UI assembly without creating circular dependencies.
    /// </summary>
    public static class ARSceneEvents
    {
        /// <summary>Fired when a marker is found and tracking begins.</summary>
        public static event Action OnMarkerFound;

        /// <summary>Fired when marker tracking is lost.</summary>
        public static event Action OnMarkerLost;

        /// <summary>Fired when the user requests exit to home from within the AR scene.</summary>
        public static event Action OnExitToHomeRequested;

        /// <summary>Fired when the user switches to explore mode.</summary>
        public static event Action OnEnterExploreRequested;

        /// <summary>Fired when the user switches to quiz mode.</summary>
        public static event Action OnEnterQuizRequested;

        internal static void RaiseMarkerFound()     => OnMarkerFound?.Invoke();
        internal static void RaiseMarkerLost()      => OnMarkerLost?.Invoke();
        internal static void RaiseExitToHome()      => OnExitToHomeRequested?.Invoke();
        internal static void RaiseEnterExplore()    => OnEnterExploreRequested?.Invoke();
        internal static void RaiseEnterQuiz()       => OnEnterQuizRequested?.Invoke();
    }
}
