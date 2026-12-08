using ASP_Step6.Models;


namespace ASP_Step6.Services
{
    public class StudentServices
    {

        public List<Student> getStudent()
        {
            return new List<Student>
                 {
                    new Student {id=101,name="smith"},
                    new Student{id=102,name="john"}

                 };
        }    
    }
}
