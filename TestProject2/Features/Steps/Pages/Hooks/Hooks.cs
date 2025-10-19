using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TechTalk.SpecFlow;

namespace TestProject2.Features.Steps.Pages.Hooks
{
    [Binding]
    public class Hooks
    {
        public static IWebDriver? Driver;


        [BeforeScenario]
        public void BeforeScenario()
        {
            var options = new ChromeOptions();
            // options.AddArgument("--headless=new"); // без вікна браузера
            options.AddArgument("--start-maximized");

            Driver = new ChromeDriver(options);
        }

        [AfterScenario]
        public void AfterScenario()
        {
            Driver?.Quit();
        }
    }
}


