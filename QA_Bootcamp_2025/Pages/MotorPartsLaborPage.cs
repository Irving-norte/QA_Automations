using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.HelperObjects;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Setup;
using static QA_Bootcamp_2025.Elements.MotorPartsLaborEnums;
namespace QA_Bootcamp_2025.Pages
{
    public class MotorPartsLaborPage : WebComponent
    {
        private WebApp App { get; }
        private ElementDefinition TreeBodyFrame { get; }
        private ElementDefinition BodyPanels { get; }
        private ElementDefinition DoorSystems { get; }
        public MotorPartsLaborPage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;
            TreeBodyFrame = new ElementDefinition(MotorPartsLaborElements.TreeBodyFrame)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.MediumTime
            };
            BodyPanels = new ElementDefinition(MotorPartsLaborElements.BodyPanels)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.MediumTime
            };
            DoorSystems = new ElementDefinition(MotorPartsLaborElements.DoorSystems)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.MediumTime
            };

        }

        public void VerifyMotorPartsLaborPageIsDisplayed()
        {
            ActionResult actionResult = Executioner.WaitForElement(TreeBodyFrame);
            SolAssert.True(actionResult.Success, "The Motor Parts & Labor page is displayed.");
        }

        public void ClickOnBodyFrame()
        {
            ActionResult actionResult = Executioner.Click(TreeBodyFrame);
            SolAssert.True(actionResult.Success, "The Alternator option was clicked.");
        }

        public void ClickOnBodyPanels()
        {
            ActionResult actionResult = Executioner.Click(BodyPanels);
            SolAssert.True(actionResult.Success, "The Body Panels option was clicked.");
        }

        public void ClickOnDoorSystems()
        {
            ActionResult actionResult = Executioner.Click(DoorSystems);
            SolAssert.True(actionResult.Success, "The Door Systems option was clicked.");
        }
    }
}
