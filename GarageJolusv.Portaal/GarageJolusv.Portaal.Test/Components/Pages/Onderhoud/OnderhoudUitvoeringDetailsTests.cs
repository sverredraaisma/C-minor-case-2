using System.Globalization;
using Bunit;
using GarageJolusv.Portaal.Agents;
using GarageJolusv.Portaal.Components.Pages.Onderhoud;
using GarageJolusv.Portaal.Models.Onderhoud;
using Microsoft.Extensions.DependencyInjection;
using Moq;
namespace GarageJolusv.Portaal.Test.Components.Pages.Onderhoud;

public class OnderhoudUitvoeringDetailsTests: TestContext
{
    private readonly Mock<IOnderhoudAgent> _onderhoudAgentMock = new();

    public OnderhoudUitvoeringDetailsTests()
    {
        Services.AddSingleton(_onderhoudAgentMock.Object);
    }
    
    [Fact]
    public async Task OnderhoudsUitvoeringDetails_ShouldDisplayDetails_inTable()
    {
        // Arrange
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "",
                    IsApkKeuring = true
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync((IEnumerable<Werkzaamheid>)[]!);

        // Act
        var cut = Render<OnderhoudUitvoeringDetail>(parameters => parameters
            .Add(p => p.Kenteken, "AA-123-BB")
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );
        await cut.InvokeAsync(() => { });
        
        // Assert
        Assert.Contains("AA-123-BB", cut.Find(".kenteken-row").InnerHtml);
        Assert.Contains("Volvo", cut.Find(".merk-row").InnerHtml);
        Assert.Contains("Eend", cut.Find(".type-row").InnerHtml);
        Assert.Contains("Benzine", cut.Find(".motortype-row").InnerHtml);
    }
    
    [Fact]
    public async Task OnderhoudsUitvoeringDetails_ShouldDisplayApkKeuringTrue_inTable()
    {
        // Arrange
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "",
                    IsApkKeuring = true
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync((IEnumerable<Werkzaamheid>)[]!);

        // Act
        var cut = Render<OnderhoudUitvoeringDetail>(parameters => parameters
            .Add(p => p.Kenteken, "AA-123-BB")
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );
        await cut.InvokeAsync(() => { });
        
        // Assert
        Assert.Contains("Ja", cut.Find(".apk-keuring-row .bg-success").InnerHtml);
    }
    
    [Fact]
    public async Task OnderhoudsUitvoeringDetails_ShouldDisplayApkKeuringFalse_inTable()
    {
        // Arrange
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "",
                    IsApkKeuring = false
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync((IEnumerable<Werkzaamheid>)[]!);

        // Act
        var cut = Render<OnderhoudUitvoeringDetail>(parameters => parameters
            .Add(p => p.Kenteken, "AA-123-BB")
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );
        await cut.InvokeAsync(() => { });
        
        // Assert
        Assert.Contains("Nee", cut.Find(".apk-keuring-row .bg-danger").InnerHtml);
    }
    
    [Fact]
    public async Task OnderhoudsUitvoeringDetails_ShouldDisplayKilometerstandWhenEmpyt_inTable()
    {
        // Arrange
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "",
                    IsApkKeuring = false,
                    MonteurKilometerstand = 0
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync((IEnumerable<Werkzaamheid>)[]!);

        // Act
        var cut = Render<OnderhoudUitvoeringDetail>(parameters => parameters
            .Add(p => p.Kenteken, "AA-123-BB")
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );
        await cut.InvokeAsync(() => { });
        
        // Assert
        Assert.Equal("0", cut.Find("#kilometerstand").GetAttribute("value"));
    }
    
    [Fact]
    public async Task OnderhoudsUitvoeringDetails_ShouldDisplayKilometerstand_inTable()
    {
        // Arrange
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "",
                    IsApkKeuring = false,
                    MonteurKilometerstand = 2000
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync((IEnumerable<Werkzaamheid>)[]!);

        // Act
        var cut = Render<OnderhoudUitvoeringDetail>(parameters => parameters
            .Add(p => p.Kenteken, "AA-123-BB")
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );
        await cut.InvokeAsync(() => { });
        
        // Assert
        Assert.Equal("2000", cut.Find("#kilometerstand").GetAttribute("value"));
    }
    
    [Fact]
    public async Task OnderhoudsUitvoeringDetails_ShouldDisplayOpdrachtOmschrijving()
    {
        // Arrange
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "Brandende geur bij opstart",
                    IsApkKeuring = false,
                    MonteurKilometerstand = 2000
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync((IEnumerable<Werkzaamheid>)[]!);

        // Act
        var cut = Render<OnderhoudUitvoeringDetail>(parameters => parameters
            .Add(p => p.Kenteken, "AA-123-BB")
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );
        await cut.InvokeAsync(() => { });
        
        // Assert
        Assert.Equal("Brandende geur bij opstart", cut.Find(".onderhouds-omschrijving").InnerHtml);
    }
    
