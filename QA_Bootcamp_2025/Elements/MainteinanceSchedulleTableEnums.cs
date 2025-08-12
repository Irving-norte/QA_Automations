using aUI.Automation.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QA_Bootcamp_2025.Elements
{
    public class MainteinanceSchedulleTableEnums
    {
        public enum MainteinanceTableElements
        {
            [EleType(AttributeType.XPATH)][EleValue(
                "//div[@class='drop-schedule']//span[@class='ui-button-icon ui-icon ui-icon-triangle-1-s']")] DropDownArrowMenu,
        }
    }
}
