using Pusula.Student.Automation.Attendances;
using Pusula.Student.Automation.Comments;
using Pusula.Student.Automation.Courses;
using Pusula.Student.Automation.Grades;
using Pusula.Student.Automation.StudentCourses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
using Volo.Abp.Guids;

namespace Pusula.Student.Automation.Teachers
{
    public class TeacherManager : DomainService
    {
        private readonly ITeacherRepository _teacherRepository;
        private readonly IRepository<Course, Guid> _courseRepository;
        private readonly IRepository<StudentCourse, Guid> _studentCourseRepository;
        private readonly IRepository<Comment, Guid> _commentRepository;
        private readonly IRepository<Grade, Guid> _gradeRepository;
        private readonly IRepository<Attendance, Guid> _attendanceRepository;

        public TeacherManager(
            ITeacherRepository teacherRepository,
            IRepository<Course, Guid> courseRepository,
            IRepository<StudentCourse, Guid> studentCourseRepository,
            IRepository<Comment, Guid> commentRepository,
            IRepository<Grade, Guid> gradeRepository,
            IRepository<Attendance, Guid> attendanceRepository)
        {
            _teacherRepository = teacherRepository;
            _courseRepository = courseRepository;
            _studentCourseRepository = studentCourseRepository;
            _commentRepository = commentRepository;
            _gradeRepository = gradeRepository;
            _attendanceRepository = attendanceRepository;
        }


        public async Task<Teacher> CreateAsync(
            Guid userId,
            string name,
            string surname,
            string? email = null,
            string? gender = null,
            string? phoneNumber = null,
            CancellationToken cancellationToken = default)
        {
            CheckValidate(name, surname, email, gender, phoneNumber);

            var teacher = new Teacher(GuidGenerator.Create(), userId, name, surname, email, gender, phoneNumber);
            await _teacherRepository.InsertAsync(teacher, autoSave: true, cancellationToken: cancellationToken);

            return teacher;
        }


        public async Task<Teacher> UpdateAsync(
            Guid id,
            string name,
            string surname,
            string? email = null,
            string? gender = null,
            string? phoneNumber = null,
            string? concurrencyStamp = null,
            CancellationToken cancellationToken = default)
        {
            var teacher = await _teacherRepository.GetAsync(id, cancellationToken: cancellationToken);
            if (teacher is null)
                throw new BusinessException("T-10001", "Teacher not found!");

            teacher.SetName(name);
            teacher.SetSurname(surname);
            teacher.SetEmail(email);
            teacher.SetGender(gender);
            teacher.SetPhoneNumber(phoneNumber);
            teacher.SetConcurrencyStampIfNotNull(concurrencyStamp);

            await _teacherRepository.UpdateAsync(teacher, autoSave: true, cancellationToken: cancellationToken);
            return teacher;
        }


       
        /// Öğretmen kendi dersinin durumunu günceller.
  
        public async Task<Course> ChangeOwnCourseStatusAsync(Guid teacherId, Guid courseId, CourseStatus newStatus)
        {
            var course = await _courseRepository.GetAsync(courseId);
            if (course == null)
                throw new BusinessException("C-10001", "Course not found.");

            if (course.TeacherId != teacherId)
                throw new BusinessException("T-10002", "You cannot change another teacher’s course status.");

            course.UpdateStatus(newStatus);
            await _courseRepository.UpdateAsync(course, autoSave: true);
            return course;
        }

        
        /// Öğrenciyi derse kaydeder. ***
      
        public async Task<StudentCourse> AddStudentToCourseAsync(Guid studentId, Guid courseId)
        {
            // aynı öğrenci-derse tekrar kayıt yapılmasın
            var exists = await _studentCourseRepository.FirstOrDefaultAsync(x =>
                x.StudentId == studentId && x.CourseId == courseId);

            if (exists is not null)
                throw new BusinessException("SC-10001","Student is already enrolled in this course.");

            var studentCourse = new StudentCourse(GuidGenerator.Create(), studentId, courseId);
            await _studentCourseRepository.InsertAsync(studentCourse, autoSave: true);

            return studentCourse;
        }

      
        /// Öğrenciyi dersten siler.
        
