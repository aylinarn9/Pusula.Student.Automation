using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Domain.Services;

namespace Pusula.Student.Automation.Students
{
    public class StudentManager(IStudentRepository ogrenciRepository) : DomainService

    {

        public async Task<Ogrenci> CreateAsync(Guid userId,string name,string surname,string? email = null,string? gender = null,string? phoneNumber = null,CancellationToken cancellationToken = default)
        {
            CheckValidate(name, surname, email, gender, phoneNumber);

            var ogrenci = new Ogrenci(GuidGenerator.Create(), userId, name,surname,email,gender,phoneNumber
            );

            await ogrenciRepository.InsertAsync(ogrenci, autoSave: true, cancellationToken: cancellationToken);
            return ogrenci;
        }

        public async Task UpdateAsync(Guid id, string name, string surname, string? email = null, string? gender = null, string? phoneNumber = null, string? concurrencyStamp = null, CancellationToken cancellationToken = default)
        {
            CheckValidate(name, surname, email, gender, phoneNumber);

            var ogrenci = await ogrenciRepository.GetAsync(id, cancellationToken: cancellationToken);
            if (ogrenci is null)
                

            ogrenci.SetName(name);
            ogrenci.SetSurname(surname);
            ogrenci.SetEmail(email);
            ogrenci.SetGender(gender);
            ogrenci.SetPhoneNumber(phoneNumber);
            ogrenci.SetConcurrencyStampIfNotNull(concurrencyStamp);

            await ogrenciRepository.UpdateAsync(ogrenci, cancellationToken: cancellationToken);
        }

        private static void CheckValidate(string name, string surname, string? email, string? gender, string? phoneNumber)
        {

            
            Check.NotNull(name, nameof(name));
            Check.Length(name, nameof(name), StudentConsts.MaxNameLength, StudentConsts.MinNameLength);

          
            Check.NotNull(surname, nameof(surname));
            Check.Length(surname, nameof(surname), StudentConsts.MaxSurnameLength, StudentConsts.MinSurnameLength);

            
            Check.Length(email, nameof(email), StudentConsts.MaxEmailLength);

           
            Check.Length(gender, nameof(gender), StudentConsts.MaxGenderLength);

           
            Check.Length(phoneNumber, nameof(phoneNumber), StudentConsts.MaxPhoneNumberLength);
        }
    }
}
