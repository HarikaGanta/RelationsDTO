using AutoMapper;


// Maps Entities - DTOs
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User
        CreateMap<User, UserDto>();
        CreateMap<CreateUserDto, User>();

        // UserProfile
        CreateMap<UserProfile, UserProfileDto>();
        CreateMap<CreateUserProfileDto, UserProfile>();

        // Post (map Tags via PostTags)
        CreateMap<Post, PostDto>()
            .ForMember(dest => dest.Tags,
                opt => opt.MapFrom(src => src.PostTags.Select(pt => pt.Tag)));
        CreateMap<CreatePostDto, Post>();

        // Tag
        CreateMap<Tag, TagDto>();
        CreateMap<CreateTagDto, Tag>();
    }
}

