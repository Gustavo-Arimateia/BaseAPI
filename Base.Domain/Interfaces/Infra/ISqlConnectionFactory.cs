using System.Data;

namespace Base.Domain.Interfaces.Infra;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}
