using aUI.Automation.BaseClasses;
using aUI.Automation.Enums;
using aUI.Automation.HelperObjects;
using QA_Bootcamp_2025.Data.Constants;
using QA_Bootcamp_2025.Objects;
using QA_Bootcamp_2025.Setup;
using static QA_Bootcamp_2025.Elements.MainteinanceSchedulleTableEnums;

namespace QA_Bootcamp_2025.Pages
{
    public class MainteinanceSchedulleTablePage : WebComponent
    {
        private WebApp App { get; }
        private ElementDefinition MainteinanceTable { get; }
        private ElementDefinition DropdownArrowMenu { get; }
        private ElementDefinition SchedulleOption { get; }
        private ElementDefinition SchedulleTable { get; }
        private ElementDefinition NextButton { get; }
        private ElementDefinition CurrentTablePage { get; }
        private ElementDefinition PrevButton { get; }
        private ElementDefinition ArrowTableItem { get; }
        private ElementDefinition SchedulleItem { get; }


        public MainteinanceSchedulleTablePage(WebAppBase appBase) : base(appBase)
        {
            App = appBase as WebApp;
            MainteinanceTable = new ElementDefinition(MainteinanceTableElements.MainteinanceTable)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.MediumTime
            };
            DropdownArrowMenu = new ElementDefinition(MainteinanceTableElements.DropdownArrowMenu)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.MediumTime
            };
            SchedulleOption = new ElementDefinition(MainteinanceTableElements.SchedulleOption)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.MediumTime
            };
            SchedulleTable = new ElementDefinition(MainteinanceTableElements.SchedulleTable)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.MediumTime
            };
            NextButton = new ElementDefinition(MainteinanceTableElements.NextButton)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.MediumTime
            };
            CurrentTablePage= new ElementDefinition(MainteinanceTableElements.CurrentTablePage)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.MediumTime
            };
            PrevButton = new ElementDefinition(MainteinanceTableElements.PrevButton)
            {
                Wait = WaitType.CLICKABLE,
                MaxWaitSeconds = Const.MediumTime
            };
            ArrowTableItem = new ElementDefinition(MainteinanceTableElements.ArrowTableItem)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.MediumTime
            };
            SchedulleItem = new ElementDefinition(MainteinanceTableElements.SchedulleItem)
            {
                Wait = WaitType.VISIBILITY,
                MaxWaitSeconds = Const.MediumTime
            };
        }

        public void VerifyMainteinanceTableIsDisplayed()
        {
            ActionResult mainteinanceTableResult = Executioner.WaitForElement(MainteinanceTable);
            SolAssert.True(mainteinanceTableResult.Success, "The Mainteinance Table is displayed.");
        }

        public void ClickOnDropdownArrowMenu()
        {
            ActionResult dropdownArrowMenuResult = Executioner.WaitForElement(DropdownArrowMenu);
            SolAssert.True(dropdownArrowMenuResult.Success, "The Dropdown Arrow Menu is displayed.");

            ActionResult clickResult = Executioner.Click(DropdownArrowMenu);
            SolAssert.True(clickResult.Success, "The Dropdown Arrow Menu is clicked successfully.");
            
        }

        public void ClickOnSchedulleOption()
        {   
            ActionResult schedulleOptionResult = Executioner.WaitForElement(SchedulleOption);
            SolAssert.True(schedulleOptionResult.Success, "The Schedulle Option is visible after dropdown is opened.");

            ActionResult clickResult = Executioner.Click(SchedulleOption);
            SolAssert.True(clickResult.Success, "The Schedulle Option is clicked successfully.");
        }
        public void VerifySchedulleTableIsDisplayed()
        {
            ActionResult schedulleTableResult = Executioner.WaitForElement(SchedulleTable);
            SolAssert.True(schedulleTableResult.Success, "The Schedulle Table is displayed.");
        }

        public void ClickOnNextButton()
        {
            ActionResult nextButtonResult = Executioner.WaitForElement(NextButton);
            SolAssert.True(nextButtonResult.Success, "The Next Button is displayed.");

            ActionResult clickResult = Executioner.Click(NextButton);
            SolAssert.True(clickResult.Success, "The Next Button is clicked successfully.");
        }

        public void VerifyCurrentTablePageValue(ManteinanceTable expectedPage)
        {
            ActionResult currentTablePageResult = Executioner.WaitForElement(CurrentTablePage);
            SolAssert.True(currentTablePageResult.Success, "The Current Table Page is displayed.");

            string actualPageValue = currentTablePageResult.PlaceAction(ElementAction.GET_TEXT).Text;
            SolAssert.TextContains(actualPageValue, expectedPage.PageNumber, false);
        }

        public void ClickOnPrevButton()
        {
            ActionResult prevButtonResult = Executioner.WaitForElement(PrevButton);
            SolAssert.True(prevButtonResult.Success, "The Prev Button is displayed.");

            ActionResult clickResult = Executioner.Click(PrevButton);
            SolAssert.True(clickResult.Success, "The Prev Button is clicked successfully.");
        }

        public void ClickOnArrowTableItem()
        {
            ActionResult arrowTableItemResult = Executioner.WaitForElement(ArrowTableItem);
            SolAssert.True(arrowTableItemResult.Success, "The Arrow Table Item is displayed.");

            ActionResult clickResult = Executioner.Click(ArrowTableItem);
            SolAssert.True(clickResult.Success, "The Arrow Table Item is clicked successfully.");
        }

        public void VerifySchedulleItemIsDisplayed()
        {
            ActionResult schedulleItemResult = Executioner.WaitForElement(SchedulleItem);
            SolAssert.True(schedulleItemResult.Success, "The Schedulle Item is displayed.");
        }
    }
}
