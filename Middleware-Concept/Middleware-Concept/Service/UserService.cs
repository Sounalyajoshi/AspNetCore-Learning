using Middleware_Concept.Models;
using Middleware_Concept.Interface;

namespace Middleware_Concept.Service
{
    public class UserService
    {
        public List<User> getUser()
        {
            List<User> users = new List<User>
            {
                new User
                {
                    name="ramya",
                    age=22,
                    email="ramya@123"
                },

                new User
                {
                    name="soumya",
                    age=24,
                    email="soumya@123"
                },

                new User
                {
                    name="janavi",
                    age=24,
                    email="janavi@123"

                }
               


            };

            return users;
        }
    }
}
