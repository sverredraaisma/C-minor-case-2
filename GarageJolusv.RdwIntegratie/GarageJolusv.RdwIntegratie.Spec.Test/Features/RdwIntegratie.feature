Feature: RdwIntegratie

	In order to register APK keuringen with the RDW
	As an owner of a garage
	I want to automatically send vehicle inspection data to the RDW system

Scenario: Register APK keuring with RDW
	Given this APK onderhoudsopdracht:
		| AutoId                               | Kenteken  | NaamEigenaar | Kilometerstand | Keuringsdatum |
		| 123e4567-e89b-12d3-a456-426614174000 | AB-123-CD | Jan Jansen   | 150000         | 2024-06-15    |
	When the APK onderhoudsopdracht is completed
	Then the APK keuring should be registered with the RDW system
	And the details sent to the RDW system should be:
		| Kenteken  | NaamEigenaar | Keuringsdatum |
		| AB-123-CD | Jan Jansen   | 2024-06-15    |
	And the confirmation message from the RDW system should be successful