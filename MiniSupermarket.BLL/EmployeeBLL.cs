using System.Collections.Generic;
using MiniSupermarket.DAL;
using MiniSupermarket.Entities;

namespace MiniSupermarket.BLL
{
    public class EmployeeBLL
    {
        private readonly EmployeeDAL _dal = new EmployeeDAL();

        public List<Employee> GetAll() => _dal.GetAll();
        public void Add(Employee e) => _dal.Add(e);
        public void Update(Employee e) => _dal.Update(e);
        public void Delete(int id) => _dal.Delete(id);
        public List<Employee> Search(string keyword) => _dal.Search(keyword);
    }
}
