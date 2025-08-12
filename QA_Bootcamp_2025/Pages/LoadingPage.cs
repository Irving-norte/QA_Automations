using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.HelperObjects;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Setup;
using static QA_Bootcamp_2025.Elements.LoadingEnums;

namespace QA_Bootcamp_2025.Pages
{
    public class LoadingPage : WebComponent
    {
        private WebApp App { get; }
        private ElementDefinition SearchingSpinnerBar { get; }
        public LoadingPage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;
            SearchingSpinnerBar = new ElementDefinition(LoadingElements.SearchingSpinnerBar)
            {
                Wait = WaitType.INVISIBILITY,
                MaxWaitSeconds = Const.MediumTime
            };
        }
        public void WaitLoadingSearchBar()
        {
            ActionResult searchingSpinnerBarResult = Executioner.WaitForElement(SearchingSpinnerBar);
            SolAssert.True(searchingSpinnerBarResult.Success, "The searching spinner bar is no longer visible.");
        }
    }
}
