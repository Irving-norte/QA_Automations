using Google.Protobuf.WellKnownTypes;
using NUnit.Framework;
using QA_Bootcamp_2025.Data;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Objects;
using QA_Bootcamp_2025.Setup;

namespace QA_Bootcamp_2025.Tests.UI
{
    [TestFixture]
    public class ManteinanceSchedullesTests: TestBaseUI
    {
        [Test, Author("Irving Neria Ortega")]
        [TestCaseSource(typeof(MainteinanceSchedullesData), nameof(VehicleHomePageData.IsDisplayed))]
        [Category("Smoke")]
        [Property("TestCaseId", "C21924")]

        public void Mainteinance_Schedulles__Is_Displayed(User user, Vehicle vehicle)
        {
            App.LoginPage.Login(user);
            App.CreateVehiclePage.VerifyCreateVehiclePageIsDisplayed();
            App.CreateVehiclePage.ClickOnTab(CreateVehicleConstants.VehicleSelection);
            App.CreateVehiclePage.FillVehicleThroughDropDowns(vehicle);
            App.CreateVehiclePage.ClickSelectVehicleButton();
            App.VehicleHomePage.VehicleHomePageIsDisplayed(vehicle);
            App.VehicleHomePage.ClickOnMainteinanceTab();
            App.MainteinanceSchedullePage.VerifyMainteinanceSchedullePanelIsDisplayed();
            App.MainteinanceSchedullePage.ClickOnMainteinanceSchedulleAnchor();


        }
    }
}
