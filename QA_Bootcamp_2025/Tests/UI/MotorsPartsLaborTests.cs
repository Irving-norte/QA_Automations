using NUnit.Framework;
using QA_Bootcamp_2025.Data;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Objects;
using QA_Bootcamp_2025.Setup;
namespace QA_Bootcamp_2025.Tests.UI
{
    [TestFixture]
    public class MotorsPartsLaborTests : TestBaseUI
    {
        [Test, Author("Irving Neria Ortega")]
        [TestCaseSource(typeof(MotorsPartsLaborData), nameof(MotorsPartsLaborData.IsDisplayed))]
        [Category("Smoke")]
        [Property("TestCaseId", "C26284480")]

        public void Motors_Parts_Labor__Is_Displayed(User user, Vehicle vehicle, PartsLaborPaths paths)
        {
            App.LoginPage.Login(user);
            App.CreateVehiclePage.VerifyCreateVehiclePageIsDisplayed();
            App.CreateVehiclePage.ClickOnTab(CreateVehicleConstants.VehicleSelection);
            App.CreateVehiclePage.FillVehicleThroughDropDowns(vehicle);
            App.CreateVehiclePage.ClickSelectVehicleButton();
            App.VehicleHomePage.VehicleHomePageIsDisplayed(vehicle);
            App.VehicleHomePage.ClickOnEstimatingTab();
            App.EstimatingPage.VerifyEstimatingPageIsDisplayed();
            App.EstimatingPage.ClickOnMotorsPartsLaborLink();
            App.MotorPartsLaborPage.ClickOnLinkTree(paths);
            App.MotorPartsLaborPage.ClickOnFrontDoorImage();
            App.MotorPartsLaborPage.ClickOnHandleOutsideItem();
            App.MotorPartsLaborPage.ClickOnMuiBotton();
            App.MotorPartsLaborPage.ClickOnMuiBotton02();
            App.MotorPartsLaborPage.Logout();
        }

    }
}
