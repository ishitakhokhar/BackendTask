namespace BackendExam.Models
{
    public class CommentModel
    {
        public int CommentID { get; set; }

        public int TicketID { get; set; }

        public int UserID { get; set; }

        public string CommentText { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}