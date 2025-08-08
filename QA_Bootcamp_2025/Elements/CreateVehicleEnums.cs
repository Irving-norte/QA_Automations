using aUI.Automation.Enums;

namespace QA_Bootcamp_2025.Elements
{
    public class CreateVehicleEnums
    {
        public enum CreateVehicleElements
        {
            [EleType(AttributeType.XPATH)][EleValue("//li[contains(.,'VEHICLE SELECTION')]")] VehicleSelectionTab,
            [EleType(AttributeType.XPATH)][EleValue("//select[@id='ddlVehicleYear']")] VehicleYearDropdown,
            [EleType(AttributeType.XPATH)][EleValue("//select[@id='ddlVehicleMake']")] VehicleMakeDropdown,
            [EleType(AttributeType.XPATH)][EleValue("//select[@id='ddlVehicleModel']")] VehicleModelDropdown,
            [EleType(AttributeType.XPATH)][EleValue("//select[@id='ddlVehicleEngine']")] VehicleEngineDropdown,
            [EleType(AttributeType.XPATH)][EleValue("//input[@id='btnSelectVehicle']")] VehicleSelectionButton,
        }
    }
}