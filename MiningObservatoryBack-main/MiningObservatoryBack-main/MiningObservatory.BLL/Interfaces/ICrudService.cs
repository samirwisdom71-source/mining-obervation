using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Interfaces
{
    public interface ICrudService<T>
    {
        Task<T> CreateAsync(T entity); // Create a new entity
        Task<T> ReadAsync(int id); // Read or retrieve an entity by ID
        Task<IEnumerable<T>> ReadAllAsync(); // Retrieve all entities
        Task UpdateAsync(T entity); // Update an existing entity
        Task DeleteAsync(int id); // Delete an entity by ID
    }
}
