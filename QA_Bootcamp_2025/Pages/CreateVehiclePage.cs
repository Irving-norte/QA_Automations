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
        private ElementDefinition VehicleSelectionButton {  get; }
        public CreateVehiclePage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;
            VehicleSelectionButton = new ElementDefinition(CreateVehicleElements.VehicleSelectionButton)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.NormalTime
            };
        }
        public void VerifyCreateVehiclePageIsDisplayed()
        {
            var myOpenFixTabEd = 
                EnumUtils.DynamicToElementDefinition(CreateVehicleElements.VehicleSelectionTabDynamic, CreateVehicleConstants.MyOpenFixes);
            ActionResult myOpenFixTabResult = Executioner.WaitForElement(myOpenFixTabEd);
            SolAssert.True(myOpenFixTabResult.Success, "The Create Vehicle Page is displayed.");
        }
        public void ClickOnTab(string tabToClick)
        {
            var vehicleSelectionTabEd = EnumUtils.DynamicToElementDefinition(CreateVehicleElements.VehicleSelectionTabDynamic, tabToClick);
            vehicleSelectionTabEd.Wait = WaitType.VISIBILITY;
            vehicleSelectionTabEd.MaxWaitSeconds = Const.NormalTime;
            ActionResult vehicleSelectionTabResult = Executioner.WaitForElement(vehicleSelectionTabEd);
            SolAssert.True(vehicleSelectionTabResult.Success, $"The vehicle selection tab {tabToClick} is displayed.");
            ActionResult vehicleSelectionTabClickResult = Executioner.Click(vehicleSelectionTabEd);
            SolAssert.True(vehicleSelectionTabClickResult.Success, $"The vehicle selection tab {tabToClick} was clicked succesfully.");
        }
        public void FillVehicleThroughDropDowns(Vehicle vehicle)
        {
            var dropdownValues = new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>(CreateVehicleConstants.Year, vehicle.Year),
                new KeyValuePair<string, string>(CreateVehicleConstants.Make, vehicle.Make),
                new KeyValuePair<string, string>(CreateVehicleConstants.Model, vehicle.Model),
                new KeyValuePair<string, string>(CreateVehicleConstants.Engine, vehicle.Engine)
            };

            foreach(var dropdownValue in dropdownValues)
            {
                var dropdownEd = 
                    EnumUtils.DynamicToElementDefinition(CreateVehicleElements.VehicleSelectionDropdownDynamic, dropdownValue.Key);
                dropdownEd.Wait = WaitType.CLICKABLE;
                dropdownEd.MaxWaitSeconds = Const.MediumTime;
                App.FillField(dropdownEd, dropdownValue.Value, isDropDown: true);
            }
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