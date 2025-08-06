using NUnit.Framework;
using QA_Bootcamp_2025.Instances;

namespace QA_Bootcamp_2025.Data
{
    public class EstimateData
    {
        public static IEnumerable<TestCaseData> CreateNewEstimate()
        {
            yield return new TestCaseData(UserInstances.LandigPageUser)
                    .SetName("Estimate__Create_New_Estimate")
                    .SetDescription("This test case covers the correct functionality of the creation of a new estimating.")
                    .SetProperty("TestCaseId", "C16456599");
        }
    }
}
