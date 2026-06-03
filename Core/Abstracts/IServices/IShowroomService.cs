using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Concretes.DTOs;
using Utilities.Responses;

namespace Core.Abstracts.IServices
{
    public interface IShowroomService
    {
        Task<IResult<IEnumerable<ProductListItemDto>>> GetProductsAsync();
    }
}
