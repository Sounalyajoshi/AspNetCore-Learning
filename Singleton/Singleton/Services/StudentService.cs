
using Singleton.Interfaces;


namespace Singleton.Services
{
    public class StudentService: IStudent
    {
        private Guid _id;
        public StudentService()
        {
            _id = Guid.NewGuid();
        }
        public Guid getId()
        {
            return _id;
        }




    }
   
}
