using Microsoft.AspNetCore.Mvc;

namespace dotnet_crud_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BudgetController : ControllerBase
    {
        
        public class Budget
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
            public decimal Amount { get; set; }
        }

        
        private static List<Budget> Budgets = new List<Budget>
        {
            new Budget { Id = 1, Name = "Monthly", Amount = 5000000 },
            new Budget { Id = 2, Name = "Vacation", Amount = 3000000 }
        };

        
        [HttpGet]
        public ActionResult<IEnumerable<Budget>> GetAll() => Ok(Budgets);

        
        [HttpGet("{id}")]
        public ActionResult<Budget> GetById(int id)
        {
            var budget = Budgets.FirstOrDefault(b => b.Id == id);
            if (budget == null) return NotFound();
            return Ok(budget);
        }

        
        [HttpPost]
        public ActionResult<Budget> Create(Budget budget)
        {
            budget.Id = Budgets.Max(b => b.Id) + 1;
            Budgets.Add(budget);
            return CreatedAtAction(nameof(GetById), new { id = budget.Id }, budget);
        }

        
        [HttpPut("{id}")]
        public IActionResult Update(int id, Budget updatedBudget)
        {
            var budget = Budgets.FirstOrDefault(b => b.Id == id);
            if (budget == null) return NotFound();

            budget.Name = updatedBudget.Name;
            budget.Amount = updatedBudget.Amount;
            return NoContent();
        }

      
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var budget = Budgets.FirstOrDefault(b => b.Id == id);
            if (budget == null) return NotFound();

            Budgets.Remove(budget);
            return NoContent();
        }
    }
}
