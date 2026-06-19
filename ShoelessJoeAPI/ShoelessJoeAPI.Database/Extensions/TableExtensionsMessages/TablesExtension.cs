using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.Core.Parameters;

namespace ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages
{
    public class TablesExtension<T> where T: class
    {
        #region Public Methods
        public async static Task<List<int>> GetIndexesAsync(List<int> list, BaseParameters parameters, IQueryable<T> query, IConfiguration configuration)
        {
            parameters.Index ??= 0;

            if (parameters.IncludeIndexes.HasValue && parameters.IncludeIndexes.Value)
            {
                list ??= [];
                int total = await query.CountAsync();
                int numPages = (int)Math.Ceiling((double)total / configuration.GetStandardTakeValue());
                int maxPagesLength = int.Parse(configuration["PageIndexes:MaxNumPages"]);
                int halfLength = (int)Math.Floor((double)maxPagesLength / 2);
                int startingIndex = 0;
                int endingIndex = numPages;

                if (parameters.Index > halfLength)
                {
                    startingIndex = parameters.Index.Value - halfLength;
                    endingIndex = parameters.Index.Value + halfLength;
                }
                else if (numPages > maxPagesLength)
                {
                    endingIndex = maxPagesLength;
                }

                if (startingIndex != 0)
                {
                    list.Add(0);
                }

                for (int i = startingIndex; i < endingIndex; i++)
                {
                    list.Add(i);
                }

                if (endingIndex != numPages)
                {
                    list.Add(numPages);
                }

                return list;
            }

            return list;
        }
        #endregion
    }
}
