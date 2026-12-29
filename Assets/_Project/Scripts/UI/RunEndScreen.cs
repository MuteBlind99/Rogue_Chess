using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Chess.UI
{
    /// <summary>Affiche le résultat de la run et signale le clic sur « Nouvelle run ».</summary>
    [RequireComponent(typeof(PanelRenderer))]
    public class RunEndScreen : MonoBehaviour
    {
        // Action sans <...> : on prévient, sans rien transmettre.
        public event Action NewRunRequested;

        private PanelRenderer _panel;
        private VisualElement _screen;
        private Label _title;
        private Label _details;
        private Button _newRun;

        private void OnEnable()
        {
            _panel = GetComponent<PanelRenderer>();
            _panel.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnDisable()
        {
            _panel.UnregisterUIReloadCallback(OnUIReload);
        }

        // Mêmes paramètres que dans ton RewardScreen (avec ou sans "int version").
        private void OnUIReload(PanelRenderer panel, VisualElement root, int version)
        {
            _screen = root.Q<VisualElement>("end-screen");
            _title = root.Q<Label>("end-title");
            _details = root.Q<Label>("end-details");
            _newRun = root.Q<Button>("new-run");

            _newRun.clicked -= OnNewRunClicked;
            _newRun.clicked += OnNewRunClicked;

            Hide();
        }

        /// <param name="combatNumber">Le numéro à afficher, à partir de 1.</param>
        public void Show(bool won, int combatNumber, int totalCombats)
        {
            _title.text = won ? "Run gagnée !" : "Run perdue";
            _details.text = won
                ? $"{totalCombats} combats remportés"
                : $"Perdue au combat {combatNumber} / {totalCombats}";

            UIHelper.SetVisible(_screen, true);
        }

        public void Hide()
        {
            UIHelper.SetVisible(_screen, false);
        }

        private void OnNewRunClicked()
        {
            NewRunRequested?.Invoke();
        }
    }
}