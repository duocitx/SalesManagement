using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Configuration;
using Translate.Entities;

namespace Translate.Services
{
    public class ResourceService : IResourceService
    {
        private readonly string connectionString;

        public ResourceService()
        {
            connectionString = WebConfigurationManager.ConnectionStrings["GlobalizationConnection"].ConnectionString;
        }

        public async Task<IEnumerable<Resource>> Search(string query, CancellationToken cancellationToken = default)
        {
            List<Resource> resources = new List<Resource>();
            if (string.IsNullOrWhiteSpace(query))
            {
                query = "";
            }
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand($"SELECT [Culture], [Name], [Value] FROM [Resources] WHERE [Name] LIKE @Keyword", connection);
            SqlDataReader reader = null;
            try
            {
                await connection.OpenAsync(cancellationToken);
                command.Parameters.AddWithValue("@Keyword", $"%{query}%");
                reader = await command.ExecuteReaderAsync(cancellationToken);

                while (reader.Read())
                {
                    var resource = new Resource
                    {
                        Culture = reader.IsDBNull(0) ? "" : reader.GetString(0),
                        Name = reader.IsDBNull(1) ? "" : reader.GetString(1),
                        Value = reader.IsDBNull(2) ? "" : reader.GetString(2)
                    };

                    resources.Add(resource);
                }
            }
            catch
            {
                throw;
            }
            finally
            {
                reader?.Close();
                command.Dispose();
                connection.Dispose();
            }
            return resources;
        }

        public async Task Remove(string name, CancellationToken cancellationToken = default)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand("DELETE FROM [Resources] WHERE [Name] = @Name", connection);
            try
            {
                await connection.OpenAsync(cancellationToken);
                command.Parameters.AddWithValue("@Name", name);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }
            catch
            {
                throw;
            }
            finally
            {
                command.Dispose();
                connection.Dispose();
            }
        }

        public async Task Update(Resource resource, CancellationToken cancellationToken = default)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand("UPDATE [Resources] SET [Value] = @Value WHERE [Name] = @Name AND [Culture] = @Culture", connection);
            try
            {
                await connection.OpenAsync(cancellationToken);
                command.Parameters.AddWithValue("@Value", resource.Value);
                command.Parameters.AddWithValue("@Name", resource.Name);
                command.Parameters.AddWithValue("@Culture", resource.Culture);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }
            catch
            {
                throw;
            }
            finally
            {
                command.Dispose();
                connection.Dispose();
            }
        }

        #region NotImplemented
        public Task Add(Resource entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task Add(IEnumerable<Resource> entities, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdate(CancellationToken cancellationToken, Resource entity, params string[] propertyNames)
        {
            throw new NotImplementedException();
        }

        public Task AddOrUpdate(CancellationToken cancellationToken, Resource entity, params Expression<Func<Resource, object>>[] properties)
        {
            throw new NotImplementedException();
        }

        public IQueryable<Resource> Search(Expression<Func<Resource, bool>> filter = null, Func<IQueryable<Resource>, IOrderedQueryable<Resource>> orderBy = null, string includeProperties = "")
        {
            throw new NotImplementedException();
        }

        public Task<Resource> Single(params object[] keyValues)
        {
            throw new NotImplementedException();
        }

        public Task<Resource> Single(CancellationToken cancellationToken, params object[] keyValues)
        {
            throw new NotImplementedException();
        }

        public Task Update(CancellationToken cancellationToken, Resource entity, params string[] propertyNames)
        {
            throw new NotImplementedException();
        }

        public Task Update(CancellationToken cancellationToken, Resource entity, params Expression<Func<Resource, object>>[] properties)
        {
            throw new NotImplementedException();
        }

        public Task Remove(Resource entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
