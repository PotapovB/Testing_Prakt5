using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Testing_Prakt5
{
    public class LoginAccessTests : IDisposable
    {
        private readonly WebDriver _driver = new ChromeDriver();

        const string EXPECTED_TITLE = "Сервис заметок";

        const string SUBMIT_BUTTON_HTML_ID = "authSubmit";
        const string EXPECTED_LOGIN_BUTTON_TEXT = "Войти";
        const string EXPECTED_REGISTER_BUTTON_TEXT = "Зарегистрироваться";

        const string REGISTER_TAB_BUTTON_HTML_ID = "registerTab";

        const string USERNAME_TEXTBOX_HTML_ID = "authUsername";
        const string PASSWORD_TEXTBOX_HTML_ID = "authPassword";

        const string TEST_LOGIN = "potapov_test_login";
        const string TEST_PASSWORD = "potapov_test_password";

        const string ALERT_MESSAGE_HTML_ID = "message";
        const string EMPTY_LOGIN_ALERT_TEXT = "Логин должен быть не короче 3 символов.";
        const string EMPTY_PASSWORD_ALERT_TEXT = "Пароль должен быть не короче 3 символов.";
        const string INCORRECT_LOGIN_ALERT_TEXT = "Неверный логин или пароль.";

        public LoginAccessTests()
        {
            _driver.Url = "https://test.webmx.ru/";
        }

        [Fact]
        public void TabShowsCorrectTitle()
        {
            Assert.Equal(EXPECTED_TITLE, _driver.Title);
        }

        [Fact]
        public void LoginButtonShowsCorrectText()
        {
            IWebElement button = _driver.FindElement(By.Id(SUBMIT_BUTTON_HTML_ID));

            Assert.Equal(EXPECTED_LOGIN_BUTTON_TEXT, button.Text);
        }

        [Fact]
        public void RegisterButtonShowsCorrectText()
        {
            IWebElement switchBtn = _driver.FindElement(By.Id(REGISTER_TAB_BUTTON_HTML_ID));
            switchBtn.Click();
            IWebElement button = _driver.FindElement(By.Id(SUBMIT_BUTTON_HTML_ID));

            Assert.Equal(EXPECTED_REGISTER_BUTTON_TEXT, button.Text);
        }

        [Fact]
        public void UsernameTextBoxAllowsInput()
        {
            IWebElement loginInput = _driver.FindElement(By.Id(USERNAME_TEXTBOX_HTML_ID));

            loginInput.SendKeys(TEST_LOGIN);

            Assert.Equal(TEST_LOGIN, loginInput.GetAttribute("value"));
        }

        [Fact]
        public void CorrectInputToPassword()
        {
            IWebElement passwordInput = _driver.FindElement(By.Id(PASSWORD_TEXTBOX_HTML_ID));

            passwordInput.SendKeys(TEST_PASSWORD);

            const string expectedText = TEST_PASSWORD;

            Assert.Equal(expectedText, passwordInput.GetAttribute("value"));
        }

        [Fact]
        public void AppAlertsAfterEmptyLogin()
        {
            IWebElement switchBtn = _driver.FindElement(By.Id(REGISTER_TAB_BUTTON_HTML_ID));
            switchBtn.Click();

            IWebElement inputLogin = _driver.FindElement(By.Id(USERNAME_TEXTBOX_HTML_ID));
            inputLogin.SendKeys("     ");

            IWebElement inputPassword = _driver.FindElement(By.Id(PASSWORD_TEXTBOX_HTML_ID));
            inputPassword.SendKeys(TEST_PASSWORD);

            IWebElement registerButton = _driver.FindElement(By.Id(SUBMIT_BUTTON_HTML_ID));
            registerButton.Click();

            Thread.Sleep(1000);

            IWebElement message = _driver.FindElement(By.Id(ALERT_MESSAGE_HTML_ID));

            Assert.Contains(EMPTY_LOGIN_ALERT_TEXT, message.Text);
        }

        [Fact]
        public void AppAlertsAfterEmptyPassword()
        {
            _driver.Url = "https://test.webmx.ru/";
            IWebElement switchBtn = _driver.FindElement(By.Id(REGISTER_TAB_BUTTON_HTML_ID));
            switchBtn.Click();

            IWebElement inputLogin = _driver.FindElement(By.Id(USERNAME_TEXTBOX_HTML_ID));
            inputLogin.SendKeys(TEST_LOGIN + "1");

            IWebElement inputPassword = _driver.FindElement(By.Id(PASSWORD_TEXTBOX_HTML_ID));
            inputPassword.SendKeys("       ");

            IWebElement registerButton = _driver.FindElement(By.Id(SUBMIT_BUTTON_HTML_ID));
            registerButton.Click();

            Thread.Sleep(1000);

            IWebElement message = _driver.FindElement(By.Id(ALERT_MESSAGE_HTML_ID));

            Assert.Contains(EMPTY_PASSWORD_ALERT_TEXT, message.Text);
        }

        [Fact]
        public void AppReactsToIncorrectPassword()
        {
            IWebElement inputLogin = _driver.FindElement(By.Id(USERNAME_TEXTBOX_HTML_ID));

            inputLogin.SendKeys(TEST_LOGIN);

            IWebElement inputPassword = _driver.FindElement(By.Id(PASSWORD_TEXTBOX_HTML_ID));

            inputPassword.SendKeys(TEST_PASSWORD + "123");

            IWebElement loginBtn = _driver.FindElement(By.Id(SUBMIT_BUTTON_HTML_ID));

            loginBtn.Click();

            Thread.Sleep(500);

            IWebElement message = _driver.FindElement(By.Id(ALERT_MESSAGE_HTML_ID));

            Assert.Contains(INCORRECT_LOGIN_ALERT_TEXT, message.Text);
        }

        [Fact]
        public void AppReactsToIncorrectLogin()
        {
            IWebElement inputLogin = _driver.FindElement(By.Id(USERNAME_TEXTBOX_HTML_ID));

            inputLogin.SendKeys(TEST_LOGIN + "123");

            IWebElement inputPassword = _driver.FindElement(By.Id(PASSWORD_TEXTBOX_HTML_ID));

            inputPassword.SendKeys(TEST_PASSWORD);

            IWebElement loginBtn = _driver.FindElement(By.Id(SUBMIT_BUTTON_HTML_ID));

            loginBtn.Click();

            Thread.Sleep(500);

            IWebElement message = _driver.FindElement(By.Id(ALERT_MESSAGE_HTML_ID));

            Assert.Contains(INCORRECT_LOGIN_ALERT_TEXT, message.Text);
        }

        public void Dispose()
        {
            _driver.Quit();
        }
    }
}