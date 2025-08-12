using aUI.Automation.Enums;

namespace QA_Bootcamp_2025.Elements
{
    public class VehicleHomePageEnums
    {
        public enum VehicleHomePageElments
        {
            [EleType(AttributeType.XPATH)][EleValue("//td[@class='vehicle-info']")] VehicleInfoLabel,
            [EleType(AttributeType.XPATH)][EleValue("//input[@id='tb-search-box']")] KeywordCodeInput,
            [EleType(AttributeType.XPATH)][EleValue("//input[@id='bt-search']")] SearchAllButton,
            [EleType(AttributeType.XPATH)][EleValue("//a[text()='MAINTENANCE']")] MainteinanceTab,
        }
    }
}