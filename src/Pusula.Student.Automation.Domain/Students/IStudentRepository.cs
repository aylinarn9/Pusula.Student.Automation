using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Pusula.Student.Automation.Students
{
    public interface IStudentRepository : IRepository<Ogrenci, Guid>
    {
        
        ///filtreye göre öğrenci listesini döner.
      
        Task<List<Ogrenci>> GetListAsync(
            string? filterText = null,
            string? name = null,
            string? surname = null,
            string? email = null,
            string? gender = null,
            string? phoneNumber = null,
            CancellationToken cancellationToken = default);

       
        /// Öğrenciyi ilişkili navigation property’lerle 
    
        Task<StudentWithNavigationProperties> GetWithNavigationPropertiesAsync(
            Guid id,
            CancellationToken cancellationToken = default);

      
        /// Tüm öğrencileri ilişkili navigation property’lerle döner 
       
        Task<List<StudentWithNavigationProperties>> GetListWithNavigationPropertiesAsync(
            string? filterText = null,
            string? name = null,
            string? surname = null,
            string? email = null,
            string? gender = null,
            string? phoneNumber = null,
            CancellationToken cancellationToken = default);

        
        /// Filtreye göre öğrenci kayıtlarını toplu siler. 
       
        Task DeleteAllAsync(
            string? filterText = null,
            string? name = null,
            string? surname = null,
            string? email = null,
            string? gender = null,
            string? phoneNumber = null,
            CancellationToken cancellationToken = default);
    }
}
