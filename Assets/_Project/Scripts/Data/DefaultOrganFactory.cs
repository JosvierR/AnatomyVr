using System.Collections.Generic;
using UnityEngine;

namespace AnatomyAR.Data
{
    /// <summary>
    /// Creates a runtime fallback organ so the app remains usable
    /// even when the authored OrganData asset or organ prefab is missing.
    /// </summary>
    public static class DefaultOrganFactory
    {
        public static OrganData CreateFallbackHeartOrgan()
        {
            OrganData organ = ScriptableObject.CreateInstance<OrganData>();
            organ.organId = "heart_fallback";
            organ.displayName = "Heart (Demo)";
            organ.organDescription = "Auto-generated fallback heart for editor preview and first-run setup.";
            organ.markerImageName = "heart_marker";
            organ.defaultScale = 0.2f;
            organ.spawnPositionOffset = Vector3.zero;
            organ.spawnRotationOffset = Vector3.zero;
            organ.organPrefab = CreateFallbackHeartPrefab();

            organ.anatomyParts = CreateFallbackParts();
            organ.guidedSteps = CreateFallbackGuidedSteps(organ.anatomyParts);
            organ.quizItems = CreateFallbackQuizItems(organ.anatomyParts);
            organ.quizQuestionCount = 5;

            return organ;
        }

        public static GameObject CreateFallbackHeartPrefab()
        {
            GameObject root = new GameObject("HeartOrgan");
            root.SetActive(false);

            CreatePart(root.transform, "RightAtrium", PrimitiveType.Sphere, new Vector3(-0.24f, 0.25f, 0f), new Vector3(0.35f, 0.28f, 0.3f), new Color(0.74f, 0.2f, 0.2f, 1f));
            CreatePart(root.transform, "LeftAtrium", PrimitiveType.Sphere, new Vector3(0.24f, 0.25f, 0f), new Vector3(0.35f, 0.28f, 0.3f), new Color(0.82f, 0.22f, 0.22f, 1f));
            CreatePart(root.transform, "RightVentricle", PrimitiveType.Capsule, new Vector3(-0.18f, -0.1f, 0f), new Vector3(0.33f, 0.5f, 0.33f), new Color(0.8f, 0.26f, 0.26f, 1f));
            CreatePart(root.transform, "LeftVentricle", PrimitiveType.Capsule, new Vector3(0.18f, -0.1f, 0f), new Vector3(0.37f, 0.58f, 0.37f), new Color(0.9f, 0.28f, 0.28f, 1f));
            CreatePart(root.transform, "Aorta", PrimitiveType.Cylinder, new Vector3(0.1f, 0.6f, 0f), new Vector3(0.13f, 0.3f, 0.13f), new Color(1f, 0.45f, 0.2f, 1f));
            CreatePart(root.transform, "PulmonaryArtery", PrimitiveType.Cylinder, new Vector3(-0.1f, 0.52f, 0f), new Vector3(0.11f, 0.25f, 0.11f), new Color(0.95f, 0.6f, 0.18f, 1f));

            root.transform.localScale = Vector3.one;
            return root;
        }

        private static void CreatePart(Transform parent, string name, PrimitiveType primitive, Vector3 localPosition, Vector3 localScale, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(primitive);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale = localScale;

            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material mat = new Material(Shader.Find("Standard"));
                mat.color = color;
                renderer.material = mat;
            }
        }

