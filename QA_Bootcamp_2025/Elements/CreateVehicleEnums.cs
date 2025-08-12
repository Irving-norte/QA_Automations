using aUI.Automation.Enums;

namespace QA_Bootcamp_2025.Elements
{
    public class CreateVehicleEnums
    {
        public enum CreateVehicleElements
        {
            [EleType(AttributeType.XPATH)][EleValue("//li[contains(.,'?')]")] VehicleSelectionTabDynamic,
            [EleType(AttributeType.XPATH)][EleValue("//select[@id='ddlVehicle?' and count(option) >1]")] VehicleSelectionDropdownDynamic,
            [EleType(AttributeType.XPATH)][EleValue("//input[@id='btnSelectVehicle']")] VehicleSelectionButton,
        }
    }
}