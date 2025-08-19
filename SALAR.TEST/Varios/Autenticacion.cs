using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALAR.TEST.Varios
{
    public class Autenticacion
    {
        IWebDriver driver;
        public Autenticacion()
        {
            Configurar();
        }

        private void Configurar()
        {
            Navegador navegador = new Navegador();
            driver = navegador.ConfigurarDriver();
        }

        public IWebDriver Autenticar()
        {
            driver.Navigate().GoToUrl(Path.Combine(EnviromentLocal.PATH_URL, "ingresar.aspx"));

            driver.FindElement(By.Id("txbCuenta")).SendKeys(EnviromentLocal.cuenta);
            driver.FindElement(By.Id("txbContrasena")).SendKeys(EnviromentLocal.contrasena);
            // Localiza el elemento select
            IWebElement dropdown = driver.FindElement(By.Id("ddlEmpresa"));

            // Crea una instancia de SelectElement
            SelectElement selectElement = new SelectElement(dropdown);

            // Selecciona por valor
            selectElement.SelectByValue(EnviromentLocal.idEmpresa.ToString());

            driver.FindElement(By.Id("btnIngresar")).Click();
            return driver;
        }
    }
}
