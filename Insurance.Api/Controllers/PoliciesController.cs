using Insurance.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Insurance.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PoliciesController : ControllerBase
    {
        private static List<Policy> policies = new()
        {
            new Policy { Id = 1, PolicyNumber = "INS-1001", PolicyHolderName = "Ravi Kumar", PremiumAmount = 15000 },
            new Policy { Id = 2, PolicyNumber = "INS-1002", PolicyHolderName = "Anita Sharma", PremiumAmount = 22000 }
        };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(policies);
        }

        [HttpPost]
        public IActionResult AddPolicy(Policy policy)
        {
            policy.Id = policies.Count + 1;
            policies.Add(policy);
            return CreatedAtAction(nameof(GetAll), policy);
        }
    }
}
