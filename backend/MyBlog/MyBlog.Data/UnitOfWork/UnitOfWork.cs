using Microsoft.EntityFrameworkCore;
using MyBlog.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using MyBlog.Data.Exceptions;
using MyBlog.Domain.Models.Media;

namespace MyBlog.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AddMyBlogData _dbContext;

        public UnitOfWork(AddMyBlogData dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception)
            {
                if (exception.InnerException is PostgresException postgresException)
                {
                    if (postgresException.SqlState == PostgresErrorCodes.UniqueViolation &&
                        postgresException.ConstraintName == "IX_MediaFiles_Sha256")
                    {
                        throw new DuplicateMediaHashException(exception);
                    }

                    if (postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation)
                    {
                        if (postgresException.ConstraintName == "FK_PostMedia_MediaFiles_MediaFileId" || postgresException.ConstraintName == "FK_Posts_MediaFiles_CoverImageId")
                        {
                            var isMediaDeletion = exception.Entries.Any(enrtry => enrtry.Entity is MediaFile && enrtry.State == EntityState.Deleted);

                            if (isMediaDeletion)
                            {
                                throw new MediaInUseException(exception);
                            }
                        }
                    }
                }

                throw;
            }
        }
       
    }
}
