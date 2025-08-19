Feature: ProcesarAsistencia

Permite procesar la asistencia de una regional específica:

@tag1
Scenario: Procesa la asistencia por regional
	Given El usuario se autentica en el sistema con las credenciales válidas
	And Ingresa a la pantalla de procesamiento por regional
	And Se seleccionan las siguiente subestaciones para el procesamiento:
		| Id | MostrarDetalle |
		| 2  | N              |
		| 4  | S			  |
	And Elimina el procesamiento de las subestaciones seleccionadas
    And Ingresa a la pantalla de programación de asistencia
    And Reprograma las subestaciones seleccionadas de forma completa
    When Ingresa nuevamente a la pantalla de procesamiento por regional
    And Procesa las asistencias de las subestaciones seleccionadas
    Then Verifica que la asistencia fue procesada para las subestaciones seleccionadas