        public async Task RemoveStudentFromCourseAsync(Guid studentId, Guid courseId)
        {
            var existing = await _studentCourseRepository.FirstOrDefaultAsync(
                x => x.StudentId == studentId && x.CourseId == courseId
            );

            if (existing is null)
                throw new BusinessException("SC-10002","Student not found in this course.");

            await _studentCourseRepository.DeleteAsync(existing);
        }


       
        /// Öğretmen öğrencisine yorum ekler.
        
        public async Task<Comment> AddCommentToStudentAsync(Guid studentCourseId, string content)
        {
            Check.NotNullOrWhiteSpace(content, nameof(content));

            // önce studentCourse var mı kontrol et
            var studentCourse = await _studentCourseRepository.GetAsync(studentCourseId);
            if (studentCourse is null)
                throw new BusinessException("C-10002", "StudentCourse not found!");

            var comment = new Comment(GuidGenerator.Create(), studentCourseId, content);
            await _commentRepository.InsertAsync(comment, autoSave: true);

            return comment;
        }

        
        /// Öğrenciye not ekler veya günceller.
       
        public async Task<Grade> AddOrUpdateGradeAsync(Guid studentCourseId, decimal value)
        {
            if (value < 0 || value > 100)
                throw new BusinessException("G-10001","Grade value must be between 0 and 100.");

            var existing = await _gradeRepository.FirstOrDefaultAsync(x => x.StudentCourseId == studentCourseId);

            if (existing is null)
            {
                var grade = new Grade(GuidGenerator.Create(), studentCourseId, value);
                await _gradeRepository.InsertAsync(grade, autoSave: true);
                return grade;
            }
            else
            {
                existing.SetScore(value);
                await _gradeRepository.UpdateAsync(existing, autoSave: true);
                return existing;
            }
        }

      
        /// Devamsızlık kaydı oluşturur veya günceller.
        
        public async Task<Attendance> RecordAttendanceAsync(Guid studentId, Guid courseId, DateTime date, bool isPresent)
        {
            // 1️⃣ Öğrencinin derse kayıtlı olup olmadığını kontrol et
            var studentCourse = await _studentCourseRepository.FirstOrDefaultAsync(
                x => x.StudentId == studentId && x.CourseId == courseId
            );

            if (studentCourse is null)
                throw new BusinessException("A-10001", "Student is not enrolled in this course.");

            //  Aynı gün için var mı kontrol et
            var existing = await _attendanceRepository.FirstOrDefaultAsync(x =>
                x.StudentCourseId == studentCourse.Id &&
                x.Date.Date == date.Date
            );

            // 3️⃣ Yoksa yeni kayıt oluştur
            if (existing is null)
            {
                var attendance = new Attendance(GuidGenerator.Create(), studentCourse.Id, date, isPresent);
                await _attendanceRepository.InsertAsync(attendance, autoSave: true);
                return attendance;
            }

            // 4️⃣ Varsa güncelle
            existing.SetPresence(isPresent);
            await _attendanceRepository.UpdateAsync(existing, autoSave: true);
            return existing;
        }

//
        private static void CheckValidate(
            string name,
            string surname,
            string? email,
            string? gender,
            string? phoneNumber)
        {
            Check.NotNull(name, nameof(name));
            Check.Length(name, nameof(name), TeacherConsts.MaxNameLength, TeacherConsts.MinNameLength);

            Check.NotNull(surname, nameof(surname));
            Check.Length(surname, nameof(surname), TeacherConsts.MaxSurnameLength, TeacherConsts.MinSurnameLength);

            if (!string.IsNullOrWhiteSpace(email))
                Check.Length(email, nameof(email), TeacherConsts.MaxEmailLength);

            if (!string.IsNullOrWhiteSpace(gender))
                Check.Length(gender, nameof(gender), TeacherConsts.MaxGenderLength);

            if (!string.IsNullOrWhiteSpace(phoneNumber))
                Check.Length(phoneNumber, nameof(phoneNumber), TeacherConsts.MaxPhoneNumberLength);
        }
    }
}
