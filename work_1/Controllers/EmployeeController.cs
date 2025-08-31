using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using work_1.Data;
using work_1.Models;
using work_1.Models.Entities;

namespace work_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public EmployeeController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }


        [HttpGet]
        public IActionResult GetEmployees()
        {
            var allemployees = dbContext.Employees.ToList();

            return Ok(allemployees);
            
        }

        [HttpPost]
        public IActionResult AddEmployee(AddEmployeedto addEmployeedto)
        {
            var employeentity = new Employee()
            {
                Name = addEmployeedto.Name,
                Email = addEmployeedto.Email,
                Phone = addEmployeedto.Phone,
                Salary = addEmployeedto.Salary,

            };

            dbContext.Add(employeentity);
            dbContext.SaveChanges();
            return StatusCode(201, new {message="Data added successfully", data=employeentity});
        }

        [HttpGet]
        [Route("{id:guid}")]
        public IActionResult GetEmployeeById(Guid id)
        {
            var employee=dbContext.Employees.Find(id);
            if(employee is null)
            {
                return StatusCode(404, new {message="Employee Not Found",data=employee});
            }
            return StatusCode(201, new { message = "Employee Found", data = employee });
        }

        [HttpPut]
        [Route("{id:guid}")]
        public IActionResult UpdateEmployee(Guid id,UpdateEmployeedto updateEmployeedto)
        {
            var updateentity= dbContext.Employees.Find(id);
            if(updateentity is null)
            {
                return NotFound();
            }
            updateentity.Name = updateEmployeedto.Name;
            updateentity.Email = updateEmployeedto.Email;
            updateentity.Phone = updateEmployeedto.Phone;
            updateentity.Salary= updateEmployeedto.Salary;

            dbContext.SaveChanges();
            return Ok();
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteEmployeeById(Guid id)
        {
            var employee= dbContext.Employees.Find(id);
            if (employee is null)
            {
                return NotFound();
            }
            dbContext.Employees.Remove(employee);
            dbContext.SaveChanges();
            return Ok(0);
        }
    }
}
