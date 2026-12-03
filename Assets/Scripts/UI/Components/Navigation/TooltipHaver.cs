using UnityEngine;

namespace Balltallion.UI.Components.Navigation
{
    public class TooltipHaver : MonoBehaviour
    {
        [SerializeField] private string title;
        [SerializeField, TextArea(2, 5)] private string description;

        public string GetTitle() => title;
        public string GetDescription() => description;
        public void SetTitle(string newTitle) => title = newTitle;
        public void SetDescription(string newDescription) => description = newDescription;
    }
}
