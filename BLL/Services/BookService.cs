using AutoMapper;
using BLL.DTOs;
using BLL.Mappers;
using DAL.EF.Tables;
using DAL.Repos;

namespace BLL.Services
{
    public class BookService
    {
        static IMapper GetMapper()
        {
            var config = new MapperConfiguration(config =>
            {
                config.AddProfile(new MapperProfile());
            });

            return config.CreateMapper();
        }

        public static List<BookDTO> Get()
        {
            var repo = new BookRepo();
            var data = repo.Get();

            var mapper = GetMapper();

            return mapper.Map<List<BookDTO>>(data);
        }

        public static BookDTO Get(int id)
        {
            var repo = new BookRepo();
            var data = repo.Get(id);

            var mapper = GetMapper();

            return mapper.Map<BookDTO>(data);
        }

        public static bool Create(BookDTO dto)
        {
            var mapper = GetMapper();

            var data = mapper.Map<Book>(dto);

            var repo = new BookRepo();

            return repo.Create(data);
        }

        public static bool Update(BookDTO dto)
        {
            var mapper = GetMapper();

            var data = mapper.Map<Book>(dto);

            var repo = new BookRepo();

            return repo.Update(data);
        }

        public static bool Delete(int id)
        {
            var repo = new BookRepo();

            return repo.Delete(id);
        }
    }
}