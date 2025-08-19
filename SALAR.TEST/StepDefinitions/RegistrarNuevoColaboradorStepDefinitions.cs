using System;
using System.Globalization;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using Reqnroll;
using SALAR.TEST.Models.Empleado;
using SALAR.TEST.Varios;
using SeleniumExtras.WaitHelpers;

namespace SALAR.TEST.StepDefinitions
{
    [Binding]
    public class RegistrarNuevoColaboradorStepDefinitions
    {
        private IWebDriver _driver;
        [BeforeScenario]
        public void BeforeScenario()
        {
            CultureInfo cultura = new CultureInfo("es-MX");
            CultureInfo.CurrentCulture = cultura;
            CultureInfo.CurrentUICulture = cultura;
        }

        [Given("El usuario se autentica en el sistema con credenciales validas")]
        public void GivenElUsuarioSeAutenticaEnElSistemaConCredencialesValidas()
        {
            Autenticacion autenticacion = new Autenticacion();
            _driver = autenticacion.Autenticar();
        }

        [Given("Ingresa a la pantalla de nuevo registro de colaborador")]
        public void GivenIngresaALaPantallaDeNuevoRegistroDeColaborador()
        {
            //Se detecta el menu principal
            _driver.FindElement(By.Id("pnlSeparadorMovimientos")).Click();

            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            Actions action = new Actions(_driver);
            Thread.Sleep(EnviromentLocal.duracion);

            // Localizar el elemento menú por su nombre
            var Menu = wait.Until(ExpectedConditions.ElementIsVisible(By.LinkText("Altas")));
            action.MoveToElement(Menu).Build().Perform();
            Thread.Sleep(2000);

            // Localizar el elemento submenú por su clase
            IWebElement SubmenuElement = wait.Until(ExpectedConditions.ElementToBeClickable(By.LinkText("Registrar")));
            Thread.Sleep(EnviromentLocal.duracion);

            // Se selecciona el submenú
            SubmenuElement.Click();
        }

        [Given("Ingresa a la información necesaria del colaborador")]
        public void GivenIngresaALaInformacionNecesariaDelColaborador()
        {
            Thread.Sleep(EnviromentLocal.duracion);
            Elements elements = new Elements(_driver);

            CargarInformacionPersona(elements);
            CargarInformacionEmpleado(elements);
        }

        [When("Presiona la opcion Guardar")]
        public void WhenPresionaLaOpcionGuardar()
        {
            _driver.FindElement(By.CssSelector(".guardar")).Click();
        }

        [Then("verifica que la información registrada sea correcta")]
        public void ThenVerificaQueLaInformacionRegistradaSeaCorrecta()
        {
            WebDriverWait wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(20));

            bool registroExitoso = false;
            var elements = wait.Until(driver =>
            {
                var elems = driver.FindElements(By.ClassName("ui-dialog"));

                var modal = elems.FirstOrDefault(e => e.Displayed);
                if (modal != null)
                {
                    var modalContent = modal.FindElement(By.ClassName("ui-dialog-content"));
                    var content = modalContent.GetAttribute("innerHTML");
                    if (content.Split(new[] { "<br/>", "<br>" }, StringSplitOptions.None).Length == 1)
                    {
                        registroExitoso = true;
                        modal.FindElement(By.XPath("//button[text()='Aceptar']")).Click();
                    }
                }
                return modal;
            });

            if (!registroExitoso)
            {
                _driver.Quit();
                throw new Exception("Se mostró un mensaje de validación de error. La prueba ha fallado.");
            }
            Thread.Sleep(EnviromentLocal.duracion);
            _driver.Quit();
        }