    [Fact]
    public async Task OnderhoudsUitvoeringDetails_ShouldWerkzaamheden_InDropdown()
    {
        // Arrange
        var original = CultureInfo.DefaultThreadCurrentCulture;
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("nl-NL");
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "Brandende geur bij opstart",
                    IsApkKeuring = false,
                    MonteurKilometerstand = 2000
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync([
            new Werkzaamheid
            {
                Id = Guid.NewGuid(),
                Naam = "Olie verversen",
                Prijs = 49.99m,
                PerUur = false
            }
            ]);

        // Act
        var cut = Render<OnderhoudUitvoeringDetail>(parameters => parameters
            .Add(p => p.Kenteken, "AA-123-BB")
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );
        await cut.InvokeAsync(() => { });
        var select = cut.Find("select.werkzaamheden-dropdown");
        var options = select.GetElementsByTagName("option");

        // Assert
        Assert.Contains("-- Selecteer een werkzaamheid --", options[0].InnerHtml);
        Assert.Contains(options, o => o.TextContent.Contains("Olie verversen (49,99)"));
    }
    
        
    [Fact]
    public async Task OnderhoudsUitvoeringDetails_VoegOnderhoudToe_ShouldBeDisabled()
    {
        // Arrange
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "Brandende geur bij opstart",
                    IsApkKeuring = false,
                    MonteurKilometerstand = 2000
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync([
                new Werkzaamheid
                {
                    Id = Guid.NewGuid(),
                    Naam = "Olie verversen",
                    Prijs = 49.99m,
                    PerUur = false
                }
            ]);

        // Act
        var cut = Render<OnderhoudUitvoeringDetail>(parameters => parameters
            .Add(p => p.Kenteken, "AA-123-BB")
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );
        await cut.InvokeAsync(() => { });
        // Assert

        var button = cut.Find(".add-standaard-werkzaamheid");
        Assert.True(button.HasAttribute("disabled"));
    }
    
    [Fact]
    public async Task OnderhoudsUitvoeringDetails_VoegOnderhoudToe_ShouldBeEnabled_WhenOptionIsSelected()
    {
        // Arrange
        var werkzaamheidId = Guid.NewGuid();
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "Brandende geur bij opstart",
                    IsApkKeuring = false,
                    MonteurKilometerstand = 2000
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync([
                new Werkzaamheid
                {
                    Id = werkzaamheidId,
                    Naam = "Olie verversen",
                    Prijs = 49.99m,
                    PerUur = false
                }
            ]);

        // Act
        var cut = Render<OnderhoudUitvoeringDetail>(parameters => parameters
            .Add(p => p.Kenteken, "AA-123-BB")
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );
        await cut.InvokeAsync(() => { });
        var select = cut.Find("select.werkzaamheden-dropdown");
        select.Change(werkzaamheidId);
        
        // Assert
        var button = cut.Find(".add-standaard-werkzaamheid");
        Assert.False(button.HasAttribute("disabled"));
    }
    
    [Fact]
    public async Task OnderhoudsUitvoeringDetails_VoegOnderhoudToe_ShouldCallVoegWerkzaamheidToeAanOnderhoudsopdrachtAsync()
    {
        // Arrange
        var werkzaamheidId = Guid.NewGuid();
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "Brandende geur bij opstart",
                    IsApkKeuring = false,
                    MonteurKilometerstand = 2000
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync([
                new Werkzaamheid
                {
                    Id = werkzaamheidId,
                    Naam = "Olie verversen",
                    Prijs = 49.99m,
                    PerUur = false
                }
            ]);

        // Act
        var cut = Render<OnderhoudUitvoeringDetail>(parameters => parameters
            .Add(p => p.Kenteken, "AA-123-BB")
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );
        await cut.InvokeAsync(() => { });
        var select = cut.Find("select.werkzaamheden-dropdown");
        select.Change(werkzaamheidId);
        
        // Assert
        cut.Find(".add-standaard-werkzaamheid").Click();
        _onderhoudAgentMock
            .Verify(x => x
                .VoegWerkzaamheidToeAanOnderhoudsopdrachtAsync(
                    It.IsAny<Guid>(), It.IsAny<Guid>()), Times.Once);
    }
    
