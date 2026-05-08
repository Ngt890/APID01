using APID01.Model;
using Microsoft.EntityFrameworkCore;

namespace APID01.Repo
{
    public interface IDepartmentRepo : IGenericRepo<Department>
    {
        Department GetByName(string name);
    }
    }
