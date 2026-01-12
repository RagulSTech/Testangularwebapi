using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Testangularwebapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestangularconnectController : ControllerBase
    {
        [HttpGet("Getangularconnect")]
        public IActionResult Getresult()
        {
            var resultdata = new
            {
                message = "Connection Angular API"
            };
            return Ok(resultdata);
        }


        [HttpGet("GetEmployeeInfo")]
        public IActionResult GetEmpinfo([FromQuery] int EmployeeId) // use FromQuery for GET
        {
            List<Employee> empdetails = new List<Employee>
            {
                new Employee { EmpId = 1, EmpName = "John Doe", EmpPosition = "Developer" },
                new Employee { EmpId = 2, EmpName = "Jane Smith", EmpPosition = "Designer" }
            };

            Employee selectedEmp = null;

            if (EmployeeId > 0)
            {
                selectedEmp = empdetails.Find(e => e.EmpId == EmployeeId);
            }

            if (selectedEmp == null)
                return NotFound("Employee not found");

            return Ok(selectedEmp);
        }

    }
    public class Employee
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string EmpPosition { get; set; }
    }

}