    [Fact]
    public async Task OnderhoudsUitvoeringDetails_VoegUurtariefOnderhoudToe_WhenOptionIsSelected()
    {
        // Arrange
        var werkzaamheidId = Guid.NewGuid();
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "Brandende geur bij opstart",
                    IsApkKeuring = false,
                    MonteurKilometerstand = 2000
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync([
                new Werkzaamheid
                {
                    Id = werkzaamheidId,
                    Naam = "Olie verversen",
                    Prijs = 49.99m,
                    PerUur = true
                }
            ]);

        // Act
        var cut = Render<OnderhoudUitvoeringDetail>(parameters => parameters
            .Add(p => p.Kenteken, "AA-123-BB")
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );
        await cut.InvokeAsync(() => { });
        var select = cut.Find("select.werkzaamheden-dropdown");
        select.Change(werkzaamheidId);
        
        // Assert
        var button = cut.Find(".add-uurtarief-werkzaamheid");
        Assert.False(button.HasAttribute("disabled"));
    }
    
    [Fact]
    public async Task OnderhoudsUitvoeringDetails_VoegUurtariefOnderhoudToe_ShouldOpenModal()
    {
        // Arrange
        var werkzaamheidId = Guid.NewGuid();
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "Brandende geur bij opstart",
                    IsApkKeuring = false,
                    MonteurKilometerstand = 2000
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync([
                new Werkzaamheid
                {
                    Id = werkzaamheidId,
                    Naam = "Olie verversen",
                    Prijs = 49.99m,
                    PerUur = true
                }
            ]);

        // Act
        var cut = Render<OnderhoudUitvoeringDetail>(parameters => parameters
            .Add(p => p.Kenteken, "AA-123-BB")
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );
        await cut.InvokeAsync(() => { });
        var select = cut.Find("select.werkzaamheden-dropdown");
        select.Change(werkzaamheidId);
        
        // Assert
        cut.Find(".add-uurtarief-werkzaamheid").Click();
        Assert.NotNull(cut.Find("div.modal.show"));
    }
    
    [Fact]
    public void Should_Display_Eigenaar_Details()
    {
        var werkzaamheidId = Guid.NewGuid();
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "Brandende geur bij opstart",
                    IsApkKeuring = false,
                    MonteurKilometerstand = 2000
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync([
                new Werkzaamheid
                {
                    Id = werkzaamheidId,
                    Naam = "Olie verversen",
                    Prijs = 49.99m,
                    PerUur = true
                }
            ]);

        // Act
        var cut = Render<OnderhoudUitvoeringDetail>(parameters => parameters
            .Add(p => p.Kenteken, "AA-123-BB")
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );

        // Assert
        cut.Find(".naam-eigenaar").MarkupMatches("<p class=\"form-control-plaintext naam-eigenaar\">John Doe</p>");
        cut.Find(".telefoonnummer-eigenaar").MarkupMatches("<p class=\"form-control-plaintext telefoonnummer-eigenaar\">0611733135</p>");
    }
    
    [Fact]
    public void Should_Display_CorrectSum()
    {
        var original = CultureInfo.DefaultThreadCurrentCulture;
        CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("nl-NL");
        var werkzaamheidId = Guid.NewGuid();
        _onderhoudAgentMock
            .Setup(x => x.GetOnderhoudsopdrachtAsync(It.IsAny<Guid>()))
            .ReturnsAsync(
                new Onderhoudsopdracht()
                {
                    Id = 0,
                    AutoId = Guid.NewGuid(),
                    Kenteken = "AA-123-BB",
                    NaamEigenaar = "John Doe",
                    Kilometerstand = 50000,
                    Status = "NietGestart",
                    Telefoonnummer = "0611733135",
                    Merk = "Volvo",
                    Type = "Eend",
                    MotorType = "Benzine",
                    Onderhoudsomschrijving = "Brandende geur bij opstart",
                    IsApkKeuring = false,
                    MonteurKilometerstand = 2000,
                    Werkzaamheden = [          
                        new Werkzaamheid
                    {
                        Id = werkzaamheidId,
                        Naam = "Olie verversen",
                        Prijs = 49.99m,
                        PerUur = true
                    },          
                        new Werkzaamheid
                    {
                        Id = werkzaamheidId,
                        Naam = "Olie verversen",
                        Prijs = 29.99m,
                        PerUur = true
                    }]
                });
        
        _onderhoudAgentMock
            .Setup(x => x.GetAllWerkzaamhedenAsync())
            .ReturnsAsync([
                new Werkzaamheid
                {
                    Id = werkzaamheidId,
                    Naam = "Olie verversen",
                    Prijs = 49.99m,
                    PerUur = true
                }
            ]);

        // Act
        var cut = Render<OnderhoudUitvoeringDetail>(parameters => parameters
            .Add(p => p.Kenteken, "AA-123-BB")
            .Add(p => p.AutoId, Guid.NewGuid().ToString())
        );

        // Assert
        // Expected total = 49.99 + 29.99= 79.98
        var totaal = cut.Find(".totaal-kosten").InnerHtml.Trim();

        Assert.Equal("€ \n                                79,98", totaal);
    }


}
