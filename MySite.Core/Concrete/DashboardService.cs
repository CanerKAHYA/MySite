using MySite.Core.Abstract;
using MySite.Entity.Concrete;

namespace MySite.Core.Concrete
{
    public class DashboardService : IDashboardService
    {
        private readonly IRepositoryFactory _factory;

        public DashboardService(IRepositoryFactory factory) => _factory = factory;

        public DashboardSummary GetSummary()
        {
            using var projects = _factory.CreateProjectRepository();
            using var categories = _factory.Create<Category>();
            using var skills = _factory.Create<Skill>();
            using var experiences = _factory.Create<Experience>();
            using var messages = _factory.Create<Message>();

            return new DashboardSummary(
                projects.Count(),
                categories.Count(),
                skills.Count(),
                experiences.Count(),
                messages.Count(),
                messages.Count(m => !m.IsRead));
        }
    }
}
