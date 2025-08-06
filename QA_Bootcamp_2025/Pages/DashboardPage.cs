using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.HelperObjects;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Elements;
using QA_Bootcamp_2025.Setup;
using static QA_Bootcamp_2025.Elements.DashboardEnums;
using static QA_Bootcamp_2025.Elements.LoadingEnums;

namespace QA_Bootcamp_2025.Pages
{
    public class DashboardPage : WebComponent
    {
        private WebApp App { get; }
        private ElementDefinition DashboardContainer { get; }
        private ElementDefinition WorkInProgressCount { get; }
        private ElementDefinition DashboardLastItem { get; }
        private ElementDefinition ProgressSpinner { get; }
        public DashboardPage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;
            DashboardContainer = new ElementDefinition(DashboardElements.DashboardContainer)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.MediumTime
            };
            WorkInProgressCount = new ElementDefinition(DashboardElements.WorkInProgressCounterText)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.MediumTime
            };
            DashboardLastItem = new ElementDefinition(DashboardElements.DashboardLastItem)
            {
                Wait = WaitType.VISIBILITY
            };
            ProgressSpinner = new ElementDefinition(LoadingElements.ProgressSpinnerBar)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.MediumTime
            };
        }
        public void DashboardPageIsDisplayed()
        {
            App.AssertElementIsDisplayed(DashboardContainer, "The dashboard is displayed.");
            App.WaitForLoadingElement(ProgressSpinner);
        }
    }
}