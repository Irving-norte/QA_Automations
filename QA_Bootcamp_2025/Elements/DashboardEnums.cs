using aUI.Automation.Enums;

namespace QA_Bootcamp_2025.Elements
{
    public class DashboardEnums
    {
        public enum DashboardElements
        {
            [EleType(AttributeType.XPATH)][EleValue("//table[@class='idfx-table table-striped full-width-table']")] DashboardContainer,
            [EleType(AttributeType.XPATH)][EleValue("//span[@class='badge idfx-num-results ng-binding']")] WorkInProgressCounterText,
            [EleType(AttributeType.XPATH)][EleValue("//tr[contains(@ng-repeat,'workInProgress')][last()]")] DashboardLastItem,
            [EleType(AttributeType.XPATH)][EleValue("//tr[contains(@id,'?')]")] DashboardItemDynamic,
            [EleType(AttributeType.XPATH)][EleValue("//tr[contains(@id,'?')]/td[?]")] DashboardItemInformationTextDynamic,
            [EleType(AttributeType.XPATH)][EleValue("//i[contains(@class, 'fa-spinner')]")] ProgressSpinnerBar,
        }
    }
}
