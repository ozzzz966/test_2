using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestProject2.Features.Steps.Pages;

namespace TestProject2.Features.Steps.Pages
{
    public class ManagerLoginPage : BasePage
    {
        public ManagerLoginPage(IWebDriver driver) : base(driver) { }

        private By BankManagerLoginBtn => By.XPath("//button[contains(text(),'Bank Manager Login')]");

        public void ClickManagerLogin()
        {
            El(BankManagerLoginBtn).Click();
        }
    }
}

