using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.HelperObjects;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Objects;
using QA_Bootcamp_2025.Setup;
using System.Security.Cryptography.X509Certificates;
using static QA_Bootcamp_2025.Elements.MotorPartsLaborEnums;
namespace QA_Bootcamp_2025.Pages
{
    public class MotorPartsLaborPage : WebComponent
    {
        private WebApp App { get; }

        private ElementDefinition FrontDoorImage { get; }
        private ElementDefinition HandleOutsideItem { get; }

        private ElementDefinition MuiBotton02 { get; }
        private ElementDefinition MuiBotton { get; }
        private ElementDefinition LogoutTab { get; }
        public MotorPartsLaborPage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;

            FrontDoorImage = new ElementDefinition(MotorPartsLaborElements.FrontDoorImage)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.NormalTime
            };
            HandleOutsideItem = new ElementDefinition(MotorPartsLaborElements.HandleOutsideItem)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.NormalTime
            };
            MuiBotton = new ElementDefinition(MotorPartsLaborElements.MuiBotton)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.NormalTime
            };
            MuiBotton02 = new ElementDefinition(MotorPartsLaborElements.MuiBotton02)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.NormalTime
            };
            LogoutTab = new ElementDefinition(MotorPartsLaborElements.LogoutTab)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.MediumTime
            };

        }

        public void ClickOnLinkTree(PartsLaborPaths laborPaths)
        {
            var pathsValues = new List<string>()
            {
                laborPaths.Path1,
                laborPaths.Path2,
                laborPaths.Path3,
                laborPaths.Path4
            };

            foreach (var path in pathsValues)
            {
                var treeBodyFrameEd = EnumUtils.DynamicToElementDefinition(MotorPartsLaborElements.DynamicTreeLink, path);
                treeBodyFrameEd.Wait = WaitType.CLICKABLE;
                treeBodyFrameEd.MaxWaitSeconds = Const.NormalTime;
                ActionResult treeBodyFrameResult = Executioner.WaitForElement(treeBodyFrameEd);
                SolAssert.True(treeBodyFrameResult.Success, $"The {path} is displayed.");
                ActionResult treeBodyFrameClickResult = Executioner.Click(treeBodyFrameEd);
                SolAssert.True(treeBodyFrameClickResult.Success, $"The {path} was clicked succesfully.");
            }
        }

        public void ClickOnFrontDoorImage()
        {
            ActionResult frontDoorImageResult = Executioner.WaitForElement(FrontDoorImage);
            SolAssert.True(frontDoorImageResult.Success, "The Front Door Image is displayed.");

            ActionResult frontDoorImageClickResult = Executioner.Click(FrontDoorImage);
            SolAssert.True(frontDoorImageClickResult.Success, "The Front Door Image was clicked succesfully.");
        }

        public void ClickOnHandleOutsideItem()
        {
            ActionResult handleOutsideItemResult = Executioner.WaitForElement(HandleOutsideItem);
            SolAssert.True(handleOutsideItemResult.Success, "The Handle Outside Item is displayed.");

            ActionResult handleOutsideItemClickResult = Executioner.Click(HandleOutsideItem);
            SolAssert.True(handleOutsideItemClickResult.Success, "The Handle Outside Item was clicked succesfully.");
        }
        public void ClickOnMuiBotton()
        {
            ActionResult muiBottonResult = Executioner.WaitForElement(MuiBotton);
            SolAssert.True(muiBottonResult.Success, "The Mui Botton is displayed.");
            ActionResult muiBottonClickResult = Executioner.Click(MuiBotton);
            SolAssert.True(muiBottonClickResult.Success, "The Mui Botton was clicked succesfully.");
        }

        public void ClickOnMuiBotton02()
        {
            ActionResult muiBotton02Result = Executioner.WaitForElement(MuiBotton02);
            SolAssert.True(muiBotton02Result.Success, "The Mui Botton 02 is displayed.");
            ActionResult muiBotton02ClickResult = Executioner.Click(MuiBotton02);
            SolAssert.True(muiBotton02ClickResult.Success, "The Mui Botton 02 was clicked succesfully.");
        }

        public void Logout()
        {
            ActionResult logoutTabResult = Executioner.WaitForElement(LogoutTab);
            SolAssert.True(logoutTabResult.Success, "The Logout Tab is displayed.");
            ActionResult logoutTabClickResult = Executioner.Click(LogoutTab);
            SolAssert.True(logoutTabClickResult.Success, "The Logout Tab was clicked succesfully.");
            
        }
    }
}
