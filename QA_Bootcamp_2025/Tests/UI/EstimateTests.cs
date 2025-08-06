using NUnit.Framework;
using QA_Bootcamp_2025.Data;
using QA_Bootcamp_2025.Objects;
using QA_Bootcamp_2025.Setup;

namespace QA_Bootcamp_2025.Tests.UI
{
    [TestFixture]
    class EstimateTests : TestBaseUI
    {
        [Test, Author("José Carlos Belmont")]
        [TestCaseSource(typeof(EstimateData), nameof(EstimateData.CreateNewEstimate))]
        [Category("Smoke")]
        [Property("TestCaseId", "C16456599")]
        public void Estimate__Create_New_Estimate(User user)
        {
            App.LoginPage.Login(user);
            App.HeaderPage.Logout();
        }
    }
}
