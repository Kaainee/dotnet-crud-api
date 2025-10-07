using Microsoft.AspNetCore.Mvc;

namespace dotnet_crud_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : ControllerBase
    {
        public class Transaction
        {
            public int Id { get; set; }
            public string Description { get; set; } = "";
            public decimal Amount { get; set; }
            public int BudgetId { get; set; }
        }

        private static List<Transaction> Transactions = new List<Transaction>
        {
            new Transaction { Id = 1, Description = "Buy food", Amount = 50000, BudgetId = 1 },
            new Transaction { Id = 2, Description = "Buy ticket", Amount = 150000, BudgetId = 2 }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Transaction>> GetAll() => Ok(Transactions);

        [HttpGet("{id}")]
        public ActionResult<Transaction> GetById(int id)
        {
            var trx = Transactions.FirstOrDefault(t => t.Id == id);
            if (trx == null) return NotFound();
            return Ok(trx);
        }

        [HttpPost]
        public ActionResult<Transaction> Create(Transaction trx)
        {
            trx.Id = Transactions.Max(t => t.Id) + 1;
            Transactions.Add(trx);
            return CreatedAtAction(nameof(GetById), new { id = trx.Id }, trx);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Transaction updatedTrx)
        {
            var trx = Transactions.FirstOrDefault(t => t.Id == id);
            if (trx == null) return NotFound();

            trx.Description = updatedTrx.Description;
            trx.Amount = updatedTrx.Amount;
            trx.BudgetId = updatedTrx.BudgetId;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var trx = Transactions.FirstOrDefault(t => t.Id == id);
            if (trx == null) return NotFound();

            Transactions.Remove(trx);
            return NoContent();
        }
    }
}
