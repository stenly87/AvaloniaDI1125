using AvaloniaDI1125.ViewModels;
using Microsoft.Extensions.Options;

namespace AvaloniaDI1125.Models;

public class MySqlPersonRepository
{
    private readonly DatabaseSettings _databaseSettings;

    public MySqlPersonRepository(IOptions<DatabaseSettings>  databaseSettings)
    {
        _databaseSettings = databaseSettings.Value;
    }

    public bool SaveToDB(Person person)
    {
        return true;
    }
}