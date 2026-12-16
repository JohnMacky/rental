using System.Data;
using MySql.Data.MySqlClient;

namespace rental
{
    public class VehicleManager : BaseManager
    {
        public DataTable GetAll()
        {
            return GetTable("SELECT * FROM vehicles");
        }

        public void SetStatus(int vehicleId, string status)
        {
            Run("UPDATE vehicles SET Status=@s WHERE VehicleId=@id",
                P("@s", status), P("@id", vehicleId));
        }
    }
}