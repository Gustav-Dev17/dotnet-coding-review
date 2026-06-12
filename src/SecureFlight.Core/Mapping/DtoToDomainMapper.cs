using SecureFlight.Core.DataTransferObjects;
using SecureFlight.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecureFlight.Core.Mapping;

public static class DtoToDomainMapper
{

    public static Airport ToAirport(this AirportDataTransferObject airportDto, string code) => new()
    {
        Code = code ?? airportDto.Code,
        Name = airportDto.Name,
        City = airportDto.City,
        Country = airportDto.Country
    };

}
