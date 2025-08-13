using NUnit.Framework;
using QA_Bootcamp_2025.Instances;

namespace QA_Bootcamp_2025.Data
{
    public class VehicleHomePageData
    {
        public static IEnumerable<TestCaseData> IsDisplayed()
        {
            var user = UserInstances.User30;
            var vehicle = VehicleInstances.V2016VolvoXc90;
            
            var keyword = "Brakes";
            yield return new TestCaseData(user, vehicle, keyword)
                    .SetName("Vehicle_Home_Page__Is_Displayed")
                    .SetDescription("This test case covers that the vehicle home page is displayed correctly.")
                    .SetProperty("TestCaseId", "C21579039");
        }
    }
}