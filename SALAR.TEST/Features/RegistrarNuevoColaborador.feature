Feature: RegistrarNuevoColaborador

Permite a los usuarios registrar un nuevo colaborador en el sistema proporcionando la información requerida y verificando que la información se haya guardado correctamente.
Pre-requisitos: 
 - API Desabilitado
@tag1
Scenario: Registra un nuevo empleado con datos válidos
	Given El usuario se autentica en el sistema con credenciales validas
	And Ingresa a la pantalla de nuevo registro de colaborador
	And Ingresa a la información necesaria del colaborador
	When Presiona la opcion Guardar
	Then verifica que la información registrada sea correcta
