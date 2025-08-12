using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.HelperObjects;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Setup;
using static QA_Bootcamp_2025.Elements.MainteinanceSchedulleTableEnums;

namespace QA_Bootcamp_2025.Pages
{
    public class MainteinanceSchedulleTablePage : WebComponent
    {
        private WebApp App { get; }
        private ElementDefinition MainteinanceTable { get; }
            
        private ElementDefinition SchedulleOptionList { get; }
        public MainteinanceSchedulleTablePage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;
            MainteinanceTable = new ElementDefinition(MainteinanceTableElements.MainteinanceTable)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.MediumTime
            };
            SchedulleOptionList = new ElementDefinition(MainteinanceTableElements.SchedulleOptionList)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.MediumTime
            };
        }

        public void VerifyMainteinanceTableIsDisplayed()
        {
            ActionResult mainteinanceTableResult = Executioner.WaitForElement(MainteinanceTable);
            SolAssert.True(mainteinanceTableResult.Success, "The Mainteinance Table is displayed.");
        }

        public void SelectSchedulleOption()
        {
            App.FillField(SchedulleOptionList,)
        }

        
    }
}
