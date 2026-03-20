using DAL;
using System.Collections.Generic;

namespace BLL
{
    public class InstructorService
    {
        private readonly InstructorRepository _repo = new InstructorRepository();
        public List<Instructor> GetAll() => _repo.GetAll();
        public void Add(Instructor i) => _repo.Add(i);

        public void Update(Instructor i)
        {
            _repo.Update(i);
        }

        public void Delete(int id)
        {
            _repo.Delete(id);
        }
    }


}