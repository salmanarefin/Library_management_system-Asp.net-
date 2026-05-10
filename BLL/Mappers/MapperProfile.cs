using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;

namespace BLL.Mappers
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<Book, BookDTO>().ReverseMap();
            CreateMap<BorrowRecord, BorrowDTO>().ReverseMap();
            CreateMap<Sale, SaleDTO>().ReverseMap();
        }
    }
}