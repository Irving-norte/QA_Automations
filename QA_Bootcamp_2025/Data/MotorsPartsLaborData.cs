using NUnit.Framework;
using QA_Bootcamp_2025.Instances;
using System;
namespace QA_Bootcamp_2025.Data
{
    public class MotorsPartsLaborData
    {
        public static IEnumerable<TestCaseData> IsDisplayed()
        {
            var user = UserInstances.User30;
            var vehicle = VehicleInstances.V2024SaturnIon2;
            var paths = PartsLaborPathsInstances.PartsLaborPaths;
            yield return new TestCaseData(user, vehicle, paths)
                    .SetName("Motors_Parts_Labor__Is_Displayed")
                    .SetDescription("This test case covers that parts and labels are display correctly")
                    .SetProperty("TestCaseId", "C26284480");
        }
    }
}
