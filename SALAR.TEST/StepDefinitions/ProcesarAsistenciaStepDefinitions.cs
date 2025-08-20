using System;
using System.Diagnostics;
using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using SALAR.TEST.Helpers;
using SALAR.TEST.Models;
using SALAR.TEST.Varios;
using SeleniumExtras.WaitHelpers;

namespace SALAR.TEST.StepDefinitions
{
    [Binding]
    public class ProcesarAsistenciaStepDefinitions
    {
        #region Variables
        private IWebDriver? _driver;
        Elements? element;
        private List<Subestacion> lSubestaciones = [];
        #endregion

        #region GIVEN THEN WEN
        [BeforeScenario]
        public void BeforeScenario()
        {
            CultureInfo cultura = new CultureInfo("es-MX");
            CultureInfo.CurrentCulture = cultura;
            CultureInfo.CurrentUICulture = cultura;
        }

        [Given("El usuario se autentica en el sistema con las credenciales válidas")]
        public void GivenElUsuarioSeAutenticaEnElSistemaConLasCredencialesValidas()
        {
            Autenticacion autenticacion = new Autenticacion();
            _driver = autenticacion.Autenticar();
            element = new Elements(_driver);
        }

        [Given("Ingresa a la pantalla de procesamiento por regional")]
        public void GivenIngresaALaPantallaDeProcesamientoPorRegional()
        {
            element.GoToMenu("pnlSeparadorAsistencia", [ "Procesamiento de resultados", "Procesar por regional" ]);
        }

        [Given("Se seleccionan las siguiente subestaciones para el procesamiento:")]
        public void GivenSeSeleccionanLasSiguienteSubestacionesParaElProcesamiento(DataTable dataTable)
        {
            foreach (DataTableRow item in dataTable.Rows)
            {
                lSubestaciones.Add(new Subestacion
                {
                    Id = Convert.ToInt32(item["Id"]),
                    MostrarDetalle = item["MostrarDetalle"].ToString().Equals("S", StringComparison.OrdinalIgnoreCase)
                });
            }
        }

        [Given("Elimina el procesamiento de las subestaciones seleccionadas")]
        public void GivenEliminaElProcesamientoDeLasSubestacionesSeleccionadas()
        {
            EliminaElProcesamientoDeLasSubestacionesSeleccionadas();
        }

        [Given("Ingresa a la pantalla de programación de asistencia")]
        public void GivenIngresaALaPantallaDeProgramacionDeAsistencia()
        {
            element.GoToSubMenu(["Programación de horarios", "Programar por regional"]);
        }

        [Given("Reprograma las subestaciones seleccionadas de forma completa")]
        public void GivenReprogramaLasSubestacionesSeleccionadasDeFormaCompleta()
        {
            ReprogramaLasSubestacionesSeleccionadasDeFormaCompleta();
        }

        [When("Ingresa nuevamente a la pantalla de procesamiento por regional")]
        public void WhenIngresaNuevamenteALaPantallaDeProcesamientoPorRegional()
        {
            element.GoToSubMenu(["Procesamiento de resultados", "Procesar por regional"]);
        }

        [When("Procesa las asistencias de las subestaciones seleccionadas")]
        public void WhenProcesaLasAsistenciasDeLasSubestacionesSeleccionadas()
        {
            ProcesaLasAsistenciasDeLasSubestacionesSeleccionadas();
        }

        [Then("Verifica que la asistencia fue procesada para las subestaciones seleccionadas")]
        public void ThenVerificaQueLaAsistenciaFueProcesadaParaLasSubestacionesSeleccionadas()
        {
            VerificaQueLaAsistenciaFueProcesadaParaLasSubestacionesSeleccionadas();
        }
        #endregion

        #region Metodos
        void EliminaElProcesamientoDeLasSubestacionesSeleccionadas()
        {
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(EnviromentLocal.duracion));
            IWebElement div = wait.Until(ExpectedConditions.ElementExists(By.Id("divResultado")));
            if (div != null)
            {
                Thread.Sleep(EnviromentLocal.duracion);
                foreach (Subestacion eSubestacion in lSubestaciones)
                {
                    Thread.Sleep(200);
                    IList<IWebElement> rows = wait.Until(driver =>
                    {
                        var tabla = element.GetRowsTableDiv("divResultado");
                        return (tabla != null && tabla.Count > 0) ? tabla : null;
                    });
                    //IList<IWebElement> rows = element.GetRowsTableDiv("divResultado");

                    var filteredRows = rows.Where(row => row.GetAttribute("idsubestacion") == eSubestacion.Id.ToString()).FirstOrDefault();
                    if (filteredRows != null && filteredRows.FindElements(By.ClassName("eliminar")).Count() > 0)
                    {
                        IWebElement btnEliminar = filteredRows.FindElement(By.ClassName("eliminar"));
                        if (btnEliminar != null)
                        {
                            btnEliminar.Click();

                            element.ClickDialogButton("SI");
                            AjaxHerper.AjaxToComplete(_driver);
                            element.ClickDialogButton("Aceptar");
                        }
                    }
                }
            }
        }

