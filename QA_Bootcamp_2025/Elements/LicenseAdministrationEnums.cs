using aUI.Automation.Enums;

namespace QA_Bootcamp_2025.Elements
{
    public class LicenseAdministrationEnums
    {
        public enum LicenseAdministrationElements
        {
            [EleType(AttributeType.XPATH)][EleValue("//div[@class='license-table']")] LicenseAdministratorTable,
            [EleType(AttributeType.ID)][EleValue("select-all-checkboxes")] SelectAllLicensesCheckBox,
            [EleType(AttributeType.XPATH)][EleValue("//input[@id='bt-update' and not(@disabled)]")] UpdateLicensesButton,
            [EleType(AttributeType.XPATH)][EleValue("//div[contains(@class,'released-license-count')]")] ReleasedLiceseCountText,
            [EleType(AttributeType.XPATH)][EleValue("//input[@id='bt-done']")] LicenseAdministratorDoneButton,
        }
    }
}