using GarageJolusv.AutoAdministratieService.Controllers;
using GarageJolusv.AutoAdministratieService.Models;
using GarageJolusv.AutoAdministratieService.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ApiLeaseBedrijf = GarageJolusv.CommunicationModels.AutoAdministratieService.Models.LeaseBedrijf;

namespace GarageJolusv.AutoAdministratieService.Test.Controllers;

public class LeaseBedrijfControllerTests
{
    private readonly Mock<ILeaseBedrijfRepository> _leaseBedrijfRepositoryMock = new();
    
    [Fact]
    public void GetAll_ShouldReturnListOfLeaseBedrijvenFromRepositoryAsApiLeaseBedrijven()
    {
        // Arrange
        var leaseBedrijven = new List<LeaseBedrijf>
        {
            new()
            {
                Adres = "adres",
                Naam = "Test",
                Telefoonnummer = "0612345678"
            },
            new()
            {
                Adres = "adres2",
                Naam = "Test2",
                Telefoonnummer = "0623456789"
            }
        };
        _leaseBedrijfRepositoryMock.Setup(m => m.GetAllLeaseBedrijven()).Returns(leaseBedrijven);
        var sut = new LeaseBedrijfController(_leaseBedrijfRepositoryMock.Object);
        
        //Act
        var result = sut.GetAll().ToList();
        
        // Assert
        Assert.IsAssignableFrom<IEnumerable<ApiLeaseBedrijf>>(result);
        Assert.Equal(2, result.Count);
        Assert.Equal(leaseBedrijven.Select(lb => lb.Id), result.Select(lb => lb.Id));
        Assert.Equal(leaseBedrijven.Select(lb => lb.Naam), result.Select(lb => lb.Naam));
        Assert.Equal(leaseBedrijven.Select(lb => lb.Telefoonnummer), result.Select(lb => lb.Telefoonnummer));
    }

    [Fact]
    public void GetById_ShouldReturnLeaseBedrijfFromRepositoryAsApiLeaseBedrijf_WhenLeaseBedrijfExists()
    {
        // Arrange
        var leaseBedrijf = new LeaseBedrijf
        {
            Id = Guid.NewGuid(),
            Adres = "adres",
            Naam = "Test",
            Telefoonnummer = "0612345678"
        };
        _leaseBedrijfRepositoryMock.Setup(m => m.GetLeaseBedrijfById(leaseBedrijf.Id)).Returns(leaseBedrijf);
        var sut = new LeaseBedrijfController(_leaseBedrijfRepositoryMock.Object);
        
        // Act
        var result = sut.GetById(leaseBedrijf.Id);
        
        // Assert
        Assert.IsType<OkObjectResult>(result);
        var body = (result as OkObjectResult)?.Value;
        Assert.IsAssignableFrom<ApiLeaseBedrijf>(body);
        Assert.Equal(leaseBedrijf.Id, (body as ApiLeaseBedrijf)?.Id);
        Assert.Equal(leaseBedrijf.Naam, (body as ApiLeaseBedrijf)?.Naam);
        Assert.Equal(leaseBedrijf.Telefoonnummer, (body as ApiLeaseBedrijf)?.Telefoonnummer);
        Assert.Equal(leaseBedrijf.Adres, (body as ApiLeaseBedrijf)?.Adres);
    }

    [Fact]
    public void GetById_ShouldReturnNotFound_WhenLeaseBedrijfDoesNotExist()
    {
        // Arrange
        _leaseBedrijfRepositoryMock.Setup(m => m.GetLeaseBedrijfById(It.IsAny<Guid>()))
            .Returns((LeaseBedrijf?)null);;
        var sut = new LeaseBedrijfController(_leaseBedrijfRepositoryMock.Object);
        
        // Act
        var result = sut.GetById(Guid.NewGuid());
        
        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}