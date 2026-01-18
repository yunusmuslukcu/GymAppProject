using GymAppEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymAppBusiness.Abstract
{
    public interface IMemberService : IGenericService<Member>
    {
        void TDelete(int id);
    }
}
