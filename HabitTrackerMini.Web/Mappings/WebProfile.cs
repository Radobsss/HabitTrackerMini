using AutoMapper;
using HabitTrackerMini.Services.DTOs.Habits;
using HabitTrackerMini.Web.Models;

namespace HabitTrackerMini.Web.Mappings;

public class WebProfile : Profile
{
    public WebProfile()
    {
        CreateMap<HabitCreateDto, CreateHabitInput>().ReverseMap();
        CreateMap<HabitEditDto, EditHabitInput>().ReverseMap();
    }
}