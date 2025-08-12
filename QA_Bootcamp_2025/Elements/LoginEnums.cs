using aUI.Automation.Enums;

namespace QA_Bootcamp_2025.Elements
{
    public class LoginEnums
    {
        public enum LoginElements
        {
            [EleType(AttributeType.XPATH)][EleValue("//input[@id='UserName']")] UserNameInput,
            [EleType(AttributeType.XPATH)][EleValue("//input[@id='Password']")] PasswordInput,
            [EleType(AttributeType.XPATH)][EleValue("//*[@id='Login']")] GoButton,
            [EleType(AttributeType.XPATH)][EleValue("//img[contains(@src, '?')]")] BrandLogoImageDynamic,
            [EleType(AttributeType.XPATH)][EleValue("(//span[contains(@class,'dh-btn')])[2]")] DirectHitLink,
            [EleType(AttributeType.XPATH)][EleValue("//span[@class='underline' and contains(text(),'edit')]")] EditUserButton,
            [EleType(AttributeType.XPATH)][EleValue("//div[@class='brand-logo']")] IdentifixSoleraIcon,
            [EleType(AttributeType.XPATH)]
            [EleValue("//li[contains(text(), 'Login Failed - Username and/or Password Incorrect')]")] WrongCredentialsMessage,
            [EleType(AttributeType.XPATH)]
            [EleValue("//li[contains(text(), 'Password must be between 8 and 20 characters.')]")] ShortPasswordMessage,
            [EleType(AttributeType.XPATH)]
            [EleValue("//div[@class='validation-summary-errors']//li[contains(text(), 'Username login cannot be used')]")] ErrorMessage,
        }
    }
}