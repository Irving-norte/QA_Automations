using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.HelperObjects;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Objects;
using QA_Bootcamp_2025.Setup;
using static QA_Bootcamp_2025.Elements.MainteinanceSchedullesEnums;
using static QA_Bootcamp_2025.Elements.VehicleHomePageEnums;

namespace QA_Bootcamp_2025.Pages
{
    public class VehicleHomePage : WebComponent
    {
        private WebApp App { get; }
        private ElementDefinition VehicleInfoLabel { get; }
        private ElementDefinition KeywordCodeInput { get; }
        private ElementDefinition SearchAllButton { get; }
        public ElementDefinition MainteinanceTab { get; }

        private ElementDefinition EstimatingTab { get; }
        public VehicleHomePage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;
            MainteinanceTab = new ElementDefinition(VehicleHomePageElments.MainteinanceTab)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.LongTime
            };
            VehicleInfoLabel = new ElementDefinition(VehicleHomePageElments.VehicleInfoLabel)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.NormalTime
            };
            KeywordCodeInput = new ElementDefinition(VehicleHomePageElments.KeywordCodeInput)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.NormalTime
            };
            SearchAllButton = new ElementDefinition(VehicleHomePageElments.SearchAllButton)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.NormalTime
            };
            EstimatingTab = new ElementDefinition(VehicleHomePageElments.EstimatingTab)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.NormalTime
            };
        }
        public void VehicleHomePageIsDisplayed(Vehicle vehicle)
        {
            ActionResult vehicleInfoLabelResult = Executioner.WaitForElement(VehicleInfoLabel);
            SolAssert.True(vehicleInfoLabelResult.Success, "The vehicle label is displayed.");
            var vehicleCurrentText = vehicleInfoLabelResult.JSWebElement.Text;
            var vehicleExpectedText = $"{vehicle.Year} {vehicle.Make} {vehicle.Model} {vehicle.Engine}";
            SolAssert.TextContains(vehicleCurrentText, vehicleExpectedText);
        }
        public void SearchKeyword(string keyword)
        {
            ActionResult keywordInputResult = Executioner.WaitForElement(KeywordCodeInput);
            SolAssert.True(keywordInputResult.Success, "The keyword input is displayed.");
            KeywordCodeInput.DesiredValue = keyword;
            KeywordCodeInput.VerifyChange = true;
            keywordInputResult = Executioner.EnterText(KeywordCodeInput);
            SolAssert.True(keywordInputResult.Success, "The keyword field was filled successfully.");
            ActionResult searchAllButtonResult = Executioner.WaitForElement(SearchAllButton);
            SolAssert.True(searchAllButtonResult.Success, "The search all button is displayed.");
            ActionResult searchAllButtonClickResult = Executioner.Click(SearchAllButton);
            SolAssert.True(searchAllButtonClickResult.Success, "The search all button was clicked successfully.");
        }
        public void ClickOnMainteinanceTab()
        {
            ActionResult mainteinanceSchedulleTabResult = Executioner.WaitForElement(MainteinanceTab);
            SolAssert.True(mainteinanceSchedulleTabResult.Success, "The Mainteinance Schedulle tab is displayed.");

            ActionResult mainteinanceSchedulleTabClickResult = Executioner.Click(MainteinanceTab);
            SolAssert.True(mainteinanceSchedulleTabClickResult.Success, "The Mainteinance Schedulle tab was clicked successfully.");

        }
        public void ClickOnEstimatingTab()
        {
            ActionResult estimatingTabResult = Executioner.WaitForElement(EstimatingTab);
            SolAssert.True(estimatingTabResult.Success, "The Estimating tab is displayed.");

            ActionResult estimatingTabClickResult = Executioner.Click(EstimatingTab);
            SolAssert.True(estimatingTabClickResult.Success, "The Estimating tab was clicked successfully.");
        }

    }
}