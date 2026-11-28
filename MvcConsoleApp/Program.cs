
namespace MvcConsoleApp
{
    #region 5. Controller & Declarative Command Router

   
    #endregion

    #region 6. Application Entry Point (Composition Root)

    public static class Program
    {
        public static void Main()
        {
            // Key generator function passed into InMemoryRepository<Person, int>.
            // Using Interlocked.Increment ensures thread-safe auto-incrementing integer IDs.
            int nextId = 0;
            IRepository<Person, int> personRepository =
                new InMemoryRepository<Person, int>(() => System.Threading.Interlocked.Increment(ref nextId));

            // Seed initial sample records
            personRepository.Add(new Person { FirstName = "Ada", LastName = "Lovelace", Email = "ada@analytical.org" });
            personRepository.Add(new Person { FirstName = "Grace", LastName = "Hopper", Email = "grace@compiler.mil" });

            // Wire up Views, Controller, and Router
            var messageView = new MessageView();
            var personView = new PersonView();
            var controller = new PersonController(personRepository, personView, messageView);
            var router = new CommandRouter(controller, messageView);

            // Start the CLI loop
            router.RunLoop();
        }
    }

    #endregion
}
