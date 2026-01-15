using AutoMapper;
using ITIExamSystem.Contracts;
using ITIExamSystem.Data.Models;

namespace ITIExamSystem.Settings
{
    public class MappingSettings : Profile
    {
        public MappingSettings()
        {
            CreateMap<User, LoginResponse>().ReverseMap();

            //CreateMap<Exam,ExamResponseV2>.ReverseMap();
            CreateMap<Course, CourseResponse>().ReverseMap();
        }
    }
}
