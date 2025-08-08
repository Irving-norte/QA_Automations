using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.HelperObjects;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Objects;
using QA_Bootcamp_2025.Setup;
using static QA_Bootcamp_2025.Elements.CreateVehicleEnums;

namespace QA_Bootcamp_2025.Pages
{
    public class CreateVehiclePage : WebComponent
    {
        private WebApp App { get; }
        private ElementDefinition VehicleSelectionTab { get; }
        private ElementDefinition VehicleYearDropdown {  get; }
        private ElementDefinition VehicleMakeDropdown {  get; }
        private ElementDefinition VehicleModelDropdown {  get; }
        private ElementDefinition VehicleEngineDropdown {  get; }
        private ElementDefinition VehicleSelectionButton {  get; }
        public CreateVehiclePage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;
            VehicleSelectionTab = new ElementDefinition(CreateVehicleElements.VehicleSelectionTab)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.MediumTime
            };
            VehicleYearDropdown = new ElementDefinition(CreateVehicleElements.VehicleYearDropdown)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.NormalTime
            };
            VehicleMakeDropdown = new ElementDefinition(CreateVehicleElements.VehicleMakeDropdown)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.NormalTime
            };
            VehicleModelDropdown = new ElementDefinition(CreateVehicleElements.VehicleModelDropdown)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.NormalTime
            };
            VehicleEngineDropdown = new ElementDefinition(CreateVehicleElements.VehicleEngineDropdown)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.NormalTime
            };
            VehicleSelectionButton = new ElementDefinition(CreateVehicleElements.VehicleSelectionButton)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.NormalTime
            };
        }
        public void VerifyCreateVehiclePageIsDisplayed()
        {
            ActionResult vehicleSelectionTabResult = Executioner.WaitForElement(VehicleSelectionTab);
            SolAssert.True(vehicleSelectionTabResult.Success, "The Create Vehicle Page is displayed.");
        }
        public void ClickOnTab()
        {
            ActionResult vehicleSelectionTabResult = Executioner.WaitForElement(VehicleSelectionTab);
            SolAssert.True(vehicleSelectionTabResult.Success, "The vehicle selection tab is displayed.");
            ActionResult vehicleSelectionTabClickResult = Executioner.Click(VehicleSelectionTab);
            SolAssert.True(vehicleSelectionTabClickResult.Success, "The vehicle selection tab was clicked succesfully.");
        }
        public void FillVehicleThroughDropDowns(Vehicle vehicle)
        {
            VehicleYearDropdown.DesiredValue = vehicle.Year;
            VehicleYearDropdown.VerifyChange = true;
            ActionResult vehicleYearDropdownResult = Executioner.SelectDropdown(VehicleYearDropdown);
            SolAssert.True(vehicleYearDropdownResult.Success, "The field was filled successfully");

            VehicleMakeDropdown.DesiredValue = vehicle.Make;
            VehicleMakeDropdown.VerifyChange = true;
            ActionResult vehicleMakeDropdownResult = Executioner.SelectDropdown(VehicleMakeDropdown);
            SolAssert.True(vehicleMakeDropdownResult.Success, "The field was filled successfully");

            VehicleModelDropdown.DesiredValue = vehicle.Model;
            VehicleModelDropdown.VerifyChange = true;
            ActionResult vehicleModelDropdownResult = Executioner.SelectDropdown(VehicleModelDropdown);
            SolAssert.True(vehicleModelDropdownResult.Success, "The field was filled successfully");

            VehicleEngineDropdown.DesiredValue = vehicle.Engine;
            VehicleEngineDropdown.VerifyChange = true;
            ActionResult vehicleEngineDropdownResult = Executioner.SelectDropdown(VehicleEngineDropdown);
            SolAssert.True(vehicleEngineDropdownResult.Success, "The field was filled successfully");
        }
        public void ClickSelectVehicleButton()
        {
            ActionResult vehicleSelectionButtonResult = Executioner.WaitForElement(VehicleSelectionButton);
            SolAssert.True(vehicleSelectionButtonResult.Success, "The vehicle selection button is displayed.");
            ActionResult vehicleSelectionButtonClickResult = Executioner.Click(VehicleSelectionButton);
            SolAssert.True(vehicleSelectionButtonResult.Success, "The vehicle selection was clicked.");
        }
    }
}