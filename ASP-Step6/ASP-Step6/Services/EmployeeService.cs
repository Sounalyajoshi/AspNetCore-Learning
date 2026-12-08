using ASP_Step6.Models;

namespace ASP_Step6.Services
{
    public class EmployeeService
    {

        public List<Employee>  getEmployee()
        {
            return new List<Employee>
            {
                new Employee{id=101,name="kiran",salary=100000},
                new Employee{id=102,name="ramya",salary=25000},
                new Employee{id=103,name="raju", salary=15000},
                new Employee{id=104,name="soumya",salary=20000}
            };

        }
    }
}
