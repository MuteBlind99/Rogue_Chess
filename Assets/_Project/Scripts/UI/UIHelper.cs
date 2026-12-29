using UnityEngine.UIElements;

namespace Chess.UI
{
    /// <summary>Petites méthodes partagées par tous les écrans.</summary>
    public static class UIHelper
    {
        public static void SetVisible(VisualElement element, bool visible)
        {
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}