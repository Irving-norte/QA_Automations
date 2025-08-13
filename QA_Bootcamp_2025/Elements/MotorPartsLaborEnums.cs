using aUI.Automation.Enums;

namespace QA_Bootcamp_2025.Elements
{
    public class MotorPartsLaborEnums
    {
        public enum MotorPartsLaborElements
        {
            [EleType(AttributeType.XPATH)][EleValue("//ul[@class='dynatree-container']//a[text()='?']")] DynamicTreeLink,
            [EleType(AttributeType.XPATH)][EleValue("//div[@class='sub-menu-item right-sub-menu-item']//a[text()='Logout']")] LogoutTab,
            [EleType(AttributeType.XPATH)][EleValue(
                "//button[@class='MuiButtonBase-root MuiIconButton-root MuiIconButton-sizeMedium IllustrationCloseButton css-12h0q9n']")] 
            MuiBotton02,
            [EleType(AttributeType.XPATH)][EleValue(
                "//button[@class='MuiButtonBase-root MuiIconButton-root MuiIconButton-sizeMedium css-12h0q9n']")] MuiBotton,
            [EleType(AttributeType.XPATH)][EleValue(
                "//tr[@class='MuiTableRow-root MuiTableRow-hover css-1stph4j']//td[text()='Handle, outside']")] HandleOutsideItem,
            [EleType(AttributeType.XPATH)][EleValue(
                "//div[@class='MuiBox-root css-1yuhvjn']//img[@alt='FRONT DOOR - LOCK & HARDWARE - IE03370 - 418929918']")] FrontDoorImage,

        }
        
    }
}
