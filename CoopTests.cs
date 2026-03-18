using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Testing_Prakt5
{
    public class CoopTests : IDisposable
    {
        private readonly WebDriver _driver = new ChromeDriver();

        const int LOGIN_DELAY_MILLISECONDS = 3000;
        const int DEFAULT_DELAY_MILLISECONDS = 1000;

        const string SUBMIT_BUTTON_HTML_ID = "authSubmit";
        const string LOGOUT_BUTTON_HTML_ID = "logoutBtn";
        const string USERNAME_TEXTBOX_HTML_ID = "authUsername";
        const string PASSWORD_TEXTBOX_HTML_ID = "authPassword";

        const string SHARE_USERNAME_TEXTBOX_HTML_ID = "shareUsername";

        const string SAVE_BUTTON_HTML_ID = "saveBtn";
        const string SHARE_BUTTON_HTML_ID = "shareBtn";
        const string NOTE_TITLE_TEXTBOX_HTML_ID = "noteTitle";
        const string NOTE_CONTENT_TEXTBOX_HTML_ID = "noteContent";

        const string TEST_LOGIN = "coop_tester1";
        const string TEST_LOGIN_2 = "coop_tester2";
        const string TEST_PASSWORD = "123456";

        const string SHARED_NOTE_TITLE = "Общая заметка";
        const string ADDED_BY_OTHER = "Отредактировано доверенным пользователем";

        public CoopTests()
        {
            _driver.Url = "https://test.webmx.ru/";
        }

        private void SelectNote(int index)
        {
            // Вспомогательная функция для некоторых тестов
            IWebElement note = _driver.FindElement(By.XPath($"//*[@id=\"notesList\"]/li[{index}]"));
            note.Click();

            Thread.Sleep(DEFAULT_DELAY_MILLISECONDS);
        }

        private void Login(string login, string password)
        {
            IWebElement inputLogin = _driver.FindElement(By.Id(USERNAME_TEXTBOX_HTML_ID));
            IWebElement inputPassword = _driver.FindElement(By.Id(PASSWORD_TEXTBOX_HTML_ID));

            inputLogin.Clear();
            inputLogin.SendKeys(login);
            inputPassword.Clear();
            inputPassword.SendKeys(password);

            IWebElement loginBtn = _driver.FindElement(By.Id(SUBMIT_BUTTON_HTML_ID));
            loginBtn.Click();

            Thread.Sleep(LOGIN_DELAY_MILLISECONDS);
        }

        [Fact]
        public void SharedNoteAreEditable()
        {
            // Вход за coop_tester1
            Login(TEST_LOGIN, TEST_PASSWORD);

            // Создание заметки, предоставление доступа
            IWebElement noteTitleInput = _driver.FindElement(By.Id(NOTE_TITLE_TEXTBOX_HTML_ID));
            IWebElement noteContentInput = _driver.FindElement(By.Id(NOTE_CONTENT_TEXTBOX_HTML_ID));

            noteTitleInput.SendKeys(SHARED_NOTE_TITLE);

            IWebElement saveBtn = _driver.FindElement(By.Id(SAVE_BUTTON_HTML_ID));
            saveBtn.Click();

            Thread.Sleep(DEFAULT_DELAY_MILLISECONDS);

            SelectNote(1);

            IWebElement shareUsernameInput = _driver.FindElement(By.Id(SHARE_USERNAME_TEXTBOX_HTML_ID));
            shareUsernameInput.SendKeys(TEST_LOGIN_2);

            IWebElement shareBtn = _driver.FindElement(By.Id(SHARE_BUTTON_HTML_ID));
            shareBtn.Click();

            Thread.Sleep(DEFAULT_DELAY_MILLISECONDS);

            // Выход

            IWebElement logoutBtn = _driver.FindElement(By.Id(LOGOUT_BUTTON_HTML_ID));
            logoutBtn.Click();

            Thread.Sleep(DEFAULT_DELAY_MILLISECONDS);

            // Вход за coop_tester2
            Login(TEST_LOGIN_2, TEST_PASSWORD);

            SelectNote(1);

            noteContentInput.SendKeys(ADDED_BY_OTHER);
            saveBtn.Click();

            Thread.Sleep(DEFAULT_DELAY_MILLISECONDS);

            logoutBtn.Click();

            Thread.Sleep(DEFAULT_DELAY_MILLISECONDS);

            // Вход за coop_tester1
            Login(TEST_LOGIN, TEST_PASSWORD);

            SelectNote(1);
            Thread.Sleep(DEFAULT_DELAY_MILLISECONDS);

            noteContentInput = _driver.FindElement(By.Id(NOTE_CONTENT_TEXTBOX_HTML_ID));

            Assert.Equal(ADDED_BY_OTHER, noteContentInput.Text);
        }

        public void Dispose()
        {
            _driver.Quit();
        }
    }
}
