using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using MiniSupermarket.Entities;

namespace MiniSupermarket.DAL
{
    public class EmployeeDAL
    {
        // READ: Lấy tất cả nhân viên
        public List<Employee> GetAll()
        {
            try
            {
                using (var context = new SupermarketContext())
                {
                    return context.Employees.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách nhân viên: " + ex.Message);
            }
        }

        // CREATE: Thêm nhân viên
        public void Add(Employee e)
        {
            try
            {
                using (var context = new SupermarketContext())
                {
                    context.Employees.Add(e);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm nhân viên: " + ex.Message);
            }
        }

        // UPDATE: Sửa nhân viên
        public void Update(Employee e)
        {
            try
            {
                using (var context = new SupermarketContext())
                {
                    context.Entry(e).State = EntityState.Modified;
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật nhân viên: " + ex.Message);
            }
        }

        // DELETE: Xóa nhân viên
        public void Delete(int id)
        {
            try
            {
                using (var context = new SupermarketContext())
                {
                    var employee = context.Employees.Find(id);
                    if (employee != null)
                    {
                        context.Employees.Remove(employee);
                        context.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa nhân viên: " + ex.Message);
            }
        }

        // SEARCH: Tìm kiếm nhân viên theo tên hoặc số điện thoại
        public List<Employee> Search(string keyword)
        {
            try
            {
                using (var context = new SupermarketContext())
                {
                    return context.Employees
                                  .Where(e => e.EmployeeName.Contains(keyword) ||
                                              e.Phone.Contains(keyword))
                                  .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm nhân viên: " + ex.Message);
            }
        }
    }
}

