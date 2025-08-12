using aUI.Automation.Enums;

namespace QA_Bootcamp_2025.Elements
{
    public class MotorPartsLaborEnums
    {
        public enum MotorPartsLaborElements
        {
            [EleType(AttributeType.XPATH)][EleValue("//ul[@class='dynatree-container']//a[text()='Body & Frame']")] TreeBodyFrame,
            [EleType(AttributeType.XPATH)][EleValue("//ul[@class='dynatree-container']//a[text()='Body Panels']")] BodyPanels,        
            [EleType(AttributeType.XPATH)][EleValue("//ul[@class='dynatree-container']//a[text()='Door Systems']")] DoorSystems,
            [EleType(AttributeType.XPATH)][EleValue("//ul[@class='dynatree-container']//a[text()='Door Handle R&R']")] DoorHandle,
            [EleType(AttributeType.XPATH)][EleValue(
                "//div[@class='MuiBox-root css-1yuhvjn']//img[@alt='FRONT DOOR - LOCK & HARDWARE - IE03370 - 418929918']")] FrontDoorImaqge,

        }
        
    }
}