        #region Metodos
        private void CargarInformacionPersona(Elements elements)
        {
            Persona ePersona = TraerInformacionColaborador().Persona;

            elements.SetValueIdText("txbPrimerNombre", ePersona.PrimerNombre);
            elements.SetValueIdText("txbSegundoNombre", ePersona.SegundoNombre);
            elements.SetValueIdText("txbTercerNombre", ePersona.TercerNombre);
            elements.SetValueIdText("txbApellidoPaterno", ePersona.ApellidoPaterno);
            elements.SetValueIdText("txbApellidoMaterno", ePersona.ApellidoMaterno);
            elements.SetValueIdText("txbApellidoCasada", ePersona.ApellidoCasada);
            elements.SetValueIdText("txbDocumentoIdentidad", ePersona.DocumentoIdentidad);
            elements.SetValueIdSelect("ddlEstadoCivil", ePersona.EstadoCivil.ToString());
            elements.SetValueIdSelect("ddlExtension", ePersona.CodigoExtensionDocumentoIdentidad);
            elements.SetValueIdSelect("ddlTipoDocumento", ePersona.IdTipoDocumentoIdentidad.ToString());
            elements.SetValueIdText("txbFechaNacimiento", ePersona.FechaNacimiento.ToString("dd/MM/yyyy"));
            elements.SetValueIdText("txbNombrePadre", ePersona.NombrePadre);
            elements.SetValueIdText("txbNombreMadre", ePersona.NombreMadre);
            elements.SetValueIdSelect("ddlNacionalidad", ePersona.IdPaisNacionalidad.ToString());
            elements.SetValueIdText("txbLugarNacimiento", ePersona.LugarNacimiento);
            elements.SetValueIdText("txbTelefonoFijo", ePersona.Telefonos);
            elements.SetValueIdText("txbTelefonoMovil", ePersona.TelefonoMovil);
            elements.SetValueIdText("txbDireccion", ePersona.Direccion);
            elements.SetValueIdSelect("ddlCiudad", ePersona.IdCiudad.ToString());
            elements.SetValueIdText("txbZona", ePersona.Zona);
            elements.SetValueIdText("txbProfesionOficio", ePersona.ProfesionOficio);
            elements.SetValueIdText("txbMatriculaProfesional", ePersona.MatriculaProfesional);
            elements.SelectIdRadioButton(ePersona.ViviendaPropia == "S" ? "rbtViviendaSi" : ePersona.ViviendaPropia == "N" ? "rbtViviendaNo" : "rbtViviendaDesconocido");
            elements.SelectIdRadioButton(ePersona.VehiculoPropio == "S" ? "rbtVehiculoSi" : ePersona.ViviendaPropia == "N" ? "rbtVehiculoNo" : "rbtViviendaDesconocido");
            elements.SetValueIdText("txbCorreo", ePersona.Correo);
            elements.SetValueIdSelect("ddlTipoSangre", ePersona.TipoSangre.ToString());
            elements.SetValueIdSelect("ddlFactorSangre", ePersona.FactorSangre.ToString());
            elements.SetValueIdText("txbConyuge", ePersona.Conyuge);
            elements.SetValueIdText("txbLugarTrabajoConyuge", ePersona.LugarTrabajoConyuge);
            elements.SetValueIdText("txbFechaNacimientoConyuge", ePersona.FechaNacimientoConyuge.HasValue ? ePersona.FechaNacimientoConyuge.Value.ToString("dd/MM/yyyy") : "");
            elements.SetValueIdText("txbTelefonoConyuge", ePersona.TelefonoConyuge);
            elements.SetValueIdText("txbDocumentoIdentidadConyuge", ePersona.DocumentoIdentidadConyuge);
            elements.SetValueIdText("txbContactoEmergencia", ePersona.ContactoEmergencia);
            elements.SetValueIdText("txbTelefonoEmergencia", ePersona.TelefonoEmergencia);
            elements.SetValueIdText("txbRelacionEmergencia", ePersona.RelacionEmergencia);
            elements.SetValueIdText("txbDireccionEmergencia", ePersona.DireccionEmergencia);
        }
        private void CargarInformacionEmpleado(Elements elements)
        {
            Colaborador eColaborador = TraerInformacionColaborador();
            Empleado eEmpleado = eColaborador.Empleado;
            Usuario eUsuario = eColaborador.Usuario;
            List<EmpleadoUnidadNegocio> lUnidadesNegocio = eColaborador.EmpleadoUnidadNegocio;
            List<EmpleadoDivision> lDivisiones = eColaborador.EmpleadoDivision;

            elements.SetValueIdText("txbCodigoEmpleado", eEmpleado.CodigoEmpleado);
            elements.SetValueIdText("txbFechaIngreso", eEmpleado.FechaIngreso.ToString("dd/MM/yyyy"));
            elements.SetValueIdText("txbFechaIngresoVacaciones", eEmpleado.FechaIngresoVacaciones.ToString("dd/MM/yyyy"));
            elements.SetValueIdText("txbFechaIngresoAntiguedadVacaciones", eEmpleado.FechaIngresoAntiguedadVacaciones.ToString("dd/MM/yyyy"));
            elements.SetValueIdText("txbFechaIngresoCajaSalud", eEmpleado.FechaIngresoCajaSalud.ToString("dd/MM/yyyy"));
            elements.SetValueIdText("txbFechaIngresoBonoAntiguedad", eEmpleado.FechaIngresoBonoAntiguedad.ToString("dd/MM/yyyy"));
            elements.SetValueIdText("txbDiasAntiguedadAdicional", eEmpleado.DiasAntiguedadAdicionales.ToString());

            elements.SetValueIdSelect("ddlMotivoMovimientoIngreso", eEmpleado.IdMotivoMovimientoIngreso.ToString());
            elements.SetValueIdSelect("ddlModalidadTrabajo", eEmpleado.IdModalidadTrabajo.ToString());
            elements.SetValueIdText("txbTelefonoFijoTrabajo", eEmpleado.TelefonoFijo);
            elements.SetValueIdText("txbTelefonoMovilTrabajo", eEmpleado.TelefonoMovil);
            elements.SetValueIdText("txbCorreoTrabajo", eEmpleado.Correo);
            elements.SetValueIdText("txbDireccionTrabajo", eEmpleado.Direccion);

            Thread.Sleep(500);
            elements.SetValueIdSelect("_ddlUnidad2", eEmpleado.IdCentroNivel2.ToString());
            if (eEmpleado.IdCentroNivel3.HasValue)
            {
                Thread.Sleep(500);
                elements.SetValueClassSelect("unidadNivel3", eEmpleado.IdCentroNivel3.ToString());
                if (eEmpleado.IdCentroNivel4.HasValue)
                {
                    Thread.Sleep(500);
                    elements.SetValueClassSelect("unidadNivel4", eEmpleado.IdCentroNivel4.ToString());
                    if (eEmpleado.IdCentroNivel5.HasValue)
                    {
                        Thread.Sleep(500);
                        elements.SetValueClassSelect("unidadNivel5", eEmpleado.IdCentroNivel5.ToString());
                        if (eEmpleado.IdCentroNivel6.HasValue)
                        {
                            Thread.Sleep(500);
                            elements.SetValueClassSelect("unidadNivel6", eEmpleado.IdCentroNivel6.ToString());
                            if (eEmpleado.IdCentroNivel7.HasValue)
                            {
                                Thread.Sleep(500);
                                elements.SetValueClassSelect("unidadNivel7", eEmpleado.IdCentroNivel7.ToString());
                            }
                        }
                    }
                }
            }

            Thread.Sleep(500);
            lUnidadesNegocio.ForEach(unidadesNegocio =>
            {
                elements.SetValueIdSelect("ddlUnidadNegocio", unidadesNegocio.IdUnidadNegocio.ToString());
                elements.SetValueDynamicTable("tlbUnidadNegocio", "id", unidadesNegocio.IdUnidadNegocio.ToString(), "porcentaje", unidadesNegocio.Porcentaje.ToString());
                Thread.Sleep(500);
            });
            Thread.Sleep(500);
            lDivisiones.ForEach(division =>
            {
                elements.SetValueIdSelect("ddlDivision", division.IdDivision.ToString());
                elements.SetValueDynamicTable("tlbDivision", "id", division.IdDivision.ToString(), "porcentaje", division.Porcentaje.ToString());
                Thread.Sleep(500);
            });

            elements.SetValueIdSelect("ddlSubestacion", eEmpleado.IdSubestacion.ToString());
            Thread.Sleep(700);
            elements.SetValueIdSelect("ddlSubregional", eEmpleado.IdSubregional.ToString());
            Thread.Sleep(700);
            elements.SetValueIdSelect("ddlOficina", eEmpleado.IdOficina.ToString());
            Thread.Sleep(700);
            elements.SetValueIdSelect("ddlCargo", eEmpleado.IdCargo.ToString());

            //elements.SetValueAutocomplete("txbEmpleadoSuperior", eEmpleado.NombreEmpleadoSuperior, eEmpleado.IdEmpleadoSuperior.ToString());

            elements.SetValueIdSelect("ddlSucursalMinisterio", eEmpleado.IdSucursalMinisterio.ToString());


            elements.SelectedRadioButton("tdSindicalizado", eEmpleado.EstaSindicalizado);

            elements.SetValueIdSelect("ddlClasificacionLaboral", eEmpleado.IdClasificacionLaboral.ToString());
            elements.SetValueIdText("txbNumeroContrato", eEmpleado.NumeroContrato);
            elements.SetValueIdSelect("ddlModalidadContrato", eEmpleado.IdModalidadContrato.ToString());
            elements.SetValueIdSelect("ddlTipoContrato", eEmpleado.IdTipoContrato.ToString());

            if (eEmpleado.IdEmpleadoAutorizadorContratacion.HasValue && !string.IsNullOrEmpty(eEmpleado.NombreEmpleadoAutorizadorContratacion))
            {
                elements.SetValueAutocomplete("txbEmpleadoAutorizadorContratacion", eEmpleado.NombreEmpleadoAutorizadorContratacion, eEmpleado.IdEmpleadoAutorizadorContratacion.Value.ToString());
            }

            elements.SetValueIdText("txbMotivoContratacion", eEmpleado.MotivoContratacion);
            elements.SetValueIdText("txbFechaRatificacion", eEmpleado.FechaRatificacion.HasValue ? eEmpleado.FechaRatificacion.Value.ToString("dd/MM/yyyy") : "");
            elements.SetValueIdText("txbFechaRenovacionContrato", eEmpleado.FechaUltimaRenovacionContrato.HasValue ? eEmpleado.FechaUltimaRenovacionContrato.Value.ToString("dd/MM/yyyy") : "");

            //*HEREDEROS*/
            {
                foreach (var heredero in eColaborador.EmpleadoHeredero)
                {
                    elements.Click("btnAgregar");
                    Thread.Sleep(500);
                    IWebElement row = elements.GetLastRowTbody("tbodyHerederos");
                    elements.SetValueClassText(row, "nombre", heredero.Nombre);
                    if (heredero.FechaNacimiento.HasValue)
                    {
                        elements.SetValueClassText(row, "fecha", heredero.FechaNacimiento.Value.ToString("dd/MM/yyyy"));
                    }
                    elements.SetValueClassText(row, "relacion", heredero.Relacion);
                    elements.SetValueClassSelect(row, "genero", heredero.Sexo);
                    elements.SetValueClassText(row, "numero", heredero.NumeroDocumento);
                    elements.SetValueClassSelect(row, "tipo", heredero.IdTipoDocumentoIdentidad.ToString());
                    elements.SetValueClassText(row, "participacion", heredero.ParticipacionPorcentual.ToString());
                }
            }

            elements.SelectIdRadioButton(eEmpleado.ModoHaberBasico == 1 ? "rbtMHB_MontoMensual" : "rbtMHB_JornalHora");
            elements.SetValueIdText("txbHaberBasico", eEmpleado.HaberBasico.ToString());
            elements.SetValueIdText("txbMontoBaseCalculoAsistencia", eEmpleado.MontoBaseCalculosAsistencia.ToString());

            elements.SelectIdRadioButton(eEmpleado.ModoQuincena == 1 ? "rbtModoQuincenaPocentaje" : "rbtModoQuincenaMonto");
            elements.SetValueIdText("txbValorModoQuincena", eEmpleado.MontoQuincena.ToString());
            elements.SelectIdRadioButton(eEmpleado.SujetoABonoAntiguedad == "S" ? "rbtBonoAntiguedadSI" : "rbtBonoAntiguedadNO");
            elements.SelectIdRadioButton(eEmpleado.AguinaldoDesdePrimerMes == "S" ? "rbtAguinaldoMesSI" : "rbtAguinaldoMesNO");

            elements.SelectIdRadioButton(eEmpleado.AplicaAguinaldo2 == "S" ? "rbtAplicaAguinaldo2SI" : "rbtAplicaAguinaldo2NO");
            elements.SelectIdRadioButton(eEmpleado.AplicaRetroactivo == "S" ? "rbtRetroactivoSi" : "rbtRetroactivoNo");
            elements.SelectIdRadioButton(eEmpleado.AplicaPrima == "S" ? "rbtPrimaSI" : "rbtPrimaNO");
            elements.SelectIdRadioButton(eEmpleado.EnviarBoleta == "S" ? "rbtEnviarBoletaSi" : "rbtEnviarBoletaNo");
            elements.SelectIdRadioButton(eEmpleado.ExcluibleDePlanillas == "S" ? "rbtExcluiblePlanillaSI" : "rbtExcluiblePlanillaNO");

            elements.SelectedRadioButton("tdFormaCalculoIndemnizacionQuinquenio", eEmpleado.FormaCalculoIndemnizacionTiempoTrabajadoQuinquenio.ToString());

            if (eEmpleado.IdUltimoQuinquenioConsolidadoQuinquenios.HasValue && eEmpleado.FormaCalculoIndemnizacionTiempoTrabajadoQuinquenio == 5)
            {
                elements.SetValueIdSelect("ddlUltimoQuinquenioConsolidado", eEmpleado.IdUltimoQuinquenioConsolidadoQuinquenios.ToString());
            }

            elements.SelectedRadioButton("tdFormaCalculoIndemnizacionRetiro", eEmpleado.FormaCalculoIndemnizacionTiempoTrabajadoQuinquenio.ToString());
            if (eEmpleado.IdUltimoQuinquenioConsolidadoRetiro.HasValue && eEmpleado.FormaCalculoIndemnizacionTiempoTrabajadoQuinquenio == 5)
            {
                elements.SetValueIdSelect("ddlUltimoQuinquenioConsolidadoRetiro", eEmpleado.IdUltimoQuinquenioConsolidadoRetiro.ToString());
            }

            elements.SelectIdRadioButton(eEmpleado.AplicaAportesPatronales == "S" ? "rbtAplicaAportePatronalSI" : "rbtAplicaAportePatronalNO");
            elements.SelectIdRadioButton(eEmpleado.IncluirEnSubsidioFrontera == "S" ? "rbtIncluirenSubsidioFornteraOficinaSI" : "rbtIncluirenSubsidioFornteraOficinaNO");
            elements.SelectIdRadioButton(eEmpleado.ModoCalculoAntiguedad == 1 ? "rbtAntiguedadRegular" : "rbtAntiguedadHaberBasico");

            elements.SetValueIdText("txbCodigoContable", eEmpleado.CodigoContable);
            elements.SetValueIdSelect("ddlTipoManoObra", eEmpleado.IdTipoManoObra.ToString());

            Thread.Sleep(500);
            eColaborador.EmpleadoCentroCosto.ForEach(centro =>
            {
                elements.SetValueIdSelect("ddlCentroCosto", centro.IdCentroCosto.ToString());
                elements.SetValueDynamicTable("tlbCentoCosto", "id", centro.IdCentroCosto.ToString(), "porcentaje", centro.Porcentaje.ToString());
                Thread.Sleep(500);
            });

            elements.SelectIdRadioButton(eEmpleado.AplicaAFP == "S" ? "rbtAplicaAFPSI" : "rbtAplicaAFPNO");
            elements.SetValueIdText("txbNumeroUnicoAsignado", eEmpleado.NumeroUnicoAsignado);
            elements.SetValueIdSelect("ddlPensiones", eEmpleado.IdAdministradoraPensiones.ToString());
            elements.SelectIdRadioButton(eEmpleado.Jubilado == "S" ? "rbJubiladoSi" : "rbJubiladoNo");
            elements.SelectIdRadioButton(eEmpleado.AportaAFP == "S" ? "rbAfpSi" : "rbAfpNo");
            elements.SetValueIdSelect("ddlSucursalAFP", eEmpleado.IdSucursalAFP.ToString());
            elements.SetValueIdSelect("ddlTipoAsegurado", eEmpleado.IdTipoAsegurado.ToString());
            elements.SelectIdRadioButton(eEmpleado.AplicaCajaSalud == "S" ? "rbtCajaSaludSi" : "rbtCajaSaludNo");
            elements.SetValueIdSelect("ddlCajaSalud", eEmpleado.IdCajaSalud.ToString());
            elements.SetValueIdText("txbNumeroAseguradoCaja", eEmpleado.NumeroAseguradoCaja);
            elements.SetValueIdText("txbLugarExpedicionCajaSalud", eEmpleado.LugarExpedicionCaja);
            if (eEmpleado.FechaExpedicionCaja.HasValue)
            {
                elements.SetValueIdText("txbFechaExpedicionCajaSalud", eEmpleado.FechaExpedicionCaja.Value.ToString("dd/MM/yyyy"));
            }
            elements.SetValueIdSelect("ddlSucursalCaja", eEmpleado.IdSucursalCaja.ToString());


            elements.SelectIdRadioButton(eEmpleado.AplicaPlanillaTributaria == "S" ? "rbtAplicaPlanillaTributariaSI" : "rbtAplicaPlanillaTributariaNO");
            elements.SelectIdRadioButton(eEmpleado.SueldoNetoCeroPlanillaTributaria == "S" ? "rbtSueldoNetoCeroSI" : "rbtSueldoNetoCeroNO");
            elements.SetValueIdText("txbCodigoDependienteRCIVA", eEmpleado.CodigoDependienteRCIVA);
            elements.SetValueIdText("txbSaldoRCIVAInicial", eEmpleado.SaldoRCIVAInicial.ToString());
            elements.SetValueIdSelect("ddlPeriodoSaldoRCIVAMes", eEmpleado.PeriodoSaldoRCIVAInicial.Value.Month.ToString());
            elements.SetValueIdSelect("ddlPeriodoSaldoRCIVAAnio", eEmpleado.PeriodoSaldoRCIVAInicial.Value.Year.ToString());

            elements.SetValueIdSelect("ddlFormaPago", eEmpleado.FormaPago.ToString());
            elements.SetValueIdSelect("ddlTipoCuenta", eEmpleado.IdTipoCuentaBancaria.ToString());
            elements.SetValueIdText("txbCuentaBancaria", eEmpleado.CuentaBancaria);
            elements.SetValueIdSelect("ddlBanco", eEmpleado.IdBanco.ToString());
            elements.SetValueIdSelect("ddlSucursalBancaria", eEmpleado.IdSucursalBancaria.ToString());
            elements.SetValueIdText("txbCodigoClienteBancario", eEmpleado.CodigoClienteBancario);


            elements.SelectIdRadioButton(eEmpleado.EsPersonaConDiscapacidad == "S" ? "rbtEsDiscapacidadSi" : "rbtEsDiscapacidadNo");
            elements.SelectIdRadioButton(eEmpleado.EsTutorDePersonaConDiscapacidad == "S" ? "rbtEsTutorDiscapacitadoSi" : "rbtEsTutorDiscapacitadoNo");

            elements.SetValueIdText("txbTallaCamisa", eEmpleado.TallaCamisa);
            elements.SetValueIdText("txbTallaPantalon", eEmpleado.TallaPantalon);
            elements.SetValueIdText("txbTallaZapato", eEmpleado.TallaZapato);

            elements.SetValueIdText("txbCodigoAsistencia", eEmpleado.CodigoAsistencia);
            elements.SetValueIdSelect("ddlDiasTrabajadosMes", eEmpleado.DiasTrabajadosMes.ToString());
            elements.SelectedRadioButton("tdControlarAsistencia", eEmpleado.ControlarAsistencia);
            elements.SetValueIdSelect("ddlModoClasificacionHE", eEmpleado.ModoClasificacionHorasExtras.ToString());
            elements.SelectedRadioButton("tdBonoHorasExtras", eEmpleado.AplicaHorasExtras);
            elements.SelectedRadioButton("tdBonoHorasExtrasNocturnas", eEmpleado.AplicaHorasExtrasNocturnas);
            elements.SetValueIdText("txbHoraTrabajoxMesExtra", eEmpleado.HorasTrabajoMesHorasExtras.ToString());
            elements.SetValueIdText("txbHorasTrabajo", eEmpleado.HorasTrabajoDia.ToString());
            elements.SelectedRadioButton("tdHorasConvenio", eEmpleado.AplicaHorasExtrasConvenio);
            elements.SelectedRadioButton("tdBonoRecargoNocturno", eEmpleado.AplicaRecargoNocturno);
            elements.SetValueIdText("txbHoraTrabajoxMesNocturno", eEmpleado.HorasTrabajoMesRecargoNocturno.ToString());
            elements.SetValueIdText("txbPorcentajeRecargoNocturno", eEmpleado.PorcentajeRecargoNocturno.ToString());
            elements.SelectedRadioButton("tdAplicaDescuentosFaltas", eEmpleado.AplicaDescuentoFaltas);
            elements.SelectedRadioButton("tdAplicaDescuentosAtrasos", eEmpleado.AplicaDescuentoAtrasos);
            elements.SelectedRadioButton("tdAplicaAusentismosIntermedios", eEmpleado.HabilitarCalculoAtrasosPorAusentismosIntermedios);
            elements.SelectedRadioButton("tdRecibeDominicales", eEmpleado.RecibeDominicales);
            elements.SelectedRadioButton("tdRecibeDomingosTrabajados", eEmpleado.RecibeDomingosTrabajados);
            elements.SetValueIdText("txbHorasTrabajoDomingoTrabajado", eEmpleado.HorasTrabajoDiaDomingoTrabajado.ToString());
            elements.SelectedRadioButton("tdRecibeFeriadosTrabajados", eEmpleado.RecibeFeriadosTrabajados);
            elements.SetValueIdText("txbHorasTrabajoFeriadoTrabajado", eEmpleado.HorasTrabajoDiaFeriadoTrabajado.ToString());
            //elements.SelectedRadioButton("tdBonoPuntualidad", eEmpleado.AplicaBonoPuntualidad);
            elements.SelectedRadioButton("tdComportamientoTiempoTrabajadoProgramadoEnFeriado", eEmpleado.ComportamientoTiempoTrabajadoProgramadoEnFeriado.ToString());
            elements.SetValueIdText("txbHorasTrabajoDiaPlanilla", eEmpleado.HorasTrabajoDiaPlanilla.ToString());
            elements.SelectedRadioButton("tdComedorHabilitado", eEmpleado.ComedorHabilitado);
            elements.SetValueIdText("txbCodigoComedor", eEmpleado.CodigoComedor);
            elements.SelectedRadioButton("tdMarcacionVirtualPermitir", eEmpleado.PermitirMarcacionesVirtuales);
            elements.SelectedRadioButton("tdMarcacionVirtual", eEmpleado.ControlarUbicacionMarcacionesVirtuales);
            elements.SetValueIdText("txbIdentificadorCelular", eEmpleado.IdentificadorCelular);
            elements.SelectedRadioButton("tdNotificarMarcaciones", eEmpleado.NotificarMarcaciones);
            elements.SelectedRadioButton("tdAccesoAsistencia", eEmpleado.AccesoInformacionAsistencia);
            elements.SelectedRadioButton("tdPermitirMarcarFueraHorario", eEmpleado.PermitirMarcarFueraDeHorario);
            elements.SelectedRadioButton("tdUtilizarSaldoCompensacionesAtrasos", eEmpleado.UtilizarSaldoCompensacionesParaDisminuirAtrasos);
            elements.SelectedRadioButton("tdUtilizarSaldoCompensacionesHorasExtras", eEmpleado.UtilizarSaldoCompensacionesParaNoContarHorasExtras);
            elements.SelectedRadioButton("tdAplicaMultasFaltasAcumuladasAnio", eEmpleado.AplicaMultasFaltasAcumuladasAnio);

            elements.SelectedRadioButton("tdModoAutenticacion", eUsuario.ModoAutenticacion.ToString());
            elements.SetValueIdText("txbCodigoUsuario", eUsuario.Codigo);
            elements.SetValueIdText("txbContrasena", eUsuario.Contrasena);
            elements.SetValueIdText("txbContrasena2", eUsuario.Contrasena);
            elements.SelectedRadioButton("tdEnviarUsuarioContrasenaxCorreo", eUsuario.EnviarUsuarioContrasenaxCorreo);

            eColaborador.EmpleadoDatoPersonalizado.ForEach(eDato =>
            {
                if (eDato.Tipo == Constantes.DATOPERSONALIZADO_TIPO_TEXTO)
                {
                    elements.SetValueIdText("txbDato" + eDato.IdDatoPersonalizado, eDato.Valor);
                }
                else if (eDato.Tipo == Constantes.DATOPERSONALIZADO_TIPO_RADIO)
                {
                    elements.SelectedRadioButton("tdDato" + eDato.IdDatoPersonalizado, eDato.Valor);
                }
                else if (eDato.Tipo == Constantes.DATOPERSONALIZADO_TIPO_LISTA)
                {
                    elements.SetValueIdSelect("ddlDato" + eDato.IdDatoPersonalizado, eDato.Valor);
                }
            });

            Thread.Sleep(500);
        }
        private Colaborador TraerInformacionColaborador()
        {
            DateTime ahora = DateTime.Now;
            return new Colaborador()
            {
                Persona = new Persona()
                {
                    PrimerNombre = "Alfonso",
                    SegundoNombre = "Gabriel",
                    ApellidoPaterno = "Saucedo",
                    ApellidoMaterno = "Dias",
                    DocumentoIdentidad = "9546325",
                    IdTipoDocumentoIdentidad = 201,
                    VencimientoDocumento = new DateTime(ahora.Year + 15, 08, 15),
                    DocumentoIdentidadCaja = "45610216",
                    CodigoExtensionDocumentoIdentidad = "SC",
                    IdTipoDocumentoIdentidadCaja = 201,
                    FechaNacimiento = new DateTime(1980, 05, 03),
                    NombrePadre = "Andres Mendoza",
                    NombreMadre = "Ana Garcia de Mendoza",
                    IdPaisNacionalidad = 1,
                    NacionalidadBoliviana = "S",
                    LugarNacimiento = "Santa Cruz de la sierra",
                    Sexo = "M",
                    EstadoCivil = 1,
                    LicenciaConducir = "4875245654",
                    VencimientoLicencia = new DateTime(ahora.Year + 2, 05, 13),
                    Telefonos = "33625489",
                    TelefonoMovil = "78596542",
                    ContactoEmergencia = "Santiago Mendoza",
                    TelefonoEmergencia = "68854563",
                    RelacionEmergencia = "Hermano mayor",
                    DireccionEmergencia = "Pampa de la Isla b/521",
                    IdCiudad = 1018,
                    Zona = "Octavo anillo",
                    ProfesionOficio = "Contador",
                    MatriculaProfesional = "8754542121",
                    ViviendaPropia = "S",
                    VehiculoPropio = "N",
                    Correo = "gsaucedo@gmail.com",
                    TipoSangre = 1,
                    FactorSangre = 1,
                    Conyuge = "Raquel Roque",
                    TelefonoConyuge = "33625489",
                    LugarTrabajoConyuge = "Supermercado"
                },
                Empleado = new Empleado()
                {
                    CodigoEmpleado = "563258",
                    FechaIngreso = new DateTime(2024, 09, 12),
                    FechaIngresoVacaciones = new DateTime(2024, 09, 12),
                    FechaIngresoAntiguedadVacaciones = new DateTime(2024, 09, 12),
                    FechaIngresoCajaSalud = new DateTime(2024, 09, 12),
                    FechaIngresoBonoAntiguedad = new DateTime(2024, 09, 12),
                    DiasAntiguedadAdicionales = 0,
                    IdMotivoMovimientoIngreso = 9765, /*Contratacion*/
                    IdModalidadTrabajo = 509, /*No especificado*/
                    TelefonoFijo = "33658965",
                    TelefonoMovil = "74521563",
                    Correo = "dias@demo.com",
                    Direccion = "Av. Beni b/001",
                    IdCentroNivel2 = 1, /*Gerencia de administración y finanzas*/
                    IdCentroNivel3 = 5, /*Jefatura de finanzas*/
                    IdCentroNivel4 = 14, /*Contabilidad*/
                    IdSubestacion = 4, /*Urubó*/
                    IdSubregional = 64,
                    IdOficina = 2181, /*Urubó 2*/
                    IdCargo = 23, /*Analista de contabilidad*/
                    IdEmpleadoSuperior = 8,
                    NombreEmpleadoSuperior = "Flores Linares Gonzalo Yamil",
                    IdSucursalMinisterio = 92, /*Subestacion arboleda*/
                    EstaSindicalizado = "S",
                    IdClasificacionLaboral = 179,
                    NumeroContrato = "478596",
                    IdModalidadContrato = 1, /*Tiempo indefinido*/
                    IdTipoContrato = 141, /*Escrito*/
                    IdEmpleadoAutorizadorContratacion = 6,
                    NombreEmpleadoAutorizadorContratacion = "Carrasco Villanueva Hugo Jamil - 01/06/2009",
                    MotivoContratacion = "Para ayudante del asistente de contabilidad",
                    FechaRatificacion = new DateTime(2024, 08, 12),
                    ModoHaberBasico = 1, /*Monto mensual*/
                    HaberBasico = 3500,
                    MontoBaseCalculosAsistencia = 1500,
                    ModoQuincena = 2, /*Monto*/
                    MontoQuincena = 1000,
                    SujetoABonoAntiguedad = "S",
                    AguinaldoDesdePrimerMes = "S",
                    AplicaAguinaldo2 = "S",
                    AplicaRetroactivo = "S",
                    AplicaPrima = "S",
                    EnviarBoleta = "S",
                    ExcluibleDePlanillas = "S",
                    FormaCalculoIndemnizacionTiempoTrabajadoQuinquenio = 1, /*Desde ultimo quinquenio*/
                    FormaCalculoIndemnizacionTiempoTrabajadoRetiro = 1, /*Desde ultimo quinquenio*/
                    AplicaAportesPatronales = "S",
                    IncluirEnSubsidioFrontera = "N",
                    ModoCalculoAntiguedad = 1, /*Regular*/
                    CodigoContable = "96547",
                    IdTipoManoObra = 293, /*directa*/
                    AplicaAFP = "S",
                    NumeroUnicoAsignado = "12466-98",
                    IdAdministradoraPensiones = 927, /*Gestora*/
                    Jubilado = "N",
                    IdSucursalAFP = 157, /*Punutuma*/
                    IdTipoAsegurado = 4, /*Normal*/
                    AplicaCajaSalud = "S",
                    IdCajaSalud = 222, /*Petrolera*/
                    NumeroAseguradoCaja = "7896441",
                    LugarExpedicionCaja = "Santa Cruz",
                    FechaExpedicionCaja = new DateTime(2015, 10, 01),
                    IdSucursalCaja = 106, /*Santivañez*/
                    AplicaPlanillaTributaria = "S",
                    SueldoNetoCeroPlanillaTributaria = "N",
                    CodigoDependienteRCIVA = "CDR-4513645-56",
                    SaldoRCIVAInicial = 1500,
                    PeriodoSaldoRCIVAInicial = new DateTime(2009, 10, 01),
                    FormaPago = 1, /*Banco*/
                    IdTipoCuentaBancaria = 784, /*Ahorros*/
                    CuentaBancaria = "45879345121532",
                    IdBanco = 38, /*Economico*/
                    IdSucursalBancaria = 76, /*Santa cruz*/
                    CodigoClienteBancario = "784596-1254",
                    EsPersonaConDiscapacidad = "N",
                    EsTutorDePersonaConDiscapacidad = "N",
                    TallaCamisa = "M",
                    TallaPantalon = "42",
                    TallaZapato = "40",
                    RequiereAprobacionPermisos = "S",
                    RequiereAprobacionVacaciones = "S",
                    ModoVacacionesSabado = 1, /*Valor manual*/
                    CodigoAsistencia = "8541256",
                    DiasTrabajadosMes = 30,
                    ControlarAsistencia = "S",
                    ModoClasificacionHorasExtras = 1, /*Dia semana*/
                    AplicaHorasExtras = "S",
                    AplicaHorasExtrasNocturnas = "S",
                    HorasTrabajoMesHorasExtras = 240,
                    HorasTrabajoDia = 8,
                    AplicaHorasExtrasConvenio = "S",
                    AplicaRecargoNocturno = "S",
                    HorasTrabajoMesRecargoNocturno = 240,
                    PorcentajeRecargoNocturno = 30,
                    AplicaDescuentoFaltas = "S",
                    AplicaDescuentoAtrasos = "S",
                    HabilitarCalculoAtrasosPorAusentismosIntermedios = "S",
                    RecibeDominicales = "S",
                    RecibeDomingosTrabajados = "S",
                    HorasTrabajoDiaDomingoTrabajado = 8,
                    RecibeFeriadosTrabajados = "S",
                    HorasTrabajoDiaFeriadoTrabajado = 8,
                    AplicaBonoPuntualidad = "S",
                    HorasTrabajoDiaPlanilla = 8,
                    ComedorHabilitado = "S",
                    CodigoComedor = "1245632",
                    PermitirMarcacionesVirtuales = "S",
                    ControlarUbicacionMarcacionesVirtuales = "N",
                    IdentificadorCelular = "",
                    NotificarMarcaciones = "N",
                    AccesoInformacionAsistencia = "S",
                    PermitirMarcarFueraDeHorario = "S",
                    UtilizarSaldoCompensacionesParaDisminuirAtrasos = "S",
                    UtilizarSaldoCompensacionesParaNoContarHorasExtras = "S",
                    AplicaMultasFaltasAcumuladasAnio = "S",
                    ComportamientoTiempoTrabajadoProgramadoEnFeriado = 1
                },
                Usuario = new Usuario()
                {
                    Codigo = "563258",
                    Contrasena = "Admin123*",
                    ModoAutenticacion = 1, /*Interno*/
                    EnviarUsuarioContrasenaxCorreo = "N"
                },
                EmpleadoCentroCosto = new List<EmpleadoCentroCosto>()
                {
                    new EmpleadoCentroCosto()
                    {
                        IdCentroCosto = 2315,
                        Porcentaje = 100
                    }
                },
                EmpleadoDivision = new List<EmpleadoDivision>()
                {
                    new EmpleadoDivision()
                    {
                        IdDivision = 2351,
                        Porcentaje = 70
                    },
                    new EmpleadoDivision()
                    {
                        IdDivision = 2352,
                        Porcentaje = 30
                    }
                },
                EmpleadoUnidadNegocio = new List<EmpleadoUnidadNegocio>()
                {
                    new EmpleadoUnidadNegocio()
                    {
                        IdUnidadNegocio = 2156,
                        Porcentaje = 80
                    },
                    new EmpleadoUnidadNegocio()
                    {
                        IdUnidadNegocio = 2157,
                        Porcentaje = 20
                    }
                },
                EmpleadoHeredero = new List<EmpleadoHeredero>()
                {
                    new EmpleadoHeredero()
                    {
                        Nombre = "Valentina Campos Dominguez",
                        FechaNacimiento = new DateTime(2010, 12, 15),
                        Relacion = "Hija",
                        NumeroDocumento = "126453",
                        IdTipoDocumentoIdentidad = 201,
                        Sexo = "F",
                        ParticipacionPorcentual = 100
                    }
                },
                EmpleadoDatoPersonalizado = new List<EmpleadoDatoPersonalizado>()
                {
                    new EmpleadoDatoPersonalizado()
                    {
                        IdDatoPersonalizado = 676,
                        Tipo = Constantes.DATOPERSONALIZADO_TIPO_TEXTO,
                        Valor = "45500",
                    },
                    new EmpleadoDatoPersonalizado()
                    {
                        IdDatoPersonalizado = 674,
                        Tipo = Constantes.DATOPERSONALIZADO_TIPO_TEXTO,
                        Valor = "Rioja Rivero Jorge Eduardo"
                    },
                    new EmpleadoDatoPersonalizado()
                    {
                        IdDatoPersonalizado = 680,
                        Tipo = Constantes.DATOPERSONALIZADO_TIPO_RADIO,
                        Valor = "S",
                    },
                    new EmpleadoDatoPersonalizado()
                    {
                        IdDatoPersonalizado = 677,
                        Tipo = Constantes.DATOPERSONALIZADO_TIPO_TEXTO,
                        Valor =  "15/10/1990"
                    },
                    new EmpleadoDatoPersonalizado()
                    {
                        IdDatoPersonalizado = 678,
                        Tipo = Constantes.DATOPERSONALIZADO_TIPO_RADIO,
                        Valor = "N"
                    },
                    new EmpleadoDatoPersonalizado()
                    {
                        IdDatoPersonalizado = 679,
                        Tipo = Constantes.DATOPERSONALIZADO_TIPO_LISTA,
                        Valor = "Azul"
                    },
                    new EmpleadoDatoPersonalizado()
                    {
                        IdDatoPersonalizado = 675,
                        Tipo = Constantes.DATOPERSONALIZADO_TIPO_TEXTO,
                        Valor = "2"
                    }
                }
            };
        }
        #endregion
    }
}
