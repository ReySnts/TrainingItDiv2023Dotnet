using TrainingItDiv2023Api.Classes.Models;
using TrainingItDiv2023Api.Classes.Outputs;
using TrainingItDiv2023Api.Classes.Setters;
using TrainingItDiv2023Api.Interfaces;

namespace TrainingItDiv2023Api.Classes.Helpers
{
    public sealed class HelperCreateStudent(DbContextSchool dbSchool)
    {
        private readonly Action<object?, IStatus, int, string> SetStatus = new SetterStatus().Set;

        private readonly DbContextSchool dbSchool = dbSchool;

        public IStatus Create(IStudent input, int codeEmpty = 204, int codeNotFound = 404)
        {
            var status = new Status();
            var cannotBeEmpty = " cannot be empty!";

            SetStatus(arg1: input, arg2: status, arg3: codeEmpty, arg4: "Input" + cannotBeEmpty);

            if (input != null)
            {
                var idGender = input.IdGender;
                var idReligion = input.IdReligion;

                var gender = dbSchool.Gender.FirstOrDefault(predicate: item => item.Id == idGender);
                var religion = dbSchool.Religion.FirstOrDefault(predicate: item => item.Id == idReligion);

                var notFound = " not found!";

                SetStatus(arg1: gender, arg2: status, arg3: codeNotFound, arg4: "Gender" + notFound);
                SetStatus(arg1: religion, arg2: status, arg3: codeNotFound, arg4: "Religion" + notFound);

                var name = input.Name;
                var email = input.Email;
                var address = input.Address;

                SetStatus(arg1: name, arg2: status, arg3: codeEmpty, arg4: "Name" + cannotBeEmpty);
                SetStatus(arg1: email, arg2: status, arg3: codeEmpty, arg4: "Email" + cannotBeEmpty);
                SetStatus(arg1: address, arg2: status, arg3: codeEmpty, arg4: "Address" + cannotBeEmpty);

                var dateBirth = input.DateBirth;

                if (dateBirth == DateTime.MinValue) status.Set(code: codeEmpty, message: "Date of Birth" + cannotBeEmpty);

                var entity = new Student() { Name = name, DateBirth = dateBirth, IdGender = idGender, IdReligion = idReligion, Email = email, Address = address };

                dbSchool.Student.Add(entity);
                dbSchool.SaveChanges();
            }

            return status;
        }
    }
}