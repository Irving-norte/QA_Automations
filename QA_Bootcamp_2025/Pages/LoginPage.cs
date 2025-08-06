using QA_Bootcamp_2025.Setup;
using static QA_Bootcamp_2025.Elements.LoginEnums;
using QA_Bootcamp_2025.Objects;
using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.Executioners;
using aUI.Automation.HelperObjects.Models;
using aUI.Automation.HelperObjects;
using static QA_Bootcamp_2025.Elements.LicenseAdministrationEnums;


namespace QA_Bootcamp_2025.Pages
{
    public class LoginPage : AuthenticableComponent<WebExecutioner>
    {
        private WebApp App { get; }
        private ElementDefinition Username { get; }
        private ElementDefinition Password { get; }
        private ElementDefinition LoginButton { get; }
        private ElementDefinition IndentiFixImage { get; }
        private ElementDefinition DirectHitImage { get; }
        private ElementDefinition DirectShopImage { get; }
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
            Username = new ElementDefinition(LoginPageEle.UserNameInput);
            Password = new ElementDefinition(LoginPageEle.PasswordInput)
            {
                Wait = WaitType.VISIBILITY
            };
            LoginButton = new ElementDefinition(LoginPageEle.GoButton);
            IndentiFixImage = new ElementDefinition(LoginPageEle.IndentiFixImage);
            DirectHitImage = new ElementDefinition(LoginPageEle.DirectHitImage)
            {
                Wait = WaitType.CLICKABLE
            };
            DirectShopImage = new ElementDefinition(LoginPageEle.DirectShopImage);
            DirectShopLink = new ElementDefinition(LoginPageEle.DirectShopLink);
            LicenseAdministrationTable = new ElementDefinition(LicenseAdministrationElements.LicenseAdministratorTable);
            SelectAllLicensesCheckBox = new ElementDefinition(LicenseAdministrationElements.SelectAllLicensesCheckBox)
            {
                Wait = WaitType.CLICKABLE
            };
            UpdateLicensesButton = new ElementDefinition(LicenseAdministrationElements.UpdateLicensesButton);
            ReleasedLicenseCountText = new ElementDefinition(LicenseAdministrationElements.ReleasedLiceseCountText);
            LicenseAdministratorDoneButton = new ElementDefinition(LicenseAdministrationElements.LicenseAdministratorDoneButton);
            EditUserButton = new ElementDefinition(LoginPageEle.EditUserButton);
            IdentifixSoleraLogo = new ElementDefinition(LoginPageEle.IdentifixSoleraIcon);
            WrongCredentialsMessage = new ElementDefinition(LoginPageEle.WrongCredentialsMessage);
            ShortPasswordMessage = new ElementDefinition(LoginPageEle.ShortPasswordMessage);
        }
        private void VerifyLandingPage()
        {
            App.AssertElementIsDisplayed(IndentiFixImage, "The Identifix logo is displayed.");
            App.AssertElementIsDisplayed(DirectHitImage, "The Direct-Hit logo is displayed");
            App.AssertElementIsDisplayed(DirectShopImage, "The Direct-Shop logo is displayed");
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
                    App.FillField(Username, user.Username);
                    App.FillField(Password, user.Password);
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
                ActionResult passwordResult = Executioner.WaitForElement(Password);
                bool passwordSuccess = passwordResult.Success;
                return !passwordSuccess;
            }
            else
            {
                return false;
            }
        }
        public void SolidLogin(User user, bool validuser = true, bool shortPass = false)
        {
            try
            {
                App.AssertElementIsDisplayed(LoginButton, "Verify 'Main' page is fully displayed");
                App.FillField(Username, user.Username);
                ActionResult loginButtonClickResult = Executioner.Click(LoginButton);
                SolAssert.True(loginButtonClickResult.Success, "The Login button was clicked.");
                App.AssertElementIsDisplayed(EditUserButton, "The Edit User Button is displayed.");
                App.AssertElementIsDisplayed(Password, "The Password field is displayed.");
                App.FillField(Password, user.Password);
                loginButtonClickResult = Executioner.Click(LoginButton);
                SolAssert.True(loginButtonClickResult.Success, "The Login button was clicked.");
                VerifyLandingPage();
                App.DashboardPage.DashboardPageIsDisplayed();
                if (!validuser && !shortPass) LoginFailed();
                if (shortPass && !validuser) LoginFailed(false, true);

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
            App.AssertElementIsDisplayed(Username, "The username field is displayed.");
            App.AssertElementIsDisplayed(LoginButton, "The login button is displayed.");
            if (wrongCredentials) App.AssertElementIsDisplayed(WrongCredentialsMessage, "The wrong credentials message is displayed.");
            if (shortPassword)
            {
                App.AssertElementIsDisplayed(Password, "The password field is displayed.");
                App.AssertElementIsDisplayed(ShortPasswordMessage, "The short password message is displayed.");
            }
        }
    }
}
