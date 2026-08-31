using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MyWebApp.Models
{
    public class EmployeeModel
    {
        public int Id { get; set;}
        [DisplayName("Full Name")]
        public string fullName{ get; set;} = "";
        
        [DisplayName("Department")]
        public string department{ get;set;} = " ";

        [DisplayName("Salary")]
        public decimal salary{get; set;}

        [DisplayName("Email")]
        public string email{get; set;} = " ";
    }
}