using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Pusula.Student.Automation.Teachers
{
    public interface ITeacherRepository : IRepository<Teacher, Guid>
    {
        
        /// öğretmenleri listelemek için.
    
        Task<List<Teacher>> GetListAsync(
            string? filterText = null,
            string? name = null,
            string? surname = null,
            string? email = null,
            string? gender = null,
            string? phoneNumber = null,
            CancellationToken cancellationToken = default);

       
        /// Öğretmeni navigation property’leriyle 
       
        Task<TeacherWithNavigationProperties> GetWithNavigationPropertiesAsync(
            Guid id,
            CancellationToken cancellationToken = default);

       // Task<TeacherWithNavigationProperties?> FindByUserIdWithNavigationAsync(Guid userId);


        /// Tüm öğretmenleri navigation property’lerle döner.
        
        Task<List<TeacherWithNavigationProperties>> GetListWithNavigationPropertiesAsync(
            string? filterText = null,
            string? name = null,
            string? surname = null,
            string? email = null,
            string? gender = null,
            string? phoneNumber = null,
            CancellationToken cancellationToken = default);

     
     
      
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
