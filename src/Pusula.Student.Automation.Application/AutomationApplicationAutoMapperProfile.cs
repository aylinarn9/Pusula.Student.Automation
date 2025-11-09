using AutoMapper;
using Pusula.Student.Automation.Attendances;
using Pusula.Student.Automation.Comments;
using Pusula.Student.Automation.Courses;
using Pusula.Student.Automation.Grades;
using Pusula.Student.Automation.Shared;
using Pusula.Student.Automation.StudentCourses;
using Pusula.Student.Automation.Students;
using Pusula.Student.Automation.Teachers;
using System;
using Volo.Abp.AutoMapper;

namespace Pusula.Student.Automation;

public class AutomationApplicationAutoMapperProfile : Profile
{
    public AutomationApplicationAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * 
         * into multiple profile classes for a better organization. */


        // 🧩 Course Mappings

        CreateMap<Course, CourseDto>()
            .ForMember(dest => dest.CourseCode, opt => opt.MapFrom(src => src.CourseCode));

        CreateMap<CourseDto, Course>();

        CreateMap<Course, CourseWithNavigationPropertiesDto>();
        CreateMap<CourseWithNavigationProperties, CourseWithNavigationPropertiesDto>();

        CreateMap<CourseCreateDto, Course>();
        CreateMap<CourseUpdateDto, Course>();

       
        // 👨‍🏫 Teacher Mappings
       
        CreateMap<Teacher, TeacherDto>();
        CreateMap<TeacherDto, Teacher>();
        CreateMap<TeacherCreateDto, Teacher>();
        CreateMap<TeacherUpdateDto, Teacher>();
        CreateMap<TeacherWithNavigationProperties, TeacherWithNavigationPropertiesDto>();

        // 🔹 Öğretmen -> LookupDto<Guid> (dropdown için)
        CreateMap<Teacher, LookupDto<Guid>>().ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.Name + " " + src.Surname));

        //ek kısım;
        CreateMap<Course, SCourseDto>();
        CreateMap<StudentCourse, SStudentCourseDto>();
        
        CreateMap<Comment, SCommentDto>();
        CreateMap<Grade, SGradeDto>();
        CreateMap<Attendance, SAttendanceDto>();

        // 🎓 Student Mappings
        CreateMap<Ogrenci, StudentDto>();
        CreateMap<StudentDto, Ogrenci>();

        CreateMap<StudentCreateDto, Ogrenci>();
        CreateMap<StudentUpdateDto, Ogrenci>();
        CreateMap<StudentWithNavigationProperties, StudentWithNavigationPropertiesDto>();


        // 🔹 Öğrenci -> LookupDto<Guid> 
        CreateMap<Ogrenci, LookupDto<Guid>>().ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.Name + " " + src.Surname));

        // burayı eklemeyince ogrenci listesi kısmı komple gitti
        CreateMap<StudentCourse, StudentCourseDetailDto>()
            .ForMember(dest => dest.CourseCode, opt => opt.MapFrom(src => src.Course.CourseCode)); ;



        CreateMap<Grade, GradeDto>();
        CreateMap<Comment, CommentDto>();
        CreateMap<Attendance, AttendanceDto>();  



    }
}
