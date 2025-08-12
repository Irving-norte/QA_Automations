using aUI.Automation.Enums;

namespace QA_Bootcamp_2025.Elements
{
    public class MainteinanceSchedullesEnums
    {
        public enum MainteinanceSchedullesElements
        {
            [EleType(AttributeType.XPATH)][EleValue(
                "//div[@class='empty-panel-body']//a[text()='Maintenance Schedules']")] MainteinanceSchedulleAnchor,
            [EleType(AttributeType.XPATH)][EleValue("//div[@class='empty-panel-body']")] MainteinanceSchedullePanel,
        }
    }
}
