using NUnit.Framework;
using QA_Bootcamp_2025.Instances;
namespace QA_Bootcamp_2025.Data
{
    public class MainteinanceSchedullesData
    {
        public static IEnumerable<TestCaseData> IsDisplayed()
        {
            var user = UserInstances.User30;
            var vehicle = VehicleInstances.V2024SaturnIon2;
            var page2 = MainteinanceTableInstances.Page02;
            var page1 = MainteinanceTableInstances.Page01;
            yield return new TestCaseData(user, vehicle, page2, page1)
                .SetName("Mainteinance_Schedulles__Is_Displayed")
                .SetDescription("This test case covers that the mainteinance schedulles table in " +
                "Primary Driving IN Dusty Conditions is diplayed correctly")
                .SetProperty("TestCaseId", "C21924");
        }
    }
}
