using Pusula.Student.Automation.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Pusula.Student.Automation.Students
{
    public interface IStudentsAppService : IApplicationService
    {
       
        /// Öğrenciyi ilişkili navigation property’lerle 
      
        Task<StudentWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id);

     
        /// Filtreye göre öğrenci listesini döner 
        
        Task<List<StudentWithNavigationPropertiesDto>> GetListAsync(GetStudentsInput input);

       
        /// Tekil öğrenci bilgisini döner.
        
        Task<StudentDto> GetAsync(Guid id);

        
        /// Yeni öğrenci oluşturur 
        
        Task<StudentDto> CreateAsync(StudentCreateDto input);

        
        /// Öğrenciyi günceller.
        
        Task<StudentDto> UpdateAsync(Guid id, StudentUpdateDto input);

       
        /// Öğrenciyi siler.
       
        Task DeleteAsync(Guid id);

       
        /// Dropdown listesi (lookup) için basit öğrenci listesi döner.
      
        Task<List<LookupDto<Guid>>> GetStudentLookupAsync();
    }
}
