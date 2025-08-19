using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SALAR.TEST.Varios
{
    public class Navegador
    {
        public Navegador() { }

        public IWebDriver ConfigurarDriver()
        {
            IWebDriver driver;
            if (EnviromentLocal.Navegador == Constantes.NAVEGADOR_DRIVERTIPO_EDGE)
            {
                EdgeOptions options = new EdgeOptions();
                options.AddArgument("--no-first-run");
                options.AddArgument("--disable-default-apps");
                options.AddArgument("--ignore-certificate-errors");
                options.AddArgument("--disable-web-security");
                options.AddArgument("--allow-running-insecure-content");
                //options.AddArgument("--start-fullscreen");
                if (!EnviromentLocal.mostrarNavegador)
                {
                    options.AddArgument("--headless");
                    options.AddArgument("--disable-gpu");
                }
                driver = new EdgeDriver(options);
            }
            else if (EnviromentLocal.Navegador == Constantes.NAVEGADOR_DRIVERTIPO_CHROME)
            {
                ChromeOptions options = new ChromeOptions();
                // Argumentos comunes
                options.AddArgument("--no-first-run");
                options.AddArgument("--disable-default-apps");
                options.AddArgument("--ignore-certificate-errors");
                options.AddArgument("--disable-web-security");
                options.AddArgument("--allow-running-insecure-content");
                options.AddArgument("--start-fullscreen");

                //Contraseña debil
                // Desactiva la gestión de contraseñas de Chrome
                options.AddUserProfilePreference("credentials_enable_service", false);
                options.AddUserProfilePreference("profile.password_manager_enabled", false);

                // Opcional: Inicia en modo incógnito para evitar sesiones previas
                options.AddArgument("--incognito");

                // Opcional: Desactiva automatizaciones visibles (útil para CI/CD)
                options.AddArgument("--disable-infobars");
                options.AddArgument("--disable-notifications");
                options.AddArgument("--disable-popup-blocking");

                // Modo headless si no se debe mostrar el navegador
                if (!EnviromentLocal.mostrarNavegador)
                {
                    options.AddArgument("--headless");
                    options.AddArgument("--disable-gpu");
                }
                driver = new ChromeDriver(options);
            }
            else if ((int)EnviromentLocal.Navegador == Constantes.NAVEGADOR_DRIVERTIPO_FIREFOX)
            {
                FirefoxOptions options = new FirefoxOptions();

                // Argumentos comunes (Firefox usa preferencias en lugar de argumentos para algunas configuraciones)
                options.SetPreference("browser.startup.firstrun", false); // Equivalente a --no-first-run
                options.SetPreference("browser.defaultApps.check", false); // Equivalente a --disable-default-apps
                options.SetPreference("network.certificate.allow_invalid", true); // Equivalente a --ignore-certificate-errors
                options.SetPreference("security.mixed_content.block_active_content", false); // Equivalente a --allow-running-insecure-content
                options.SetPreference("security.fileuri.strict_origin_policy", false); // Equivalente a --disable-web-security
                driver.Manage().Window.Maximize();

                // Modo headless si no se debe mostrar el navegador
                if (!EnviromentLocal.mostrarNavegador)
                {
                    options.AddArgument("--headless");
                }
                driver = new FirefoxDriver(options);
            }
            driver.Manage().Window.Maximize();
            return driver;
        }
    }
}
