using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using System;

class Program
{
    static void Main(string[] args)
    {
        var options = new EdgeOptions();
        options.AddArgument("headless");
        options.AddArgument("disable-gpu");

        using (IWebDriver driver = new EdgeDriver(options))
        {
            driver.Navigate().GoToUrl("https://asset.credentinfotech.com/login");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Wait until at least one input appears
            wait.Until(d => d.FindElements(By.TagName("input")).Count > 0);

            // Get input fields
            var inputs = driver.FindElements(By.TagName("input"));
            Console.WriteLine("Input fields:");
            foreach (var input in inputs)
            {
                Console.WriteLine($"Type: {input.GetAttribute("type")}, Id: {input.GetAttribute("id")}, Name: {input.GetAttribute("name")}");
            }

            // Get buttons
            //var buttons = driver.FindElements(By.TagName("button"));
            var buttons = driver.FindElements(By.CssSelector("button[type='submit']"));
            
            var waitbtn = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            var submitButton = waitbtn.Until(d => d.FindElement(By.CssSelector("button[type='submit']")));
            
            Console.WriteLine("\nButtons:");
            foreach (var button in buttons)
            {
                Console.WriteLine($"Text: {button.Text}, Id: {button.GetAttribute("id")}, Name: {button.GetAttribute("name")}");
            }
        }
    }
}
