using TrybeHotel.Models;
using TrybeHotel.Dto;

namespace TrybeHotel.Repository
{
    public class CityRepository : ICityRepository
    {
        protected readonly ITrybeHotelContext _context;
        public CityRepository(ITrybeHotelContext context)
        {
            _context = context;
        }

        public IEnumerable<CityDto> GetCities()
        {
            return _context.Cities.Select(city => new CityDto
            {
                CityId = city.CityId,
                Name = city.Name,
                State = city.State,
            }).ToList();
        }

        public CityDto AddCity(City city)
        {
            _context.Cities.Add(city);
            _context.SaveChanges();
            return new CityDto
            {
                CityId = city.CityId,
                Name = city.Name,
                State = city.State,
            };
        }

        public CityDto UpdateCity(City city)
        {
            var town = _context.Cities.First(c => c.CityId == city.CityId);
            town.State = city.State;
            town.Name = city.Name;
            _context.SaveChanges();
            return new CityDto
            {
                CityId = town.CityId,
                Name = town.Name,
                State = town.State,
            };
        }
    }
}
