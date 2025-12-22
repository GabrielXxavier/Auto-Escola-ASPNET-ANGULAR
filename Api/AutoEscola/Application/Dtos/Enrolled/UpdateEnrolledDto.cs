namespace AutoEscola.Application.Dtos.Enrolled
{
    public class UpdateEnrolledDto
    {
        public Guid Id { get; set; }

        public Guid? UserId { get; set; }

        public DateTime? CompletionDate { get; set; }
    }
}
