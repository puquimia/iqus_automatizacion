using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SeleniumExtras.WaitHelpers;

namespace SALAR.TEST.Varios
{
    public class Elements
    {
        private IWebDriver _driver;
        public Elements(IWebDriver driver)
        {
            _driver = driver;
        }

        //TEXT
        public void SetValueIdText(string idControl, string value)
        {
            IWebElement element = GetElementId(idControl);
            element.Clear();
            element.SendKeys(value ?? "");
        }
        public void SetValueClassText(IWebElement element, string className, string value)
        {
            IWebElement elementTbody = element.FindElement(By.CssSelector($".{className}"));
            elementTbody.Clear();
            elementTbody.SendKeys(value);
        }
        public void SetValueAutocomplete(string idControl, string text, string value)
        {
            IWebElement autocomplete = GetElementId(idControl);
            autocomplete.SendKeys(text);

            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;

            js.ExecuteScript($"arguments[0].setAttribute('valoractual', '{value}');", autocomplete);
            js.ExecuteScript($"arguments[0].setAttribute('etiquetaanterior', '{text}');", autocomplete);
        }

        //RADIO BUTTON
        public void SelectIdRadioButton(string idControl)
        {
            IWebElement radioButton = GetElementId(idControl);
            radioButton.Click();
        }

        public void SelectedRadioButton(string idElementoPadre, string value)
        {
            IWebElement elementPadre = GetElementId(idElementoPadre);
            IWebElement radioButton = elementPadre.FindElement(By.CssSelector($"input[type='radio'][value='{value}']"));
            if (!radioButton.Selected)
            {
                radioButton.Click();
            }
        }
        //CHECKBOX
        public void SelectIdCheckboxn(string idControl)
        {
            IWebElement radioButton = GetElementId(idControl);
            radioButton.Click();
        }

        //SELECT
        public void SetValueIdSelect(string idControl, string value)
        {
            IWebElement dropdown = GetElementId(idControl);
            SetValueSelect(dropdown, value);
        }

        public void SetValueClassSelect(string className, string value)
        {
            IWebElement dropdown = GetElementClass(className);
            SetValueSelect(dropdown, value);
        }
        public void SetValueClassSelect(IWebElement element, string className, string value)
        {
            IWebElement dropdown = element.FindElement(By.CssSelector($".{className}"));
            SetValueSelect(dropdown, value);
        }
        private void SetValueSelect(IWebElement dropdown, string value)
        {
            SelectElement selectElement = new SelectElement(dropdown);
            selectElement.SelectByValue(value ?? "");
        }

        //TABLE
        public void SetValueDynamicTable(string idTabla, string nombreDataTR, string valueDataTR, string classValue, string value)
        {
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            IWebElement fila = wait.Until(driver => driver.FindElement(By.XPath($"//table[@id='{idTabla}']//tr[@data-{nombreDataTR}='{valueDataTR}']")));

            IWebElement campoTexto = fila.FindElement(By.CssSelector($".{classValue}"));
            campoTexto.SendKeys(value);
        }

        public IWebElement GetLastRowTable(string nameTable)
        {
            IWebElement tabla = GetElementId(nameTable);
            IWebElement tbody = tabla.FindElement(By.TagName("tbody"));
            return GetTbodyElement(tbody).Last();
        }
        public IWebElement GetLastRowTbody(string nameTbody)
        {
            return GetRowsTBody(nameTbody).Last();
        }

        private IList<IWebElement> GetRowsTBody(string nameTbody)
        {
            var tBody = GetElementId(nameTbody);
            return GetTbodyElement(tBody);
        }

        public IList<IWebElement> GetRowsTableDiv(string nameDiv)
        {
            IList<IWebElement> div = GetElementsId(nameDiv);
            if (div.Count > 0)
            {
                IList<IWebElement> tbody = div.First().FindElements(By.TagName("tbody"));
                return tbody == null || tbody.Count == 0 ? null : GetTbodyElement(tbody.First());
            }
            else
            {
                return null;
            }
        }
        private IList<IWebElement> GetTbodyElement(IWebElement tBody)
        {
            IList<IWebElement> rows = tBody.FindElements(By.TagName("tr"));
            return rows;
        }
        //EVENTOS
        public void Click(string idControl)
        {
            Actions action = new Actions(_driver);
            IWebElement button = GetElementId(idControl);
            action.MoveToElement(button).Build().Perform();
            button.Click();
        }

        //DIALOG
        public IWebElement GetElementDialog()
        {
            try
            {
                return _driver.FindElements(By.ClassName("ui-dialog"))
                              .FirstOrDefault(e => e.Displayed);
            }
            catch (NoSuchElementException)
            {
                return null;
            }
        }
        public void ClickDialogButton(string buttonText)
        {
            var dialog = GetElementDialog();
            if (dialog != null)
            {
                Actions action = new Actions(_driver);
                IWebElement button = dialog.FindElement(By.XPath($"//button[text()='{buttonText}']"));
                action.MoveToElement(button).Build().Perform();
                button.Click();
            }
            else
            {
                throw new InvalidOperationException("dialog no visible.");
            }
        }

        //NAVEGACION MENÚ
        public void GoToMenu(string idMenuHeader, string[] lSubMenus)
        {
            Click(idMenuHeader);
            GoToSubMenu(lSubMenus);
        }
        public void GoToSubMenu(string[] lSubMenus)
        {
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            Actions action = new Actions(_driver);

            IWebElement SubmenuElement = null;
            foreach (string menu in lSubMenus)
            {
                try
                {
                    SubmenuElement = wait.Until(ExpectedConditions.ElementToBeClickable(By.LinkText(menu)));
                    action.MoveToElement(SubmenuElement).Build().Perform();
                }
                catch (StaleElementReferenceException)
                {
                    SubmenuElement = wait.Until(ExpectedConditions.ElementToBeClickable(By.LinkText(menu)));
                    action.MoveToElement(SubmenuElement).Build().Perform();
                }
            }
            SubmenuElement.Click();
        }
        public void GoToUrl(string urlMenu)
        {
            _driver.Navigate().GoToUrl(Path.Combine(EnviromentLocal.PATH_URL, urlMenu));
        }

        //VARIOS
        private IWebElement GetElementId(string id)
        {
            return _driver.FindElement(By.Id(id));
        }
        public IList<IWebElement> GetElementsId(string id)
        {
            return _driver.FindElements(By.Id(id));
        }
        private IWebElement GetElementClass(string className)
        {
            return _driver.FindElement(By.ClassName(className));
        }
    }
}
