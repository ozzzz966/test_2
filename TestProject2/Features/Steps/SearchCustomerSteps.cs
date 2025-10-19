using NUnit.Framework;                 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using TestProject2.Features.Steps.Pages;
using TestProject2.Features.Steps.Pages.Hooks;
using System.Threading;


namespace TestProject2.Features.Steps
{
    [Binding] // <- це обов'язково, інакше SpecFlow не бачить клас
    public class SearchCustomerSteps
    {
        private ManagerLoginPage? _manager;
        private CustomersPage? _customers;

        [Given(@"I open the BankingProject app")]
        public void GivenOpenApp()
        {
            Hooks.Driver.Navigate().GoToUrl("https://www.globalsqa.com/angularJs-protractor/BankingProject");
            Thread.Sleep(3000);
        }

        [Given(@"I login as Bank Manager")]
        public void GivenLoginAsBankManager()
        {
            _manager = new ManagerLoginPage(Hooks.Driver!);
            _manager.ClickManagerLogin();
            Thread.Sleep(2000);
        }

        [When(@"I navigate to the ""Customers"" tab")]
        public void WhenNavigateToCustomersTab()
        {
            _customers = new CustomersPage(Hooks.Driver!);
            _customers.OpenCustomersTab();
            Thread.Sleep(3000);
        }

        [When(@"I search for ""(.*)""")]
        public void WhenISearchFor(string text)
        {
            _customers!.Search(text);
            Thread.Sleep(2000);
        }

        
        [Then(@"I should see ""(.*)"" in the search results")]
        public void ThenIShouldSeeInTheSearchResults(string expected)
        {
            Thread.Sleep(2000);
            Assert.IsTrue(_customers!.TableContains(expected), $"Expected '{expected}' in results.");
        }

        [Then(@"I should see no results")]
        public void ThenIShouldSeeNoResults()
        {
            Thread.Sleep(2000);
            Assert.IsTrue(_customers!.TableIsEmpty(), "Expected empty results, but some rows were found.");
        }
    }
}

