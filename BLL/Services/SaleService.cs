using BLL.DTOs;
using DAL.Repos;

namespace BLL.Services
{
    public class SaleService
    {
        public static bool Buy(int userId, int bookId)
        {
            var repo = new SaleRepo();
            return repo.Buy(userId, bookId);
        }

        public static List<SaleDTO> Get()
        {
            var repo = new SaleRepo();
            var data = repo.Get();

            var config = new AutoMapper.MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new BLL.Mappers.MapperProfile());
            });

            var mapper = config.CreateMapper();

            return mapper.Map<List<SaleDTO>>(data);
        }

        public static object HighestSelling()
        {
            var repo = new SaleRepo();
            return repo.HighestSelling();
        }
    }
}