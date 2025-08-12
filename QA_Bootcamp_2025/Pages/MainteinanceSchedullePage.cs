using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.HelperObjects;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Setup;
using static QA_Bootcamp_2025.Elements.MainteinanceSchedullesEnums;

namespace QA_Bootcamp_2025.Pages
{
    public class MainteinanceSchedullePage : WebComponent
    {
        private WebApp App { get; }
        
        private ElementDefinition MainteinanceSchedulleAnchor { get; }
        private ElementDefinition MainteinanceSchedullePanel { get; }

        public MainteinanceSchedullePage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;
            MainteinanceSchedullePanel = new ElementDefinition(MainteinanceSchedullesElements.MainteinanceSchedullePanel)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.MediumTime
            };
            MainteinanceSchedulleAnchor = new ElementDefinition(MainteinanceSchedullesElements.MainteinanceSchedulleAnchor)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.MediumTime
            };
        }
        public void VerifyMainteinanceSchedullePanelIsDisplayed()
        {
            ActionResult mainteinanceSchedullePanelResult = Executioner.WaitForElement(MainteinanceSchedullePanel);
            SolAssert.True(mainteinanceSchedullePanelResult.Success, "The Mainteinance Schedulle panel is displayed.");
        }


        public void ClickOnMainteinanceSchedulleAnchor()
        {
            ActionResult mainteinanceSchedulleAnchorResult = Executioner.WaitForElement(MainteinanceSchedulleAnchor);
            SolAssert.True(mainteinanceSchedulleAnchorResult.Success, "The Mainteinance Schedulle anchor is displayed.");

            ActionResult mainteinanceSchedulleAnchorClickResult = Executioner.Click(MainteinanceSchedulleAnchor);
            SolAssert.True(mainteinanceSchedulleAnchorClickResult.Success, "The Mainteinance Schedulle anchor was clicked successfully.");
            Executioner.Pause(Const.LongTime);
        }
    }
}
