using aUI.Automation.Enums;

namespace QA_Bootcamp_2025.Elements
{
    public class HeaderEnums
    {
        public enum HeaderElements
        {
            [EleType(AttributeType.XPATH)][EleValue("//a[@title='?'] | //span[text()='?']")] MenuItemDynamic,
            [EleType(AttributeType.XPATH)][EleValue("//li[@role='presentation']//a[text()='?']")] ActiveButtonDynamic,
            [EleType(AttributeType.XPATH)][EleValue("//nav//ul[contains(@class,'hidden-xs')]//a[@title='?']")] IconButtonDynamic,
            [EleType(AttributeType.XPATH)][EleValue("//div[contains(@class,'menu-item')]//*[text()='?']")] HeaderItemDynamic,
        }
    }
}
