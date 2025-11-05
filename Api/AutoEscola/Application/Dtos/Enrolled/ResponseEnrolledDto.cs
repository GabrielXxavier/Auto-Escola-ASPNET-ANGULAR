namespace AutoEscola.Application.Dtos.Enrolled
{
    public class ResponseEnrolledDto
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public DateOnly InitialDate { get; set; }

        public DateOnly? CompletionDate { get; set; } = null;
    }
}
