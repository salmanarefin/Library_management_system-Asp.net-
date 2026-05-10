using AutoMapper;
using BLL.DTOs;
using BLL.Mappers;
using DAL.EF.Tables;
using DAL.Repos;

namespace BLL.Services
{
    public class BorrowService
    {
        static IMapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MapperProfile>();
            });

            return config.CreateMapper();
        }

        public static bool Create(BorrowDTO dto)
        {
            var mapper = GetMapper();
            var data = mapper.Map<BorrowRecord>(dto);

            var repo = new BorrowRepo();
            return repo.Create(data);
        }

        public static List<BorrowDTO> Get()
        {
            var repo = new BorrowRepo();
            var data = repo.Get();

            var mapper = GetMapper();
            return mapper.Map<List<BorrowDTO>>(data);
        }

        public static bool ReturnBook(int id)
        {
            var repo = new BorrowRepo();
            return repo.ReturnBook(id);
        }
    }
}