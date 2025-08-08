using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.HelperObjects;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Setup;
using static QA_Bootcamp_2025.Elements.HeaderEnums;

namespace QA_Bootcamp_2025.Pages
{
    public class HeaderPage : WebComponent
    {
        private WebApp App { get; }
        public HeaderPage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;
        }
        public void Logout()
        {
            ElementDefinition logoutMenuItemEd =
                EnumUtils.DynamicToElementDefinition(HeaderElements.MenuItemDynamic, HeaderConstants.Logout, HeaderConstants.Logout);
            ActionResult logoutMenuItemResult =
                App.AssertElementIsDisplayed(logoutMenuItemEd, $"The '{HeaderConstants.Logout}' menu item is displayed.");
            Executioner.ScrollElementIntoViewJS(logoutMenuItemResult.JSWebElement);
            ClickOnMenuItem(HeaderConstants.Logout);
        }
        public void ClickOnMenuItem(string menuItem, bool isAnIcon = false)
        {
            var menuItemEd = isAnIcon ? EnumUtils.DynamicToElementDefinition(HeaderElements.IconButtonDynamic, menuItem) :
                EnumUtils.DynamicToElementDefinition(HeaderElements.MenuItemDynamic, menuItem, menuItem);
            var menuItemResult = App.AssertElementIsDisplayed(menuItemEd, $"The '{menuItem}' menu item is displayed.");
            Executioner.ScrollElementIntoViewJS(menuItemResult.JSWebElement);
            ActionResult menuItemClickResult = Executioner.Click(menuItemEd);
            SolAssert.True(menuItemClickResult.Success, $"The '{menuItem}' menu item was clicked.");
        }
        public void ClickOnMenuHeader(string menuHeaderItem)
        {
            ElementDefinition headerItemEd = EnumUtils.DynamicToElementDefinition(HeaderElements.HeaderItemDynamic, menuHeaderItem);
            headerItemEd.Wait = WaitType.CLICKABLE;
            headerItemEd.MaxWaitSeconds = Const.MediumTime;
            App.AssertElementIsDisplayed(headerItemEd, $"The {menuHeaderItem} header menu item is dipslayed.");
            ActionResult headerItemClickResult = Executioner.Click(headerItemEd);
            SolAssert.True(headerItemClickResult.Success, $"The {menuHeaderItem} header menu item was clicked successfully.");
        }
    }
}
