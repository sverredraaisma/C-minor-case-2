1.  Hoe lang zijn onze sprints?
    - 2 dagen
2.  Wie is de Scrummaster?
    - Sverre Draaisma
3.  Hebben we een PO by Proxy?
    - Luuk Schoon
4.  Wanneer vergaderen we?
    - 9:30 volledige vergadering
    - 13:00 korte checkup
    - 15:50 dag afronding
5.  Doen we een Event Storm?
    - Ja
6.  Maken we een Story Map?
    - Ja
7.  Wat is onze (Generic) Definition of Done?
    - 80% code coverage
    - 60% mutation score
    - 2 reviewers (inclusief zelf)
    - Het werkt
8.  Hoe richten we ons digitaal scrumboard in?
    - azure scrumboard
    - per microservice
9.  Checklist voor code Review?
    - code coverage & mutation score
    - compiled en gerund
10. Hoe kunnen we ons werk laten zien; is het demoable?
    - de applicatie is in een demoable state
11. Hoe zorgen we dat de remote dag goed werkt?
    - vergaderingen aanhouden
12. Wat moeten we nog meer afstemmen over het proces?
    - screenshot bij pull request als frontend is aangepast
    - We doen een sprint 0 om de algemene setup van het process en azure te regelen
    - Alle events en commands zijn beschikbaar in een gedeeld project library
    - We verdelen het werk van elk subsysteem zodat iedereen aan alles een beetje heeft gewerkt
    - Commit messages met starten met een all caps FEAT:, FIX:, REFACTOR:, STYLE:, TEST:, etc...

13. Wie vindt wat leuk om te doen?
    - Luuk: logica voorkeur, minder met UI design
    - Joeri: logica voorkeur, minder met UI design
    - Sverre: prima met UI, maar geen voorkeur
14. Voor welk cijfer willen we gaan?
    - 9
15. Wie kan wat goed?
    - zie 13.
16. Wat was mijn valkuil in Case 1?
    - Luuk: Minder TDD dan gewenst bij Case 1, iets te veel opgepakt sprint, sprint planning niet genotuleerd tijdens de sprinten
    - Joeri: Documentatie niet goed bijgehouden tijdens de sprints
    - Sverre: Teveel opgepakt per sprint
17. Wat ga **ik** in case 2 beter doen? => hebben **jullie** nog tips voor mij?
    - n.v.t.
18. _Wat moeten we nog meer afstemmen over het team?_
    - We maken een Whatsapp groep voor communicatie

19. Doen we TDD?
    - We testen goed, maar dwingen TDD niet af.
20. Gebruiken we MoQ?
    - Ja
21. Gebruiken we MSTest, XUnit, NUnit, of iets anders?
    - XUnit
22. Welke Nijntje-implementatie gebruiken we?
    - Luuk, als een probleem is dan die van Sverre proberen
23. Hoe ziet de applicatie architectuur van één micro service er uit?
    - mappen op basis van rol van de klasse (controllers, services, etc.)
    - 1 centrale IO library met namespaces per micro service en dan events en commands
24. _Wat moeten we nog meer afstemmen over tools & frameworks?_
    - n.v.t.