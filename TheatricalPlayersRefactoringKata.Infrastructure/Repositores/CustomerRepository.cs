using Microsoft.EntityFrameworkCore;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;
using TheatricalPlayersRefactoringKata.Domain.Entities;
using TheatricalPlayersRefactoringKata.Infrastructure.Context;

namespace TheatricalPlayersRefactoringKata.Infrastructure.Repositores
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly IDbContextFactory<AikoContext> _aikoContext;

        public CustomerRepository(IDbContextFactory<AikoContext> aikoContext)
        {
            _aikoContext = aikoContext;
        }

        public async Task<Customer> AddCustomer(Customer customer)
        {

            using var context = _aikoContext.CreateDbContext();

            context.Set<Customer>().Add(customer);

            await context.SaveChangesAsync();

            return customer;
        }

        public async Task<Customer> GetByName(string name)
        {

            using var context = _aikoContext.CreateDbContext();

            var play = await context
                              .Set<Customer>()
                              .Where(c => c.Name == name)
                              .FirstOrDefaultAsync();

            return play!;
        }
    }
}
