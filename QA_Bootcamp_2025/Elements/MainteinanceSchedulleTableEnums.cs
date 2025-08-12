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
            [EleType(AttributeType.XPATH)][EleValue("//div[@id='tblMaintenanceSchedule_wrapper']")] MainteinanceTable,
            [EleType(AttributeType.XPATH)][EleValue("//ul[@id='ui-id-1']//li[@class='ui-menu-item']//a[@id='ui-id-3']")] SchedulleOption,
            [EleType(AttributeType.XPATH)][EleValue("//table[@id='tblMaintenanceSchedule']")] SchedulleTable,
            [EleType(AttributeType.XPATH)][EleValue("//div[@class='gridview-pager']//a[@id='lnkNext']")] NextButton,
            [EleType(AttributeType.XPATH)][EleValue("//div[@class='gridview-pager']//a[@id='lnkPrev']")] PrevButton,
            [EleType(AttributeType.XPATH)][EleValue("//select[@id='ddlPage']")] CurrentTablePage,
            [EleType(AttributeType.XPATH)][EleValue("//tr[@class='odd']//div[@class='inactive-arrow-image']")] ArrowTableItem,
            [EleType(AttributeType.XPATH)][EleValue("//div[@class='notetask-content']")] SchedulleItem,

            [EleType(AttributeType.XPATH)][EleValue(
                "//div[@class='drop-schedule']//button[@tabindex='-1']")] DropdownArrowMenu,


        }
    }
}
