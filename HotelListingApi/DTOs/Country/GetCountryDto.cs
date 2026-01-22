using HotelListingApi.DTOs.Hotel;

namespace HotelListingApi.DTOs.Country;

public record GetCountryDto(
    int Id,
    string Name,
    string ShortName,
    List<GetHotelSlimDto>? Hotels
);