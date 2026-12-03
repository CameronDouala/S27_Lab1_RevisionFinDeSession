using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        [Key]
        public int Id { get; set; }
        [Length(4, 64, ErrorMessage = "Le nom doit être entre {0} et {1} caractères")]
        public string Name { get; set; }

        [Length(10,1024,ErrorMessage = "Le commentaire doit être entre {0} et {1} caractères")]
        public string Comments { get; set; }
        public DateTime? CompletionDate { get; set; }
        [ValidateNever]
        public Project Project { get; set; }

        public int ProjectId { get; set; }
    }
}
