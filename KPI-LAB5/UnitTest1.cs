using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;

namespace KPI_LAB5
{
    public class Tests
    {
        IWebDriver driver;
        WebDriverWait wait;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        }

        [Test]
        public void Verify_HomePageTitleAndUrl_AreCorrect()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/");
            Assert.That(driver.Url, Is.EqualTo("https://the-internet.herokuapp.com/"));
            Assert.That(driver.Title, Is.EqualTo("The Internet"));
        }

        /// <summary>
        /// Test 1 — Checkboxes
        /// Натискаємо перший чекбокс, перевіряємо стан обох
        /// </summary>
        [Test]
        public void Checkboxes_WhenClicked_ShouldHaveCorrectStates()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/checkboxes");

            var first = driver.FindElement(By.XPath("//*[@id='checkboxes']/input[1]"));
            var second = driver.FindElement(By.XPath("//*[@id='checkboxes']/input[2]"));

            first.Click();

            Assert.That(first.Selected, Is.True);
            Assert.That(second.Selected, Is.True);
        }

        /// <summary>
        /// Test 2 — Add/Remove Elements
        /// Додаємо 3 елементи, видаляємо 1, очікується 2 елементи
        /// </summary>
        [Test]
        public void AddRemoveElements_ShouldAddAndRemoveCorrectly()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/add_remove_elements/");

            var addBtn = driver.FindElement(By.CssSelector("button[onclick='addElement()']"));

            addBtn.Click();
            addBtn.Click();
            addBtn.Click();

            driver.FindElement(By.ClassName("added-manually")).Click();

            var remaining = driver.FindElements(By.ClassName("added-manually"));

            Assert.That(remaining.Count, Is.EqualTo(2));
        }

        /// <summary>
        /// Test 3 — Dropdown
        /// Обираємо Option 1 і перевіряємо вибір
        /// </summary>
        [Test]
        public void Dropdown_SelectOption_ShouldWorkCorrectly()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dropdown");

            var select = new SelectElement(driver.FindElement(By.Id("dropdown")));

            select.SelectByText("Option 1");

            Assert.That(select.SelectedOption.Text, Is.EqualTo("Option 1"));
        }

        /// <summary>
        /// Test 4 — Inputs
        /// Перевірка вводу цифр та блокування тексту
        /// </summary>
        [Test]
        public void Inputs_AcceptsNumbersOnly()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/inputs");

            var input = driver.FindElement(By.XPath("//*[@id='content']/div/div/div/input"));

            string numbers = "12345";
            input.SendKeys(numbers);

            Assert.That(input.GetAttribute("value"), Is.EqualTo(numbers));

            input.Clear();
            input.SendKeys("abcdef");

            Assert.That(input.GetAttribute("value"), Is.Empty);
        }

        /// <summary>
        /// Test 5 — Status Codes
        /// Перевіряємо статус-коди по 4 сторінках
        /// </summary>
        [Test]
        [TestCase(200)]
        [TestCase(301)]
        [TestCase(404)]
        [TestCase(500)]
        public void StatusCodes_ShouldMatchExpected(int expectedStatus)
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/status_codes");
            driver.FindElement(By.LinkText(expectedStatus.ToString())).Click();

            var body = driver.FindElement(By.TagName("p")).Text;

            Assert.That(body, Does.Contain(expectedStatus.ToString()));
        }

        /// <summary>
        /// Test 6 — Nested Frames
        /// Читаємо текст з left/right/bottom фреймів
        /// </summary>
        [Test]
        public void NestedFrames_ShouldReadCorrectTexts()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/nested_frames");

            // top -> left
            driver.SwitchTo().Frame("frame-top");
            driver.SwitchTo().Frame("frame-left");
            var leftText = driver.FindElement(By.TagName("body")).Text;

            Assert.That(leftText, Is.EqualTo("LEFT"));

            driver.SwitchTo().DefaultContent();

            // top -> right
            driver.SwitchTo().Frame("frame-top");
            driver.SwitchTo().Frame("frame-right");

            var rightText = driver.FindElement(By.TagName("body")).Text;

            Assert.That(rightText, Is.EqualTo("RIGHT"));

            driver.SwitchTo().DefaultContent();

            // bottom frame
            driver.SwitchTo().Frame("frame-bottom");
            var bottomText = driver.FindElement(By.TagName("body")).Text;

            Assert.That(bottomText, Is.EqualTo("BOTTOM"));

            driver.SwitchTo().DefaultContent();
        }

        /// <summary>
        /// Test 7 — Form Authentication
        /// Перевіряємо успішний логін
        /// </summary>
        [Test]
        public void FormAuthentication_ShouldLoginSuccessfully()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/login");

            driver.FindElement(By.Id("username")).SendKeys("tomsmith");
            driver.FindElement(By.Id("password")).SendKeys("SuperSecretPassword!");
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            var flash = driver.FindElement(By.Id("flash")).Text;

            Assert.That(driver.Url, Does.Contain("/secure"));
            Assert.That(flash, Does.Contain("You logged into a secure area!"));
        }

        /// <summary>
        /// Test 8 — Dynamic Content
        /// Перевіряємо, що контент змінюється після перезавантаження
        /// </summary>
        [Test]
        public void DynamicContent_ShouldChangeAfterRefresh()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dynamic_content");

            var before = driver.FindElements(By.CssSelector("#content .row div:nth-child(2)"))
                               .Select(e => e.Text).ToList();

            driver.Navigate().Refresh();

            var after = driver.FindElements(By.CssSelector("#content .row div:nth-child(2)"))
                              .Select(e => e.Text).ToList();

            Assert.That(before.SequenceEqual(after), Is.False);
        }

        /// <summary>
        /// Test 9 — Disappearing Elements
        /// Перевіряємо, що кнопка Gallery інколи є, інколи немає
        /// </summary>
        [Test]
        public void DisappearingElements_GalleryMayAppearOrDisappear()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/disappearing_elements");

            bool found = false;

            for (int i = 0; i < 5; i++)
            {
                var items = driver.FindElements(By.CssSelector(".example a"))
                                  .Select(e => e.Text).ToList();

                if (items.Contains("Gallery"))
                {
                    found = true;
                    break;
                }

                driver.Navigate().Refresh();
            }

            Assert.That(found, Is.True, "Gallery не з'явилась протягом 5 перезавантажень.");
        }

        /// <summary>
        /// Test 10 — Hover
        /// Наводимо мишу на перше фото та перевіряємо появу підпису
        /// </summary>
        [Test]
        public void Hover_ShouldShowUserName()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/hovers");

            var figure = driver.FindElements(By.ClassName("figure"))[0];

            new Actions(driver).MoveToElement(figure).Perform();

            var caption = figure.FindElement(By.CssSelector(".figcaption h5")).Text;

            Assert.That(caption, Does.Contain("name: user1"));
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}
