using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestProject2.Features.Steps.Pages;

namespace TestProject2.Features.Steps.Pages
{
    public class CustomersPage : BasePage
    {
        public CustomersPage(IWebDriver driver) : base(driver) { }

        private By CustomersTab => By.XPath("//button[@ng-class='btnClass3' or contains(text(),'Customers')]");
        private By SearchInput => By.XPath("//input[@ng-model='searchCustomer']");
        private By TableBody => By.XPath("//table/tbody");

        public void OpenCustomersTab()
        {
            El(CustomersTab).Click();
        }

        public void Search(string text)
        {
            var box = El(SearchInput);
            box.Clear();
            box.SendKeys(text);
        }

        public bool TableContains(string text)
        {
            return El(TableBody).Text.Contains(text, StringComparison.OrdinalIgnoreCase);
        }

        public bool TableIsEmpty()
        {
            return string.IsNullOrWhiteSpace(El(TableBody).Text);
        }
    }
}

