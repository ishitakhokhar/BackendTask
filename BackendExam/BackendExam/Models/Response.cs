using System.Data;

namespace BackendExam.Models
{
    public class Response
    {
        public bool IsError { get; set; }
        public DataTable Data { get; set; }
        public string Message { get; set; }
    }
}
