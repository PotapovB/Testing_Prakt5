using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Testing_Prakt5
{
    public class MainSectionTests : IDisposable
    {
        private readonly WebDriver _driver = new ChromeDriver();

        const int LOGIN_DELAY_MILLISECONDS = 3000;
        const int DEFAULT_DELAY_MILLISECONDS = 1000;

        const string SUBMIT_BUTTON_HTML_ID = "authSubmit";
        const string USERNAME_TEXTBOX_HTML_ID = "authUsername";
        const string PASSWORD_TEXTBOX_HTML_ID = "authPassword";
        const string TEST_LOGIN = "potapov_test_login";
        const string TEST_PASSWORD = "potapov_test_password";

        const string NEW_NOTE_BUTTON_HTML_ID = "newNoteBtn";
        const string SEARCH_INPUT_HTML_ID = "searchInput";
        const string NOTE_SCOPE_COMBOBOX_HTML_ID = "noteScopeFilter";
        const string NOTE_LIST_HTML_ID = "notesList";

        const string NOTE_TITLE_TEXTBOX_HTML_ID = "noteTitle";
        const string NOTE_CONTENT_TEXTBOX_HTML_ID = "noteContent";
        const string SAVE_BUTTON_HTML_ID = "saveBtn";
        const string DELETE_BUTTON_HTML_ID = "deleteBtn";

        const string EDITOR_TITLE_HTML_ID = "editorTitle";
        const string SHARE_BLOCK_HTML_ID = "shareBlock";

        const string NEW_NOTE_UI_TEXT = "Новая заметка";
        const string EDIT_NOTE_UI_TEXT = "Редактирование заметки";
        const string COOP_NOTE_UI_TEXT = "Совместное редактирование заметки";

        public MainSectionTests()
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
        public void NewNoteButtonIsAvailable()
        {
            IWebElement newNoteBtn = _driver.FindElement(By.Id(NEW_NOTE_BUTTON_HTML_ID));
            Assert.Multiple(() => {
                Assert.True(newNoteBtn.Displayed);
                Assert.True(newNoteBtn.Enabled);
            });
        }

        [Fact]
        public void SearchInputIsAvailable()
        {
            IWebElement searchInput = _driver.FindElement(By.Id(SEARCH_INPUT_HTML_ID));

            Assert.Multiple(() => {
                Assert.True(searchInput.Displayed);
                Assert.True(searchInput.Enabled);
            });
        }

        [Fact]
        public void ComboBoxIsAvailable()
        {
            IWebElement combobox = _driver.FindElement(By.Id(NOTE_SCOPE_COMBOBOX_HTML_ID));
            Assert.Multiple(() =>
            {
                Assert.True(combobox.Displayed);
                Assert.True(combobox.Enabled);
            });
        }

        [Fact]
        public void NotesListIsDisplayed()
        {
            IWebElement notesList = _driver.FindElement(By.Id(NOTE_LIST_HTML_ID));
            Assert.True(notesList.Displayed);
        }

        [Fact]
        public void NoteTitleTextBoxIsAvailable()
        {
            IWebElement noteTitleInput = _driver.FindElement(By.Id(NOTE_TITLE_TEXTBOX_HTML_ID));
            Assert.Multiple(() =>
            {
                Assert.True(noteTitleInput.Displayed);
                Assert.True(noteTitleInput.Enabled);
            });
        }

        [Fact]
        public void NoteContentTextBoxIsAvailable()
        {
            IWebElement noteContentInput = _driver.FindElement(By.Id(NOTE_CONTENT_TEXTBOX_HTML_ID));
            Assert.Multiple(() =>
            {
                Assert.True(noteContentInput.Displayed);
                Assert.True(noteContentInput.Enabled);
            });
        }

        [Fact]
        public void SaveButtonIsAvailable()
        {
            IWebElement saveBtn = _driver.FindElement(By.Id(SAVE_BUTTON_HTML_ID));
            Assert.Multiple(() =>
            {
                Assert.True(saveBtn.Displayed);
                Assert.True(saveBtn.Enabled);
            });
        }

        [Fact]
        public void DeleteButtonIsDisplayed()
        {
            IWebElement deleteBtn = _driver.FindElement(By.Id(DELETE_BUTTON_HTML_ID));
            Assert.True(deleteBtn.Displayed);
        }

        [Fact]
        public void DeleteButtonIsEnabled()
        {
            SelectNote(2);

            IWebElement deleteBtn = _driver.FindElement(By.Id(DELETE_BUTTON_HTML_ID));

            Assert.True(deleteBtn.Enabled);
        }

        [Fact]
        public void EditorTitleShowsCorrectEditText()
        {
            SelectNote(2);

            IWebElement title = _driver.FindElement(By.Id(EDITOR_TITLE_HTML_ID));

            Assert.Contains(EDIT_NOTE_UI_TEXT, title.Text);
        }

        [Fact]
        public void EditorTitleShowsCorrectCoopText()
        {
            SelectNote(1);

            IWebElement title = _driver.FindElement(By.Id(EDITOR_TITLE_HTML_ID));

            Assert.Contains(COOP_NOTE_UI_TEXT, title.Text);
        }

        [Fact]
        public void CheckNewNote()
        {
            IWebElement btn = _driver.FindElement(By.Id(NEW_NOTE_BUTTON_HTML_ID));
            btn.Click();

            Thread.Sleep(DEFAULT_DELAY_MILLISECONDS);

            IWebElement title = _driver.FindElement(By.Id(EDITOR_TITLE_HTML_ID));

            Assert.Contains(NEW_NOTE_UI_TEXT, title.Text);
        }

        [Fact]
        public void OpenShareBlock()
        {
            SelectNote(2);

            IWebElement shareBlock = _driver.FindElement(By.Id(SHARE_BLOCK_HTML_ID));
            string classes = shareBlock.GetAttribute("class");
            string expectedClass = "hidden";

            Assert.DoesNotContain(expectedClass, classes);
        }

        public void Dispose()
        {
            _driver.Quit();
        }
    }
}
