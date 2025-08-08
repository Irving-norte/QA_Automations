using aUI.Automation.Enums;

namespace QA_Bootcamp_2025.Elements
{
    public class CreateVehicleEnums
    {
        public enum CreateVehicleElements
        {
            [EleType(AttributeType.XPATH)][EleValue("//li[contains(.,'VEHICLE SELECTION')]")] VehicleSelectionTab,
            [EleType(AttributeType.XPATH)][EleValue("//select[@id='ddlVehicle?']")] VehicleSelectionDropdownDynamic,
            [EleType(AttributeType.XPATH)][EleValue("//input[@id='btnSelectVehicle']")] VehicleSelectionButton,
        }
    }
}