        private static List<AnatomyPartData> CreateFallbackParts()
        {
            return new List<AnatomyPartData>
            {
                CreatePartData("right_atrium", "Right Atrium", "Upper right chamber that receives blood from the body.", "RightAtrium", new Color(0.3f, 0.8f, 1f, 1f)),
                CreatePartData("left_atrium", "Left Atrium", "Upper left chamber that receives oxygenated blood from the lungs.", "LeftAtrium", new Color(0.2f, 1f, 0.8f, 1f)),
                CreatePartData("right_ventricle", "Right Ventricle", "Lower right chamber that pumps blood to the lungs.", "RightVentricle", new Color(1f, 0.85f, 0.25f, 1f)),
                CreatePartData("left_ventricle", "Left Ventricle", "Lower left chamber with thicker walls that pumps blood to the body.", "LeftVentricle", new Color(1f, 0.45f, 0.45f, 1f)),
                CreatePartData("aorta", "Aorta", "Main artery carrying oxygen-rich blood from the heart to the body.", "Aorta", new Color(1f, 0.6f, 0.2f, 1f)),
                CreatePartData("pulmonary_artery", "Pulmonary Artery", "Vessel carrying oxygen-poor blood from heart to lungs.", "PulmonaryArtery", new Color(0.7f, 0.6f, 1f, 1f))
            };
        }

        private static AnatomyPartData CreatePartData(string id, string displayName, string description, string targetName, Color highlightColor)
        {
            AnatomyPartData part = ScriptableObject.CreateInstance<AnatomyPartData>();
            part.partId = id;
            part.displayName = displayName;
            part.shortDescription = description;
            part.longDescription = description;
            part.highlightTargetName = targetName;
            part.highlightColor = highlightColor;
            return part;
        }

        private static List<GuidedStepData> CreateFallbackGuidedSteps(List<AnatomyPartData> parts)
        {
            return new List<GuidedStepData>
            {
                CreateStep(parts, "aorta", "The Aorta", "The aorta is the largest artery and distributes oxygen-rich blood.", HighlightStyle.Pulse),
                CreateStep(parts, "left_ventricle", "Left Ventricle", "This is the strongest chamber and pumps blood to the full body.", HighlightStyle.Glow),
                CreateStep(parts, "right_ventricle", "Right Ventricle", "This chamber pumps blood toward the lungs.", HighlightStyle.Pulse),
                CreateStep(parts, "left_atrium", "Left Atrium", "Receives oxygenated blood returning from lungs.", HighlightStyle.Standard),
                CreateStep(parts, "right_atrium", "Right Atrium", "Receives oxygen-poor blood from the body.", HighlightStyle.Standard),
                CreateStep(parts, "pulmonary_artery", "Pulmonary Artery", "Carries blood from heart to lungs for oxygenation.", HighlightStyle.Glow)
            };
        }

        private static GuidedStepData CreateStep(List<AnatomyPartData> parts, string id, string title, string explanation, HighlightStyle style)
        {
            GuidedStepData step = new GuidedStepData();
            step.targetPart = parts.Find(p => p.partId == id);
            step.stepTitle = title;
            step.explanation = explanation;
            step.attentionHint = "Tap to inspect this structure";
            step.highlightStyle = style;
            step.dimOtherParts = true;
            return step;
        }

        private static List<QuizItemData> CreateFallbackQuizItems(List<AnatomyPartData> parts)
        {
            return new List<QuizItemData>
            {
                CreateQuiz(parts, "left_ventricle", "Tap the left ventricle."),
                CreateQuiz(parts, "aorta", "Identify the aorta."),
                CreateQuiz(parts, "right_atrium", "Select the right atrium."),
                CreateQuiz(parts, "pulmonary_artery", "Where does blood leave toward the lungs?"),
                CreateQuiz(parts, "left_atrium", "Tap the chamber that receives blood from the lungs.")
            };
        }

        private static QuizItemData CreateQuiz(List<AnatomyPartData> parts, string id, string prompt)
        {
            QuizItemData item = new QuizItemData();
            item.questionPrompt = prompt;
            item.correctPart = parts.Find(p => p.partId == id);
            item.correctFeedback = "Correct!";
            item.incorrectFeedback = "Try again.";
            item.explanationAfterAnswer = item.correctPart != null ? item.correctPart.shortDescription : string.Empty;
            return item;
        }
    }
}
