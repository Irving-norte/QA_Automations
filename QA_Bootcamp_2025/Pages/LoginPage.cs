using QA_Bootcamp_2025.Setup;
using static QA_Bootcamp_2025.Elements.LoginEnums;
using QA_Bootcamp_2025.Objects;
using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.Executioners;
using aUI.Automation.HelperObjects.Models;
using aUI.Automation.HelperObjects;
using static QA_Bootcamp_2025.Elements.LicenseAdministrationEnums;
using QA_Bootcamp_2025.Data.Constants;


namespace QA_Bootcamp_2025.Pages
{
    public class LoginPage : AuthenticableComponent<WebExecutioner>
    {
        private WebApp App { get; }
        private ElementDefinition UsernameInput { get; }
        private ElementDefinition PasswordInput { get; }
        private ElementDefinition LoginButton { get; }
        private ElementDefinition DirectShopLink { get; }
        private ElementDefinition LicenseAdministrationTable { get; }
        private ElementDefinition SelectAllLicensesCheckBox { get; }
        private ElementDefinition UpdateLicensesButton { get; }
        private ElementDefinition ReleasedLicenseCountText { get; }
        private ElementDefinition LicenseAdministratorDoneButton { get; }
        private ElementDefinition EditUserButton { get; }
        private ElementDefinition IdentifixSoleraLogo { get; }
        private ElementDefinition WrongCredentialsMessage { get; }
        private ElementDefinition ShortPasswordMessage { get; }
        public LoginPage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;
            UsernameInput = new ElementDefinition(LoginElements.UserNameInput);
            PasswordInput = new ElementDefinition(LoginElements.PasswordInput)
            {
                Wait = WaitType.VISIBILITY
            };
            LoginButton = new ElementDefinition(LoginElements.GoButton);
            DirectShopLink = new ElementDefinition(LoginElements.DirectShopLink);
            LicenseAdministrationTable = new ElementDefinition(LicenseAdministrationElements.LicenseAdministratorTable);
            SelectAllLicensesCheckBox = new ElementDefinition(LicenseAdministrationElements.SelectAllLicensesCheckBox)
            {
                Wait = WaitType.CLICKABLE
            };
            UpdateLicensesButton = new ElementDefinition(LicenseAdministrationElements.UpdateLicensesButton);
            ReleasedLicenseCountText = new ElementDefinition(LicenseAdministrationElements.ReleasedLiceseCountText);
            LicenseAdministratorDoneButton = new ElementDefinition(LicenseAdministrationElements.LicenseAdministratorDoneButton);
            EditUserButton = new ElementDefinition(LoginElements.EditUserButton);
            IdentifixSoleraLogo = new ElementDefinition(LoginElements.IdentifixSoleraIcon);
            WrongCredentialsMessage = new ElementDefinition(LoginElements.WrongCredentialsMessage);
            ShortPasswordMessage = new ElementDefinition(LoginElements.ShortPasswordMessage);
        }
        private void VerifyLandingPage()
        {
            var identifixImageEd = EnumUtils.DynamicToElementDefinition(LoginElements.BrandLogoImageDynamic, LoginConstants.Identifix);
            var directHitImageEd = EnumUtils.DynamicToElementDefinition(LoginElements.BrandLogoImageDynamic, LoginConstants.DirectHit);
            var directShopImageEd = EnumUtils.DynamicToElementDefinition(LoginElements.BrandLogoImageDynamic, LoginConstants.DirectShop);
            identifixImageEd.Wait = WaitType.VISIBILITY;
            directHitImageEd.Wait = WaitType.VISIBILITY;
            directShopImageEd.Wait = WaitType.VISIBILITY;
            App.AssertElementIsDisplayed(identifixImageEd, "The Identifix logo is displayed.");
            App.AssertElementIsDisplayed(directHitImageEd, "The Direct-Hit logo is displayed");
            App.AssertElementIsDisplayed(directShopImageEd, "The Direct-Shop logo is displayed");
            ActionResult clickDirectHitButtonResult = Executioner.Click(DirectShopLink);
            SolAssert.True(clickDirectHitButtonResult.Success, "The Direct-Hit button was clicked");
        }
        public override void Authenticate(IUser user)
        {
            Login(user as User);
        }
        public void Login(User user)
        {
            bool isSoldImplemented = GetSolidImplementation();
            if (isSoldImplemented)
            {
                SolidLogin(user);
            }
            else
            {
                try
                {
                    App.AssertElementIsDisplayed(LoginButton, "Verify 'Main' page is fully displayed");
                    App.FillField(UsernameInput, user.Username);
                    App.FillField(PasswordInput, user.Password);
                    ActionResult loginButtonClickResult = Executioner.Click(LoginButton);
                    SolAssert.True(loginButtonClickResult.Success, "The Login button was clicked.");
                    VerifyLandingPage();
                    App.DashboardPage.DashboardPageIsDisplayed();
                }
                catch (NUnit.Framework.AssertionException)
                {
                    App.AssertElementIsDisplayed(LicenseAdministrationTable, "The License Administration page is displayed");
                    App.AssertElementIsDisplayed(SelectAllLicensesCheckBox, "The Select All Licenses checkbox is displayed");
                    SelectAllLicensesCheckBox.VerifyChange = true;
                    ActionResult clickSelectAllLicensesResult = Executioner.Click(SelectAllLicensesCheckBox);
                    SolAssert.True(clickSelectAllLicensesResult.Success, "The Select All Licenses checkbox was clicked");
                    App.AssertElementIsDisplayed(UpdateLicensesButton, "The Update licenses button is displayed and enabled");
                    ActionResult clickUpdateButtonResult = Executioner.Click(UpdateLicensesButton);
                    SolAssert.True(clickUpdateButtonResult.Success, "The Update Button was clicked");
                    App.AssertElementIsDisplayed(ReleasedLicenseCountText, "The License Release Count text message is displayed");
                    SolAssert.TextContains("license released", ReleasedLicenseCountText);
                    App.AssertElementIsDisplayed(ReleasedLicenseCountText, "The License Release Count text message is displayed");
                    App.AssertElementIsDisplayed(LicenseAdministratorDoneButton, "The Licese Release Done button is displayed");
                    ActionResult clickLicenseReleaseDoneButtonResult = Executioner.Click(LicenseAdministratorDoneButton);
                    SolAssert.True(clickLicenseReleaseDoneButtonResult.Success, "The Licese Release Done button was clicked");
                    VerifyLandingPage();
                    App.DashboardPage.DashboardPageIsDisplayed();
                }
            }
        }
        private bool GetSolidImplementation()
        {
            string environmentUrl = Executioner.Url;
            bool solidUrl = environmentUrl.Contains("Default/LogOnIdentifix");
            if (solidUrl)
            {
                ActionResult passwordResult = Executioner.WaitForElement(PasswordInput);
                bool passwordSuccess = passwordResult.Success;
                return !passwordSuccess;
            }
            else
            {
                return false;
            }
        }
        public void SolidLogin(User user, bool validUser = true, bool shortPass = false)
        {
            try
            {
                App.AssertElementIsDisplayed(LoginButton, "Verify 'Main' page is fully displayed");
                App.FillField(UsernameInput, user.Username);
                ActionResult loginButtonClickResult = Executioner.Click(LoginButton);
                SolAssert.True(loginButtonClickResult.Success, "The Login button was clicked.");
                App.AssertElementIsDisplayed(EditUserButton, "The Edit User Button is displayed.");
                App.AssertElementIsDisplayed(PasswordInput, "The Password field is displayed.");
                App.FillField(PasswordInput, user.Password);
                loginButtonClickResult = Executioner.Click(LoginButton);
                SolAssert.True(loginButtonClickResult.Success, "The Login button was clicked.");
                VerifyLandingPage();
                App.DashboardPage.DashboardPageIsDisplayed();
                if (!validUser && !shortPass) LoginFailed();
                if (shortPass && !validUser) LoginFailed(false, true);

            }
            catch (NUnit.Framework.AssertionException)
            {
                App.AssertElementIsDisplayed(LicenseAdministrationTable, "The License Administration page is displayed");
                App.AssertElementIsDisplayed(SelectAllLicensesCheckBox, "The Select All Licenses checkbox is displayed");
                SelectAllLicensesCheckBox.VerifyChange = true;
                ActionResult clickSelectAllLicensesResult = Executioner.Click(SelectAllLicensesCheckBox);
                SolAssert.True(clickSelectAllLicensesResult.Success, "The Select All Licenses checkbox was clicked");
                App.AssertElementIsDisplayed(UpdateLicensesButton, "The Update licenses button is displayed and enabled");
                ActionResult clickUpdateButtonResult = Executioner.Click(UpdateLicensesButton);
                SolAssert.True(clickUpdateButtonResult.Success, "The Update Button was clicked");
                App.AssertElementIsDisplayed(ReleasedLicenseCountText, "The License Release Count text message is displayed");
                SolAssert.TextContains("license released", ReleasedLicenseCountText);
                App.AssertElementIsDisplayed(ReleasedLicenseCountText, "The License Release Count text message is displayed");
                App.AssertElementIsDisplayed(LicenseAdministratorDoneButton, "The Licese Release Done button is displayed");
                ActionResult clickLicenseReleaseDoneButtonResult = Executioner.Click(LicenseAdministratorDoneButton);
                SolAssert.True(clickLicenseReleaseDoneButtonResult.Success, "The Licese Release Done button was clicked");
                VerifyLandingPage();
                App.DashboardPage.DashboardPageIsDisplayed();
            }
        }
        public void LoginFailed(bool wrongCredentials = true, bool shortPassword = false)
        {
            App.AssertElementIsDisplayed(IdentifixSoleraLogo, "The logo For Solera IdentiFix Is Displayed");
            App.AssertElementIsDisplayed(UsernameInput, "The username field is displayed.");
            App.AssertElementIsDisplayed(LoginButton, "The login button is displayed.");
            if (wrongCredentials) App.AssertElementIsDisplayed(WrongCredentialsMessage, "The wrong credentials message is displayed.");
            if (shortPassword)
            {
                App.AssertElementIsDisplayed(PasswordInput, "The password field is displayed.");
                App.AssertElementIsDisplayed(ShortPasswordMessage, "The short password message is displayed.");
            }
        }
    }
}