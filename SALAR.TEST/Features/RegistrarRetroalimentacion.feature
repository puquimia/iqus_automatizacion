Feature: RegistrarRetroalimentacion

Registra las retroalimentaciones para colaboradores de la empresa

@tag1
Scenario: Retroalimentación para un colaborador de la empresa
	Given Se autentica en el sistema
	And Carga la informacion de la retroalimentacion
		| ColaboradorObservado | ColaboradorObservador | Retroalimentación | Tipo     |
		| Juan Perez           | Maria Lopez           | Buen trabajo      | Positiva |
		| Juan Perez           | Maria Lopez           | Necesita mejorar  | Negativa |
		| Juan Perez           | Maria Lopez           | Buen trabajo      | Positiva |
		| Juan Perez           | Maria Lopez           | Necesita mejorar  | Negativa |
		| Juan Perez           | Maria Lopez           | Buen trabajo      | Positiva |
		| Juan Perez           | Maria Lopez           | Necesita mejorar  | Negativa |
		| Juan Perez           | Maria Lopez           | Buen trabajo      | Positiva |
		| Juan Perez           | Maria Lopez           | Necesita mejorar  | Negativa |
		| Juan Perez           | Maria Lopez           | Buen trabajo      | Positiva |
	When Presiona la opción guardar
	Then Muestra un mensaje de éxito
