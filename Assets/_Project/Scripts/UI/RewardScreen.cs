using System;
using System.Collections.Generic;
using Chess.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace Chess.UI
{
    /// <summary>
    /// Affiche les récompenses et signale l'option cliquée.
    /// Il ne connaît pas la run : il prévient, et RunController décide.
    /// </summary>
    [RequireComponent(typeof(PanelRenderer))]
    public class RewardScreen : MonoBehaviour
    {
        // Déclenché avec l'indice de l'option cliquée (0 ou 1).
        public event Action<int> OptionChosen;

        private PanelRenderer _panel;
        private VisualElement _screen;
        private VisualElement _placementHint;
        private Button _option0;
        private Button _option1;

        private void OnEnable()
        {
            _panel = GetComponent<PanelRenderer>();
            _panel.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnDisable()
        {
            _panel.UnregisterUIReloadCallback(OnUIReload);
        }

        // Appelée par Unity quand l'interface est chargée (parfois plusieurs fois).
        // Unity 6.5 : si le compilateur refuse, supprime "int version".
        private void OnUIReload(PanelRenderer panel, VisualElement root, int version)
        {
            _screen = root.Q<VisualElement>("reward-screen");
            _placementHint = root.Q<VisualElement>("placement-hint");
            _option0 = root.Q<Button>("option-0");
            _option1 = root.Q<Button>("option-1");

            // "-=" avant "+=" : jamais deux abonnements sur le même bouton.
            _option0.clicked -= OnOption0Clicked;
            _option0.clicked += OnOption0Clicked;
            _option1.clicked -= OnOption1Clicked;
            _option1.clicked += OnOption1Clicked;

            Hide();
        }

        public void Show(IReadOnlyList<PieceDefinition> options)
        {
            FillButton(_option0, options, 0);
            FillButton(_option1, options, 1);

            SetVisible(_screen, true);
            SetVisible(_placementHint, false);
        }

        public void ShowPlacementHint()
        {
            SetVisible(_screen, false);
            SetVisible(_placementHint, true);
        }

        public void Hide()
        {
            SetVisible(_screen, false);
            SetVisible(_placementHint, false);
        }

        private void OnOption0Clicked()
        {
            OptionChosen?.Invoke(0);
        }

        private void OnOption1Clicked()
        {
            OptionChosen?.Invoke(1);
        }

        // Écrit le nom de la pièce, ou cache le bouton s'il n'y a pas assez d'options.
        private static void FillButton(Button button, IReadOnlyList<PieceDefinition> options, int index)
        {
            bool exists = index < options.Count;
            SetVisible(button, exists);

            // Pas d'option pour ce bouton : rien à écrire.
            if (!exists)
                return;

            PieceDefinition definition = options[index];
            string text = definition.Name;

            // Une ligne par compétence. Sans compétence, la boucle ne fait rien.
            foreach (Ability ability in definition.Abilities)
                text += "\n" + ability.Name;

            button.text = text;
        }

        private static void SetVisible(VisualElement element, bool visible)
        {
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}