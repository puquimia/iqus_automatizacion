Feature: RegistrarObjetivos

  Registra objetivos y resultados clave para una empresa específica

  @tag1
  Scenario: Registrar objetivos y resultados clave para una empresa específica
    Given El usuario se autentica en el sistema
    And Ingresa a la pantalla de registro de objetivos
    And Especifica los siguientes objetivos:
      | Numero | Nombre                      | Descripcion                                                                                             | Empresa | Propietarios | PeriodoMayor | PeriodoMenor | PlazoInicio | PlazoFin | Alcance | UnidadOrganizativa | Visivilidad | Categorias | TipoAvance | Unidad | PermitirDecimales | ValorBase | ValorObjetivo |
      | 1      | Aumentar las ventas anuales | Incrementar los ingresos mediante estrategias de marketing, expansión de clientes y mejora de productos | 124     |              |              |              |             |          |         |                    |             |            |            |        |                   |           |               |
    And Especifica los siguientes resultados clave asociados a los objetivos:
      | NombreObjetivo | ResultadoClave           | Meta | Unidad |
      | Objetivo 1     | Resultado Clave 1.1      | 100  | %      |
      | Objetivo 2     | Resultado Clave 2.1      | 200  | Unidades |
    When Presiona la opción guardar
    Then Muestra un mensaje de éxito
