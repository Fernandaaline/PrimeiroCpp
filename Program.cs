using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

Console.WriteLine("iniciando processo");

IWebDriver driver = new ChromeDriver();

try
{
    driver.Navigate().GoToUrl("https://github.com/");
}
catch (Exception ex) {
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(ex.Message);
    Console.ResetColor();
}
