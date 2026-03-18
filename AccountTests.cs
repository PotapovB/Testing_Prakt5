using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Testing_Prakt5
{
    public class AccountTests : IDisposable
    {
        private readonly WebDriver _driver = new ChromeDriver();

        const int LOGIN_DELAY_MILLISECONDS = 3000;

        const string SUBMIT_BUTTON_HTML_ID = "authSubmit";

        const string USERNAME_TEXTBOX_HTML_ID = "authUsername";
        const string PASSWORD_TEXTBOX_HTML_ID = "authPassword";

        const string TEST_LOGIN = "potapov_test_login";
        const string TEST_PASSWORD = "potapov_test_password";

        const string WELCOME_TEXT_HTML_ID = "welcomeText";

        const string ALERT_MESSAGE_HTML_ID = "message";

        const string LOGOUT_BUTTON_HTML_ID = "logoutBtn";
        const string LOGOUT_ALERT_TEXT = "Вы вышли из системы.";

        const string AUTH_SECTION_HTML_ID = "authSection";

        public AccountTests()
        {
            // Начинаем с входа
            _driver.Url = "https://test.webmx.ru/";

            IWebElement inputLogin = _driver.FindElement(By.Id(USERNAME_TEXTBOX_HTML_ID));
            IWebElement inputPassword = _driver.FindElement(By.Id(PASSWORD_TEXTBOX_HTML_ID));

            inputLogin.SendKeys(TEST_LOGIN);
            inputPassword.SendKeys(TEST_PASSWORD);

            IWebElement loginBtn = _driver.FindElement(By.Id(SUBMIT_BUTTON_HTML_ID));
            loginBtn.Click();

            Thread.Sleep(LOGIN_DELAY_MILLISECONDS);
        }

        [Fact]
        public void CorrectAuth()
        {
            IWebElement _welcomeText = _driver.FindElement(By.Id(WELCOME_TEXT_HTML_ID));

            Assert.Equal($"Здравствуйте, {TEST_LOGIN}!", _welcomeText.Text);
        }

        [Fact]
        public void CorrectLogout()
        {
            IWebElement logoutBtn = _driver.FindElement(By.Id(LOGOUT_BUTTON_HTML_ID));
            logoutBtn.Click();

            Thread.Sleep(1000);

            IWebElement message = _driver.FindElement(By.Id(ALERT_MESSAGE_HTML_ID));

            Assert.Contains(LOGOUT_ALERT_TEXT, message.Text);
        }

        [Fact]
        public void AuthFormHiddenAfterLogin()
        {
            IWebElement section = _driver.FindElement(By.Id(AUTH_SECTION_HTML_ID));
            string classes = section.GetAttribute("class");
            string expectedClass = "hidden";

            Assert.Contains(expectedClass, classes);
        }

        public void Dispose()
        {
            _driver.Quit();
        }
    }
}
