using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Testing_Prakt5
{
    public class UserDataTests : IDisposable
    {
        private readonly WebDriver _driver = new ChromeDriver();

        const int LOGIN_DELAY_MILLISECONDS = 3000;
        const int DEFAULT_DELAY_MILLISECONDS = 1000;

        const string SUBMIT_BUTTON_HTML_ID = "authSubmit";
        const string USERNAME_TEXTBOX_HTML_ID = "authUsername";
        const string PASSWORD_TEXTBOX_HTML_ID = "authPassword";
        const string TEST_LOGIN = "potapov_test_login";
        const string TEST_PASSWORD = "potapov_test_password";

        const string ALERT_MESSAGE_HTML_ID = "message";
        const string SAVE_BUTTON_HTML_ID = "saveBtn";
        const string NOTE_TITLE_TEXTBOX_HTML_ID = "noteTitle";
        const string NOTE_CONTENT_TEXTBOX_HTML_ID = "noteContent";

        const string NOTE_CREATE_SUCCESS_TEXT = "Заметка создана.";
        const string NOTE_EDIT_SUCCESS_TEXT = "Заметка обновлена.";

        const string TEST_NOTE_TITLE = "Тестовое название заметки";
        const string TEST_NOTE_DESCRIPTION = "Тестовое описание";
        const string NOTE_REDACTED_MARK = "Отредактировано";

        public UserDataTests()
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

        private void SelectNote(int index)
        {
            // Вспомогательная функция для некоторых тестов
            IWebElement note = _driver.FindElement(By.XPath($"//*[@id=\"notesList\"]/li[{index}]"));
            note.Click();

            Thread.Sleep(DEFAULT_DELAY_MILLISECONDS);
        }

        [Fact]
        public void EmptyTitleNoteIsNotCreated()
        {
            IWebElement saveBtn = _driver.FindElement(By.Id(SAVE_BUTTON_HTML_ID));
            saveBtn.Click();

            IWebElement message = _driver.FindElement(By.Id(ALERT_MESSAGE_HTML_ID));

            Thread.Sleep(DEFAULT_DELAY_MILLISECONDS);

            Assert.DoesNotContain(NOTE_CREATE_SUCCESS_TEXT, message.Text);
        }

        [Fact]
        public void ValidNoteIsCreated()
        {
            IWebElement noteTitleInput = _driver.FindElement(By.Id(NOTE_TITLE_TEXTBOX_HTML_ID));
            IWebElement noteContentInput = _driver.FindElement(By.Id(NOTE_CONTENT_TEXTBOX_HTML_ID));

            noteTitleInput.SendKeys(TEST_NOTE_TITLE);
            noteContentInput.SendKeys(TEST_NOTE_DESCRIPTION);

            IWebElement message = _driver.FindElement(By.Id(ALERT_MESSAGE_HTML_ID));

            IWebElement saveBtn = _driver.FindElement(By.Id(SAVE_BUTTON_HTML_ID));
            saveBtn.Click();

            Thread.Sleep(DEFAULT_DELAY_MILLISECONDS);

            Assert.Contains(NOTE_CREATE_SUCCESS_TEXT, message.Text);
        }

        [Fact]
        public void EditNoteIsWorking()
        {
            SelectNote(1);

            IWebElement noteTitleInput = _driver.FindElement(By.Id(NOTE_TITLE_TEXTBOX_HTML_ID));
            IWebElement noteContentInput = _driver.FindElement(By.Id(NOTE_CONTENT_TEXTBOX_HTML_ID));

            noteTitleInput.SendKeys(NOTE_REDACTED_MARK);
            noteContentInput.SendKeys(NOTE_REDACTED_MARK);

            IWebElement message = _driver.FindElement(By.Id(ALERT_MESSAGE_HTML_ID));

            IWebElement saveBtn = _driver.FindElement(By.Id(SAVE_BUTTON_HTML_ID));
            saveBtn.Click();

            Thread.Sleep(DEFAULT_DELAY_MILLISECONDS);

            Assert.Contains(NOTE_EDIT_SUCCESS_TEXT, message.Text);
        }

        public void Dispose()
        {
            _driver.Quit();
        }
    }
}
