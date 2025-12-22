using AutoEscola.Domain.Models;

namespace AutoEscola.Domain.Entities
{
    public class ClassTeacher
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid ClassId { get; set; }

        public DateTime CreatedOn { get; set; }

        public bool IsDeleted { get; set; } = false;

        public virtual ClassDriving Class { get; set; } = null!;

        public virtual User User { get; set; } = null!;

    }
}
