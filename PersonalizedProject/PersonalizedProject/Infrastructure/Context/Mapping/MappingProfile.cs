using PersonalizedProject.Domain.Contracts;
using PersonalizedProject.Domain.Entity;
using AutoMapper;
using System.Linq;

namespace PersonalizedProject.Infrastructure.Context.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<UserRegisterRequest, ApplicationUser>();
            CreateMap<ApplicationUser, UserResponse>();
            CreateMap<ApplicationUser, CurrentUserResponse>();
            CreateMap<ApplicationUser, ApplicationUser>();

            // Book mappings
            CreateMap<BookCreateRequest, Book>();
            CreateMap<Book, BookResponse>()
                .ForMember(dest => dest.AuthorName,
                           opt => opt.MapFrom(src => src.Author != null ? src.Author.Name : "Unknown"))
                .ForMember(dest => dest.Genres,
                           opt => opt.MapFrom(src => src.Genres != null ? src.Genres.Select(g => g.Name).ToList() : new List<string>()));

            // Author mappings
            CreateMap<AuthorCreateRequest, Author>();
            CreateMap<Author, AuthorResponse>();

            // Genre mappings
            CreateMap<GenreCreateRequest, Genre>();
            CreateMap<Genre, GenreResponse>();

            // ReadingList mappings
            CreateMap<ReadingList, ReadingListResponse>()
                .ForMember(dest => dest.Books, opt => opt.MapFrom(src => src.Books));
        }
    }
}
