using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALAR.TEST.Helpers
{
    public class AjaxHerper
    {
        public static void AjaxToComplete(IWebDriver driver)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(EnviromentLocal.duracion));
            wait.Until(d =>
            {
                var fondoEspera = d.FindElements(By.ClassName("fondoEsperaAjax")).FirstOrDefault();
                return fondoEspera == null || !fondoEspera.Displayed;
            });
        }
    }
}
