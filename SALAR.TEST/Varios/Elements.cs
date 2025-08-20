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
    /*
    public class Elements
    {
        private IWebDriver _driver;
        private WebDriverWait _wait;

        public Elements(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(EnviromentLocal.duracion));
        }

        // Método genérico para manejar elementos stale con reintentos
        public T RetryStaleElement<T>(Func<T> action, int maxRetries = 3, string errorMessage = "Error al interactuar con el elemento")
        {
            int attempts = 0;
            while (attempts < maxRetries)
            {
                try
                {
                    return action();
                }
                catch (StaleElementReferenceException)
                {
                    attempts++;
                    if (attempts >= maxRetries)
                        throw;
                    Thread.Sleep(500);
                }
                catch (NoSuchElementException)
                {
                    attempts++;
                    if (attempts >= maxRetries)
                        throw;
                    Thread.Sleep(500);
                }
            }
            throw new InvalidOperationException($"{errorMessage} después de {maxRetries} intentos");
        }

        private void RetryStaleAction(Action action, int maxRetries = 3, string errorMessage = "Error al ejecutar acción")
        {
            int attempts = 0;
            while (attempts < maxRetries)
            {
                try
                {
                    action();
                    return;
                }
                catch (StaleElementReferenceException)
                {
                    attempts++;
                    if (attempts >= maxRetries)
                        throw;
                    Thread.Sleep(500);
                }
                catch (NoSuchElementException)
                {
                    attempts++;
                    if (attempts >= maxRetries)
                        throw;
                    Thread.Sleep(500);
                }
            }
        }

        //TEXT
        public void SetValueIdText(string idControl, string value)
        {
            RetryStaleAction(() =>
            {
                IWebElement element = GetElementId(idControl);
                element.Clear();
                element.SendKeys(value ?? "");
            }, errorMessage: $"Error al establecer valor en elemento {idControl}");
        }

        public void SetValueClassText(IWebElement element, string className, string value)
        {
            RetryStaleAction(() =>
            {
                IWebElement elementTbody = element.FindElement(By.CssSelector($".{className}"));
                elementTbody.Clear();
                elementTbody.SendKeys(value);
            }, errorMessage: $"Error al establecer valor en clase {className}");
        }

        public void SetValueAutocomplete(string idControl, string text, string value)
        {
            RetryStaleAction(() =>
            {
                IWebElement autocomplete = GetElementId(idControl);
                autocomplete.SendKeys(text);

                IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
                js.ExecuteScript($"arguments[0].setAttribute('valoractual', '{value}');", autocomplete);
                js.ExecuteScript($"arguments[0].setAttribute('etiquetaanterior', '{text}');", autocomplete);
            }, errorMessage: $"Error en autocomplete {idControl}");
        }

        //RADIO BUTTON
        public void SelectIdRadioButton(string idControl)
        {
            RetryStaleAction(() =>
            {
                IWebElement radioButton = GetElementId(idControl);
                radioButton.Click();
            }, errorMessage: $"Error al seleccionar radio button {idControl}");
        }

        public void SelectedRadioButton(string idElementoPadre, string value)
        {
            RetryStaleAction(() =>
            {
                IWebElement elementPadre = GetElementId(idElementoPadre);
                IWebElement radioButton = elementPadre.FindElement(By.CssSelector($"input[type='radio'][value='{value}']"));
                if (!radioButton.Selected)
                {
                    radioButton.Click();
                }
            }, errorMessage: $"Error al seleccionar radio button en {idElementoPadre}");
        }

        //CHECKBOX
        public void SelectIdCheckboxn(string idControl)
        {
            RetryStaleAction(() =>
            {
                IWebElement radioButton = GetElementId(idControl);
                radioButton.Click();
            }, errorMessage: $"Error al seleccionar checkbox {idControl}");
        }

        //SELECT
        public void SetValueIdSelect(string idControl, string value)
        {
            RetryStaleAction(() =>
            {
                IWebElement dropdown = GetElementId(idControl);
                SetValueSelect(dropdown, value);
            }, errorMessage: $"Error al seleccionar valor en {idControl}");
        }

        public void SetValueClassSelect(string className, string value)
        {
            RetryStaleAction(() =>
            {
                IWebElement dropdown = GetElementClass(className);
                SetValueSelect(dropdown, value);
            }, errorMessage: $"Error al seleccionar valor en clase {className}");
        }

        public void SetValueClassSelect(IWebElement element, string className, string value)
        {
            RetryStaleAction(() =>
            {
                IWebElement dropdown = element.FindElement(By.CssSelector($".{className}"));
                SetValueSelect(dropdown, value);
            }, errorMessage: $"Error al seleccionar valor en clase {className}");
        }

        private void SetValueSelect(IWebElement dropdown, string value)
        {
            RetryStaleAction(() =>
            {
                SelectElement selectElement = new SelectElement(dropdown);
                selectElement.SelectByValue(value ?? "");
            }, errorMessage: "Error al seleccionar valor en dropdown");
        }

        //TABLE - Métodos mejorados con protección stale
        public void SetValueDynamicTable(string idTabla, string nombreDataTR, string valueDataTR, string classValue, string value)
        {
            RetryStaleAction(() =>
            {
                IWebElement fila = _wait.Until(driver =>
                    driver.FindElement(By.XPath($"//table[@id='{idTabla}']//tr[@data-{nombreDataTR}='{valueDataTR}']")));

                IWebElement campoTexto = fila.FindElement(By.CssSelector($".{classValue}"));
                campoTexto.Clear();
                campoTexto.SendKeys(value);
            }, errorMessage: $"Error en tabla dinámica {idTabla}");
        }

        public IWebElement GetLastRowTable(string nameTable)
        {
            return RetryStaleElement(() =>
            {
                IWebElement tabla = GetElementId(nameTable);
                IWebElement tbody = tabla.FindElement(By.TagName("tbody"));
                return GetTbodyElement(tbody).Last();
            }, errorMessage: $"Error obteniendo última fila de tabla {nameTable}");
        }

        public IWebElement GetLastRowTbody(string nameTbody)
        {
            return RetryStaleElement(() => GetRowsTBody(nameTbody).Last(),
                errorMessage: $"Error obteniendo última fila de tbody {nameTbody}");
        }

        private IList<IWebElement> GetRowsTBody(string nameTbody)
        {
            return RetryStaleElement(() =>
            {
                var tBody = GetElementId(nameTbody);
                return GetTbodyElement(tBody);
            }, errorMessage: $"Error obteniendo filas de tbody {nameTbody}");
        }

        public IList<IWebElement> GetRowsTableDiv(string nameDiv)
        {
            return RetryStaleElement(() =>
            {
                IList<IWebElement> div = GetElementsId(nameDiv);
                if (div.Count > 0)
                {
                    IList<IWebElement> tbody = div.First().FindElements(By.TagName("tbody"));
                    return tbody == null || tbody.Count == 0 ? null : GetTbodyElement(tbody.First());
                }
                return null;
            }, errorMessage: $"Error obteniendo filas de div {nameDiv}");
        }

        private IList<IWebElement> GetTbodyElement(IWebElement tBody)
        {
            return RetryStaleElement(() =>
            {
                IList<IWebElement> rows = _wait.Until(driver =>
                {
                    var tabla = tBody.FindElements(By.TagName("tr"));
                    return (tabla != null && tabla.Count > 0) ? tabla : null;
                });
                return rows;
            }, errorMessage: "Error obteniendo elementos de tbody");
        }

        //EVENTOS
        public void Click(string idControl)
        {
            RetryStaleAction(() =>
            {
                Actions action = new Actions(_driver);
                IWebElement button = GetElementId(idControl);
                action.MoveToElement(button).Build().Perform();
                button.Click();
            }, errorMessage: $"Error al hacer click en {idControl}");
        }

        //DIALOG
        public IWebElement GetElementDialog()
        {
            return RetryStaleElement(() =>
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
            }, errorMessage: "Error obteniendo diálogo");
        }

        public void ClickDialogButton(string buttonText)
        {
            RetryStaleAction(() =>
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
                    throw new InvalidOperationException("Dialog no visible.");
                }
            }, errorMessage: $"Error al hacer click en botón {buttonText}");
        }

        //NAVEGACION MENÚ
        public void GoToMenu(string idMenuHeader, string[] lSubMenus)
        {
            RetryStaleAction(() =>
            {
                Click(idMenuHeader);
                GoToSubMenu(lSubMenus);
            }, errorMessage: $"Error navegando al menú {idMenuHeader}");
        }

        public void GoToSubMenu(string[] lSubMenus)
        {
            RetryStaleAction(() =>
            {
                try
                {
                    Actions action = new Actions(_driver);
                    IWebElement SubmenuElement = null;

                    foreach (string menu in lSubMenus)
                    {
                        SubmenuElement = _wait.Until(ExpectedConditions.ElementToBeClickable(By.LinkText(menu)));
                        action.MoveToElement(SubmenuElement).Build().Perform();
                        Thread.Sleep(200); // Pequeña pausa para estabilidad
                    }

                    if (SubmenuElement != null)
                    {
                        ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView(true);", SubmenuElement);
                        ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", SubmenuElement);
                    }
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException("Submenu no encontrado.");
                }
            }, errorMessage: "Error navegando submenús");
        }

        public void GoToUrl(string urlMenu)
        {
            RetryStaleAction(() =>
            {
                _driver.Navigate().GoToUrl(Path.Combine(EnviromentLocal.PATH_URL, urlMenu));
            }, errorMessage: $"Error navegando a URL {urlMenu}");
        }

        //VARIOS
        private IWebElement GetElementId(string id)
        {
            return RetryStaleElement(() => _driver.FindElement(By.Id(id)),
                errorMessage: $"Elemento con ID {id} no encontrado");
        }

        public IList<IWebElement> GetElementsId(string id)
        {
            return RetryStaleElement(() =>
            {
                IWebElement div = _wait.Until(ExpectedConditions.ElementExists(By.Id(id)));
                return _driver.FindElements(By.Id(id));
            }, errorMessage: $"Elementos con ID {id} no encontrados");
        }

        private IWebElement GetElementClass(string className)
        {
            return RetryStaleElement(() => _driver.FindElement(By.ClassName(className)),
                errorMessage: $"Elemento con clase {className} no encontrado");
        }
    }
    */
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
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(EnviromentLocal.duracion));
            IList<IWebElement> rows = wait.Until(driver =>
            {
                var tabla = tBody.FindElements(By.TagName("tr"));
                return (tabla != null && tabla.Count > 0) ? tabla : null;
            });
            //IList<IWebElement> rows = tBody.FindElements(By.TagName("tr"));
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
            try
            {
                WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));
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
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].scrollIntoView(true);", SubmenuElement);
                ((IJavaScriptExecutor)_driver).ExecuteScript("arguments[0].click();", SubmenuElement);
                //SubmenuElement.Click();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Submenu no encontrado.");
            }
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
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(EnviromentLocal.duracion));
            IWebElement div = wait.Until(ExpectedConditions.ElementExists(By.Id(id)));
            return _driver.FindElements(By.Id(id));
        }
        private IWebElement GetElementClass(string className)
        {
            return _driver.FindElement(By.ClassName(className));
        }
    }
}
