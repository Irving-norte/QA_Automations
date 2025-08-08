using NUnit.Framework;
using QA_Bootcamp_2025.Data;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Objects;
using QA_Bootcamp_2025.Setup;

namespace QA_Bootcamp_2025.Tests.UI
{
    [TestFixture]
    public class VehicleHomePageTests : TestBaseUI
    {
        [Test, Author("José Carlos Belmont")]
        [TestCaseSource(typeof(VehicleHomePageData), nameof(VehicleHomePageData.IsDisplayed))]
        [Category("Smoke")]
        [Property("TestCaseId", "C21579039")]
        public void Vehicle_Home_Page__Is_Displayed(User user, Vehicle vehicle, string keyword)
        {
            App.LoginPage.Login(user);
            App.CreateVehiclePage.VerifyCreateVehiclePageIsDisplayed();
            App.CreateVehiclePage.ClickOnTab();
            App.CreateVehiclePage.FillVehicleThroughDropDowns(vehicle);
            App.CreateVehiclePage.ClickSelectVehicleButton();
            App.VehicleHomePage.VehicleHomePageIsDisplayed(vehicle);
            App.VehicleHomePage.SearchKeyword(keyword);
            App.LoadingPage.WaitLoadingSearchBar();
            App.HeaderPage.ClickOnMenuHeader(HeaderConstants.Home);
            App.VehicleHomePage.VehicleHomePageIsDisplayed(vehicle);
            App.VehicleHomePage.ClickOnQuickHitsTabs(tabToClick);
            App.VehicleHomePage.ClickOnQuickHitsButtons(buttonToClick);
        }
    }
}