using Authentication.Repositories.Interfaces.SLTs;

namespace Authentication.Repositories.Implementations.SLTs
{
    [Service(ServiceLifetime.Transient)]
    public class Transient : ITransient
    {
        public Guid Guid { get; set; }

        public Transient()
        {
            Guid = Guid.NewGuid();
        }

        public Guid GenerateID() => Guid;
    }
}