        void ReprogramaLasSubestacionesSeleccionadasDeFormaCompleta()
        {
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(EnviromentLocal.duracion));
            wait.Until(driver => driver.FindElement(By.Id("divResultado")).Displayed);
            IWebElement div = wait.Until(ExpectedConditions.ElementExists(By.Id("divResultado")));
            if (div != null)
            {
                foreach (Subestacion eSubestacion in lSubestaciones)
                {
                    Thread.Sleep(200);
                    IList<IWebElement> rows = wait.Until(driver =>
                    {
                        var divActual = driver.FindElements(By.Id("divResultado"));

                        IList<IWebElement> tbody = divActual.First().FindElements(By.TagName("tbody"));
                        return tbody == null || tbody.Count == 0 ? null : tbody.First().FindElements(By.TagName("tr"));

                        /*var tabla = element.GetRowsTableDiv("divResultado");
                        return (tabla != null && tabla.Count > 0) ? tabla : null;*/
                    });

                    //IList<IWebElement> rows = element.GetRowsTableDiv("divResultado");
                    IWebElement filteredRows = rows.Where(row => row.GetAttribute("data-idsubestacion") == eSubestacion.Id.ToString()).FirstOrDefault();
                    if (filteredRows != null)
                    {
                        IWebElement btnReprogramar = filteredRows.FindElement(By.ClassName("reprogramar"));
                        if (btnReprogramar != null)
                        {
                            btnReprogramar.Click();

                            IWebElement modalReprogramacion = ModalHelper.ElementModalVisible(_driver, "divReprogramar");

                            IWebElement radioButton = modalReprogramacion.FindElement(By.CssSelector($"input[type='radio'][class='completa']"));
                            radioButton.Click();

                            element.ClickDialogButton("Reprogramar");
                            AjaxHerper.AjaxToComplete(_driver);
                            element.ClickDialogButton("Aceptar");
                        }
                    }
                }
            }
        }

        void ProcesaLasAsistenciasDeLasSubestacionesSeleccionadas()
        {
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(EnviromentLocal.duracion));
            wait.Until(driver => driver.FindElement(By.Id("divResultado")).Displayed);
            IWebElement div = wait.Until(ExpectedConditions.ElementExists(By.Id("divResultado")));

            if (div != null)
            {
                foreach (Subestacion eSubestacion in lSubestaciones)
                {
                    Thread.Sleep(200);
                    IList<IWebElement> rows = wait.Until(driver =>
                    {
                        var tabla = element.GetRowsTableDiv("divResultado");
                        return (tabla != null && tabla.Count > 0) ? tabla : null;
                    });
                    var filteredRows = rows.Where(row => row.GetAttribute("idsubestacion") == eSubestacion.Id.ToString()).FirstOrDefault();
                    if (filteredRows != null && filteredRows.FindElements(By.ClassName("procesar")).Count() > 0)
                    {
                        IWebElement btnProcesar = filteredRows.FindElement(By.ClassName("procesar"));
                        if (btnProcesar != null)
                        {
                            btnProcesar.Click();

                            element.ClickDialogButton("SI");
                            AjaxHerper.AjaxToComplete(_driver);
                            element.ClickDialogButton("Aceptar");
                        }
                    }
                }
            }
        }

        void VerificaQueLaAsistenciaFueProcesadaParaLasSubestacionesSeleccionadas()
        {
            List<string> lMensajes = new List<string>();
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(EnviromentLocal.duracion));
            IWebElement div = wait.Until(ExpectedConditions.ElementExists(By.Id("divResultado")));
            if (div != null)
            {
                Thread.Sleep(EnviromentLocal.duracion);
                foreach (Subestacion eSubestacion in lSubestaciones)
                {
                    Thread.Sleep(EnviromentLocal.duracion);
                    IList<IWebElement> rows = element.GetRowsTableDiv("divResultado");
                    var filteredRows = rows.Where(row => row.GetAttribute("idsubestacion") == eSubestacion.Id.ToString()).FirstOrDefault();
                    if (filteredRows == null || filteredRows.FindElements(By.ClassName("eliminar")).Count() == 0)
                    {
                        lMensajes.Add($"La subeestación '{eSubestacion.Id}' no se ha programado.");
                    }
                    Thread.Sleep(EnviromentLocal.duracion);
                }
                if (lMensajes.Count() > 0)
                {
                    throw new Exception(string.Join("\n", lMensajes));
                }
                else
                {
                    // Obtén la URL actual
                    string currentUrl = _driver.Url;
                    if (lSubestaciones.Any(x => x.MostrarDetalle))
                    {
                        foreach (Subestacion eSubestacion in lSubestaciones.Where(x=>x.MostrarDetalle))
                        {
                            string url = $"{EnviromentLocal.PATH_URL}asis/revisiones.aspx?IdSubestacion={eSubestacion.Id}&Anio=2009&Mes=10";
                            //Process.Start(new ProcessStartInfo("cmd", $"/c start {url}") { CreateNoWindow = true });
                            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true , CreateNoWindow = true });
                        }    
                    }
                    else
                    {
                        Process.Start(new ProcessStartInfo(currentUrl) { UseShellExecute = true, CreateNoWindow = true });
                    }
                }
            }
            else
            {
                throw new Exception("No existen procesamientos de asistencia.");
            }
            _driver.Quit();
        }
        #endregion
    }
}
