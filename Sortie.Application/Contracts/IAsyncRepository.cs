using Sortie.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortie.Application.Contracts
{
    public interface IAsyncRepository<T> where T : BaseDto
    {
        //Task<IReadOnlyList<T>> GetAllAsync();
    }
}
