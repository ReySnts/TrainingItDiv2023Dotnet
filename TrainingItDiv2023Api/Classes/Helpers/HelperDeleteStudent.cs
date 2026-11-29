using TrainingItDiv2023Api.Classes.Outputs;
using TrainingItDiv2023Api.Classes.Setters;
using TrainingItDiv2023Api.Interfaces;

namespace TrainingItDiv2023Api.Classes.Helpers
{
    public sealed class HelperDeleteStudent(DbContextSchool dbSchool)
    {
        private readonly Action<object?, IStatus, int, string> SetStatus = new SetterStatus().Set;

        private readonly DbContextSchool dbSchool = dbSchool;

        public IStatus Delete(int id)
        {
            var table = dbSchool.Student;
            var entity = table.FirstOrDefault(predicate: student => student.Id == id);
            var status = new Status();

            SetStatus(arg1: entity, arg2: status, arg3: 404, arg4: "No student found!");

            if (entity != null)
            {
                table.Remove(entity);
                dbSchool.SaveChanges();
                status.Set(code: 200, message: "Student successfully deleted!");
            }

            return status;
        }
    }
}