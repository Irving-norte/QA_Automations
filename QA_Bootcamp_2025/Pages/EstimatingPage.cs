using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.HelperObjects;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Setup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static QA_Bootcamp_2025.Elements.EstimatingEnums;

namespace QA_Bootcamp_2025.Pages
{
    public class EstimatingPage : WebComponent
    {
        private WebApp App { get; }

        private ElementDefinition EstimatingLanding { get; }
        private ElementDefinition MotorsPartsLaborLink { get; }

        public EstimatingPage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;
            EstimatingLanding = new ElementDefinition(EstimatingElements.EstimatingLanding)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.NormalTime
            };
            MotorsPartsLaborLink = new ElementDefinition(EstimatingElements.MotorsPartsLaborLink)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.NormalTime
            };
        }

        public void VerifyEstimatingPageIsDisplayed()
        {
            ActionResult estimatingLandingResult = Executioner.WaitForElement(EstimatingLanding);
            SolAssert.True(estimatingLandingResult.Success, "The Estimating Page is displayed.");
        }

        public void ClickOnMotorsPartsLaborLink()
        {
            ActionResult motorsPartsLaborLinkResult = Executioner.WaitForElement(MotorsPartsLaborLink);
            SolAssert.True(motorsPartsLaborLinkResult.Success, "The Motors Parts Labor link is displayed.");
            
            ActionResult clickResult = Executioner.Click(MotorsPartsLaborLink);
            SolAssert.True(clickResult.Success, "The Motors Parts Labor link was clicked successfully.");
        }
    }
}
