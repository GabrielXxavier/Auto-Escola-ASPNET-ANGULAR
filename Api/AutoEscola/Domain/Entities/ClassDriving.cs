using AutoEscola.Domain.Models;


namespace AutoEscola.Domain.Entities
{
    public class ClassDriving
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string ClassType { get; set; }

        public DateTime InitialDate { get; set; }

        public DateTime? CompletionDate { get; set; } = null;

        public bool IsDeleted { get; set; } = false;

        public virtual DriverLicense DriverLicense { get; set; } = null!;
        public ICollection<ClassStudent> Students { get; set; }
        public ICollection<ClassTeacher> Teachers { get; set; }
    }
}
