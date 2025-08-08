using aUI.Automation.Enums;

namespace QA_Bootcamp_2025.Elements
{
    public class LoadingEnums
    {
        public enum LoadingElements
        {
            [EleType(AttributeType.XPATH)][EleValue("//i[contains(@class, 'fa-spinner')]")] ProgressSpinnerBar,
            [EleType(AttributeType.XPATH)]
            [EleValue("//div[text()='Searching...']")] SearchingSpinnerBar,
        }
    }
}