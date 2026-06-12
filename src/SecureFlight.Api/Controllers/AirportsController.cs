using Microsoft.AspNetCore.Mvc;
using SecureFlight.Api.Utils;
using SecureFlight.Core.DataTransferObjects;
using SecureFlight.Core.Entities;
using SecureFlight.Core.Interfaces;
using SecureFlight.Core.Mapping;

namespace SecureFlight.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class AirportsController(IService<Airport> airportService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AirportDataTransferObject>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Get()
    {
        var airports = await airportService.GetAllAsync();
        return airports.Succeeded
            ? Ok(airports.Result.Select(x => x.ToAirportDto()))
            : Problem(airports.ErrorResult.Message, statusCode: airports.ErrorResult.Code.ToHttpStatusCode(), title: "Error Retrieving Airports");
    }

    [HttpGet("{code}")]
    [ProducesResponseType(typeof(IEnumerable<AirportDataTransferObject>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetById([FromRoute] string code)
    {
        var airports = await airportService.FindAsync(code);
        return airports.Succeeded
            ? Ok(airports.Result.ToAirportDto())
            : Problem(airports.ErrorResult.Message, statusCode: airports.ErrorResult.Code.ToHttpStatusCode(), title: "Error Retrieving Airport");
    }

    [HttpPost]
    [ProducesResponseType(typeof(AirportDataTransferObject), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]

    public async Task<IActionResult> Post(AirportDataTransferObject airportDto)
    {
        var operation = await airportService.CreateAsync(airportDto.ToAirport(airportDto.Code), airportDto.Code);
        return operation.Succeeded
            ? Created($"/airports/{airportDto.Code}", operation.Result.ToAirportDto())
            : Problem(operation.ErrorResult.Message, statusCode: operation.ErrorResult.Code.ToHttpStatusCode(), title: "Error Creating Airport");
    }

    [HttpPut("{code}")]
    [ProducesResponseType(typeof(AirportDataTransferObject), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]

    public async Task<IActionResult> Put([FromRoute] string code, AirportDataTransferObject airportDto)
    {
        var operation = await airportService.UpdateAsync(airportDto.ToAirport(code), code);
        return operation.Succeeded
            ? Ok(operation.Result.ToAirportDto())
            : Problem(operation.ErrorResult.Message, statusCode: operation.ErrorResult.Code.ToHttpStatusCode(), title: "Error Updating Airport");
    }

    [HttpDelete("{code}")]
    [ProducesResponseType(typeof(AirportDataTransferObject), StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] string code)
    {
        var operation = await airportService.DeleteAsync(code);
        return operation.Succeeded
            ? NoContent()
            : Problem(operation.ErrorResult.Message, statusCode: operation.ErrorResult.Code.ToHttpStatusCode(), title: "Error Deleting Airport");
    }
}