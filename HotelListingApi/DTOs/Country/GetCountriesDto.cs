using HotelListingApi.DTOs.Hotel;

namespace HotelListingApi.DTOs.Country;

public record GetCountriesDto(
    int Id,
    string Name,
    string ShortName
);