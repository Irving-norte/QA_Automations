using aUI.Automation.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QA_Bootcamp_2025.Elements
{
    public class EstimatingEnums
    {
        public enum EstimatingElements
        {
            [EleType(AttributeType.XPATH)][EleValue(
                "//div[@class='quote-estimating-landing']")] EstimatingLanding,
            [EleType(AttributeType.XPATH)][EleValue(
                "//div[@class='motor-multi-mode']//a[@class='current-motor-part-link']")] MotorsPartsLaborLink,
        }
    }
}
